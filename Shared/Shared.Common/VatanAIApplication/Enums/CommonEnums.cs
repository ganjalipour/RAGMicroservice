// Common enums used globaly
namespace VatanAI.Shared.Common.VatanAIApplication.Enums;

public enum FiatCurrency
{
    USD = 1,
    EUR = 2,
    IRT = 100,
}

public enum Sexuality
{
    Male = 1,
    Female = 2,
    NonBinary = 3,
    PreferNotToSay = 4
}

/// <summary>
/// Specifies the types of objects that can be stored in the object-store (R2).
/// </summary>
public enum BusinessDocumentType
{
    BusinessProducts = 1,
    BusinessServices = 2,
    ProductsAndServices = 3,
    General = 4,
    PersonalResume = 5,
}

public enum ObjectContentType
{
    /// <summary>
    /// Any general file not falling into other categories. It can be a document, spreadsheet, presentation, etc.
    /// </summary>
    File = 1,

    Image = 2,
    Voice = 3,
    Video = 4,
    Pdf = 5,
}

public enum ObjectStoreBucket
{
    PublicBucket = 1,

    PrivateBucket = 2,
}