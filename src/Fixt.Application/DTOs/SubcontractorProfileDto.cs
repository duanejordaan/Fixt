using Fixt.Domain.Enums;

namespace Fixt.Application.DTOs;

public record SubcontractorProfileDto(
    Guid Id,
    Guid UserId,
    string UserFullName,
    Guid? InvitedByTradieId,
    string? InvitedByTradieName,
    string PrimarySkill,
    string? AdditionalSkills,
    VerificationStatus KycStatus,
    WithdrawalMethod PreferredPaymentMethod,
    DateTime CreatedAt);

public record CreateSubcontractorProfileRequest(
    string PrimarySkill,
    string? AdditionalSkills,
    string? IdNumber,
    WithdrawalMethod PreferredPaymentMethod,
    string? BankName,
    string? BankAccountNumber,
    string? BankBranchCode,
    string? BankAccountType,
    string? EWalletNumber);

public record UpdateSubcontractorProfileRequest(
    string PrimarySkill,
    string? AdditionalSkills,
    WithdrawalMethod PreferredPaymentMethod,
    string? BankName,
    string? BankAccountNumber,
    string? BankBranchCode,
    string? BankAccountType,
    string? EWalletNumber);
