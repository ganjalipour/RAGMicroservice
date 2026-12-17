namespace VatanAI.Core.Entity.Entities;

/// <summary>
/// Business or User Wallet.
/// A wallet represents a digital account that holds funds for a business or user.
/// </summary>
public class Wallet : AppEntity
{
    public int BusinessId { get; set; }
    //public int? CustomerId { get; set; }

    /// <summary>
    /// Gets or sets the current account balance (IRR)
    /// </summary>
    public long Balance { get; set; }

    /// <summary>
    /// Blocked amount of the wallet
    /// </summary>
    public long Blocked { get; set; }

    #region Navigation Properties
    public List<WalletTransaction> WalletTransactions { get; set; } = new();

    public Business? Business { get; set; }
    #endregion

    public Wallet()
    {
    }

    /// <summary>
    /// Makes the wallet credit
    /// </summary>
    public void Credit(long amount, string message)
    {
        Balance += amount;

        WalletTransactions.Add(new WalletTransaction()
        {
            IsDebit = false,
            Amount = amount,
            BalanceSnapshot = -1,
            Description = message,
            CreatedAt = DateTime.UtcNow,
        });
    }

    /// <summary>
    /// Makes the wallet debit
    /// </summary>
    public void Debit(long amount, string message)
    {
        Balance -= amount;

        WalletTransactions.Add(new WalletTransaction()
        {
            IsDebit = true,
            Amount = amount,
            BalanceSnapshot = -1,
            Description = message,
            CreatedAt = DateTime.UtcNow,
        });
    }
}
