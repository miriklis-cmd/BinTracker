using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using BinTracker.Core;
using BinTracker.Data;
using Microsoft.EntityFrameworkCore;

namespace BinTracker.Services;

public sealed record ImportSourceFingerprint(
    string FileName,
    string? ClientPath,
    string Sha256,
    long Length,
    DateTime ClientLastWriteUtc);

public sealed record ImportCutoverRunSummary(
    long ImportRunId,
    DateOnly CutoverDate,
    string SourceFileName,
    string SourceSha256,
    DateTime? CompletedUtc,
    string Username,
    int CreatedCustomers,
    int MovementCount);

public sealed record ImportPreflightResult(
    ImportSourceFingerprint Source,
    bool ExactWorkbookPreviouslyImported,
    long? PreviousImportRunId,
    DateTime? PreviousCompletedUtc,
    string? PreviousUsername,
    ImportCutoverRunSummary? PreviousCutoverRun)
{
    public bool CanProceed => !ExactWorkbookPreviouslyImported;

    public bool RequiresReplacement =>
        !ExactWorkbookPreviouslyImported &&
        PreviousCutoverRun is not null;
}

public enum ImportExecutionMode
{
    NewImport = 0,
    ReplacePreviousCutover = 1
}

public sealed record ImportExecutionRequest(
    ImportSourceDocument Source,
    string ExpectedSourceSha256,
    ExcelImportAnalysis Analysis,
    IReadOnlyList<ImportWorksheetMapping> Mappings,
    IReadOnlyDictionary<string, int> ContainerTokenMappings,
    IReadOnlyDictionary<string, ImportCustomerDecision> CustomerDecisions,
    IReadOnlyDictionary<string, ImportExistingCustomerDecision> ExistingCustomerDecisions,
    DateOnly CutoverDate,
    ImportExecutionMode Mode = ImportExecutionMode.NewImport,
    long? PreviousImportRunId = null,
    Guid ClientOperationId = default,
    ImportReviewIssueResolutions? IssueResolutions = null);

public sealed record ImportReplacementDifference(
    string CustomerCode,
    string Container,
    int PreviousNetEffect,
    int ProposedNetEffect)
{
    public int Difference => QuantityMath.Subtract(ProposedNetEffect, PreviousNetEffect);
}

public sealed record ImportReplacementComparison(
    ImportCutoverRunSummary PreviousRun,
    int PreviousMovementCount,
    int ProposedMovementCount,
    IReadOnlyList<ImportReplacementDifference> Differences)
{
    public int ChangedPositionCount => Differences.Count;
}

public sealed record ImportCorrectionChangeSnapshot(
    int CustomerId,
    string CustomerCode,
    string CustomerName,
    int ContainerTypeId,
    string ContainerType,
    int PreviousNetEffect,
    int CorrectedNetEffect)
{
    public int Difference => QuantityMath.Subtract(CorrectedNetEffect, PreviousNetEffect);
}

public sealed record ImportOpeningReconciliationSnapshot(
    int CustomerId,
    string CustomerCode,
    string CustomerName,
    int ContainerTypeId,
    string ContainerType,
    int PreviousBinTrackerBalance,
    int ExcelBroughtForward,
    int ExcelTarget,
    int OpeningAdjustment,
    bool BroughtForwardWasVerified = false,
    string BroughtForwardVerificationReason = "",
    string SourceWorksheet = "",
    string SourceRow = "");

public sealed record ImportExecutionResult(
    long ImportRunId,
    int CreatedCustomers,
    int OpeningAdjustmentMovements,
    int OutMovements,
    int InMovements,
    int MovementCount);

public enum ImportExecutionFailurePoint
{
    AfterDatabaseSaveBeforeCommit
}

public interface IImportExecutionFailureInjector
{
    Task ReachAsync(
        ImportExecutionFailurePoint point,
        CancellationToken cancellationToken = default);
}

internal sealed class NoOpImportExecutionFailureInjector
    : IImportExecutionFailureInjector
{
    public Task ReachAsync(
        ImportExecutionFailurePoint point,
        CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}

public interface IImportExecutionService
{
    Task<ImportPreflightResult> PreflightAsync(
        ImportSourceDocument source,
        DateOnly? cutoverDate = null,
        CancellationToken cancellationToken = default);

    Task<ImportReplacementComparison> CompareReplacementAsync(
        ImportExecutionRequest request,
        CancellationToken cancellationToken = default);

    Task<ImportExecutionResult> ExecuteAsync(
        ImportExecutionRequest request,
        CancellationToken cancellationToken = default);
}

internal sealed class ImportExecutionService(
    IDbContextFactory<BinTrackerDbContext> factory,
    IUserContext session,
    IImportExecutionFailureInjector failureInjector,
    IBusinessClock clock,
    IClientContext client,
    ICurrentAccountAuthorization authorization,
    IOperationalMovementProjectionAuthority? operationalProjection = null)
    : IImportExecutionService
{
    public async Task<ImportPreflightResult> PreflightAsync(
        ImportSourceDocument source,
        DateOnly? cutoverDate = null,
        CancellationToken cancellationToken = default)
    {
        await authorization.RequireAdministratorAsync(cancellationToken);
        var fingerprint = await FingerprintAsync(
            source,
            cancellationToken);

        await using var db =
            await factory.CreateDbContextAsync(cancellationToken);

        var previous = await db.ImportRuns
            .AsNoTracking()
            .Where(x =>
                x.SourceSha256 == fingerprint.Sha256)
            .OrderByDescending(x => x.CompletedUtc)
            .Select(x => new
            {
                x.Id,
                x.CompletedUtc,
                x.Username
            })
            .FirstOrDefaultAsync(cancellationToken);

        ImportCutoverRunSummary? previousCutover = null;

        if (cutoverDate.HasValue)
        {
            previousCutover = await db.ImportRuns
                .AsNoTracking()
                .Where(x =>
                    x.CurrentCutoverDate == cutoverDate.Value &&
                    x.Status == "Completed")
                .OrderByDescending(x => x.CompletedUtc)
                .Select(x => new ImportCutoverRunSummary(
                    x.Id,
                    x.CutoverDate!.Value,
                    x.SourceFileName,
                    x.SourceSha256,
                    x.CompletedUtc,
                    x.Username,
                    x.CreatedCustomers,
                    x.MovementCount))
                .FirstOrDefaultAsync(cancellationToken);
        }

        return new ImportPreflightResult(
            fingerprint,
            previous is not null,
            previous?.Id,
            previous?.CompletedUtc,
            previous?.Username,
            previousCutover);
    }

    public async Task<ImportReplacementComparison> CompareReplacementAsync(
        ImportExecutionRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await authorization.RequireAdministratorAsync(cancellationToken);
        ValidateRequestEnums(request);

        if (request.Mode != ImportExecutionMode.ReplacePreviousCutover ||
            !request.PreviousImportRunId.HasValue)
        {
            throw new InvalidOperationException(
                "Replacement comparison requires a previous Import Run.");
        }

        await using var db =
            await factory.CreateDbContextAsync(cancellationToken);

        if (operationalProjection is null)
            return await CompareReplacementInSnapshotAsync(
                db, request, request.PreviousImportRunId.Value, null, cancellationToken);

        if (operationalProjection is not
            ITransactionalOperationalMovementProjectionAuthority snapshots)
        {
            throw new InvalidOperationException(
                "Corrected Import replacement comparison requires one shared evidence and position snapshot.");
        }

        return await snapshots.ReadSnapshotAsync(
            db,
            token => CompareReplacementInSnapshotAsync(
                db, request, request.PreviousImportRunId.Value, snapshots, token),
            cancellationToken);
    }

    private async Task<ImportReplacementComparison> CompareReplacementInSnapshotAsync(
        BinTrackerDbContext db,
        ImportExecutionRequest request,
        long previousImportRunId,
        ITransactionalOperationalMovementProjectionAuthority? snapshots,
        CancellationToken cancellationToken)
    {

        var previous = await db.ImportRuns
            .AsNoTracking()
            .Where(x =>
                x.Id == previousImportRunId &&
                x.CurrentCutoverDate == request.CutoverDate &&
                x.Status == "Completed")
            .Select(x => new ImportCutoverRunSummary(
                x.Id,
                x.CutoverDate!.Value,
                x.SourceFileName,
                x.SourceSha256,
                x.CompletedUtc,
                x.Username,
                x.CreatedCustomers,
                x.MovementCount))
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException(
                "The previous completed Import Run is no longer available.");

        var previousRows = await db.BinMovements
            .AsNoTracking()
            .Where(x => x.ImportRunId == previous.ImportRunId)
            .Select(x => new PreviousImportMovement(
                x.CustomerId,
                x.Customer.CustomerCode ?? string.Empty,
                x.MovementDate,
                x.ContainerTypeId,
                x.ContainerType.Name,
                x.MovementType,
                x.Quantity))
            .ToListAsync(cancellationToken);

        var plan = await BuildReplacementPlanAsync(
            db,
            request,
            previous.ImportRunId,
            previousRows,
            snapshots,
            cancellationToken);

        var previousEffects = previousRows
            .GroupBy(x => ReplacementKey(
                x.CustomerCode,
                x.ContainerTypeId))
            .ToDictionary(
                g => g.Key,
                g => new
                {
                    CustomerCode = g.First().CustomerCode,
                    ContainerTypeId = g.First().ContainerTypeId,
                    Container = g.First().Container,
                    Net = QuantityMath.SumSigned(
                        g, x => x.Quantity, x => x.MovementType == MovementType.Out)
                },
                StringComparer.OrdinalIgnoreCase);

        var proposedRows = plan.Reconciliation.Rows
            .Where(x => x.IsReady)
            .Select(x =>
            {
                if (!x.ContainerTypeId.HasValue)
                {
                    throw new InvalidOperationException(
                        $"Ready reconciliation row '{x.CustomerCode}' / '{x.Container}' has no resolved container.");
                }

                return new
                {
                    Row = x,
                    ContainerTypeId = x.ContainerTypeId.Value
                };
            })
            .ToList();

        var proposedEffects = proposedRows
            .GroupBy(x => ReplacementKey(
                x.Row.CustomerCode,
                x.ContainerTypeId))
            .ToDictionary(
                g => g.Key,
                g => new
                {
                    CustomerCode = g.First().Row.CustomerCode,
                    ContainerTypeId = g.First().ContainerTypeId,
                    Container = g.First().Row.Container,
                    Net = QuantityMath.Sum(g.Select(x =>
                        QuantityMath.SumToInt32(
                            x.Row.OpeningAdjustment ?? 0,
                            x.Row.ExcelOut,
                            -(long)x.Row.ExcelIn)))
                },
                StringComparer.OrdinalIgnoreCase);

        var keys = previousEffects.Keys
            .Concat(proposedEffects.Keys)
            .Distinct(StringComparer.OrdinalIgnoreCase);

        var differences = new List<ImportReplacementDifference>();

        foreach (var key in keys)
        {
            previousEffects.TryGetValue(key, out var oldValue);
            proposedEffects.TryGetValue(key, out var newValue);

            var previousNet = oldValue?.Net ?? 0;
            var proposedNet = newValue?.Net ?? 0;

            if (previousNet == proposedNet)
                continue;

            differences.Add(new ImportReplacementDifference(
                newValue?.CustomerCode ?? oldValue!.CustomerCode,
                newValue?.Container ?? oldValue!.Container,
                previousNet,
                proposedNet));
        }

        var proposedMovementCount = proposedRows.Sum(x =>
            ((x.Row.OpeningAdjustment ?? 0) != 0 ? 1 : 0) +
            (x.Row.ExcelOut > 0 ? 1 : 0) +
            (x.Row.ExcelIn > 0 ? 1 : 0));

        return new ImportReplacementComparison(
            previous,
            previousRows.Count,
            proposedMovementCount,
            differences
                .OrderBy(x => x.CustomerCode, StringComparer.OrdinalIgnoreCase)
                .ThenBy(x => x.Container, StringComparer.OrdinalIgnoreCase)
                .ToList());
    }

    public async Task<ImportExecutionResult> ExecuteAsync(
        ImportExecutionRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await authorization.RequireAdministratorAsync(cancellationToken);
        ValidateRequestEnums(request);

        if (request.ClientOperationId == Guid.Empty)
            throw new ArgumentException("Client operation ID is required.");

        var fingerprint = await FingerprintAsync(
            request.Source,
            cancellationToken);
        var requestFingerprint = BuildRequestFingerprint(request, fingerprint.Sha256);

        if (!string.Equals(
                fingerprint.Sha256,
                request.ExpectedSourceSha256,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "The workbook changed after Step 4 preflight. " +
                "Go back to Analyse and review the changed workbook before importing.");
        }

        await using (var retryDb =
            await factory.CreateDbContextAsync(cancellationToken))
        {
            var existing = await retryDb.ImportRuns
                .AsNoTracking()
                .Where(x =>
                    x.ClientOperationId == request.ClientOperationId &&
                    x.Status == "Completed")
                .Select(x => new
                {
                    x.Id,
                    x.SourceSha256,
                    x.ClientRequestFingerprint,
                    x.CutoverDate,
                    x.ReplacesImportRunId,
                    x.CreatedCustomers,
                    OpeningAdjustmentMovements =
                        x.Movements.Count(m => m.Source == MovementSource.Adjustment),
                    OutMovements =
                        x.Movements.Count(m =>
                            m.Source == MovementSource.ExcelImport &&
                            m.MovementType == MovementType.Out),
                    InMovements =
                        x.Movements.Count(m =>
                            m.Source == MovementSource.ExcelImport &&
                            m.MovementType == MovementType.In),
                    x.MovementCount
                })
                .SingleOrDefaultAsync(cancellationToken);

            if (existing is not null)
            {
                var expectedPreviousRunId =
                    request.Mode == ImportExecutionMode.ReplacePreviousCutover
                        ? request.PreviousImportRunId
                        : null;

                if (!string.Equals(existing.ClientRequestFingerprint, requestFingerprint, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        "This client operation ID was already used for a different import request.");
                }

                return new ImportExecutionResult(
                    existing.Id,
                    existing.CreatedCustomers,
                    existing.OpeningAdjustmentMovements,
                    existing.OutMovements,
                    existing.InMovements,
                    existing.MovementCount);
            }
        }

        if (request.Analysis is null)
            throw new ArgumentException(
                "Import analysis is required.");

        if (request.Mappings.Count == 0 ||
            request.Mappings.All(x => x.Role != ImportWorksheetRole.Source))
        {
            throw new InvalidOperationException(
                "At least one Source worksheet is required.");
        }

        await using var db =
            await factory.CreateDbContextAsync(cancellationToken);
        await using var transaction =
            await db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        // Re-check inside the write transaction so a second process cannot
        // silently apply the exact same source after preflight.
        var alreadyImported = await db.ImportRuns
            .AnyAsync(
                x =>
                    x.SourceSha256 == fingerprint.Sha256,
                cancellationToken);

        if (alreadyImported)
        {
            throw new InvalidOperationException(
                "This exact workbook has already been imported. " +
                "Exact re-import is blocked.");
        }

        ImportRun? previousRun = null;

        if (request.Mode == ImportExecutionMode.ReplacePreviousCutover)
        {
            if (!request.PreviousImportRunId.HasValue)
            {
                throw new InvalidOperationException(
                    "Replacement requires a previous Import Run.");
            }

            previousRun = await db.ImportRuns
                .SingleOrDefaultAsync(
                    x =>
                        x.Id == request.PreviousImportRunId.Value &&
                        x.CurrentCutoverDate == request.CutoverDate &&
                        x.Status == "Completed",
                    cancellationToken)
                ?? throw new InvalidOperationException(
                    "The previous completed Import Run is no longer eligible for replacement.");

            var competingCompletedRun = await db.ImportRuns.AnyAsync(
                x =>
                    x.CurrentCutoverDate == request.CutoverDate &&
                    x.Id != previousRun.Id,
                cancellationToken);

            if (competingCompletedRun)
            {
                throw new InvalidOperationException(
                    "Another completed Import Run now exists for this cutover date. Return to Review and reopen Step 4.");
            }
        }
        else
        {
            var sameCutoverExists = await db.ImportRuns.AnyAsync(
                x =>
                    x.CurrentCutoverDate == request.CutoverDate,
                cancellationToken);

            if (sameCutoverExists)
            {
                throw new InvalidOperationException(
                    "A completed Import Run already exists for this cutover date. Use Replace/Correct instead of importing again.");
            }
        }

        var previousMovements = previousRun is null
            ? []
            : await db.BinMovements
                .Where(x => x.ImportRunId == previousRun.Id)
                .ToListAsync(cancellationToken);

        var existingCustomers = await db.Customers
            .AsNoTracking()
            .OrderBy(x => x.CustomerCode)
            .Select(x => new CustomerListRow(
                x.Id,
                x.Name,
                x.CustomerCode ?? string.Empty,
                x.CustomerType,
                x.IsActive,
                0))
            .ToListAsync(cancellationToken);

        var containerTypes = await db.ContainerTypes
            .AsNoTracking()
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Name)
            .Select(x => new ContainerTypeListRow(
                x.Id,
                x.Name,
                x.ShortCode,
                x.DisplayOrder,
                x.IsActive,
                x.IsSpecialFloorReportContainer,
                0))
            .ToListAsync(cancellationToken);

        IReadOnlyList<BalanceRow> currentBalances;
        if (operationalProjection is null)
        {
            var balanceQuery = db.BinMovements
                .AsNoTracking()
                .AsQueryable();

            if (previousRun is not null)
            {
                var previousId = previousRun.Id;

                // Same-cutover correction must reconstruct the workbook position
                // from history that existed before the cutover. Legitimate
                // operator activity on/after the cutover stays in the database
                // but must not be absorbed into the corrected Excel adjustment.
                balanceQuery = balanceQuery.Where(
                    x =>
                        x.MovementDate < request.CutoverDate &&
                        (x.ImportRunId == null ||
                         x.ImportRunId != previousId));
            }

            var totals = await balanceQuery
                .GroupBy(x => new
                {
                    x.CustomerId,
                    x.ContainerTypeId
                })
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

            currentBalances = totals
                .Select(x => new BalanceRow(
                    x.CustomerId,
                    string.Empty,
                    x.ContainerTypeId,
                    string.Empty,
                    QuantityMath.ToInt32(x.Balance)))
                .ToList();
        }
        else
        {
            if (operationalProjection is not
                ITransactionalOperationalMovementProjectionAuthority transactionalProjection)
            {
                throw new InvalidOperationException(
                    "Corrected Import execution requires a projection authority that participates in the caller-owned transaction.");
            }

            OperationalMovementProjectionResult? projected = null;
            if (previousRun is null)
            {
                // DateOnly.MaxValue includes every representable movement date and therefore
                // preserves the accepted whole-ledger baseline for an ordinary new import.
                projected = await transactionalProjection.QueryInTransactionAsync(
                    db,
                    OperationalMovementProjectionScope.PositionAsOf(DateOnly.MaxValue),
                    cancellationToken);
            }
            else if (request.CutoverDate != DateOnly.MinValue)
            {
                projected = await transactionalProjection.QueryInTransactionAsync(
                    db,
                    OperationalMovementProjectionScope.PositionAsOf(
                        request.CutoverDate.AddDays(-1)),
                    cancellationToken);
            }

            var previousPreCutoverEffects = previousRun is null
                ? new Dictionary<(int CustomerId, int ContainerTypeId), long>()
                : previousMovements
                    .Where(x => x.MovementDate < request.CutoverDate)
                    .GroupBy(x => (x.CustomerId, x.ContainerTypeId))
                    .ToDictionary(
                        x => x.Key,
                        x => x.Aggregate(0L, (total, movement) => checked(total +
                            (movement.MovementType == MovementType.Out
                                ? movement.Quantity
                                : -(long)movement.Quantity))));

            currentBalances = ProjectedBalancesExcluding(
                projected?.Positions ?? [],
                previousPreCutoverEffects);
        }

        var review = ExcelImportReviewPlanner.Build(
            request.Analysis,
            request.Mappings,
            existingCustomers,
            request.IssueResolutions);

        ValidateDecisions(review, request);

        var reconciliation =
            ImportBalanceReconciliationPlanner.Build(
                request.Analysis,
                request.Mappings,
                review,
                containerTypes,
                currentBalances,
                request.ContainerTokenMappings,
                request.CustomerDecisions,
                request.ExistingCustomerDecisions,
                request.IssueResolutions);

        ValidateReadiness(review, reconciliation);

        var now = clock.UtcNow;

        var run = new ImportRun
        {
            ClientOperationId = request.ClientOperationId,
            ClientRequestFingerprint = requestFingerprint,
            SourceFileName = fingerprint.FileName,
            SourceClientPath = fingerprint.ClientPath ?? fingerprint.FileName,
            SourceSha256 = fingerprint.Sha256,
            SourceLength = fingerprint.Length,
            SourceLastWriteUtc = fingerprint.ClientLastWriteUtc,
            CutoverDate = request.CutoverDate,
            CurrentCutoverDate = request.CutoverDate,
            ReplacesImportRunId = previousRun?.Id,
            StartedUtc = now,
            Status = "Pending",
            UserId = session.UserId,
            Username = session.Username,
            SessionId = session.SessionId,
            Notes =
                $"Cutover date {request.CutoverDate:yyyy-MM-dd}. " +
                "Excel balances treated as authoritative cutover targets."
        };

        if (previousRun is not null)
        {
            previousRun.CurrentCutoverDate = null;
            await db.SaveChangesAsync(cancellationToken);
        }

        db.ImportRuns.Add(run);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync(cancellationToken);

            await using var verify =
                await factory.CreateDbContextAsync(cancellationToken);

            var duplicateOperation = await verify.ImportRuns
                .AsNoTracking()
                .Where(x =>
                    x.ClientOperationId == request.ClientOperationId &&
                    x.Status == "Completed")
                .Select(x => new
                {
                    x.Id,
                    x.SourceSha256,
                    x.ClientRequestFingerprint,
                    x.CutoverDate,
                    x.ReplacesImportRunId,
                    x.CreatedCustomers,
                    OpeningAdjustmentMovements =
                        x.Movements.Count(m => m.Source == MovementSource.Adjustment),
                    OutMovements =
                        x.Movements.Count(m =>
                            m.Source == MovementSource.ExcelImport &&
                            m.MovementType == MovementType.Out),
                    InMovements =
                        x.Movements.Count(m =>
                            m.Source == MovementSource.ExcelImport &&
                            m.MovementType == MovementType.In),
                    x.MovementCount
                })
                .SingleOrDefaultAsync(cancellationToken);

            if (duplicateOperation is not null)
            {
                var expectedPreviousRunId =
                    request.Mode == ImportExecutionMode.ReplacePreviousCutover
                        ? request.PreviousImportRunId
                        : null;

                if (!string.Equals(duplicateOperation.ClientRequestFingerprint, requestFingerprint, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        "This client operation ID was already used for a different import request.");
                }

                return new ImportExecutionResult(
                    duplicateOperation.Id,
                    duplicateOperation.CreatedCustomers,
                    duplicateOperation.OpeningAdjustmentMovements,
                    duplicateOperation.OutMovements,
                    duplicateOperation.InMovements,
                    duplicateOperation.MovementCount);
            }

            if (await verify.ImportRuns.AsNoTracking().AnyAsync(
                    x => x.SourceSha256 == fingerprint.Sha256,
                    cancellationToken))
            {
                throw new InvalidOperationException(
                    "This exact workbook has already been imported. Exact re-import is blocked.");
            }

            if (await verify.ImportRuns.AsNoTracking().AnyAsync(
                    x => x.CurrentCutoverDate == request.CutoverDate,
                    cancellationToken))
            {
                throw new InvalidOperationException(
                    "Another Import Run now owns this cutover date. Return to Review and reopen Step 4.");
            }

            throw;
        }

        var customerIds =
            new Dictionary<string, int>(
                StringComparer.OrdinalIgnoreCase);

        // Existing matches: use the operator-confirmed target, not the
        // automatic proposal.
        foreach (var row in review.Customers
                     .Where(x =>
                         x.Status == ImportCustomerReviewStatus.Existing))
        {
            if (!request.ExistingCustomerDecisions.TryGetValue(
                    row.CustomerCode,
                    out var decision) ||
                decision.Action ==
                    ImportExistingCustomerDecisionAction.Unconfirmed ||
                !decision.CustomerId.HasValue)
            {
                throw new InvalidOperationException(
                    $"Existing customer '{row.CustomerCode}' has not been confirmed.");
            }

            var customerKey = ImportReviewIssueResolutions.CustomerKey(
                row.CustomerCode);
            var targetId = decision.CustomerId.Value;
            CustomerType? expectedRepairedType = null;
            if (review.ValidatedIssueResolutions.TypeMismatches.TryGetValue(
                    customerKey,
                    out var repairedTarget))
            {
                if (targetId != repairedTarget.ExistingCustomerId)
                {
                    throw new InvalidOperationException(
                        $"The confirmed BinTracker customer for repaired type mismatch '{row.CustomerCode}' conflicts with the exact reviewed customer.");
                }

                targetId = repairedTarget.ExistingCustomerId;
                expectedRepairedType = repairedTarget.ExistingCustomerType;
            }

            var targetExists = await db.Customers
                .AnyAsync(
                    x => x.Id == targetId &&
                        (!expectedRepairedType.HasValue ||
                         x.CustomerType == expectedRepairedType.Value),
                    cancellationToken);

            if (!targetExists)
            {
                throw new InvalidOperationException(
                    expectedRepairedType.HasValue
                        ? $"The exact repaired BinTracker customer for '{row.CustomerCode}' no longer exists or its saved type changed. Return to Review."
                        : $"The confirmed BinTracker customer for '{row.CustomerCode}' no longer exists.");
            }

            customerIds[
                customerKey] = targetId;
        }

        // New customers: create only explicit Create decisions. Skip rows were
        // already excluded from reconciliation by the planner.
        var existingCodes = (await db.Customers
                .AsNoTracking()
                .Select(x => x.CustomerCode ?? string.Empty)
                .ToListAsync(cancellationToken))
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var createdCustomers = 0;

        foreach (var row in review.Customers
                     .Where(x =>
                         x.Status == ImportCustomerReviewStatus.New))
        {
            if (!request.CustomerDecisions.TryGetValue(
                    row.CustomerCode,
                    out var decision))
            {
                throw new InvalidOperationException(
                    $"New customer '{row.CustomerCode}' has no decision.");
            }

            if (decision.Action == ImportCustomerDecisionAction.Skip)
                continue;

            if (decision.Action != ImportCustomerDecisionAction.Create)
            {
                throw new InvalidOperationException(
                    $"New customer '{row.CustomerCode}' is not confirmed for creation.");
            }

            var customerCode =
                row.CustomerCode.Trim().ToUpperInvariant();
            var name = decision.ProposedName.Trim();

            if (customerCode.Length == 0)
            {
                throw new InvalidOperationException(
                    "A new imported customer has a blank customer code.");
            }

            if (name.Length < 2)
            {
                throw new InvalidOperationException(
                    $"Customer '{row.CustomerCode}' needs a valid proposed name.");
            }

            MasterDataLimits.RequireMaximum(
                customerCode, MasterDataLimits.CustomerCode, nameof(Customer.CustomerCode));
            MasterDataLimits.RequireMaximum(
                name, MasterDataLimits.CustomerName, nameof(Customer.Name));
            ProviderNeutralValidation.RequireDefined(row.DetectedType, nameof(row.DetectedType));

            if (!existingCodes.Add(customerCode))
            {
                throw new InvalidOperationException(
                    $"Customer code '{customerCode}' already exists. " +
                    "Return to Review and resolve the customer match.");
            }

            var notes =
                $"Created by Excel import run #{run.Id} " +
                $"from '{fingerprint.FileName}'.";
            MasterDataLimits.RequireMaximum(
                notes, MasterDataLimits.CustomerNotes, nameof(Customer.Notes));

            var customer = new Customer
            {
                CustomerCode = customerCode,
                Name = name,
                CustomerType = row.DetectedType,
                IsActive = true,
                CreatedUtc = now,
                UpdatedUtc = now,
                CreatedByUserId = session.UserId,
                UpdatedByUserId = session.UserId,
                Notes = notes
            };

            db.Customers.Add(customer);
            await db.SaveChangesAsync(cancellationToken);

            customerIds[
                CustomerNameNormalizer.ComparisonKey(
                    row.CustomerCode)] =
                customer.Id;

            createdCustomers++;
        }

        if (previousRun is not null)
        {
            // Persist the exact approved correction difference before the old
            // generated rows are removed from the live ledger. Use resolved
            // database identities, never legacy/display strings.
            var previousEffects = previousMovements
                .GroupBy(x => new
                {
                    x.CustomerId,
                    x.ContainerTypeId
                })
                .ToDictionary(
                    g => (g.Key.CustomerId, g.Key.ContainerTypeId),
                    g => QuantityMath.SumSigned(
                        g, x => x.Quantity, x => x.MovementType == MovementType.Out));

            var proposedEffects = reconciliation.Rows
                .Where(x => x.IsReady)
                .Select(x =>
                {
                    if (!x.ContainerTypeId.HasValue ||
                        !x.OpeningAdjustment.HasValue)
                    {
                        throw new InvalidOperationException(
                            $"Ready reconciliation row '{x.CustomerCode}' / '{x.Container}' is missing correction values.");
                    }

                    var key = CustomerNameNormalizer.ComparisonKey(
                        x.CustomerCode);

                    if (!customerIds.TryGetValue(key, out var customerId))
                    {
                        throw new InvalidOperationException(
                            $"No resolved BinTracker customer exists for correction comparison '{x.CustomerCode}'.");
                    }

                    return new
                    {
                        CustomerId = customerId,
                        ContainerTypeId = x.ContainerTypeId.Value,
                        Net = QuantityMath.SumToInt32(
                            x.OpeningAdjustment.Value,
                            x.ExcelOut,
                            -(long)x.ExcelIn)
                    };
                })
                .GroupBy(x => new
                {
                    x.CustomerId,
                    x.ContainerTypeId
                })
                .ToDictionary(
                    g => (g.Key.CustomerId, g.Key.ContainerTypeId),
                    g => QuantityMath.Sum(g.Select(x => x.Net)));

            var effectKeys = previousEffects.Keys
                .Concat(proposedEffects.Keys)
                .Distinct()
                .ToList();

            var changedKeys = effectKeys
                .Where(key =>
                    previousEffects.GetValueOrDefault(key) !=
                    proposedEffects.GetValueOrDefault(key))
                .ToList();

            if (changedKeys.Count > 0)
            {
                var changedCustomerIds = changedKeys
                    .Select(x => x.CustomerId)
                    .Distinct()
                    .ToHashSet();

                var changedContainerIds = changedKeys
                    .Select(x => x.ContainerTypeId)
                    .Distinct()
                    .ToHashSet();

                // Load master data in small tables, then resolve in memory.
                var customerLookup = (await db.Customers
                        .AsNoTracking()
                        .ToListAsync(cancellationToken))
                    .Where(x => changedCustomerIds.Contains(x.Id))
                    .ToDictionary(x => x.Id);

                var containerLookup = (await db.ContainerTypes
                        .AsNoTracking()
                        .ToListAsync(cancellationToken))
                    .Where(x => changedContainerIds.Contains(x.Id))
                    .ToDictionary(x => x.Id);

                var correctionChanges = changedKeys
                    .Select(key =>
                    {
                        var customer = customerLookup[key.CustomerId];
                        var container = containerLookup[key.ContainerTypeId];

                        return new ImportCorrectionChangeSnapshot(
                            key.CustomerId,
                            customer.CustomerCode ?? string.Empty,
                            customer.Name,
                            key.ContainerTypeId,
                            container.Name,
                            previousEffects.GetValueOrDefault(key),
                            proposedEffects.GetValueOrDefault(key));
                    })
                    .OrderBy(
                        x => x.CustomerCode,
                        StringComparer.OrdinalIgnoreCase)
                    .ThenBy(
                        x => x.ContainerType,
                        StringComparer.OrdinalIgnoreCase)
                    .ToList();

                run.CorrectionChangesJson =
                    JsonSerializer.Serialize(correctionChanges);
            }
            else
            {
                run.CorrectionChangesJson = "[]";
            }

            db.BinMovements.RemoveRange(previousMovements);

            previousRun.Status = "Replaced";
            previousRun.Notes =
                (previousRun.Notes ?? string.Empty).TrimEnd() +
                $" Replaced by corrected import run #{run.Id}.";
        }

        // Persist the approved opening-reconciliation provenance before the
        // generated movements are written. This survives later Replace/Correct
        // operations that deliberately remove an older run's linked movements.
        var openingRows = reconciliation.Rows
            .Where(x => x.IsReady)
            .Select(x =>
            {
                if (!x.ContainerTypeId.HasValue ||
                    !x.ExcelBroughtForward.HasValue ||
                    !x.ExcelTarget.HasValue ||
                    !x.OpeningAdjustment.HasValue)
                {
                    throw new InvalidOperationException(
                        $"Ready reconciliation row '{x.CustomerCode}' / '{x.Container}' is missing opening-reconciliation values.");
                }

                return new
                {
                    Row = x,
                    ContainerTypeId = x.ContainerTypeId.Value,
                    ExcelBroughtForward = x.ExcelBroughtForward.Value,
                    ExcelTarget = x.ExcelTarget.Value,
                    OpeningAdjustment = x.OpeningAdjustment.Value
                };
            })
            .Where(x => x.OpeningAdjustment != 0 ||
                x.Row.BroughtForwardWasVerified)
            .ToList();

        if (openingRows.Count > 0)
        {
            var openingCustomerIds = openingRows
                .Select(x =>
                {
                    var key = CustomerNameNormalizer.ComparisonKey(
                        x.Row.CustomerCode);

                    if (!customerIds.TryGetValue(key, out var customerId))
                    {
                        throw new InvalidOperationException(
                            $"No resolved BinTracker customer exists for reconciliation snapshot '{x.Row.CustomerCode}'.");
                    }

                    return customerId;
                })
                .Distinct()
                .ToHashSet();

            var openingContainerIds = openingRows
                .Select(x => x.ContainerTypeId)
                .Distinct()
                .ToHashSet();

            var openingCustomerLookup = (await db.Customers
                    .AsNoTracking()
                    .ToListAsync(cancellationToken))
                .Where(x => openingCustomerIds.Contains(x.Id))
                .ToDictionary(x => x.Id);

            var openingContainerLookup = (await db.ContainerTypes
                    .AsNoTracking()
                    .ToListAsync(cancellationToken))
                .Where(x => openingContainerIds.Contains(x.Id))
                .ToDictionary(x => x.Id);

            var openingSnapshots = openingRows
                .Select(item =>
                {
                    var key = CustomerNameNormalizer.ComparisonKey(
                        item.Row.CustomerCode);
                    var customerId = customerIds[key];
                    var customer = openingCustomerLookup[customerId];
                    var container =
                        openingContainerLookup[item.ContainerTypeId];

                    return new ImportOpeningReconciliationSnapshot(
                        customerId,
                        customer.CustomerCode ?? string.Empty,
                        customer.Name,
                        container.Id,
                        container.Name,
                        item.Row.CurrentBinTrackerBalance,
                        item.ExcelBroughtForward,
                        item.ExcelTarget,
                        item.OpeningAdjustment,
                        item.Row.BroughtForwardWasVerified,
                        item.Row.BroughtForwardVerificationReason,
                        item.Row.SourceWorksheet,
                        item.Row.SourceRow);
                })
                .OrderBy(
                    x => x.CustomerCode,
                    StringComparer.OrdinalIgnoreCase)
                .ThenBy(
                    x => x.ContainerType,
                    StringComparer.OrdinalIgnoreCase)
                .ToList();

            run.OpeningReconciliationChangesJson =
                JsonSerializer.Serialize(openingSnapshots);
        }
        else
        {
            // [] means the current build captured the reconciliation and found
            // no non-zero opening adjustments. NULL is reserved for historical
            // runs created before this provenance existed.
            run.OpeningReconciliationChangesJson = "[]";
        }

        var openingCount = 0;
        var outCount = 0;
        var inCount = 0;
        var movementCount = 0;

        foreach (var item in reconciliation.Rows)
        {
            if (!item.IsReady ||
                !item.ContainerTypeId.HasValue ||
                !item.OpeningAdjustment.HasValue ||
                !item.ProjectedBalance.HasValue)
            {
                throw new InvalidOperationException(
                    $"Balance row '{item.CustomerCode}' / '{item.Container}' is not ready to import.");
            }

            var key =
                CustomerNameNormalizer.ComparisonKey(
                    item.CustomerCode);

            if (!customerIds.TryGetValue(key, out var customerId))
            {
                throw new InvalidOperationException(
                    $"No resolved BinTracker customer exists for '{item.CustomerCode}'.");
            }

            var commonReference = $"IMPORT-{run.Id}";
            var sourceText =
                $"{item.SourceWorksheet} row {item.SourceRow}";

            if (item.OpeningAdjustment.Value != 0)
            {
                var adjustment = item.OpeningAdjustment.Value;

                db.BinMovements.Add(new BinMovement
                {
                    MovementDate = request.CutoverDate,
                    MovementType =
                        adjustment > 0
                            ? MovementType.Out
                            : MovementType.In,
                    Source = MovementSource.Adjustment,
                    CustomerId = customerId,
                    ContainerTypeId = item.ContainerTypeId.Value,
                    Quantity = QuantityMath.Absolute(adjustment),
                    ImportRunId = run.Id,
                    ReferenceNumber = commonReference,
                    Notes =
                        $"Excel import run #{run.Id}: opening adjustment " +
                        $"to B/Fwd {item.ExcelBroughtForward}. Source {sourceText}.",
                    CreatedBy = session.Username,
                    CreatedUtc = now
                });

                openingCount++;
                movementCount++;
            }

            if (item.ExcelOut > 0)
            {
                db.BinMovements.Add(new BinMovement
                {
                    MovementDate = request.CutoverDate,
                    MovementType = MovementType.Out,
                    Source = MovementSource.ExcelImport,
                    CustomerId = customerId,
                    ContainerTypeId = item.ContainerTypeId.Value,
                    Quantity = item.ExcelOut,
                    ImportRunId = run.Id,
                    ReferenceNumber = commonReference,
                    Notes =
                        $"Excel import run #{run.Id}: legacy OUT movement. " +
                        $"Source {sourceText}.",
                    CreatedBy = session.Username,
                    CreatedUtc = now
                });

                outCount++;
                movementCount++;
            }

            if (item.ExcelIn > 0)
            {
                db.BinMovements.Add(new BinMovement
                {
                    MovementDate = request.CutoverDate,
                    MovementType = MovementType.In,
                    Source = MovementSource.ExcelImport,
                    CustomerId = customerId,
                    ContainerTypeId = item.ContainerTypeId.Value,
                    Quantity = item.ExcelIn,
                    ImportRunId = run.Id,
                    ReferenceNumber = commonReference,
                    Notes =
                        $"Excel import run #{run.Id}: legacy IN movement. " +
                        $"Source {sourceText}.",
                    CreatedBy = session.Username,
                    CreatedUtc = now
                });

                inCount++;
                movementCount++;
            }
        }

        run.CreatedCustomers = createdCustomers;
        run.MovementCount = movementCount;
        run.Status = "Completed";
        run.CompletedUtc = clock.UtcNow;

        db.AuditEvents.Add(new AuditEvent
        {
            TimestampUtc = clock.UtcNow,
            UserId = session.UserId,
            Username = session.Username,
            Action = previousRun is null
                ? "EXCEL_IMPORT_COMPLETED"
                : "EXCEL_IMPORT_REPLACED",
            EntityType = "ImportRun",
            EntityId = run.Id.ToString(),
            Description =
                (previousRun is null
                    ? $"Imported '{fingerprint.FileName}' as run #{run.Id}: "
                    : $"Replaced import run #{previousRun.Id} with '{fingerprint.FileName}' as run #{run.Id}: ") +
                $"{createdCustomers} customer(s), " +
                $"{openingCount} opening adjustment(s), " +
                $"{outCount} OUT movement(s), " +
                $"{inCount} IN movement(s).",
            ComputerName = client.DeviceName,
            SessionId = session.SessionId,
            Succeeded = true
        });

        await db.SaveChangesAsync(cancellationToken);

        // Deliberate test seam: at this point all import writes have been
        // flushed into the open database transaction, but none are committed.
        // A forced exception here must leave the database exactly as it was
        // before ExecuteAsync began.
        await failureInjector.ReachAsync(
            ImportExecutionFailurePoint.AfterDatabaseSaveBeforeCommit,
            cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return new ImportExecutionResult(
            run.Id,
            createdCustomers,
            openingCount,
            outCount,
            inCount,
            movementCount);
    }

    private sealed record ReplacementPlan(
        ImportBalanceReconciliationPlan Reconciliation);

    private sealed record PreviousImportMovement(
        int CustomerId,
        string CustomerCode,
        DateOnly MovementDate,
        int ContainerTypeId,
        string Container,
        MovementType MovementType,
        int Quantity);

    private async Task<ReplacementPlan> BuildReplacementPlanAsync(
        BinTrackerDbContext db,
        ImportExecutionRequest request,
        long previousImportRunId,
        IReadOnlyList<PreviousImportMovement> previousRows,
        ITransactionalOperationalMovementProjectionAuthority? snapshots,
        CancellationToken cancellationToken)
    {
        var existingCustomers = await db.Customers
            .AsNoTracking()
            .OrderBy(x => x.CustomerCode)
            .Select(x => new CustomerListRow(
                x.Id,
                x.Name,
                x.CustomerCode ?? string.Empty,
                x.CustomerType,
                x.IsActive,
                0))
            .ToListAsync(cancellationToken);

        var containerTypes = await db.ContainerTypes
            .AsNoTracking()
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Name)
            .Select(x => new ContainerTypeListRow(
                x.Id,
                x.Name,
                x.ShortCode,
                x.DisplayOrder,
                x.IsActive,
                x.IsSpecialFloorReportContainer,
                0))
            .ToListAsync(cancellationToken);

        IReadOnlyList<BalanceRow> balances;
        if (snapshots is null)
        {
            var totals = await db.BinMovements
                .AsNoTracking()
                .Where(x =>
                    x.MovementDate < request.CutoverDate &&
                    (x.ImportRunId == null ||
                     x.ImportRunId != previousImportRunId))
                .GroupBy(x => new
                {
                    x.CustomerId,
                    x.ContainerTypeId
                })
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

            balances = totals
                .Select(x => new BalanceRow(
                    x.CustomerId,
                    string.Empty,
                    x.ContainerTypeId,
                    string.Empty,
                    QuantityMath.ToInt32(x.Balance)))
                .ToList();
        }
        else if (request.CutoverDate == DateOnly.MinValue)
        {
            // No DateOnly value can be strictly earlier, so the authoritative
            // pre-cutover position is empty without subtracting one day.
            balances = [];
        }
        else
        {
            var projected = await snapshots.QueryInTransactionAsync(
                db,
                OperationalMovementProjectionScope.PositionAsOf(
                    request.CutoverDate.AddDays(-1)),
                cancellationToken);

            // The operational projection deliberately includes legitimate import domains.
            // Replacement comparison removes only the selected prior run by persisted
            // ImportRun ownership; its physical rows remain the forensic comparison side.
            var previousPreCutoverEffects = previousRows
                .Where(x => x.MovementDate < request.CutoverDate)
                .GroupBy(x => new { x.CustomerId, x.ContainerTypeId })
                .ToDictionary(
                    x => (x.Key.CustomerId, x.Key.ContainerTypeId),
                    x => x.Aggregate(0L, (total, movement) => checked(total +
                        (movement.MovementType == MovementType.Out
                            ? movement.Quantity
                            : -(long)movement.Quantity))));

            balances = ProjectedBalancesExcluding(
                projected.Positions,
                previousPreCutoverEffects);
        }

        var review = ExcelImportReviewPlanner.Build(
            request.Analysis,
            request.Mappings,
            existingCustomers,
            request.IssueResolutions);

        ValidateDecisions(review, request);

        var reconciliation =
            ImportBalanceReconciliationPlanner.Build(
                request.Analysis,
                request.Mappings,
                review,
                containerTypes,
                balances,
                request.ContainerTokenMappings,
                request.CustomerDecisions,
                request.ExistingCustomerDecisions,
                request.IssueResolutions);

        ValidateReadiness(review, reconciliation);

        return new ReplacementPlan(reconciliation);
    }

    private static IReadOnlyList<BalanceRow> ProjectedBalancesExcluding(
        IReadOnlyList<OperationalMovementPosition> positions,
        IReadOnlyDictionary<(int CustomerId, int ContainerTypeId), long> excludedEffects) =>
        positions
            .Select(position =>
            {
                excludedEffects.TryGetValue(
                    (position.CustomerId, position.ContainerTypeId),
                    out var excludedEffect);
                return new BalanceRow(
                    position.CustomerId,
                    string.Empty,
                    position.ContainerTypeId,
                    string.Empty,
                    checked((int)(position.Quantity - excludedEffect)));
            })
            .ToList();

    private static string ReplacementKey(
        string customerCode,
        int containerTypeId) =>
        $"{CustomerNameNormalizer.ComparisonKey(customerCode)}|" +
        containerTypeId.ToString(
            System.Globalization.CultureInfo.InvariantCulture);

    private static void ValidateDecisions(
        ImportReviewPlan review,
        ImportExecutionRequest request)
    {
        if (request.IssueResolutions is not null &&
            request.IssueResolutions.TypeMismatches.Keys.Any(key =>
                !review.ValidatedIssueResolutions.TypeMismatches.ContainsKey(key)))
        {
            throw new InvalidOperationException(
                "A repaired type-mismatch customer no longer has the exact reviewed ID and saved type. Return to Review.");
        }

        if (review.HasBlockingCustomerConflicts)
        {
            throw new InvalidOperationException(
                "Customer-code/type conflicts remain unresolved.");
        }

        if (review.SnapshotTotalMismatchCount > 0)
        {
            throw new InvalidOperationException(
                "One or more Excel B/Fwd/OUT/IN rows do not reconcile to the workbook total.");
        }

        foreach (var row in review.Customers)
        {
            if (row.Status == ImportCustomerReviewStatus.New)
            {
                if (!request.CustomerDecisions.TryGetValue(
                        row.CustomerCode,
                        out var decision) ||
                    decision.Action ==
                        ImportCustomerDecisionAction.Unconfirmed)
                {
                    throw new InvalidOperationException(
                        $"New customer '{row.CustomerCode}' still needs a Create or Skip decision.");
                }
            }

            if (row.Status == ImportCustomerReviewStatus.Existing)
            {
                if (!request.ExistingCustomerDecisions.TryGetValue(
                        row.CustomerCode,
                        out var decision) ||
                    decision.Action ==
                        ImportExistingCustomerDecisionAction.Unconfirmed ||
                    !decision.CustomerId.HasValue)
                {
                    throw new InvalidOperationException(
                        $"Existing customer '{row.CustomerCode}' still needs match confirmation.");
                }

                var customerKey = ImportReviewIssueResolutions.CustomerKey(
                    row.CustomerCode);
                if (review.ValidatedIssueResolutions.TypeMismatches.TryGetValue(
                        customerKey,
                        out var repairedTarget) &&
                    decision.CustomerId != repairedTarget.ExistingCustomerId)
                {
                    throw new InvalidOperationException(
                        $"The existing-match decision for repaired type mismatch '{row.CustomerCode}' conflicts with the exact reviewed customer.");
                }
            }
        }
    }

    private static void ValidateReadiness(
        ImportReviewPlan review,
        ImportBalanceReconciliationPlan reconciliation)
    {
        if (reconciliation.HasBlockingIssues)
        {
            throw new InvalidOperationException(
                "Balance reconciliation still contains blocking issues.");
        }

        if (reconciliation.Rows.Any(x => !x.IsReady))
        {
            throw new InvalidOperationException(
                "Every balance reconciliation row must be Ready before import.");
        }

        if (review.SnapshotRowCount > 0 &&
            reconciliation.Rows.Count == 0)
        {
            throw new InvalidOperationException(
                "No reconciled Source balance rows are available to import.");
        }
    }

    private static async Task<ImportSourceFingerprint> FingerprintAsync(
        ImportSourceDocument source,
        CancellationToken cancellationToken)
    {
        if (source is null || source.Content is null || source.Content.Length == 0)
            throw new ArgumentException("Import workbook content is required.");

        ExcelWorkbookResourceGuard.ValidateFileLength(source);

        using var sha256 = SHA256.Create();
        await using var stream =
            new MemoryStream(source.Content, writable: false);

        var hash = await sha256.ComputeHashAsync(
            stream,
            cancellationToken);

        return new ImportSourceFingerprint(
            source.FileName,
            source.ClientPath,
            Convert.ToHexString(hash),
            source.Length,
            source.ClientLastWriteUtc);
    }

    private static void ValidateRequestEnums(ImportExecutionRequest request)
    {
        ProviderNeutralValidation.RequireDefined(request.Mode, nameof(request.Mode));
        ArgumentNullException.ThrowIfNull(request.Mappings);
        ArgumentNullException.ThrowIfNull(request.CustomerDecisions);
        ArgumentNullException.ThrowIfNull(request.ExistingCustomerDecisions);
        foreach (var mapping in request.Mappings)
            ProviderNeutralValidation.RequireDefined(mapping.Role, nameof(mapping.Role));
        foreach (var decision in request.CustomerDecisions.Values)
            ProviderNeutralValidation.RequireDefined(decision.Action, nameof(decision.Action));
        foreach (var decision in request.ExistingCustomerDecisions.Values)
            ProviderNeutralValidation.RequireDefined(decision.Action, nameof(decision.Action));

        if (request.IssueResolutions is null)
            return;

        ArgumentNullException.ThrowIfNull(request.IssueResolutions.TypeMismatches);
        ArgumentNullException.ThrowIfNull(request.IssueResolutions.SourceConflicts);
        ArgumentNullException.ThrowIfNull(request.IssueResolutions.MissingBroughtForwards);

        foreach (var pair in request.IssueResolutions.TypeMismatches)
        {
            ProviderNeutralValidation.RequireDefined(
                pair.Value.ExistingCustomerType,
                nameof(pair.Value.ExistingCustomerType));
            if (!pair.Key.Equals(
                    ImportReviewIssueResolutions.CustomerKey(pair.Value.CustomerCode),
                    StringComparison.OrdinalIgnoreCase) ||
                pair.Value.ExistingCustomerId <= 0)
            {
                throw new InvalidOperationException(
                    "A type-mismatch resolution has invalid customer identity.");
            }
        }

        foreach (var pair in request.IssueResolutions.SourceConflicts)
        {
            if (!pair.Key.Equals(
                    ImportReviewIssueResolutions.CustomerKey(pair.Value.CustomerCode),
                    StringComparison.OrdinalIgnoreCase) ||
                string.IsNullOrWhiteSpace(pair.Value.SelectedWorksheet))
            {
                throw new InvalidOperationException(
                    "A source-conflict resolution has invalid source identity.");
            }
        }

        foreach (var pair in request.IssueResolutions.MissingBroughtForwards)
        {
            var decision = pair.Value;
            if (!pair.Key.Equals(
                    ImportReviewIssueResolutions.BalanceKey(
                        decision.CustomerCode,
                        decision.SourceWorksheet,
                        decision.SourceRow),
                    StringComparison.OrdinalIgnoreCase) ||
                string.IsNullOrWhiteSpace(decision.SourceWorksheet) ||
                string.IsNullOrWhiteSpace(decision.SourceRow) ||
                string.IsNullOrWhiteSpace(decision.Reason) ||
                decision.Reason.Trim().Length > 500)
            {
                throw new InvalidOperationException(
                    "A verified B/Fwd resolution has invalid source identity or reason.");
            }
        }
    }

    private static string BuildRequestFingerprint(ImportExecutionRequest request, string sourceSha256)
    {
        static object[] Ordered<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> values)
            where TKey : notnull => values
                .OrderBy(x => x.Key?.ToString(), StringComparer.Ordinal)
                .Select(x => (object)new { Key = x.Key, Value = x.Value })
                .ToArray();

        var mappings = request.Mappings
            .OrderBy(x => x.Worksheet, StringComparer.Ordinal)
            .ThenBy(x => x.Role)
            .Select(x => new { x.Worksheet, x.Role, x.Reason })
            .ToArray();
        var hasIssueResolutions = request.IssueResolutions is not null &&
            (request.IssueResolutions.TypeMismatches.Count > 0 ||
             request.IssueResolutions.SourceConflicts.Count > 0 ||
             request.IssueResolutions.MissingBroughtForwards.Count > 0);

        // Preserve the exact pre-alpha.28 canonical payload for legacy requests.
        // Adding even empty resolution arrays would break durable exact replay.
        var canonical = hasIssueResolutions
            ? JsonSerializer.Serialize(new
            {
                SourceSha256 = sourceSha256.ToUpperInvariant(),
                request.CutoverDate,
                request.Mode,
                request.PreviousImportRunId,
                Mappings = mappings,
                ContainerTokenMappings = Ordered(request.ContainerTokenMappings),
                CustomerDecisions = Ordered(request.CustomerDecisions),
                ExistingCustomerDecisions = Ordered(request.ExistingCustomerDecisions),
                TypeMismatchResolutions = Ordered(request.IssueResolutions!.TypeMismatches),
                SourceConflictResolutions = Ordered(request.IssueResolutions.SourceConflicts),
                MissingBroughtForwardResolutions = Ordered(request.IssueResolutions.MissingBroughtForwards)
            })
            : JsonSerializer.Serialize(new
            {
                SourceSha256 = sourceSha256.ToUpperInvariant(),
                request.CutoverDate,
                request.Mode,
                request.PreviousImportRunId,
                Mappings = mappings,
                ContainerTokenMappings = Ordered(request.ContainerTokenMappings),
                CustomerDecisions = Ordered(request.CustomerDecisions),
                ExistingCustomerDecisions = Ordered(request.ExistingCustomerDecisions)
            });

        return Convert.ToHexString(
            SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(canonical)));
    }

}
