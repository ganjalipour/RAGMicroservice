
namespace VatanAI.Core.Service.Services;

[AutoRegister]
public class OnlinePaymentService(IServiceProvider serviceProvider) : CoreServiceBase<Payment>(serviceProvider)
{
    //public async Task<OnlinePayment> CreatePaymentAsync(
    // PaymentPurpose purpose, int payerId, int? businessId, long usdAmount, string trackingCode, string? securityToken = null, string? stripeSessionId = null,
    // PlanKey? planKey = null, int? subscriptionId = null)
    //{
    //    var payment = new OnlinePayment(Ipg.BaleMessenger, businessId, payerId, null)
    //    {
    //        //StripeSessionId = stripeSessionId,
    //        Amount = usdAmount,
    //        Currency = FiatCurrency.USD,
    //        TrackingCode = trackingCode,
    //        SecurityToken = securityToken,

    //        Purpose = purpose,
    //        PlanKey = planKey,
    //        SubscriptionId = subscriptionId
    //    };

    //    DbContext.OnlinePayments.Add(payment);
    //    await DbContext.SaveChangesAsync();
    //    return payment;
    //}

    //public async Task ConfirmPaymentAsync(string trackingCode, string stripePaymentIntentId)
    //{
    //    var payment = await DbContext.OnlinePayments
    //        .Include(x => x.Invoice)
    //        .SingleAsync(x => x.TrackingCode == trackingCode);

    //    switch (payment.Status)
    //    {
    //        case OnlinePaymentStatus.Pending:
    //            payment.Status = OnlinePaymentStatus.Paid;
    //            payment.Invoice?.IsPaid = true;
    //            //payment.StripePaymentIntentId = stripePaymentIntentId;
    //            await DbContext.SaveChangesAsync();

    //            var message = Mapper.Map<PaymentSucceededEvent>(payment);
    //            await PublishEndpoint.Publish(message);
    //            break;
    //        case OnlinePaymentStatus.Failed:
    //            throw new BusinessException(CommonExceptions.InvalidOperation);
    //        case OnlinePaymentStatus.Paid:
    //            return; // Do nothing
    //    }
    //}

    //public async Task FailPaymentAsync(string trackingCode)
    //{
    //    var payment = await DbContext.OnlinePayments
    //        .Include(x => x.Invoice)
    //        .SingleAsync(x => x.TrackingCode == trackingCode);

    //    switch (payment.Status)
    //    {
    //        case OnlinePaymentStatus.Pending:
    //            payment.Status = OnlinePaymentStatus.Failed;
    //            break;
    //        case OnlinePaymentStatus.Paid:
    //            throw new BusinessException("Invalid payment status");

    //        case OnlinePaymentStatus.Failed:
    //        // Do nothing
    //        default:
    //            break;
    //    }


    //    await DbContext.SaveChangesAsync();
    //}

    //public async Task<string> GetNextPaymentTrackingCodeAsync() 
    //{
    //    return (await DbContext.GetNextPaymentTrackingCodeAsync()).ToString();
    //}

    /// <summary>
    /// Process a payment and it's invoice if it has not already been processed.
    /// </summary>
    //public async Task ProcessPaymentAsync(int storeId, string paymentSecurityToken, int? customerId = null)
    //{
    //    var invoiceQuery = DbContext.Invoices
    //        .Include(x => x.Payments)
    //        .Include(x => x.Customer)
    //        .Include(x => x.Store!.Owner)
    //        .Include(x => x.Store!.PaymentMethod)
    //        .AsQueryable();

    //    if (customerId != null)
    //    {
    //        invoiceQuery = invoiceQuery.Where(x => x.CustomerId == customerId);
    //    }

    //    var invoice = await invoiceQuery.SingleAsync(x => x.StoreId == storeId && x.Payments.Any(p => p.SecurityToken == paymentSecurityToken));
    //    var payment = invoice.Payments.Single(x => x.SecurityToken == paymentSecurityToken);

    //    if (payment.Status == PaymentStatus.WaitForPayment || payment.Status == PaymentStatus.WaitingForBlockchainConfirmations)
    //    {
    //        var paymentProcessor = GetPaymentProcessor(invoice.Store, payment.IPG);
    //        await paymentProcessor.ProcessPaymentAsync(payment);

    //        invoice.SumupPayments();
    //        await DbContext.SaveChangesAsync();
    //        await PublishNotificationIfInvoiceIsPaid(invoice);
    //    }
    //}

    /// <summary>
    ///  Process all payments of an invoice, if they has not already been processed.
    /// </summary>
    //public async Task ProcessPaymentsAsync(int storeId, int invoiceId, int? customerId = null)
    //{
    //    var invoiceQuery = dbContext.Invoices
    //        .Include(x => x.OnlinePayments)
    //        .AsQueryable();

    //    if (customerId != null)
    //    {
    //        invoiceQuery = invoiceQuery.Where(x => x.CustomerId == customerId);
    //    }

    //    var invoice = await invoiceQuery.SingleAsync(x => x.StoreId == storeId && x.Id == invoiceId);
    //    if (invoice.PayStatus == InvoicePayStatus.Paid)
    //    {
    //        return;
    //    }

    //    foreach (var payment in invoice.Payments)
    //    {
    //        if (payment.Status == PaymentStatus.Pending || payment.Status == PaymentStatus.WaitingForBlockchainConfirmations)
    //        {
    //            try
    //            {
    //                var paymentProcessor = GetPaymentProcessor(invoice.Store!.PaymentMethod, payment.IPG);
    //                await paymentProcessor.ProcessPaymentAsync(invoice, payment);
    //            }
    //            catch (Exception ex)
    //            {
    //                Logger.LogException(ex, "Error while proccessing Payment with ID: {0}", payment.Id);
    //                return;
    //            }
    //        }
    //    }

    //    invoice.SumupPayments();
    //    await DbContext.SaveChangesAsync();
    //    await PublishNotificationIfInvoiceIsPaid(invoice);
    //}

}

