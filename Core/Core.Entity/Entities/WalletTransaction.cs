namespace VatanAI.Core.Entity.Entities;

/// <summary>
/// A money transfer in a wallet.
/// A Transfer represents a debit or credit operation that affects the wallet's balance.
/// </summary>
public class WalletTransaction : AppEntity
{
    public int WalletId { get; set; }
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Amount of the transaction in USD cents.
    /// </summary>
    public long Amount { get; set; }

    /// <summary>
    /// Indicating whether the transaction is a debit.
    /// Debit transactions reduce the account balance, while credit transactions increase it.
    /// </summary>
    public bool IsDebit { get; set; }

    /// <summary>
    /// Account balance after this transaction
    /// </summary>
    public long BalanceSnapshot { get; set; }

    public string Description { get; set; }

    public Wallet Wallet { get; set; }

    public WalletTransaction()
    {
    }

    public WalletTransaction(int walletId, long amount, bool isDebit, long balanceSnapshot, string description)
    {
        WalletId = walletId;
        Amount = amount;
        IsDebit = isDebit;
        BalanceSnapshot = balanceSnapshot;
        Description = description;
    }
}
