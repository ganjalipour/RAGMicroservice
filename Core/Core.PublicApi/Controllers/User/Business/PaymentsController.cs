//using Dot0.Common.Random;
//using VatanAI.Core.Service.Services;
//using VatanAI.Payment.PublicApi.Dto;
//using VatanAI.Shared.Common.Enums.Payment;
//using VatanAI.Shared.Common.Mvc;
//using VatanAI.Shared.Grpc.Billing.Plan;
//namespace VatanAI.Payment.PublicApi.Controllers.User.Business;

//[ApiController]
//[Authorize]
//[Route("payment/user/business/payments")]
//public class PaymentsController : AppControllerBase
//{
//    private readonly OnlinePaymentService paymentService;
//    private readonly IWebHostEnvironment environment;
//    //private readonly string callbackHost;
//    private readonly string redirectHost;
//    PlanGrpcService.PlanGrpcServiceClient planGrpcClient;

//    public PaymentsController(OnlinePaymentService paymentService, IWebHostEnvironment environment, IConfiguration configuration, PlanGrpcService.PlanGrpcServiceClient planGrpcClient)
//    {
//        this.paymentService = paymentService;
//        this.environment = environment;
//        redirectHost = configuration["Ipg:RedirectHost"]!;
//        //callbackHost = configuration["Ipg:CallbackHost"]!;
//        this.planGrpcClient = planGrpcClient;
//    }

//    [HttpPost("")]
//    public async Task<object> CreatePaymentAsync(CreatePaymentDto dto)
//    {
//        var plan = await planGrpcClient.GetPlanAsync(new GetPlanRequest() { PlanKey = (int)dto.PlanKey });
//        var securityToken = RandomUtility.RandomString(16);
//        var trackingCode =  await paymentService.GetNextPaymentTrackingCodeAsync();

//        var stripeSession = await CreateStripePaymentAsync(plan.Price, trackingCode, securityToken);

//        var onlinePayment = await paymentService.CreatePaymentAsync(
//            purpose: PaymentPurpose.PurchaseSubscription,
//            planKey: dto.PlanKey,

//            payerId: UserIdentity.UserId, 
//            businessId: UserIdentity.BusinessId, 
//            usdAmount: plan.Price, 
//            trackingCode: trackingCode, 
//            securityToken: securityToken,
//            stripeSessionId: stripeSession.Id);

//        return new { ipgUrl = stripeSession.Url };
//    }

//    [NonAction]
//    private async Task<Session> CreateStripePaymentAsync(long usdAmount, string trackingCode, string securityToken)
//    {
//        var redirectUrl = $"{redirectHost}/user/business?pst={securityToken}";

//        var options = new SessionCreateOptions
//        {
//            LineItems = new List<SessionLineItemOptions>
//                {
//                  new SessionLineItemOptions
//                  {
//                    Quantity = 1,
//                    PriceData = new() {
//                        Currency = "USD",
//                        UnitAmount = usdAmount,
//                        ProductData = new SessionLineItemPriceDataProductDataOptions
//                        {
//                            Name = $"Payment #{trackingCode}",
//                        },
//                    },
//                  },
//                },
//            Metadata = new Dictionary<string, string>
//            {
//                { "trackingCode", trackingCode },
//                { "securityToken", securityToken },
//            },
//            Mode = "payment",
//            ClientReferenceId = trackingCode,
//            SuccessUrl = redirectUrl,
//            CancelUrl = redirectUrl,
//        };

//        var service = new SessionService();
//        return await service.CreateAsync(options);
//    }
//}
