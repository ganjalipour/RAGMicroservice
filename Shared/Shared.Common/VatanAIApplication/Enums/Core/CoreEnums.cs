// Core domain enums
namespace VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

public enum RoleCode
{
    SystemAdministrator = 1,
    SystemReporter = 2
}

public enum BusinessMemberRole
{
    Owner = 1,
    Employee = 2
}

public enum IntegrationKey
{
    AI = 1,
    Commerce = 2,
    Booking = 3,
    Crm = 4,
    ImageGallery = 5,
    Call = 6,
    Sms = 7,
    Email = 8,
    Telegram = 9,
    WhatsApp = 10,
    Instagram = 11,
    GoogleCalendar = 12,
}

public enum ConfigurationKey
{
    // Zerobrain Keys: 0 => 10000
    UsdIrtRate = 0,
    StoreGiftCredit = 1,
    TxRegistrationMinAmount = 2,

    // Business keys: 10001 => ..
    StoreWireguardInstallScript = 10001,
    StoreWireguardUninstallScript = 10002,

}

public enum BusinessDataItemType
{
    // About
    About = 100,

    // products and services
    Products = 200,
    Services = 201,

    // Business policies and rules
    TermsAndConditions = 301,
    PrivacyPolicy = 302,
    DeliveryPolicy = 303,

    /// <summary>
    /// سیاست لغو سفارش و برگشت پول
    /// </summary>
    CancellationPolicy = 304,
}


/// <summary>
/// Internet Payment Gateway
/// </summary>
public enum Ipg
{
    BaleMessenger = 1,
}

public enum PlanKey
{
    Free = 1,
    Eco = 2,
    Pro = 3,
    Enterprise = 4
}
