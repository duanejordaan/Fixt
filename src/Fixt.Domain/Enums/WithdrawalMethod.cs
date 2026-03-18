namespace Fixt.Domain.Enums;

/// <summary>
/// Supported withdrawal methods for South African payments.
/// </summary>
public enum WithdrawalMethod
{
    /// <summary>
    /// Standard bank EFT (1-2 business days).
    /// </summary>
    BankEft = 1,

    /// <summary>
    /// Instant EFT (real-time).
    /// </summary>
    InstantEft = 2,

    /// <summary>
    /// eWallet payout (FNB, Standard Bank, etc.).
    /// </summary>
    EWallet = 3
}
