namespace VatanAI.Integration.AI2.Entity.Entities;

/// <summary>
/// Stores AI-generated summaries of past conversations.
/// Used to provide long-term memory while managing token limits.
/// </summary>
public class Document : AppEntity
{
    public string Content { get; set; } = string.Empty;

    public Vector Embedding { get; set; } = default!;

    public string NormalizedContent { get; set; } = "";

    public SourceID Source { get; set; }
    public int BusinessId { get; set; }
    public string? ObjectKey { get; set; }

}

public enum SourceID
{
    NotSet = 0,
    Main = 1,
    Rule = 2,
    About = 3,
    Profile = 4,
    BusinessBasicInfo = 5,
    BusinessLocation = 6,
    BusinessLocationCoordinates = 7,
    AboutBusiness = 8,

    // products and services
    Products = 9,
    Services = 10,

    // Business policies and rules
    TermsAndConditions = 11,
    PrivacyPolicy = 12,
    DeliveryPolicy = 13,

    /// <summary>
    /// سیاست لغو سفارش و برگشت پول
    /// </summary>
    CancellationPolicy = 14,
    BusinessSocialNetworks = 15,
    BusinessContacts = 16,

    // fileTypes
    BusinessProducts = 17,
    BusinessServices = 18,
    ProductsAndServices = 19,
    General = 20,
    PersonalResume = 21,
}