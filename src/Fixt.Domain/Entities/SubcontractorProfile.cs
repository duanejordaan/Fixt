using Fixt.Domain.Common;
using Fixt.Domain.Enums;

namespace Fixt.Domain.Entities;

/// <summary>
/// Profile for subcontractors (not licensed).
/// Subcontractors are invited by tradies and NEVER interact directly with clients.
/// The licensed tradie remains 100% accountable for their work.
/// </summary>
public class SubcontractorProfile : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    /// <summary>
    /// The tradie who invited/manages this subcontractor.
    /// </summary>
    public Guid? InvitedByTradieId { get; set; }
    public TradieProfile? InvitedByTradie { get; set; }

    /// <summary>
    /// Primary skill/trade of the subcontractor.
    /// </summary>
    public string PrimarySkill { get; set; } = string.Empty;

    /// <summary>
    /// Additional skills.
    /// </summary>
    public string? AdditionalSkills { get; set; }

    /// <summary>
    /// ID number for payment verification.
    /// </summary>
    public string? IdNumber { get; set; }

    /// <summary>
    /// KYC status for receiving payments.
    /// </summary>
    public VerificationStatus KycStatus { get; set; } = VerificationStatus.NotSubmitted;

    /// <summary>
    /// Preferred payment method.
    /// </summary>
    public WithdrawalMethod PreferredPaymentMethod { get; set; } = WithdrawalMethod.BankEft;

    /// <summary>
    /// Bank account details for EFT payments.
    /// </summary>
    public string? BankName { get; set; }
    public string? BankAccountNumber { get; set; }
    public string? BankBranchCode { get; set; }
    public string? BankAccountType { get; set; }

    /// <summary>
    /// Mobile number for eWallet payments.
    /// </summary>
    public string? EWalletNumber { get; set; }
}
