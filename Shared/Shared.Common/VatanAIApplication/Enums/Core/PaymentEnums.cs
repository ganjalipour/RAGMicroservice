// Payment domain enums
namespace VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

public enum InvoiceType
{
    PurchaseSubscription = 1,
}

/// <summary>
/// وضعیت پرداخت
/// </summary>
public enum OnlinePaymentStatus
{
    Pending = 1,
    Succeeded = 2,
    Failed = 3
}

/// <summary>
/// The purpose of a payment
/// </summary>
public enum PaymentPurpose
{
    /// <summary>
    /// Purchasing a subscription
    /// </summary>
    PurchaseSubscription = 1,

    /// <summary>
    /// Charge wallet without purchasing anything
    /// </summary>
    ChargeWallet = 2,
}

