namespace VatanAI.Core.Service.Models;


public class CreatePaymentResultModel
{
    /// <summary>
    /// Internal payment
    /// </summary>
    public Payment OnlinePayment { get; set; }

    public string RedirectUrl { get; set; }

    public CreatePaymentResultModel(Payment onlinePayment, string redirectUrl)
    {
        OnlinePayment = onlinePayment;
        RedirectUrl = redirectUrl;
    }
}
