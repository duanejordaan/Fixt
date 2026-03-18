namespace Fixt.Domain.Enums;

/// <summary>
/// Status of a withdrawal request.
/// </summary>
public enum WithdrawalStatus
{
    /// <summary>
    /// Withdrawal requested, awaiting processing.
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Awaiting admin approval (if required by config).
    /// </summary>
    AwaitingApproval = 1,

    /// <summary>
    /// Approved and being processed by payment provider.
    /// </summary>
    Processing = 2,

    /// <summary>
    /// Successfully completed.
    /// </summary>
    Completed = 3,

    /// <summary>
    /// Failed during processing.
    /// </summary>
    Failed = 4,

    /// <summary>
    /// Rejected by admin.
    /// </summary>
    Rejected = 5,

    /// <summary>
    /// Cancelled by user.
    /// </summary>
    Cancelled = 6
}
