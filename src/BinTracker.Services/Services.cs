using System.Security.Cryptography;
using System.Text.Json;
using BinTracker.Core;
using BinTracker.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BinTracker.Services;

public sealed record BalanceRow(int CustomerId, string CustomerName, int ContainerTypeId, string ContainerTypeName, int Balance)
{
    public bool IsOutstanding => Balance > 0;
    public bool IsCredit => Balance < 0;
}

public sealed class UserSession(IBusinessClock clock) : IUserContext
{
    private static readonly UserSessionState AnonymousState = new(
        UserId: null,
        Username: "anonymous",
        DisplayName: "Not signed in",
        Role: UserRole.Viewer,
        AuthorizationRevision: 0,
        MustChangePassword: false,
        LoginUtc: null);

    private UserSessionState state = AnonymousState;

    public string SessionId { get; } = Guid.NewGuid().ToString("N");
    public int? UserId => Volatile.Read(ref state).UserId;
    public string Username => Volatile.Read(ref state).Username;
    public string DisplayName => Volatile.Read(ref state).DisplayName;
    public UserRole Role => Volatile.Read(ref state).Role;
    public long AuthorizationRevision => Volatile.Read(ref state).AuthorizationRevision;
    public bool MustChangePassword => Volatile.Read(ref state).MustChangePassword;
    public DateTime? LoginUtc => Volatile.Read(ref state).LoginUtc;
    public bool IsAuthenticated => Volatile.Read(ref state).UserId.HasValue;

    public void SignIn(UserAccount user)
    {
        ArgumentNullException.ThrowIfNull(user);

        Volatile.Write(ref state, new UserSessionState(
            user.Id,
            user.Username,
            user.DisplayName,
            user.Role,
            user.AuthorizationRevision,
            user.MustChangePassword,
            clock.UtcNow));
    }

    internal void RefreshAuthorization(UserAccount user)
    {
        ArgumentNullException.ThrowIfNull(user);

        while (true)
        {
            var current = Volatile.Read(ref state);
            if (current.UserId != user.Id)
                return;

            var updated = current with
            {
                Username = user.Username,
                DisplayName = user.DisplayName,
                Role = user.Role,
                AuthorizationRevision = user.AuthorizationRevision,
                MustChangePassword = user.MustChangePassword
            };
            if (ReferenceEquals(
                    Interlocked.CompareExchange(ref state, updated, current),
                    current))
            {
                return;
            }
        }
    }

    internal AuthenticatedUserSession? SignOut()
    {
        var prior = Interlocked.Exchange(ref state, AnonymousState);
        return prior.UserId.HasValue
            ? new(prior.UserId.Value, prior.Username, prior.DisplayName)
            : null;
    }

    public void PasswordChanged()
    {
        while (true)
        {
            var current = Volatile.Read(ref state);
            if (!current.UserId.HasValue || !current.MustChangePassword)
                return;

            var updated = current with { MustChangePassword = false };
            if (ReferenceEquals(
                    Interlocked.CompareExchange(ref state, updated, current),
                    current))
            {
                return;
            }
        }
    }

    private sealed record UserSessionState(
        int? UserId,
        string Username,
        string DisplayName,
        UserRole Role,
        long AuthorizationRevision,
        bool MustChangePassword,
        DateTime? LoginUtc);
}

internal sealed record AuthenticatedUserSession(
    int UserId,
    string Username,
    string DisplayName);

public interface IAuditService
{
    Task<IReadOnlyList<AuditEventSummary>> GetRecentAsync(int limit = 500, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AuditTrailRow>> GetAuditTrailAsync(AuditReviewFilter filter = AuditReviewFilter.All,
        int limit = 500, CancellationToken cancellationToken = default);
    Task<AdministratorReviewState> GetAdministratorReviewStateAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PendingMovementChangeAuditEvent>> GetUnreviewedMovementChangesAsync(CancellationToken cancellationToken = default);
    Task MarkMovementChangesReviewedAsync(IReadOnlyCollection<long> auditEventIds, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MovementBatchAuditLine>> GetMovementBatchDetailAsync(int batchId, CancellationToken cancellationToken = default);
    Task<MovementChangeAuditDetail?> GetMovementChangeDetailAsync(long auditEventId, CancellationToken cancellationToken = default);
    event EventHandler<AdministratorReviewState>? AdministratorReviewStateChanged;
}

public sealed record AuditEventSummary(
    long Id,
    DateTime TimestampUtc,
    string Username,
    string Action,
    string EntityType,
    string? EntityId,
    string Description,
    bool Succeeded);

public sealed record PendingMovementChangeAuditEvent(
    long Id,
    DateTime TimestampUtc,
    string Username,
    string Action,
    string EntityType,
    string? EntityId,
    string Description);

internal interface IAuditAppender
{
    Task AppendAsync(
        string action,
        string entityType,
        string? entityId,
        string description,
        bool succeeded = true,
        object? before = null,
        object? after = null,
        CancellationToken cancellationToken = default);
}

internal interface IAuthenticationAuditAppender
{
    Task AppendAuthenticationEventAsync(
        string action,
        string entityType,
        string? entityId,
        string description,
        int? actorUserId,
        string actorUsername,
        bool succeeded = true,
        object? before = null,
        object? after = null,
        CancellationToken cancellationToken = default);
}

internal static class TrustedAuditExtensions
{
    public static Task WriteAsync(
        this IAuditService audit,
        string action,
        string entityType,
        string? entityId,
        string description,
        bool succeeded = true,
        object? before = null,
        object? after = null,
        CancellationToken cancellationToken = default) =>
        audit is IAuditAppender appender
            ? appender.AppendAsync(
                action, entityType, entityId, description,
                succeeded, before, after, cancellationToken)
            : throw new InvalidOperationException(
                "The configured audit query service does not provide the trusted internal audit appender.");
}

public enum AuditReviewFilter { All, NeedsReview, Reviewed }

public sealed record AdministratorReviewState(int PendingCount);

public sealed record AuditTrailRow(long Id, DateTime TimestampUtc, string Username, string Action,
    string EntityType, string? EntityId, string Description, bool Succeeded,
    bool RequiresAdministratorReview, DateTime? ReviewedUtc, int? ReviewedByUserId,
    string? ReviewedByUsername)
{
    public string ActionDisplay => AuditActionDisplay.Label(Action);
    public string ReviewState => AuditReviewPolicy.StateText(RequiresAdministratorReview, ReviewedUtc);
    public string ReviewedBy => ReviewedUtc.HasValue
        ? $"{ReviewedByUsername ?? "Administrator"} · {ReviewedUtc.Value:yyyy-MM-dd HH:mm} UTC"
        : string.Empty;
    public bool CanMarkReviewed => AuditReviewPolicy.CanMarkReviewed(this);
    public bool HasAuthoritativeBatchDetail =>
        EntityType == "MovementBatch" && int.TryParse(EntityId, out _);
    public long? ReferencedMovementChangeAuditEventId =>
        AuditReviewPolicy.TryGetAcknowledgedAuditEventId(Action, EntityType, EntityId, out var id) ? id : null;
    public bool HasMovementChangeDetail =>
        AuditReviewPolicy.IsMovementChangeAction(Action) || ReferencedMovementChangeAuditEventId.HasValue;
}

public static class AuditActionDisplay
{
    public static string Label(string action) => action switch
    {
        "MOVEMENT_REVERSED" => "Movement reversed",
        "MOVEMENT_RESTORED" => "Movement restored",
        "MOVEMENT_CORRECTED" => "Movement corrected",
        "MOVEMENT_BATCH_CORRECTED" => "Batch corrected",
        "MOVEMENT_CHANGE_REVIEWED" => "Movement change reviewed",
        "LOGIN_SUCCESS" => "Login succeeded",
        "LOGIN_FAILED" => "Login failed",
        "LOGOUT" => "Logout",
        _ => string.Join(' ', action.Split('_', StringSplitOptions.RemoveEmptyEntries)
            .Select((word, index) => index == 0
                ? char.ToUpperInvariant(word[0]) + word[1..].ToLowerInvariant()
                : word.ToLowerInvariant()))
    };
}

public static class AuditReviewPolicy
{
    private static readonly HashSet<string> MovementChangeActions = new(StringComparer.Ordinal)
    {
        "MOVEMENT_REVERSED", "MOVEMENT_RESTORED", "MOVEMENT_CORRECTED", "MOVEMENT_BATCH_CORRECTED"
    };

    public static bool IsMovementChangeAction(string action) => MovementChangeActions.Contains(action);
    public static bool TryGetAcknowledgedAuditEventId(string action, string entityType, string? entityId, out long id)
    {
        id = 0;
        return action == "MOVEMENT_CHANGE_REVIEWED" && entityType == "AuditEvent" &&
            long.TryParse(entityId, out id) && id > 0;
    }
    public static string StateText(bool required, DateTime? reviewedUtc) =>
        !required ? string.Empty : reviewedUtc.HasValue ? "Reviewed" : "Needs review";
    public static bool CanMarkReviewed(AuditTrailRow? row) => row is not null && row.Succeeded &&
        row.RequiresAdministratorReview && !row.ReviewedUtc.HasValue && IsMovementChangeAction(row.Action);
    public static bool Matches(AuditTrailRow row, AuditReviewFilter filter) => filter switch
    {
        AuditReviewFilter.All => true,
        AuditReviewFilter.NeedsReview => row.RequiresAdministratorReview && !row.ReviewedUtc.HasValue,
        AuditReviewFilter.Reviewed => row.RequiresAdministratorReview && row.ReviewedUtc.HasValue,
        _ => throw new ArgumentOutOfRangeException(nameof(filter), filter, "Audit review filter is invalid.")
    };
    public static AuditTrailRow? SelectOldestPending(IEnumerable<AuditTrailRow> rows) => rows
        .Where(CanMarkReviewed).OrderBy(x => x.TimestampUtc).ThenBy(x => x.Id).FirstOrDefault();
}

public sealed record MovementBatchAuditLine(long MovementId, int BatchId, DateOnly MovementDate,
    string CustomerCode, string CustomerName, string ContainerType, MovementType Direction,
    int Quantity, string Reference, string Notes);

public sealed record MovementChangeAuditLine(string Role, long MovementId, int? BatchId,
    DateOnly MovementDate, string CustomerCode, string CustomerName, string ContainerType,
    MovementType Direction, int Quantity, string Reference, string Notes, long? LinkedMovementId)
{
    public string ReferenceAndNotes => string.Join(" · ", new[] { Reference, Notes }.Where(x => !string.IsNullOrWhiteSpace(x)));
}

public sealed record MovementChangeAuditDetail(long AuditEventId, string Action, string Actor,
    DateTime ChangedUtc, string Reason, int? OriginalBatchId, int? ReplacementBatchId,
    IReadOnlyList<MovementChangeAuditLine> Lines, bool OpenedFromReviewAcknowledgement = false,
    string? ReviewedBy = null, DateTime? ReviewedUtc = null,
    NativeMovementChangeAuditEvidence? NativeEvidence = null);

/// <summary>Client-neutral native schema17 operation evidence shown by Audit/History detail.</summary>
public sealed record NativeMovementChangeAuditEvidence(
    long LogicalRootId,
    long OperationId,
    Guid ClientOperationId,
    MovementCorrectionKind OperationKind,
    int ExpectedGenerationNumber,
    int ResultGenerationNumber,
    long GenerationId,
    LogicalMovementGenerationAction GenerationAction,
    int? PhysicalOutputBatchId,
    IReadOnlyList<NativeMovementChangeAuditLine> Lines);

public sealed record NativeMovementChangeAuditLine(
    long LogicalLineId,
    int OriginalDisplayOrdinal,
    long GenerationLineId,
    long PreviousGenerationLineId,
    LogicalMovementLineState PriorState,
    LogicalMovementLineState ResultingState,
    LogicalMovementGenerationAction Action,
    MovementChangeField AppliedFieldMask,
    IReadOnlyList<MovementChangeAuditLine> Evidence);

public sealed record MovementChangeDifference(string Field, string OriginalValue, string CorrectedValue)
{
    public string Display => $"{Field}: {OriginalValue} → {CorrectedValue}";
}

/// <summary>Builds presentation-independent, field-accurate before/after correction differences.</summary>
public static class MovementChangeComparison
{
    public static IReadOnlyList<MovementChangeDifference> Compare(IReadOnlyList<MovementChangeAuditLine> lines)
    {
        var originals = lines.Where(x => x.Role == "Original").OrderBy(x => x.MovementId).ToArray();
        var replacements = lines.Where(x => x.Role == "Corrected replacement").OrderBy(x => x.MovementId).ToArray();
        if (originals.Length == 0 || originals.Length != replacements.Length) return [];
        if (originals.Length > 1) return CompareBatch(originals, replacements);
        var before = originals[0]; var after = replacements[0];
        var differences = new List<MovementChangeDifference>();
        Add(differences, "Date", before.MovementDate.ToString("dd/MM/yyyy"), after.MovementDate.ToString("dd/MM/yyyy"));
        Add(differences, "Customer", Customer(before), Customer(after));
        Add(differences, "Container", before.ContainerType, after.ContainerType);
        Add(differences, "Direction", before.Direction.ToString().ToUpperInvariant(), after.Direction.ToString().ToUpperInvariant());
        Add(differences, "Quantity", before.Quantity.ToString("N0"), after.Quantity.ToString("N0"));
        Add(differences, "Reference", Text(before.Reference), Text(after.Reference));
        Add(differences, "Notes", Text(before.Notes), Text(after.Notes));
        return differences;
    }

    public static string Describe(IReadOnlyList<MovementChangeAuditLine> lines)
    {
        var differences = Compare(lines);
        if (differences.Count > 0) return string.Join(Environment.NewLine, differences.Select(x => x.Display));
        return lines.Any(x => x.Role.Contains("reversal", StringComparison.OrdinalIgnoreCase))
            ? "Reversal neutralises the selected original movement."
            : "No corrected field difference could be resolved.";
    }

    private static IReadOnlyList<MovementChangeDifference> CompareBatch(
        IReadOnlyList<MovementChangeAuditLine> originals, IReadOnlyList<MovementChangeAuditLine> replacements)
    {
        var result = new List<MovementChangeDifference>();
        AddDistinct(result, "Date", originals.Select(x => x.MovementDate.ToString("dd/MM/yyyy")), replacements.Select(x => x.MovementDate.ToString("dd/MM/yyyy")));
        AddDistinct(result, "Direction", originals.Select(x => x.Direction.ToString().ToUpperInvariant()), replacements.Select(x => x.Direction.ToString().ToUpperInvariant()));
        return result;
    }

    private static void AddDistinct(List<MovementChangeDifference> result, string field,
        IEnumerable<string> originals, IEnumerable<string> replacements)
    {
        var before = originals.Distinct().Order().ToArray(); var after = replacements.Distinct().Order().ToArray();
        Add(result, field, string.Join(", ", before), string.Join(", ", after));
    }
    private static void Add(List<MovementChangeDifference> result, string field, string before, string after)
    { if (!string.Equals(before, after, StringComparison.Ordinal)) result.Add(new(field, before, after)); }
    private static string Customer(MovementChangeAuditLine line) => string.IsNullOrWhiteSpace(line.CustomerCode)
        ? line.CustomerName : string.IsNullOrWhiteSpace(line.CustomerName) ? line.CustomerCode : $"{line.CustomerCode} — {line.CustomerName}";
    private static string Text(string value) => string.IsNullOrWhiteSpace(value) ? "(blank)" : value;
}

/// <summary>Describes native changes from generation pointers, never audit JSON or root-source values.</summary>
public static class NativeMovementChangeComparison
{
    public static string Describe(IReadOnlyList<NativeMovementChangeAuditLine> lines)
    {
        var descriptions = new List<string>();
        foreach (var line in lines.OrderBy(x => x.OriginalDisplayOrdinal))
        {
            var prior = line.Evidence.FirstOrDefault(x => x.Role == "Prior effective");
            var result = line.Evidence.FirstOrDefault(x => x.Role == "Result effective");
            var terminal = line.Evidence.FirstOrDefault(x => x.Role == "Result terminal reversal");
            if (prior is not null && result is not null)
            {
                var differences = MovementChangeComparison.Compare([
                    prior with { Role = "Original" }, result with { Role = "Corrected replacement" }]);
                if (differences.Count > 0)
                    descriptions.Add($"Line {line.OriginalDisplayOrdinal + 1}: {string.Join("; ", differences.Select(x => x.Display))}");
            }
            else if (prior is not null && terminal is not null)
                descriptions.Add($"Line {line.OriginalDisplayOrdinal + 1}: reversed by movement #{terminal.MovementId}.");
            else if (line.PriorState != line.ResultingState)
                descriptions.Add($"Line {line.OriginalDisplayOrdinal + 1}: {line.PriorState} → {line.ResultingState}.");
        }
        return descriptions.Count == 0 ? "No field difference; see the generation-line evidence below." :
            string.Join(Environment.NewLine, descriptions);
    }
}

internal sealed class AuditService(
    IDbContextFactory<BinTrackerDbContext> factory,
    IUserContext session,
    ICurrentAccountAuthorization authorization,
    IBusinessClock clock,
    IClientContext client,
    IMovementMutationWriter mutationWriter) : IAuditService, IAuditAppender, IAuthenticationAuditAppender
{
    public event EventHandler<AdministratorReviewState>? AdministratorReviewStateChanged;
    public Task AppendAsync(
        string action,
        string entityType,
        string? entityId,
        string description,
        bool succeeded = true,
        object? before = null,
        object? after = null,
        CancellationToken cancellationToken = default) =>
        AppendCoreAsync(
            action, entityType, entityId, description,
            session.UserId, session.Username,
            succeeded, before, after, cancellationToken);

    public Task AppendAuthenticationEventAsync(
        string action,
        string entityType,
        string? entityId,
        string description,
        int? actorUserId,
        string actorUsername,
        bool succeeded = true,
        object? before = null,
        object? after = null,
        CancellationToken cancellationToken = default) =>
        AppendCoreAsync(
            action, entityType, entityId, description,
            actorUserId, actorUsername,
            succeeded, before, after, cancellationToken);

    private async Task AppendCoreAsync(
        string action,
        string entityType,
        string? entityId,
        string description,
        int? actorUserId,
        string actorUsername,
        bool succeeded,
        object? before,
        object? after,
        CancellationToken cancellationToken)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        db.AuditEvents.Add(TrustedAuditEventFactory.Create(
            action,
            entityType,
            entityId,
            description,
            actorUserId,
            actorUsername,
            succeeded,
            before,
            after,
            clock,
            client,
            session.SessionId));
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AuditEventSummary>> GetRecentAsync(int limit = 500, CancellationToken cancellationToken = default)
    {
        await authorization.RequireAdministratorAsync(cancellationToken);
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.AuditEvents.AsNoTracking()
            .OrderByDescending(x => x.TimestampUtc)
            .Take(Math.Clamp(limit, 1, 5000))
            .Select(x => new AuditEventSummary(
                x.Id,
                x.TimestampUtc,
                x.Username,
                x.Action,
                x.EntityType,
                x.EntityId,
                x.Description,
                x.Succeeded))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AuditTrailRow>> GetAuditTrailAsync(AuditReviewFilter filter = AuditReviewFilter.All,
        int limit = 500, CancellationToken cancellationToken = default)
    {
        await authorization.RequireAdministratorAsync(cancellationToken);
        ProviderNeutralValidation.RequireDefined(filter, nameof(filter));
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var query = db.AuditEvents.AsNoTracking();
        query = filter switch
        {
            AuditReviewFilter.NeedsReview => query.Where(x => x.RequiresAdministratorReview && x.ReviewedUtc == null),
            AuditReviewFilter.Reviewed => query.Where(x => x.RequiresAdministratorReview && x.ReviewedUtc != null),
            _ => query
        };
        return await query.OrderByDescending(x => x.TimestampUtc).ThenByDescending(x => x.Id)
            .Take(Math.Clamp(limit, 1, 5000))
            .Select(x => new AuditTrailRow(x.Id, x.TimestampUtc, x.Username, x.Action, x.EntityType,
                x.EntityId, x.Description, x.Succeeded, x.RequiresAdministratorReview, x.ReviewedUtc,
                x.ReviewedByUserId, x.ReviewedByUsername))
            .ToListAsync(cancellationToken);
    }

    public async Task<AdministratorReviewState> GetAdministratorReviewStateAsync(CancellationToken cancellationToken = default)
    {
        await authorization.RequireAdministratorAsync(cancellationToken);
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return new(await db.AuditEvents.CountAsync(
            x => x.RequiresAdministratorReview && x.ReviewedUtc == null, cancellationToken));
    }

    public async Task<IReadOnlyList<PendingMovementChangeAuditEvent>> GetUnreviewedMovementChangesAsync(CancellationToken cancellationToken = default)
    {
        await authorization.RequireAdministratorAsync(cancellationToken);
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.AuditEvents.AsNoTracking()
            .Where(x => x.RequiresAdministratorReview && x.ReviewedUtc == null)
            .OrderBy(x => x.TimestampUtc)
            .Select(x => new PendingMovementChangeAuditEvent(
                x.Id,
                x.TimestampUtc,
                x.Username,
                x.Action,
                x.EntityType,
                x.EntityId,
                x.Description))
            .ToListAsync(cancellationToken);
    }

    public async Task MarkMovementChangesReviewedAsync(IReadOnlyCollection<long> auditEventIds, CancellationToken cancellationToken = default)
    {
        var actor = await authorization.RequireAdministratorAsync(cancellationToken);
        if (auditEventIds.Count == 0) return;
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);
        var events = await db.AuditEvents.Where(x => auditEventIds.Contains(x.Id) &&
            x.RequiresAdministratorReview && x.ReviewedUtc == null).ToListAsync(cancellationToken);
        if (events.Count != auditEventIds.Distinct().Count())
        {
            await tx.RollbackAsync(cancellationToken);
            throw new InvalidOperationException("One or more selected movement-change events are not eligible for review or were already reviewed.");
        }

        // A native review acknowledges already-committed operation evidence.
        // Read the same native detail evidence in this transaction so every
        // predecessor and transformation attribution is proven before tracked
        // review state is changed.
        foreach (var item in events)
        {
            var association = await mutationWriter.InspectAuditAssociationAsync(db, item.Id, cancellationToken);
            if (association.Kind == MovementAuditAssociationKind.Native)
                _ = await mutationWriter.ReadNativeAuditEvidenceAsync(db, item.Id, cancellationToken);
        }

        var reviewedAt = clock.UtcNow;
        foreach (var item in events)
        {
            item.ReviewedUtc = reviewedAt; item.ReviewedByUserId = actor.UserId;
            item.ReviewedByUsername = actor.Username;
        }
        db.AuditEvents.Add(new AuditEvent { TimestampUtc = reviewedAt, UserId = actor.UserId,
            Username = actor.Username, Action = "MOVEMENT_CHANGE_REVIEWED", EntityType = "AuditEvent",
            EntityId = string.Join(",", events.Select(x => x.Id)),
            Description = string.Join(" ", events.OrderBy(x => x.Id).Select(x =>
                $"Administrator {actor.Username} reviewed {AuditActionDisplay.Label(x.Action).ToLowerInvariant()} " +
                $"#{x.EntityId} performed by {x.Username} (audit event #{x.Id}).")),
            BeforeValues = JsonSerializer.Serialize(events.Select(x => new { x.Id, x.Action, x.Username })),
            AfterValues = JsonSerializer.Serialize(new { ReviewedAt = reviewedAt, ReviewedBy = actor.Username }),
            ComputerName = client.DeviceName, SessionId = session.SessionId, Succeeded = true });
        await db.SaveChangesAsync(cancellationToken); await tx.CommitAsync(cancellationToken);
        AdministratorReviewStateChanged?.Invoke(this, await GetAdministratorReviewStateAsync(cancellationToken));
    }

    public async Task<IReadOnlyList<MovementBatchAuditLine>> GetMovementBatchDetailAsync(int batchId, CancellationToken cancellationToken = default)
    {
        await authorization.RequireAdministratorAsync(cancellationToken);
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.BinMovements.AsNoTracking().Where(x => x.MovementBatchId == batchId)
            .OrderBy(x => x.Id).Select(x => new MovementBatchAuditLine(x.Id, batchId, x.MovementDate,
                x.Customer.CustomerCode ?? "", x.Customer.Name, x.ContainerType.Name, x.MovementType,
                x.Quantity, x.ReferenceNumber ?? "", x.Notes ?? "")).ToListAsync(cancellationToken);
    }

    public async Task<MovementChangeAuditDetail?> GetMovementChangeDetailAsync(long auditEventId, CancellationToken cancellationToken = default)
    {
        await authorization.RequireAdministratorAsync(cancellationToken);
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var requestedEvent = await db.AuditEvents.AsNoTracking().SingleOrDefaultAsync(x => x.Id == auditEventId, cancellationToken);
        if (requestedEvent is null) return null;
        var openedFromAcknowledgement = AuditReviewPolicy.TryGetAcknowledgedAuditEventId(
            requestedEvent.Action, requestedEvent.EntityType, requestedEvent.EntityId, out var referencedId);
        var auditEvent = openedFromAcknowledgement
            ? await db.AuditEvents.AsNoTracking().SingleOrDefaultAsync(x => x.Id == referencedId, cancellationToken)
            : requestedEvent;
        if (auditEvent is null || !AuditReviewPolicy.IsMovementChangeAction(auditEvent.Action)) return null;
        if (openedFromAcknowledgement && (!auditEvent.ReviewedUtc.HasValue ||
            !string.Equals(auditEvent.ReviewedByUsername, requestedEvent.Username, StringComparison.Ordinal))) return null;

        var association = await mutationWriter.InspectAuditAssociationAsync(
            db, auditEvent.Id, cancellationToken);
        if (association.Kind == MovementAuditAssociationKind.Native)
        {
            var native = await mutationWriter.ReadNativeAuditEvidenceAsync(db, auditEvent.Id, cancellationToken);
            var nativeDetail = ToNativeDetail(native);
            return new(auditEvent.Id, auditEvent.Action, native.ActorUsername, native.CreatedUtc,
                native.Reason, null, native.PhysicalOutputBatchId,
                nativeDetail.Lines.SelectMany(x => x.Evidence).ToArray(), openedFromAcknowledgement,
                auditEvent.ReviewedByUsername, auditEvent.ReviewedUtc, nativeDetail);
        }

        if (auditEvent.Action == "MOVEMENT_REVERSED")
        {
            if (!long.TryParse(auditEvent.EntityId, out var originalId)) return null;
            var rows = await db.BinMovements.AsNoTracking()
                .Where(x => x.Id == originalId || x.ReversesMovementId == originalId)
                .OrderBy(x => x.Id).Select(x => new { Movement = x, x.Customer.CustomerCode,
                    CustomerName = x.Customer.Name, Container = x.ContainerType.Name }).ToListAsync(cancellationToken);
            if (rows.Count != 2 || rows.Count(x => x.Movement.Id == originalId) != 1 ||
                rows.Count(x => x.Movement.ReversesMovementId == originalId) != 1) return null;
            return new(auditEvent.Id, auditEvent.Action, auditEvent.Username, auditEvent.TimestampUtc,
                rows.Single(x => x.Movement.ReversesMovementId == originalId).Movement.CorrectionReason ?? "",
                rows.Single(x => x.Movement.Id == originalId).Movement.MovementBatchId, null,
                rows.Select(x => ToLine(x.Movement.Id == originalId ? "Original" : "Neutralising reversal",
                    x.Movement, x.CustomerCode ?? "", x.CustomerName, x.Container,
                    x.Movement.Id == originalId ? rows.Single(y => y.Movement.ReversesMovementId == originalId).Movement.Id : originalId)).ToArray(),
                openedFromAcknowledgement, auditEvent.ReviewedByUsername, auditEvent.ReviewedUtc);
        }

        var parsed = ParseCorrectionLineage(auditEvent.AfterValues);
        if (parsed.Length == 0) return null;
        var originalIds = parsed.Select(x => x.Original).ToList();
        var neutralIds = parsed.Select(x => x.Neutral).ToList();
        var replacementIds = parsed.Select(x => x.Replacement).ToList();
        var allIds = originalIds.Concat(neutralIds).Concat(replacementIds).Distinct().ToList();
        if (allIds.Count != parsed.Length * 3) return null;
        var movements = await db.BinMovements.AsNoTracking().Where(x => allIds.Contains(x.Id))
            .Select(x => new { Movement = x, x.Customer.CustomerCode, CustomerName = x.Customer.Name,
                Container = x.ContainerType.Name }).ToListAsync(cancellationToken);
        if (movements.Count != allIds.Count) return null;
        var operations = await db.MovementCorrectionOperations.AsNoTracking().Include(x => x.Lines)
            .Where(x => x.Lines.Any(l => originalIds.Contains(l.OriginalMovementId))).ToListAsync(cancellationToken);
        var matching = operations.Where(op => op.Lines.Count == parsed.Length && parsed.All(p => op.Lines.Any(l =>
            l.OriginalMovementId == p.Original && l.NeutralisingMovementId == p.Neutral && l.ReplacementMovementId == p.Replacement))).ToArray();
        if (matching.Length != 1) return null;
        var operation = matching[0];
        var lines = new List<MovementChangeAuditLine>();
        foreach (var item in parsed)
        {
            var original = movements.Single(x => x.Movement.Id == item.Original);
            var neutral = movements.Single(x => x.Movement.Id == item.Neutral);
            var replacement = movements.Single(x => x.Movement.Id == item.Replacement);
            lines.Add(ToLine("Original", original.Movement, original.CustomerCode ?? "", original.CustomerName, original.Container, neutral.Movement.Id));
            lines.Add(ToLine("Neutraliser", neutral.Movement, neutral.CustomerCode ?? "", neutral.CustomerName, neutral.Container, original.Movement.Id));
            lines.Add(ToLine("Corrected replacement", replacement.Movement, replacement.CustomerCode ?? "", replacement.CustomerName, replacement.Container, original.Movement.Id));
        }
        return new(auditEvent.Id, auditEvent.Action, operation.ActorUsername, operation.CreatedUtc,
            operation.Reason, operation.OriginalBatchId, operation.ReplacementBatchId, lines,
            openedFromAcknowledgement, auditEvent.ReviewedByUsername, auditEvent.ReviewedUtc);
    }

    private static MovementChangeAuditLine ToLine(string role, BinMovement movement, string code,
        string customer, string container, long? linkedId) => new(role, movement.Id, movement.MovementBatchId,
        movement.MovementDate, code, customer, container, movement.MovementType, movement.Quantity,
        movement.ReferenceNumber ?? "", movement.Notes ?? "", linkedId);

    private static NativeMovementChangeAuditEvidence ToNativeDetail(NativeMovementAuditEvidence native)
    {
        MovementChangeAuditLine ToLine(string role, NativeMovementAuditMovement movement, long? linkedId = null) =>
            new(role, movement.MovementId, movement.MovementBatchId, movement.MovementDate,
                movement.CustomerCode, movement.CustomerName, movement.ContainerType, movement.Direction,
                movement.Quantity, movement.Reference, movement.Notes, linkedId);
        var lines = native.Lines.Select(line =>
        {
            var evidence = new List<MovementChangeAuditLine>
            {
                ToLine("Original", line.Original)
            };
            if (line.PriorEffective is not null) evidence.Add(ToLine("Prior effective", line.PriorEffective));
            if (line.PriorTerminalReversal is not null) evidence.Add(ToLine("Prior terminal reversal", line.PriorTerminalReversal));
            if (line.ResultEffective is not null) evidence.Add(ToLine("Result effective", line.ResultEffective));
            if (line.ResultTerminalReversal is not null) evidence.Add(ToLine("Result terminal reversal", line.ResultTerminalReversal));
            evidence.AddRange(line.OperationEvidence.Select(item => ToLine(NativeRole(item.Role), item.Movement)));
            return new NativeMovementChangeAuditLine(line.LogicalMovementLineId, line.OriginalDisplayOrdinal,
                line.GenerationLineId, line.PreviousGenerationLineId ?? throw new InvalidOperationException(
                    "MOVEMENT_MUTATION_AUDIT_HEALTH_INVALID"), line.PriorState, line.ResultingState,
                line.Action, line.AppliedFieldMask, evidence);
        }).ToArray();
        return new(native.RootId.Value, native.OperationId, native.ClientOperationId, native.OperationKind,
            native.ExpectedGenerationNumber, native.ResultGenerationNumber, native.GenerationId,
            native.GenerationAction, native.PhysicalOutputBatchId, lines);
    }

    private static string NativeRole(LogicalMovementTransformationRole role) => role switch
    {
        LogicalMovementTransformationRole.CorrectionNeutraliser => "Correction neutraliser",
        LogicalMovementTransformationRole.CorrectionReplacement => "Correction replacement",
        LogicalMovementTransformationRole.OrdinaryReversal => "Ordinary reversal",
        LogicalMovementTransformationRole.Restoration => "Restoration",
        LogicalMovementTransformationRole.RootOriginal => "Root original evidence",
        _ => throw new InvalidOperationException("MOVEMENT_MUTATION_AUDIT_HEALTH_INVALID")
    };

    private static (long Original, long Neutral, long Replacement)[] ParseCorrectionLineage(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return [];
        try
        {
            using var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind != JsonValueKind.Array) return [];
            return document.RootElement.EnumerateArray().Select(x => (
                x.GetProperty("Id").GetInt64(),
                x.GetProperty("NeutralisingMovementId").GetInt64(),
                x.GetProperty("ReplacementMovementId").GetInt64())).ToArray();
        }
        catch (JsonException) { return []; }
        catch (InvalidOperationException) { return []; }
        catch (KeyNotFoundException) { return []; }
    }
}

public interface IAuthenticationService
{
    Task<bool> HasUsersAsync(CancellationToken cancellationToken = default);
    Task CreateInitialAdministratorAsync(string username, string displayName, string password, CancellationToken cancellationToken = default);
    Task<bool> LoginAsync(string username, string password, CancellationToken cancellationToken = default);
    Task ChangeOwnPasswordAsync(string currentPassword, string newPassword, CancellationToken cancellationToken = default);
    Task LogoutAsync(CancellationToken cancellationToken = default);
}

internal sealed class AuthenticationService(
    IDbContextFactory<BinTrackerDbContext> factory,
    UserSession session,
    IAuthenticationAuditAppender authenticationAudit,
    ITransactionalAudit transactionalAudit,
    IBusinessClock clock,
    ICurrentAccountAuthorization authorization) : IAuthenticationService
{
    public async Task<bool> HasUsersAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.UserAccounts.AnyAsync(cancellationToken);
    }

    public async Task CreateInitialAdministratorAsync(string username, string displayName, string password, CancellationToken cancellationToken = default)
    {
        username = SecurityIdentifierPolicy.CanonicalizeNewUsername(username);
        displayName = displayName.Trim();
        ValidateCredentials(username, displayName, password);

        var (hash, salt) = PasswordSecurity.Hash(password);
        await transactionalAudit.ExecuteAsync(async (scope, token) =>
        {
            if (await scope.Db.UserAccounts.AnyAsync(token))
                throw new InvalidOperationException("The initial administrator has already been created.");

            var user = new UserAccount
            {
                Username = username,
                DisplayName = displayName,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = UserRole.Administrator,
                IsActive = true,
                CreatedUtc = clock.UtcNow
            };
            scope.Db.UserAccounts.Add(user);
            await scope.Db.SaveChangesAsync(token);
            scope.AppendAuthentication(
                "USER_CREATED", "UserAccount", user.Id.ToString(),
                $"Initial administrator '{username}' created.",
                user.Id, user.Username,
                after: new { user.Username, user.DisplayName, user.Role });
            return true;
        }, cancellationToken);
    }

    public async Task<bool> LoginAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        // A login attempt is a new authentication boundary. Clear any prior
        // desktop identity before work that can fail or be cancelled so an old
        // user can never survive a return to the login screen.
        session.SignOut();

        cancellationToken.ThrowIfCancellationRequested();
        if (!SecurityIdentifierPolicy.IsPasswordWithinRequestBounds(password) ||
            !SecurityIdentifierPolicy.TryGetUsernameComparisonKey(username, out var usernameKey))
        {
            return false;
        }

        var result = await transactionalAudit.ExecuteAsync(async (scope, token) =>
        {
            var db = scope.Db;
            var identities = await db.UserAccounts.AsNoTracking()
                .Select(user => new { user.Id, user.Username })
                .ToListAsync(token);
            var matches = identities
                .Where(identity =>
                    SecurityIdentifierPolicy.TryGetUsernameComparisonKey(identity.Username, out var key) &&
                    string.Equals(key, usernameKey, StringComparison.Ordinal))
                .Select(identity => identity.Id)
                .ToArray();
            if (matches.Length > 1)
                throw new InvalidOperationException(
                    "Multiple accounts have the same canonical username. Authentication is blocked until the data conflict is resolved.");

            var user = matches.Length == 0
                ? null
                : await db.UserAccounts.SingleAsync(item => item.Id == matches[0], token);

            if (user is not null && user.IsLocked)
            {
                scope.AppendAuthentication(
                    "LOGIN_BLOCKED_LOCKED",
                    "Session",
                    null,
                    $"Login blocked because account '{user.Username}' is locked.",
                    user.Id,
                    user.Username,
                    succeeded: false);
                return new LoginAttemptResult(user, Locked: true, Succeeded: false);
            }

            var valid = user is not null &&
                        user.IsActive &&
                        PasswordSecurity.Verify(password, user.PasswordHash, user.PasswordSalt);

            if (!valid)
            {
                if (user is not null && user.IsActive)
                {
                    var settings = await db.ApplicationSettings.AsNoTracking()
                        .SingleOrDefaultAsync(x => x.Id == 1, token);
                    var maximum = Math.Max(1, settings?.MaxFailedLoginAttempts ?? 5);

                    // The database expression remains the concurrent increment
                    // arbiter; the surrounding transaction couples it to audit.
                    await db.UserAccounts
                        .Where(x => x.Id == user.Id && x.IsActive && !x.IsLocked)
                        .ExecuteUpdateAsync(
                            setters => setters.SetProperty(
                                x => x.FailedLoginCount,
                                x => x.FailedLoginCount + 1),
                            token);

                    await db.UserAccounts
                        .Where(x =>
                            x.Id == user.Id &&
                            !x.IsLocked &&
                            x.FailedLoginCount >= maximum)
                        .ExecuteUpdateAsync(
                            setters => setters
                                .SetProperty(x => x.IsLocked, true)
                                .SetProperty(x => x.LockedUtc, clock.UtcNow)
                                .SetProperty(x => x.AuthorizationRevision,
                                    x => x.AuthorizationRevision + 1),
                            token);

                    user = await db.UserAccounts
                        .AsNoTracking()
                        .SingleAsync(x => x.Id == user.Id, token);
                }

                scope.AppendAuthentication(
                    "LOGIN_FAILED",
                    "Session",
                    null,
                    $"Failed login attempt for username '{usernameKey}'.",
                    user?.Id,
                    usernameKey,
                    succeeded: false);

                if (user?.IsLocked == true)
                {
                    scope.AppendAuthentication(
                        "ACCOUNT_LOCKED",
                        "UserAccount",
                        user.Id.ToString(),
                        $"User '{user.Username}' locked after repeated failed login attempts.",
                        user.Id,
                        user.Username,
                        succeeded: false);
                }

                return new LoginAttemptResult(user, Locked: false, Succeeded: false);
            }

            var loginUtc = clock.UtcNow;
            var loginUpdated = await db.UserAccounts
                .Where(x => x.Id == user!.Id && x.IsActive && !x.IsLocked)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(x => x.LastLoginUtc, loginUtc)
                        .SetProperty(x => x.FailedLoginCount, 0)
                        .SetProperty(x => x.LockedUtc, (DateTime?)null),
                    token);

            if (loginUpdated != 1)
                throw new InvalidOperationException(
                    "This account changed while you were signing in. Please try again.");

            user = await db.UserAccounts
                .AsNoTracking()
                .SingleAsync(x => x.Id == user!.Id, token);
            scope.AppendAuthentication(
                "LOGIN_SUCCEEDED",
                "Session",
                session.SessionId,
                $"{user.DisplayName} logged in.",
                user.Id,
                user.Username);
            return new LoginAttemptResult(user, Locked: false, Succeeded: true);
        }, cancellationToken);

        if (result.Locked)
            throw new InvalidOperationException(
                "This account is locked after too many failed login attempts. Ask an administrator to unlock it.");

        if (!result.Succeeded)
            return false;

        session.SignIn(result.User!);
        return true;
    }

    public async Task ChangeOwnPasswordAsync(
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        var actor = await authorization.RequireCredentialChangeAsync(cancellationToken);

        if (!SecurityIdentifierPolicy.IsPasswordWithinRequestBounds(currentPassword))
            throw new ArgumentException(
                $"Current password must be no more than {SecurityIdentifierPolicy.MaximumPasswordLength} characters.",
                nameof(currentPassword));
        PasswordPolicy.Validate(newPassword);

        var (hash, salt) = PasswordSecurity.Hash(newPassword);
        await transactionalAudit.ExecuteAsync(async (scope, token) =>
        {
            var user = await scope.Db.UserAccounts
                .SingleAsync(x => x.Id == actor.UserId, token);

            if (!PasswordSecurity.Verify(currentPassword, user.PasswordHash, user.PasswordSalt))
                throw new InvalidOperationException("The current password is incorrect.");

            if (PasswordSecurity.Verify(newPassword, user.PasswordHash, user.PasswordSalt))
                throw new InvalidOperationException("The new password must be different from the current password.");

            var changed = await scope.Db.UserAccounts
                .Where(x =>
                    x.Id == user.Id &&
                    x.PasswordHash == user.PasswordHash &&
                    x.PasswordSalt == user.PasswordSalt)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(x => x.PasswordHash, hash)
                        .SetProperty(x => x.PasswordSalt, salt)
                        .SetProperty(x => x.MustChangePassword, false)
                        .SetProperty(x => x.PasswordChangedUtc, clock.UtcNow)
                        .SetProperty(x => x.FailedLoginCount, 0)
                        .SetProperty(x => x.IsLocked, false)
                        .SetProperty(x => x.LockedUtc, (DateTime?)null),
                    token);

            if (changed != 1)
                throw new InvalidOperationException(
                    "Your account credentials changed while this request was in progress. Sign in again and retry the password change.");

            scope.Append(
                "PASSWORD_CHANGED",
                "UserAccount",
                user.Id.ToString(),
                $"User '{user.Username}' changed their password.");
            return true;
        }, cancellationToken);

        session.PasswordChanged();
    }

    public async Task LogoutAsync(CancellationToken cancellationToken = default)
    {
        // Authentication ends before the audit write. Audit failure or
        // cancellation must never preserve the authority being logged out.
        var signedOut = session.SignOut();
        if (signedOut is null)
            return;

        await authenticationAudit.AppendAuthenticationEventAsync(
            "LOGOUT",
            "Session",
            session.SessionId,
            $"{signedOut.DisplayName} logged out.",
            signedOut.UserId,
            signedOut.Username,
            cancellationToken: cancellationToken);
    }

    private static void ValidateCredentials(string username, string displayName, string password)
    {
        if (username.Length is < SecurityIdentifierPolicy.MinimumUsernameLength or > SecurityIdentifierPolicy.MaximumUsernameLength)
            throw new ArgumentException("Username length is invalid.");
        if (displayName.Length < 2) throw new ArgumentException("Display name is required.");
        if (displayName.Length > SecurityIdentifierPolicy.MaximumDisplayNameLength)
            throw new ArgumentException(
                $"Display name must be no more than {SecurityIdentifierPolicy.MaximumDisplayNameLength} characters.");
        PasswordPolicy.Validate(password);
    }

    private sealed record LoginAttemptResult(
        UserAccount? User,
        bool Locked,
        bool Succeeded);
}

public interface IUserService
{
    Task<IReadOnlyList<UserAdministrationUser>> GetUsersAsync(CancellationToken cancellationToken = default);
    Task CreateUserAsync(string username, string displayName, string password, UserRole role, CancellationToken cancellationToken = default);
    Task SetActiveAsync(int userId, bool active, CancellationToken cancellationToken = default);
    Task ResetPasswordAsync(int userId, string temporaryPassword, CancellationToken cancellationToken = default);
    Task SetLockedAsync(int userId, bool locked, CancellationToken cancellationToken = default);
    Task SetRoleAsync(int userId, UserRole role, CancellationToken cancellationToken = default);
}

public sealed record UserAdministrationUser(
    int Id,
    string Username,
    string DisplayName,
    UserRole Role,
    bool IsActive,
    bool IsLocked,
    bool MustChangePassword,
    DateTime? LastLoginUtc);

internal sealed class UserService(
    IDbContextFactory<BinTrackerDbContext> factory,
    IUserContext session,
    ITransactionalAudit transactionalAudit,
    IBusinessClock clock,
    ICurrentAccountAuthorization authorization) : IUserService
{
    public async Task<IReadOnlyList<UserAdministrationUser>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        await authorization.RequireAdministratorAsync(cancellationToken);
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.UserAccounts.AsNoTracking()
            .OrderBy(x => x.Username)
            .Select(x => new UserAdministrationUser(
                x.Id,
                x.Username,
                x.DisplayName,
                x.Role,
                x.IsActive,
                x.IsLocked,
                x.MustChangePassword,
                x.LastLoginUtc))
            .ToListAsync(cancellationToken);
    }

    public async Task CreateUserAsync(string username, string displayName, string password, UserRole role, CancellationToken cancellationToken = default)
    {
        var actor = await authorization.RequireAdministratorAsync(cancellationToken);
        username = SecurityIdentifierPolicy.CanonicalizeNewUsername(username);
        displayName = displayName.Trim();
        if (displayName.Length < 2) throw new ArgumentException("Display name is required.");
        if (displayName.Length > SecurityIdentifierPolicy.MaximumDisplayNameLength)
            throw new ArgumentException(
                $"Display name must be no more than {SecurityIdentifierPolicy.MaximumDisplayNameLength} characters.");
        PasswordPolicy.Validate(password);
        if (!Enum.IsDefined(role)) throw new ArgumentException("User role is invalid.", nameof(role));

        var (hash, salt) = PasswordSecurity.Hash(password);
        try
        {
            await transactionalAudit.ExecuteAsync(async (scope, token) =>
            {
                if (await HasCanonicalUsernameAsync(scope.Db, username, token))
                    throw new InvalidOperationException("That username already exists.");
                var user = new UserAccount
                {
                    Username=username, DisplayName=displayName, PasswordHash=hash, PasswordSalt=salt,
                    Role=role, IsActive=true, MustChangePassword=true, CreatedUtc=clock.UtcNow, CreatedByUserId=actor.UserId
                };
                scope.Db.UserAccounts.Add(user);
                await scope.Db.SaveChangesAsync(token);
                if (role == UserRole.Operator)
                    scope.Db.CommunicationUserPermissions.Add(new()
                    {
                        UserId = user.Id,
                        CanPrepareManual = true,
                        CanApproveScheduled = true,
                        Revision = 1,
                        UpdatedByUserId = actor.UserId,
                        UpdatedByUsername = actor.Username,
                        UpdatedUtc = clock.UtcNow
                    });
                scope.Append(
                    "USER_CREATED",
                    "UserAccount",
                    user.Id.ToString(),
                    $"User '{username}' created with role {role}.",
                    after: new { user.Username, user.DisplayName, user.Role });
                return user.Id;
            }, cancellationToken);
        }
        catch (DbUpdateException)
        {
            await using var verify = await factory.CreateDbContextAsync(cancellationToken);
            if (await HasCanonicalUsernameAsync(verify, username, cancellationToken))
            {
                throw new InvalidOperationException("That username already exists.");
            }

            throw;
        }
    }

    public async Task SetActiveAsync(int userId, bool active, CancellationToken cancellationToken = default)
    {
        var actor = await authorization.RequireAdministratorAsync(cancellationToken);
        if (actor.UserId == userId && !active) throw new InvalidOperationException("You cannot deactivate your own account.");
        await transactionalAudit.ExecuteAsync(async (scope, token) =>
        {
            var user = await scope.Db.UserAccounts.AsNoTracking()
                .SingleAsync(x => x.Id == userId, token);
            var before = user.IsActive;
            if (before == active)
                return false;
            await scope.Db.UserAccounts
                .Where(x => x.Id == userId)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(x => x.IsActive, active)
                        .SetProperty(x => x.AuthorizationRevision,
                            x => x.AuthorizationRevision + 1),
                    token);
            scope.Append(
                active ? "USER_ACTIVATED" : "USER_DEACTIVATED",
                "UserAccount",
                user.Id.ToString(),
                $"User '{user.Username}' {(active ? "activated" : "deactivated")}.",
                before: new { IsActive = before },
                after: new { IsActive = active });
            return true;
        }, cancellationToken);
    }

    public async Task ResetPasswordAsync(
        int userId,
        string temporaryPassword,
        CancellationToken cancellationToken = default)
    {
        var actor = await authorization.RequireAdministratorAsync(cancellationToken);
        PasswordPolicy.Validate(temporaryPassword);

        var (hash, salt) = PasswordSecurity.Hash(temporaryPassword);
        var selfReset = actor.UserId == userId;
        try
        {
            await transactionalAudit.ExecuteAsync(async (scope, token) =>
            {
                var user = await scope.Db.UserAccounts
                    .SingleAsync(x => x.Id == userId, token);
                await scope.Db.UserAccounts
                    .Where(x => x.Id == userId)
                    .ExecuteUpdateAsync(
                        setters => setters
                            .SetProperty(x => x.PasswordHash, hash)
                            .SetProperty(x => x.PasswordSalt, salt)
                            .SetProperty(x => x.MustChangePassword, true)
                            .SetProperty(x => x.PasswordChangedUtc, clock.UtcNow)
                            .SetProperty(x => x.FailedLoginCount, 0)
                            .SetProperty(x => x.IsLocked, false)
                            .SetProperty(x => x.LockedUtc, (DateTime?)null)
                            .SetProperty(x => x.AuthorizationRevision,
                                x => x.IsLocked ? x.AuthorizationRevision + 1 : x.AuthorizationRevision),
                        token);
                scope.Append(
                    "PASSWORD_RESET_BY_ADMIN",
                    "UserAccount",
                    user.Id.ToString(),
                    $"Administrator reset the password for '{user.Username}'. User must change it at next login.");
                return true;
            }, cancellationToken);
        }
        finally
        {
            if (selfReset && session is UserSession desktopSession)
                desktopSession.SignOut();
        }
    }

    public async Task SetLockedAsync(
        int userId,
        bool locked,
        CancellationToken cancellationToken = default)
    {
        var actor = await authorization.RequireAdministratorAsync(cancellationToken);

        if (actor.UserId == userId && locked)
            throw new InvalidOperationException("You cannot lock your own account.");

        await transactionalAudit.ExecuteAsync(async (scope, token) =>
        {
            var user = await scope.Db.UserAccounts.AsNoTracking()
                .SingleAsync(x => x.Id == userId, token);

            if (user.IsLocked == locked)
                return false;

            if (locked)
            {
                await scope.Db.UserAccounts
                    .Where(x => x.Id == userId)
                    .ExecuteUpdateAsync(
                        setters => setters
                            .SetProperty(x => x.IsLocked, true)
                            .SetProperty(x => x.LockedUtc, clock.UtcNow)
                            .SetProperty(x => x.AuthorizationRevision,
                                x => x.AuthorizationRevision + 1),
                        token);
            }
            else
            {
                await scope.Db.UserAccounts
                    .Where(x => x.Id == userId)
                    .ExecuteUpdateAsync(
                        setters => setters
                            .SetProperty(x => x.IsLocked, false)
                            .SetProperty(x => x.LockedUtc, (DateTime?)null)
                            .SetProperty(x => x.FailedLoginCount, 0)
                            .SetProperty(x => x.AuthorizationRevision,
                                x => x.AuthorizationRevision + 1),
                        token);
            }

            scope.Append(
                locked ? "ACCOUNT_LOCKED_BY_ADMIN" : "ACCOUNT_UNLOCKED",
                "UserAccount",
                user.Id.ToString(),
                $"Administrator {(locked ? "locked" : "unlocked")} user '{user.Username}'.");
            return true;
        }, cancellationToken);
    }

    public async Task SetRoleAsync(
        int userId,
        UserRole role,
        CancellationToken cancellationToken = default)
    {
        var actor = await authorization.RequireAdministratorAsync(cancellationToken);
        if (!Enum.IsDefined(role)) throw new ArgumentException("User role is invalid.", nameof(role));

        if (actor.UserId == userId && role != UserRole.Administrator)
            throw new InvalidOperationException(
                "You cannot remove your own Administrator role while you are signed in.");

        await transactionalAudit.ExecuteAsync(async (scope, token) =>
        {
            var user = await scope.Db.UserAccounts.AsNoTracking()
                .SingleAsync(x => x.Id == userId, token);
            var before = user.Role;
            if (before == role)
                return false;

            if (role == UserRole.Operator && !await scope.Db.CommunicationUserPermissions
                    .AnyAsync(x => x.UserId == userId, token))
                scope.Db.CommunicationUserPermissions.Add(new()
                {
                    UserId = userId,
                    CanPrepareManual = true,
                    CanApproveScheduled = true,
                    Revision = 1,
                    UpdatedByUserId = actor.UserId,
                    UpdatedByUsername = actor.Username,
                    UpdatedUtc = clock.UtcNow
                });

            await scope.Db.UserAccounts
                .Where(x => x.Id == userId)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(x => x.Role, role)
                        .SetProperty(x => x.AuthorizationRevision,
                            x => x.AuthorizationRevision + 1),
                    token);
            scope.Append(
                "USER_ROLE_CHANGED",
                "UserAccount",
                user.Id.ToString(),
                $"User '{user.Username}' role changed from {before} to {role}.",
                before: new { Role = before },
                after: new { Role = role });
            return true;
        }, cancellationToken);
    }

    private static async Task<bool> HasCanonicalUsernameAsync(
        BinTrackerDbContext db,
        string username,
        CancellationToken cancellationToken)
    {
        var identities = await db.UserAccounts.AsNoTracking()
            .Select(user => user.Username)
            .ToListAsync(cancellationToken);
        return identities.Any(existing =>
            SecurityIdentifierPolicy.TryGetUsernameComparisonKey(existing, out var key) &&
            string.Equals(key, username, StringComparison.Ordinal));
    }
}


public static class PasswordPolicy
{
    public static void Validate(string password)
    {
        ArgumentNullException.ThrowIfNull(password);
        if (password.Length > SecurityIdentifierPolicy.MaximumPasswordLength)
            throw new ArgumentException(
                $"Password must be no more than {SecurityIdentifierPolicy.MaximumPasswordLength} characters.");
        if (password.Length < 10)
            throw new ArgumentException("Password must be at least 10 characters.");

        if (!password.Any(char.IsUpper) ||
            !password.Any(char.IsLower) ||
            !password.Any(char.IsDigit))
        {
            throw new ArgumentException(
                "Password must contain at least one uppercase letter, one lowercase letter, and one number.");
        }
    }

    public static string StrengthText(string password)
    {
        if (string.IsNullOrEmpty(password))
            return string.Empty;

        var score = 0;
        if (password.Length >= 10) score++;
        if (password.Length >= 14) score++;
        if (password.Any(char.IsUpper) && password.Any(char.IsLower)) score++;
        if (password.Any(char.IsDigit)) score++;
        if (password.Any(ch => !char.IsLetterOrDigit(ch))) score++;

        return score switch
        {
            <= 2 => "Weak",
            3 => "Good",
            _ => "Strong"
        };
    }
}

internal static class PasswordSecurity
{
    private const int Iterations = 210_000;
    public static (string Hash, string Salt) Hash(string password)
    {
        if (!SecurityIdentifierPolicy.IsPasswordWithinRequestBounds(password))
            throw new ArgumentException(
                $"Password must be no more than {SecurityIdentifierPolicy.MaximumPasswordLength} characters.",
                nameof(password));
        var salt = RandomNumberGenerator.GetBytes(32);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
    }
    public static bool Verify(string password, string expectedHash, string salt)
    {
        if (!SecurityIdentifierPolicy.IsPasswordWithinRequestBounds(password))
            return false;
        try
        {
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, Convert.FromBase64String(salt), Iterations, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(actual, Convert.FromBase64String(expectedHash));
        }
        catch { return false; }
    }
}

public interface IBalanceService
{
    Task<IReadOnlyList<BalanceRow>> GetBalancesAsync(CancellationToken cancellationToken = default);
}

internal sealed class BalanceService(
    IDbContextFactory<BinTrackerDbContext> factory,
    IBusinessClock clock,
    ICurrentAccountAuthorization authorization,
    IOperationalMovementProjectionAuthority? operationalProjection = null) : IBalanceService
{
    public async Task<IReadOnlyList<BalanceRow>> GetBalancesAsync(CancellationToken cancellationToken = default)
    {
        await authorization.RequireAuthenticatedAsync(cancellationToken);
        await using var db = await factory.CreateDbContextAsync(cancellationToken);

        List<(int CustomerId, int ContainerTypeId, int Balance)> totals;
        if (operationalProjection is null)
        {
            // Explicit schema16/no-projection compatibility composition retains
            // the accepted alpha.8 authority.
            // Keep this provider-compatible query grouped by scalar foreign keys;
            // navigation-property grouping failed translation in the Import Review path.
            var rawTotals = await db.BinMovements.AsNoTracking()
                .GroupBy(x => new { x.CustomerId, x.ContainerTypeId })
                .Select(g => new
                {
                    g.Key.CustomerId,
                    g.Key.ContainerTypeId,
                    Balance = g.Sum(x =>
                        x.MovementType == MovementType.Out
                            ? (long)x.Quantity
                            : -(long)x.Quantity)
                })
                .ToListAsync(cancellationToken);
            totals = rawTotals
                .Select(x => (x.CustomerId, x.ContainerTypeId, QuantityMath.ToInt32(x.Balance)))
                .ToList();
        }
        else
        {
            var projected = await operationalProjection.QueryAsync(
                OperationalMovementProjectionScope.PositionAsOf(clock.Today),
                cancellationToken);
            totals = projected.Positions
                .Select(x => (x.CustomerId, x.ContainerTypeId, checked((int)x.Quantity)))
                .ToList();
        }

        if (totals.Count == 0)
            return [];

        // Load the small master-data lookup tables directly.
        //
        // Do not filter these with int[].Contains(...) inside the EF query.
        // In the .NET 8 / EF Core 8 runtime used by BinTracker that pattern can
        // be reduced to a ReadOnlySpan<int> call while EF extracts parameters,
        // which is not valid inside the LINQ expression interpreter and throws
        // before the provider receives any SQL.
        var customerNames = await db.Customers.AsNoTracking()
            .ToDictionaryAsync(
                x => x.Id,
                x => x.Name,
                cancellationToken);

        var containerNames = await db.ContainerTypes.AsNoTracking()
            .ToDictionaryAsync(
                x => x.Id,
                x => x.Name,
                cancellationToken);

        return totals
            .Select(x => new BalanceRow(
                x.CustomerId,
                customerNames.TryGetValue(x.CustomerId, out var customerName)
                    ? customerName
                    : $"Customer #{x.CustomerId}",
                x.ContainerTypeId,
                containerNames.TryGetValue(x.ContainerTypeId, out var containerName)
                    ? containerName
                    : $"Container #{x.ContainerTypeId}",
                x.Balance))
            .OrderBy(x => x.CustomerName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.ContainerTypeName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}

public static class ServiceSetup
{
    /// <summary>
    /// Registers provider-neutral BinTracker business services. The host must
    /// supply IUserContext and IClientContext with lifetimes appropriate to its
    /// execution model. A future API uses request-scoped implementations;
    /// the local desktop composition is provided by AddBinTrackerServices().
    /// </summary>
    public static IServiceCollection AddBinTrackerBusinessServices(
        this IServiceCollection services)
    {
        services.TryAddSingleton<IBusinessClock, ConfiguredBusinessClock>();
        services.AddScoped<ICurrentAccountAuthorization, CurrentAccountAuthorization>();
        services.AddScoped<AuditService>();
        services.AddScoped<IAuditService>(provider =>
            provider.GetRequiredService<AuditService>());
        services.AddScoped<IAuditAppender>(provider =>
            provider.GetRequiredService<AuditService>());
        services.AddScoped<IAuthenticationAuditAppender>(provider =>
            provider.GetRequiredService<AuditService>());
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IBalanceService, BalanceService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<ICommunicationService, CommunicationService>();
        services.AddScoped<ICommunicationSettingsService, CommunicationSettingsService>();
        services.TryAddSingleton<ICommunicationProviderGateway, UnavailableCommunicationProviderGateway>();
        services.TryAddSingleton<ICommunicationTestPacer, CommunicationTestPacer>();
        services.AddScoped<ICommunicationTestService, CommunicationTestService>();
        services.AddScoped<ICustomerStatementReportService, CustomerStatementReportService>();
        services.AddScoped<IContainerTypeService, ContainerTypeService>();
        services.AddScoped<IBusinessInformationService, BusinessInformationService>();
        services.AddScoped<IExcelImportService, ExcelImportService>();
        services.AddSingleton<
            IImportExecutionFailureInjector,
            NoOpImportExecutionFailureInjector>();
        services.AddScoped<IImportExecutionService, ImportExecutionService>();
        services.AddScoped<IImportRunHistoryService, ImportRunHistoryService>();
        services.AddScoped<IMarketFloorReportService, MarketFloorReportService>();
        services.AddScoped<IOutstandingReportService, OutstandingReportService>();
        services.AddScoped<IOutstandingReportPdfService, OutstandingReportPdfService>();
        services.AddScoped<IDailyMovementsReportService, DailyMovementsReportService>();
        services.AddScoped<IDailyMovementsReportPdfService, DailyMovementsReportPdfService>();
        services.AddScoped<IDailyPrintPackService, DailyPrintPackService>();
        services.AddScoped<IWeeklyMovementsReportService, WeeklyMovementsReportService>();
        services.AddScoped<IWeeklyMovementsReportPdfService, WeeklyMovementsReportPdfService>();
        services.AddScoped<IMovementHistoryReportService, MovementHistoryReportService>();
        services.AddScoped<IMovementHistoryReportPdfService, MovementHistoryReportPdfService>();
        services.AddScoped<IMonthlySummaryReportService, MonthlySummaryReportService>();
        services.AddScoped<IMonthlySummaryReportPdfService, MonthlySummaryReportPdfService>();
        services.AddScoped<IReportExportAuditService, ReportExportAuditService>();
        services.TryAddScoped<
            IInitialMovementLineageWriter,
            DormantInitialMovementLineageWriter>();
        services.TryAddScoped<
            ISingleMovementResponseReceiptStore,
            DormantSingleMovementResponseReceiptStore>();
        services.TryAddScoped<IMovementMutationWriter, DormantMovementMutationWriter>();
        services.TryAddScoped<TransactionAuditAppender>();
        services.TryAddScoped<PersistenceTransactionRunner>();
        services.AddScoped<ITransactionalAudit, TransactionalAudit>();
        services.AddScoped<IMovementService, MovementService>();
        services.AddScoped<IMovementCorrectionService, MovementCorrectionService>();
        return services;
    }

    /// <summary>
    /// Current local WinForms composition. Desktop-only mutable session state,
    /// device identity, authentication adapter and crash-draft storage live
    /// here so a future central API cannot inherit them accidentally.
    /// </summary>
    public static IServiceCollection AddBinTrackerServices(
        this IServiceCollection services)
    {
        services.AddSingleton<IClientContext, DesktopClientContext>();
        services.AddSingleton<UserSession>();
        services.AddSingleton<IUserContext>(sp => sp.GetRequiredService<UserSession>());
        services.AddSingleton<IBatchDraftStore, FileBatchDraftStore>();
        services.AddSingleton<ApplicationState>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IDeveloperDatabaseToolsService, DeveloperDatabaseToolsService>();

        return services.AddBinTrackerBusinessServices();
    }
}
