using Dot0.Common.Date;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;


namespace VatanAI.Integration.Bale.Common.Service;

[AutoRegister]
public class BaleInvoiceService
{
    public string CreatePayload(string trackingCode, PlanKey planKey, DateTime dateTime)
    {
        var payload = $"{trackingCode}#{planKey}#{dateTime.ToUnixTime()}";
        return payload;
    }

    public (string trackingCode, PlanKey planKey, DateTime dateTime) DecodePayload(string invoicePayload)
    {
        var parts = invoicePayload.Split('#');

        var trackingCode = parts[0];
        var planKey = Enum.Parse<PlanKey>(parts[1]);
        var unixTime = long.Parse(parts[2]);
        var dateTime = DateTimeOffset.FromUnixTimeMilliseconds(unixTime).UtcDateTime;

        return (trackingCode, planKey, dateTime);
    }
}
