namespace BinTracker.Core;

public enum CommunicationRunKind { Manual = 0, Scheduled = 1, Automatic = 2, OneOff = 3 }
public enum CommunicationRunState { ReviewRequired = 0, Approved = 1, Cancelled = 2, Completed = 3 }
public enum CommunicationEligibilityState { Eligible = 0, Blocked = 1, Skipped = 2, Held = 3 }
public enum CommunicationMode { ManualOnly = 0, ScheduledApproval = 1, FullyAutomatic = 2 }
public enum CommunicationDefaultChannels { None = 0, Email = 1, Sms = 2, Both = 3 }
public enum CommunicationEmailProviderKind { None = 0, GmailApi = 1, MicrosoftGraph = 2, SecureSmtp = 3 }
public enum CommunicationSmsProviderKind { None = 0, Texto = 1 }
public enum CommunicationCommandKind { Prepare = 0, Refresh = 1, Approve = 2, Cancel = 3, SaveSettings = 4, SavePermission = 5 }
public enum CommunicationCommandResultCode { Applied = 0, ReviewChanged = 1, Replayed = 2 }

public static class CommunicationLimits
{
    public const int ScopeKey = 120;
    public const int CycleKey = 160;
    public const int ActorUsername = 100;
    public const int ActorDisplayName = 150;
    public const int SessionId = 100;
    public const int ClientInstanceId = 100;
    public const int DeviceName = 260;
    public const int Destination = 300;
    public const int Subject = 300;
    public const int Body = 5000;
    public const int ReasonCode = 80;
    public const int Fingerprint = 64;
    public const int TemplateId = 80;
    public const int TimeZoneId = 100;
    public const int CommandResultPayload = 2000;
}

public sealed class CommunicationSettings
{
    public int Id { get; set; } = 1;
    public long Revision { get; set; } = 1;
    public CommunicationDefaultChannels DefaultChannels { get; set; } = CommunicationDefaultChannels.Both;
    public CommunicationMode Mode { get; set; } = CommunicationMode.ScheduledApproval;
    public DayOfWeek ScheduleDay { get; set; } = DayOfWeek.Friday;
    public TimeOnly ScheduleLocalTime { get; set; } = new(13, 0);
    public string TimeZoneId { get; set; } = "Australia/Melbourne";
    public CommunicationEmailProviderKind EmailProvider { get; set; }
    public CommunicationSmsProviderKind SmsProvider { get; set; }
    public int TemplateSetVersion { get; set; } = 1;
    public int? UpdatedByUserId { get; set; }
    public string UpdatedByUsername { get; set; } = string.Empty;
    public DateTime UpdatedUtc { get; set; }
}

public sealed class CommunicationUserPermission
{
    public int UserId { get; set; }
    public bool CanPrepareManual { get; set; } = true;
    public bool CanApproveScheduled { get; set; } = true;
    public long Revision { get; set; } = 1;
    public int UpdatedByUserId { get; set; }
    public string UpdatedByUsername { get; set; } = string.Empty;
    public DateTime UpdatedUtc { get; set; }
}

public sealed class CommunicationRun
{
    public Guid Id { get; set; }
    public CommunicationRunKind Kind { get; set; }
    public CommunicationRunState State { get; set; }
    public DateOnly BusinessDate { get; set; }
    public string ScopeKey { get; set; } = string.Empty;
    public string CycleKey { get; set; } = string.Empty;
    public int? OneOffCustomerId { get; set; }
    public long Revision { get; set; }
    public DateTime CreatedUtc { get; set; }
    public DateTime UpdatedUtc { get; set; }
    public int InitiatedByUserId { get; set; }
    public string InitiatedByUsername { get; set; } = string.Empty;
    public string InitiatedByDisplayName { get; set; } = string.Empty;
    public long InitiatedByAuthorizationRevision { get; set; }
    public string InitiatedSessionId { get; set; } = string.Empty;
    public string InitiatedClientInstanceId { get; set; } = string.Empty;
    public string InitiatedDeviceName { get; set; } = string.Empty;
    public int? CancelledByUserId { get; set; }
    public string? CancelledByUsername { get; set; }
    public long? CancelledByAuthorizationRevision { get; set; }
    public DateTime? CancelledUtc { get; set; }
}

public sealed class CommunicationActiveCycle
{
    public string ScopeKey { get; set; } = string.Empty;
    public Guid RunId { get; set; }
    public string CycleKey { get; set; } = string.Empty;
    public DateTime AcquiredUtc { get; set; }
}

public sealed class CommunicationRunRevision
{
    public Guid RunId { get; set; }
    public long Revision { get; set; }
    public DateTime PreparedUtc { get; set; }
    public int PreparedByUserId { get; set; }
    public string PreparedByUsername { get; set; } = string.Empty;
    public string PreparedByDisplayName { get; set; } = string.Empty;
    public long PreparedByAuthorizationRevision { get; set; }
    public string PreparedSessionId { get; set; } = string.Empty;
    public string PreparedClientInstanceId { get; set; } = string.Empty;
    public string PreparedDeviceName { get; set; } = string.Empty;
    public long SettingsRevision { get; set; }
    public int TemplateSetVersion { get; set; }
    public string SourceFingerprint { get; set; } = string.Empty;
    public int MessageCount { get; set; }
    public int EligibleCount { get; set; }
    public int BlockedCount { get; set; }
    public int SkippedCount { get; set; }
}

public sealed class CommunicationMessage
{
    public Guid Id { get; set; }
    public Guid RunId { get; set; }
    public int CustomerId { get; set; }
    public CommunicationChannel Channel { get; set; }
}

public sealed class CommunicationMessageRevision
{
    public Guid MessageId { get; set; }
    public long RunRevision { get; set; }
    public CommunicationEligibilityState Eligibility { get; set; }
    public string? ReasonCode { get; set; }
    public long CustomerRevision { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public CustomerType CustomerType { get; set; }
    public bool CustomerIsActive { get; set; }
    public string Destination { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string TemplateId { get; set; } = string.Empty;
    public int TemplateVersion { get; set; }
    public string ContentFingerprint { get; set; } = string.Empty;
}

public sealed class CommunicationMessageBalance
{
    public Guid MessageId { get; set; }
    public long RunRevision { get; set; }
    public int ContainerTypeId { get; set; }
    public string ContainerTypeName { get; set; } = string.Empty;
    public long Quantity { get; set; }
}

public sealed class CommunicationApprovalDecision
{
    public Guid Id { get; set; }
    public Guid RunId { get; set; }
    public long RunRevision { get; set; }
    public CommunicationChannel Channel { get; set; }
    public Guid ClientOperationId { get; set; }
    public string ListFingerprint { get; set; } = string.Empty;
    public int ApprovedByUserId { get; set; }
    public string ApprovedByUsername { get; set; } = string.Empty;
    public string ApprovedByDisplayName { get; set; } = string.Empty;
    public long ApprovedByAuthorizationRevision { get; set; }
    public string ApprovedSessionId { get; set; } = string.Empty;
    public string ApprovedClientInstanceId { get; set; } = string.Empty;
    public string ApprovedDeviceName { get; set; } = string.Empty;
    public DateTime ApprovedUtc { get; set; }
}

public sealed class CommunicationMessageApprovalBinding
{
    public Guid ApprovalId { get; set; }
    public Guid MessageId { get; set; }
    public string ContentFingerprint { get; set; } = string.Empty;
}

public sealed class CommunicationCommandReceipt
{
    public Guid ClientOperationId { get; set; }
    public CommunicationCommandKind Kind { get; set; }
    public string RequestFingerprint { get; set; } = string.Empty;
    public Guid? RunId { get; set; }
    public long? ExpectedRevision { get; set; }
    public long? ResultRevision { get; set; }
    public CommunicationCommandResultCode ResultCode { get; set; }
    public Guid? ResultApprovalId { get; set; }
    public string? ResultPayload { get; set; }
    public int ActorUserId { get; set; }
    public string ActorUsername { get; set; } = string.Empty;
    public long ActorAuthorizationRevision { get; set; }
    public DateTime CreatedUtc { get; set; }
}

public sealed class CommunicationAttempt
{
    public Guid Id { get; set; }
    public Guid MessageId { get; set; }
    public Guid ApprovalId { get; set; }
    public string ContentFingerprint { get; set; } = string.Empty;
    public string SubmissionKey { get; set; } = string.Empty;
    public int AttemptNumber { get; set; }
    public DateTime SubmissionStartedUtc { get; set; }
}
