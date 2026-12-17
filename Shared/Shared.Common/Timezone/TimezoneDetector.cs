using PhoneNumbers;

namespace VatanAI.Shared.Common.Timezone;

/// <summary>
/// Detects timezone from various sources (phone number, country code, etc.)
/// Used across all channels: Voice, Telegram, WhatsApp, Web Chat.
/// </summary>
public static class TimezoneDetector
{
    private static readonly PhoneNumberUtil PhoneUtil = PhoneNumberUtil.GetInstance();

    /// <summary>
    /// Country code to primary timezone mapping.
    /// Uses the most common timezone for each country.
    /// For countries with multiple zones, uses the capital/most populous city's timezone.
    /// </summary>
    private static readonly Dictionary<string, string> CountryToTimezone = new(StringComparer.OrdinalIgnoreCase)
    {
        // North America
        ["US"] = "America/New_York",      // Default to Eastern, can be refined by area code
        ["CA"] = "America/Toronto",        // Default to Eastern Canada
        ["MX"] = "America/Mexico_City",

        // Europe
        ["AT"] = "Europe/Vienna",
        ["DE"] = "Europe/Berlin",
        ["FR"] = "Europe/Paris",
        ["GB"] = "Europe/London",
        ["UK"] = "Europe/London",
        ["ES"] = "Europe/Madrid",
        ["IT"] = "Europe/Rome",
        ["NL"] = "Europe/Amsterdam",
        ["BE"] = "Europe/Brussels",
        ["CH"] = "Europe/Zurich",
        ["PL"] = "Europe/Warsaw",
        ["CZ"] = "Europe/Prague",
        ["SE"] = "Europe/Stockholm",
        ["NO"] = "Europe/Oslo",
        ["DK"] = "Europe/Copenhagen",
        ["FI"] = "Europe/Helsinki",
        ["PT"] = "Europe/Lisbon",
        ["IE"] = "Europe/Dublin",
        ["GR"] = "Europe/Athens",
        ["RO"] = "Europe/Bucharest",
        ["HU"] = "Europe/Budapest",
        ["UA"] = "Europe/Kiev",
        ["RU"] = "Europe/Moscow",

        // Middle East
        ["IL"] = "Asia/Jerusalem",
        ["AE"] = "Asia/Dubai",
        ["SA"] = "Asia/Riyadh",
        ["TR"] = "Europe/Istanbul",
        ["IR"] = "Asia/Tehran",

        // Asia Pacific
        ["JP"] = "Asia/Tokyo",
        ["CN"] = "Asia/Shanghai",
        ["HK"] = "Asia/Hong_Kong",
        ["SG"] = "Asia/Singapore",
        ["KR"] = "Asia/Seoul",
        ["IN"] = "Asia/Kolkata",
        ["TH"] = "Asia/Bangkok",
        ["VN"] = "Asia/Ho_Chi_Minh",
        ["MY"] = "Asia/Kuala_Lumpur",
        ["ID"] = "Asia/Jakarta",
        ["PH"] = "Asia/Manila",
        ["AU"] = "Australia/Sydney",
        ["NZ"] = "Pacific/Auckland",

        // South America
        ["BR"] = "America/Sao_Paulo",
        ["AR"] = "America/Buenos_Aires",
        ["CL"] = "America/Santiago",
        ["CO"] = "America/Bogota",
        ["PE"] = "America/Lima",

        // Africa
        ["ZA"] = "Africa/Johannesburg",
        ["EG"] = "Africa/Cairo",
        ["NG"] = "Africa/Lagos",
        ["KE"] = "Africa/Nairobi"
    };

    /// <summary>
    /// US area code to timezone mapping for more accurate US timezone detection.
    /// Maps common area codes to their respective timezones.
    /// </summary>
    private static readonly Dictionary<string, string> UsAreaCodeToTimezone = new()
    {
        // Eastern Time (ET)
        ["201"] = "America/New_York",
        ["202"] = "America/New_York",
        ["203"] = "America/New_York",
        ["212"] = "America/New_York",
        ["215"] = "America/New_York",
        ["216"] = "America/New_York",
        ["301"] = "America/New_York",
        ["302"] = "America/New_York",
        ["305"] = "America/New_York",
        ["312"] = "America/Chicago",  // Chicago is Central
        ["313"] = "America/Detroit",
        ["404"] = "America/New_York",
        ["407"] = "America/New_York",
        ["410"] = "America/New_York",
        ["412"] = "America/New_York",
        ["413"] = "America/New_York",
        ["414"] = "America/Chicago",
        ["415"] = "America/Los_Angeles", // San Francisco
        ["416"] = "America/Toronto",
        ["470"] = "America/New_York", // Atlanta
        ["503"] = "America/Los_Angeles", // Portland
        ["504"] = "America/Chicago",  // New Orleans
        ["508"] = "America/New_York", // Massachusetts
        ["510"] = "America/Los_Angeles", // Oakland
        ["512"] = "America/Chicago",  // Austin
        ["513"] = "America/New_York", // Cincinnati
        ["516"] = "America/New_York", // Long Island
        ["518"] = "America/New_York", // Albany
        ["602"] = "America/Phoenix",  // Arizona (no DST)
        ["603"] = "America/New_York", // New Hampshire
        ["604"] = "America/Vancouver",
        ["617"] = "America/New_York", // Boston
        ["619"] = "America/Los_Angeles", // San Diego
        ["626"] = "America/Los_Angeles", // Pasadena
        ["646"] = "America/New_York", // Manhattan
        ["650"] = "America/Los_Angeles", // San Mateo
        ["678"] = "America/New_York", // Atlanta
        ["702"] = "America/Los_Angeles", // Las Vegas
        ["703"] = "America/New_York", // Northern Virginia
        ["704"] = "America/New_York", // Charlotte
        ["713"] = "America/Chicago",  // Houston
        ["714"] = "America/Los_Angeles", // Orange County
        ["718"] = "America/New_York", // NYC
        ["720"] = "America/Denver",   // Colorado
        ["727"] = "America/New_York", // Tampa
        ["732"] = "America/New_York", // New Jersey
        ["773"] = "America/Chicago",  // Chicago
        ["786"] = "America/New_York", // Miami
        ["801"] = "America/Denver",   // Utah
        ["802"] = "America/New_York", // Vermont
        ["803"] = "America/New_York", // South Carolina
        ["804"] = "America/New_York", // Richmond
        ["805"] = "America/Los_Angeles", // Santa Barbara
        ["808"] = "Pacific/Honolulu", // Hawaii
        ["813"] = "America/New_York", // Tampa
        ["818"] = "America/Los_Angeles", // LA
        ["832"] = "America/Chicago",  // Houston
        ["845"] = "America/New_York", // Hudson Valley
        ["847"] = "America/Chicago",  // Chicago suburbs
        ["858"] = "America/Los_Angeles", // San Diego
        ["860"] = "America/New_York", // Connecticut
        ["901"] = "America/Chicago",  // Memphis
        ["904"] = "America/New_York", // Jacksonville
        ["908"] = "America/New_York", // New Jersey
        ["909"] = "America/Los_Angeles", // Inland Empire
        ["910"] = "America/New_York", // Fayetteville NC
        ["914"] = "America/New_York", // Westchester
        ["916"] = "America/Los_Angeles", // Sacramento
        ["917"] = "America/New_York", // NYC
        ["919"] = "America/New_York", // Raleigh
        ["925"] = "America/Los_Angeles", // East Bay
        ["929"] = "America/New_York", // NYC
        ["949"] = "America/Los_Angeles", // Orange County
        ["954"] = "America/New_York", // Fort Lauderdale
        ["971"] = "America/Los_Angeles", // Portland
        ["972"] = "America/Chicago",  // Dallas
    };

    /// <summary>
    /// Detects timezone from a phone number.
    /// Returns null if detection fails.
    /// </summary>
    /// <param name="phoneNumber">Phone number in E.164 or national format</param>
    /// <param name="defaultRegion">Default region code if number doesn't have country code (e.g., "US")</param>
    /// <returns>IANA timezone identifier or null</returns>
    public static string? DetectFromPhoneNumber(string? phoneNumber, string defaultRegion = "US")
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return null;

        try
        {
            // Clean the phone number
            var cleaned = phoneNumber.Trim();
            if (cleaned.StartsWith("00"))
                cleaned = "+" + cleaned[2..];

            // Parse the phone number
            var parsedNumber = PhoneUtil.Parse(cleaned, defaultRegion);

            if (!PhoneUtil.IsValidNumber(parsedNumber))
                return null;

            // Get the country code
            var countryCode = PhoneUtil.GetRegionCodeForNumber(parsedNumber);

            if (string.IsNullOrEmpty(countryCode))
                return null;

            // For US numbers, try to get more specific timezone from area code
            if (countryCode == "US" || countryCode == "CA")
            {
                var nationalNumber = parsedNumber.NationalNumber.ToString();
                if (nationalNumber.Length >= 3)
                {
                    var areaCode = nationalNumber[..3];
                    if (UsAreaCodeToTimezone.TryGetValue(areaCode, out var usTimezone))
                    {
                        return usTimezone;
                    }
                }
            }

            // Fall back to country-level timezone
            if (CountryToTimezone.TryGetValue(countryCode, out var timezone))
            {
                return timezone;
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Detects timezone from a country code (ISO 3166-1 alpha-2).
    /// </summary>
    /// <param name="countryCode">Two-letter country code (e.g., "US", "DE")</param>
    /// <returns>IANA timezone identifier or null</returns>
    public static string? DetectFromCountryCode(string? countryCode)
    {
        if (string.IsNullOrWhiteSpace(countryCode))
            return null;

        return CountryToTimezone.TryGetValue(countryCode.Trim().ToUpperInvariant(), out var timezone)
            ? timezone
            : null;
    }

    /// <summary>
    /// Detects timezone from various metadata sources.
    /// Tries multiple detection methods in order of reliability.
    /// </summary>
    /// <param name="phoneNumber">Customer's phone number</param>
    /// <param name="countryCode">Explicit country code if known</param>
    /// <param name="ipAddress">IP address for geolocation (not implemented yet)</param>
    /// <returns>Detected timezone result</returns>
    public static TimezoneDetectionResult Detect(
        string? phoneNumber = null,
        string? countryCode = null,
        string? ipAddress = null)
    {
        // Try phone number first (most reliable for voice/SMS)
        if (!string.IsNullOrWhiteSpace(phoneNumber))
        {
            var phoneTimezone = DetectFromPhoneNumber(phoneNumber);
            if (phoneTimezone != null)
            {
                return new TimezoneDetectionResult
                {
                    Timezone = phoneTimezone,
                    Source = TimezoneSource.PhoneNumber,
                    Confidence = TimezoneConfidence.High
                };
            }
        }

        // Try country code
        if (!string.IsNullOrWhiteSpace(countryCode))
        {
            var countryTimezone = DetectFromCountryCode(countryCode);
            if (countryTimezone != null)
            {
                return new TimezoneDetectionResult
                {
                    Timezone = countryTimezone,
                    Source = TimezoneSource.CountryCode,
                    Confidence = TimezoneConfidence.Medium
                };
            }
        }

        // IP geolocation would go here (future enhancement)
        // For now, return unknown
        return new TimezoneDetectionResult
        {
            Timezone = null,
            Source = TimezoneSource.Unknown,
            Confidence = TimezoneConfidence.None
        };
    }

    /// <summary>
    /// Validates if a timezone identifier is valid.
    /// </summary>
    public static bool IsValidTimezone(string? timezone)
    {
        if (string.IsNullOrWhiteSpace(timezone))
            return false;

        try
        {
            TimeZoneInfo.FindSystemTimeZoneById(timezone);
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Gets TimeZoneInfo for a timezone identifier, with fallback.
    /// </summary>
    public static TimeZoneInfo GetTimeZoneInfo(string? timezone, string fallback = "UTC")
    {
        if (!string.IsNullOrWhiteSpace(timezone))
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(timezone);
            }
            catch { }
        }

        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(fallback);
        }
        catch
        {
            return TimeZoneInfo.Utc;
        }
    }
}

/// <summary>
/// Result of timezone detection.
/// </summary>
public record TimezoneDetectionResult
{
    /// <summary>
    /// Detected IANA timezone identifier (e.g., "America/New_York").
    /// Null if detection failed.
    /// </summary>
    public string? Timezone { get; init; }

    /// <summary>
    /// Source of the timezone detection.
    /// </summary>
    public TimezoneSource Source { get; init; }

    /// <summary>
    /// Confidence level of the detection.
    /// </summary>
    public TimezoneConfidence Confidence { get; init; }

    /// <summary>
    /// Whether a timezone was successfully detected.
    /// </summary>
    public bool IsDetected => !string.IsNullOrEmpty(Timezone);
}

/// <summary>
/// Source of timezone detection.
/// </summary>
public enum TimezoneSource
{
    Unknown,
    PhoneNumber,
    CountryCode,
    IpAddress,
    UserProvided,
    Stored
}

/// <summary>
/// Confidence level of timezone detection.
/// </summary>
public enum TimezoneConfidence
{
    None,
    Low,
    Medium,
    High
}
