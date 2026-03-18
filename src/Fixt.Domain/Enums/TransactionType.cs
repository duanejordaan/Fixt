namespace Fixt.Domain.Enums;

/// <summary>
/// Types of financial transactions in the ledger.
/// All money movement must be logged with a transaction type.
/// </summary>
public enum TransactionType
{
    /// <summary>
    /// Client funding escrow account.
    /// </summary>
    EscrowDeposit = 1,

    /// <summary>
    /// Escrow funds released to tradie wallet.
    /// </summary>
    EscrowRelease = 2,

    /// <summary>
    /// Escrow funds returned to client (refund).
    /// </summary>
    EscrowRefund = 3,

    /// <summary>
    /// Tradie paying subcontractor from wallet.
    /// </summary>
    SubcontractorPayout = 4,

    /// <summary>
    /// Tradie withdrawal to bank/eWallet.
    /// </summary>
    Withdrawal = 5,

    /// <summary>
    /// Platform fee deduction.
    /// </summary>
    PlatformFee = 6,

    /// <summary>
    /// Manual adjustment by admin.
    /// </summary>
    Adjustment = 7,

    /// <summary>
    /// Reversal of previous transaction.
    /// </summary>
    Reversal = 8
}
