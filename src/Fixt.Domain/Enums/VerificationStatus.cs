namespace Fixt.Domain.Enums;

/// <summary>
/// Verification status for tradies and KYC.
/// </summary>
public enum VerificationStatus
{
    /// <summary>
    /// Not yet submitted for verification.
    /// </summary>
    NotSubmitted = 0,

    /// <summary>
    /// Verification documents submitted, under review.
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Verified and approved.
    /// </summary>
    Verified = 2,

    /// <summary>
    /// Verification rejected.
    /// </summary>
    Rejected = 3,

    /// <summary>
    /// Previously verified but now suspended.
    /// </summary>
    Suspended = 4
}
