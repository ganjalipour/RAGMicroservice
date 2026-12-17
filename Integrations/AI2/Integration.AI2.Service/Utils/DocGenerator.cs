using VatanAI.Integration.AI2.Service.Models;
namespace VatanAI.Integration.AI2.Service.Utils;

public static class DocGenerator
{
    public static string BusinessDataItemUpdatedGenerateDoc(SourceID type, string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        return type switch
        {
            SourceID.About => $$"""
                         درباره کسب و کار : {{value}}
                        """,
            SourceID.Products => $$"""
                         کالا و محصولات : {{value}}
                        """,
            SourceID.Services => $$"""
                         خدمات و سرویس ها : {{value}}
                        """,
            SourceID.TermsAndConditions => $$"""
                         قوانین و مقررات : {{value}}
                        """,
            SourceID.PrivacyPolicy => $$"""
                         قوانین حریم شخصی : {{value}}
                        """,
            SourceID.DeliveryPolicy => $$"""
                         قوانین ارسال کالا : {{value}}
                        """,
            SourceID.CancellationPolicy => $$"""
                         قوانین لغو سفارش : {{value}}
                        """,
            _ => $"اطلاعات کسب و کار : {value}"
        };
    }
    public static string BusinessLocationUpdatedGenerateDoc(string address)
    {
        if (string.IsNullOrWhiteSpace(address)) return string.Empty;
        string doc = $$""" آدرس : {{address ?? string.Empty}} """;
        return doc;
    }
    public static string BusinessLocationCoordinatesUpdatedGenerateDoc(double latitude, double Longitude)
    {
        string doc = $$"""
           لوکیشن و مختصات جغرافیایی موقعیت مکانی : ({{latitude}} , {{Longitude}})
        """;
        return doc;
    }


    public static string BusinessSocialNetworksUpdatedGenerateDoc(SocialNetworksModel socialNetworksModel)
    {
        var parts = new List<string>();

        if (!string.IsNullOrWhiteSpace(socialNetworksModel.BaleChannel))
            parts.Add($"bale channel کانال بله: {socialNetworksModel.BaleChannel}");

        if (!string.IsNullOrWhiteSpace(socialNetworksModel.BaleSupport))
            parts.Add($"bale support پشتیبانی پشتیبان انسان: {socialNetworksModel.BaleSupport}");

        if (!string.IsNullOrWhiteSpace(socialNetworksModel.TelegramChannel))
            parts.Add($"telegram channel کانال تلگرام: {socialNetworksModel.TelegramChannel}");

        if (!string.IsNullOrWhiteSpace(socialNetworksModel.TelegramSupport))
            parts.Add($"telegram support پشتیبانی تلگرام: {socialNetworksModel.TelegramSupport}");

        if (!string.IsNullOrWhiteSpace(socialNetworksModel.Instagram))
            parts.Add($"instagram اینستاگرام: {socialNetworksModel.Instagram}");

        if (!string.IsNullOrWhiteSpace(socialNetworksModel.X))
            parts.Add($"x twitter توییتر: {socialNetworksModel.X}");

        if (!string.IsNullOrWhiteSpace(socialNetworksModel.YouTube))
            parts.Add($"youtube یوتیوب: {socialNetworksModel.YouTube}");

        if (!string.IsNullOrWhiteSpace(socialNetworksModel.LinkedIn))
            parts.Add($"linkedin لینکدین: {socialNetworksModel.LinkedIn}");

        return string.Join("\n", parts);

    }

    public static string BusinessSetupCompletedGenerateDoc(string bizName, string bizHeadLine)
    {
        return $$"""
          نام کسب و کار : {{bizName ?? string.Empty}}
          عنوان اصلی کسب و کار : {{bizHeadLine ?? string.Empty}} 
        """;

    }

    public static string BusinessContactsUpdatedGenerateDoc(string mobileNumber, string primaryPhone, string secondPhone, string email, string webSite)
    {
        return $$"""
          موبایل تماس و ارتباط با پشتیبانی : {{mobileNumber ?? string.Empty}}
          تلفن تماس : {{primaryPhone ?? string.Empty}} , {{secondPhone ?? string.Empty}} 
          ایمیل : {{email ?? string.Empty}}
          وب سایت : {{webSite ?? string.Empty}}
        """;
    }
    public static string GetPrompt(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        return extension switch
        {
            ".xlsx" or ".xls" or ".csv" => """
            You are extracting product information for a semantic search engine.
            Each spreadsheet row represents exactly one product.

            For every row:
            Create one independent section.

            The section must begin with:
            # Product

            Then include every non-empty column as:
            Column Name: Value

            If a description exists, keep it exactly.
            Do not merge rows.
            Do not summarize.
            Do not infer values.

            Repeat this for every worksheet.

            Separate products using:
            ==================================================
            """,

            ".pdf" or ".docx" or ".doc" => """
            Extract all textual content from this document.

            Rules:
            - Preserve the original reading order.
            - Preserve headings if they exist.
            - Preserve tables as Markdown tables whenever possible.
            - Do not summarize.
            - Do not rewrite.
            - Do not infer missing information.
            - Ignore headers, footers and page numbers if they are repetitive.
            - Return only the extracted content in Markdown.
            """,

            _ => """
            Extract all text from this file.
            Preserve the original structure.
            Return the content as Markdown.
            Do not summarize.
            """
        };
    }

}
