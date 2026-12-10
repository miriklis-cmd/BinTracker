namespace BinTracker.Core;

public enum CommunicationTestOutcome
{
    Prepared = 0,
    Submitting = 1,
    Accepted = 2,
    Failed = 3,
    Uncertain = 4
}

public sealed record CommunicationTestConnectionStatus(
    CommunicationChannel Channel,
    string Provider,
    string Sender,
    long ConfigurationRevision,
    string ConfigurationIdentity,
    bool IsConfigured,
    bool IsVerified,
    string StatusText,
    DateTime? VerifiedUtc = null,
    DateTime? BackoffUntilUtc = null);

public sealed record CommunicationTestSubmission(
    Guid ClientOperationId,
    CommunicationChannel Channel,
    string Sender,
    string Destination,
    string Subject,
    string Body);

public sealed record CommunicationTransportResult(
    CommunicationTestOutcome Outcome,
    string? ProviderReference = null,
    string? Diagnostic = null,
    DateTime? BackoffUntilUtc = null);

/// <summary>
/// Serializes the durable claim and provider call for one test-send channel.
/// Provider-specific implementations may coordinate across processes.
/// </summary>
public interface ICommunicationTestChannelGate
{
    ValueTask<IAsyncDisposable> AcquireAsync(
        CommunicationChannel channel,
        CancellationToken cancellationToken = default);
}
