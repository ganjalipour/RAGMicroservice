namespace VatanAI.Shared.Common.Timezone;

/// <summary>
/// Converts times between business and customer timezones.
/// Provides formatted strings showing times in both zones for clarity.
/// </summary>
public static class TimezoneConverter
{
    /// <summary>
    /// Converts a UTC time to both business and customer local times.
    /// </summary>
    public static DualTimezoneResult ConvertFromUtc(
        DateTime utcTime,
        string businessTimezone,
        string? customerTimezone)
    {
        var utc = DateTime.SpecifyKind(utcTime, DateTimeKind.Utc);
        var businessTz = TimezoneDetector.GetTimeZoneInfo(businessTimezone);
        var customerTz = !string.IsNullOrEmpty(customerTimezone)
            ? TimezoneDetector.GetTimeZoneInfo(customerTimezone)
            : null;

        var businessLocal = TimeZoneInfo.ConvertTimeFromUtc(utc, businessTz);
        var customerLocal = customerTz != null
            ? TimeZoneInfo.ConvertTimeFromUtc(utc, customerTz)
            : (DateTime?)null;

        return new DualTimezoneResult
        {
            UtcTime = utc,
            BusinessLocalTime = businessLocal,
            BusinessTimezone = businessTimezone,
            CustomerLocalTime = customerLocal,
            CustomerTimezone = customerTimezone,
            OffsetHours = customerTz != null
                ? (businessTz.GetUtcOffset(utc) - customerTz.GetUtcOffset(utc)).TotalHours
                : 0
        };
    }

    /// <summary>
    /// Converts a business local time to UTC and optionally to customer local time.
    /// </summary>
    public static DualTimezoneResult ConvertFromBusinessLocal(
        DateTime businessLocalTime,
        string businessTimezone,
        string? customerTimezone)
    {
        var businessTz = TimezoneDetector.GetTimeZoneInfo(businessTimezone);
        var utc = TimeZoneInfo.ConvertTimeToUtc(businessLocalTime, businessTz);

        return ConvertFromUtc(utc, businessTimezone, customerTimezone);
    }

    /// <summary>
    /// Converts a customer local time to UTC and business local time.
    /// Use this when customer says "book me for 10am" in their timezone.
    /// </summary>
    public static DualTimezoneResult ConvertFromCustomerLocal(
        DateTime customerLocalTime,
        string businessTimezone,
        string customerTimezone)
    {
        var customerTz = TimezoneDetector.GetTimeZoneInfo(customerTimezone);
        var utc = TimeZoneInfo.ConvertTimeToUtc(customerLocalTime, customerTz);

        return ConvertFromUtc(utc, businessTimezone, customerTimezone);
    }

    /// <summary>
    /// Formats a time slot showing both business and customer times.
    /// Example: "10:00 AM Vienna time (4:00 AM your time)"
    /// </summary>
    public static string FormatDualTime(
        DateTime utcTime,
        string businessTimezone,
        string? customerTimezone,
        bool includeDate = false)
    {
        var result = ConvertFromUtc(utcTime, businessTimezone, customerTimezone);
        return result.FormatDual(includeDate);
    }

    /// <summary>
    /// Formats a list of available time slots with dual timezone display.
    /// </summary>
    public static List<FormattedTimeSlot> FormatTimeSlots(
        IEnumerable<DateTime> utcSlots,
        string businessTimezone,
        string? customerTimezone)
    {
        return utcSlots.Select(slot =>
        {
            var result = ConvertFromUtc(slot, businessTimezone, customerTimezone);
            return new FormattedTimeSlot
            {
                UtcTime = slot,
                BusinessLocalTime = result.BusinessLocalTime,
                CustomerLocalTime = result.CustomerLocalTime,
                DisplayText = result.FormatDual(false),
                BusinessTimeOnly = result.BusinessLocalTime.ToString("h:mm tt"),
                CustomerTimeOnly = result.CustomerLocalTime?.ToString("h:mm tt")
            };
        }).ToList();
    }

    /// <summary>
    /// Gets the timezone abbreviation for display (e.g., "EST", "CET").
    /// </summary>
    public static string GetTimezoneAbbreviation(string timezone, DateTime? forDate = null)
    {
        var tz = TimezoneDetector.GetTimeZoneInfo(timezone);
        var date = forDate ?? DateTime.UtcNow;

        // Check if daylight saving time is in effect
        var isDst = tz.IsDaylightSavingTime(date);

        // Common abbreviations
        return timezone switch
        {
            "America/New_York" => isDst ? "EDT" : "EST",
            "America/Chicago" => isDst ? "CDT" : "CST",
            "America/Denver" => isDst ? "MDT" : "MST",
            "America/Los_Angeles" => isDst ? "PDT" : "PST",
            "America/Phoenix" => "MST", // Arizona doesn't observe DST
            "Pacific/Honolulu" => "HST",
            "Europe/London" => isDst ? "BST" : "GMT",
            "Europe/Vienna" or "Europe/Berlin" or "Europe/Paris" => isDst ? "CEST" : "CET",
            "Europe/Moscow" => "MSK",
            "Asia/Tokyo" => "JST",
            "Asia/Shanghai" or "Asia/Hong_Kong" => "CST",
            "Asia/Singapore" => "SGT",
            "Asia/Dubai" => "GST",
            "Australia/Sydney" => isDst ? "AEDT" : "AEST",
            _ => tz.IsDaylightSavingTime(date) ? tz.DaylightName : tz.StandardName
        };
    }

    /// <summary>
    /// Gets a friendly name for the timezone for display.
    /// </summary>
    public static string GetFriendlyTimezoneName(string timezone)
    {
        return timezone switch
        {
            "America/New_York" => "Eastern Time",
            "America/Chicago" => "Central Time",
            "America/Denver" => "Mountain Time",
            "America/Los_Angeles" => "Pacific Time",
            "America/Phoenix" => "Arizona Time",
            "Pacific/Honolulu" => "Hawaii Time",
            "Europe/London" => "London Time",
            "Europe/Vienna" => "Vienna Time",
            "Europe/Berlin" => "Berlin Time",
            "Europe/Paris" => "Paris Time",
            "Europe/Moscow" => "Moscow Time",
            "Asia/Tokyo" => "Tokyo Time",
            "Asia/Shanghai" => "China Standard Time",
            "Asia/Singapore" => "Singapore Time",
            "Asia/Dubai" => "Dubai Time",
            "Australia/Sydney" => "Sydney Time",
            _ => timezone.Split('/').LastOrDefault()?.Replace("_", " ") ?? timezone
        };
    }

    /// <summary>
    /// Calculates the offset between two timezones in hours.
    /// Positive means customer is ahead, negative means behind.
    /// </summary>
    public static double GetOffsetHours(string businessTimezone, string customerTimezone, DateTime? forDate = null)
    {
        var date = forDate ?? DateTime.UtcNow;
        var businessTz = TimezoneDetector.GetTimeZoneInfo(businessTimezone);
        var customerTz = TimezoneDetector.GetTimeZoneInfo(customerTimezone);

        var businessOffset = businessTz.GetUtcOffset(date);
        var customerOffset = customerTz.GetUtcOffset(date);

        return (businessOffset - customerOffset).TotalHours;
    }

    /// <summary>
    /// Determines if timezone clarification is needed based on the offset.
    /// Returns true if the timezones differ significantly (> 1 hour difference).
    /// </summary>
    public static bool NeedsTimezoneClarification(string? businessTimezone, string? customerTimezone)
    {
        if (string.IsNullOrEmpty(businessTimezone) || string.IsNullOrEmpty(customerTimezone))
            return false;

        if (businessTimezone == customerTimezone)
            return false;

        var offset = Math.Abs(GetOffsetHours(businessTimezone, customerTimezone));
        return offset > 1; // More than 1 hour difference warrants clarification
    }
}

/// <summary>
/// Result of converting a time to both business and customer timezones.
/// </summary>
public record DualTimezoneResult
{
    public DateTime UtcTime { get; init; }
    public DateTime BusinessLocalTime { get; init; }
    public string BusinessTimezone { get; init; } = "UTC";
    public DateTime? CustomerLocalTime { get; init; }
    public string? CustomerTimezone { get; init; }

    /// <summary>
    /// Hours difference (positive = customer is behind business time)
    /// </summary>
    public double OffsetHours { get; init; }

    /// <summary>
    /// Whether the customer and business are in different timezones.
    /// </summary>
    public bool HasDifferentTimezones =>
        !string.IsNullOrEmpty(CustomerTimezone) &&
        CustomerTimezone != BusinessTimezone;

    /// <summary>
    /// Formats the time showing both zones if different.
    /// </summary>
    public string FormatDual(bool includeDate = false)
    {
        var businessTimeStr = includeDate
            ? BusinessLocalTime.ToString("MMMM d 'at' h:mm tt")
            : BusinessLocalTime.ToString("h:mm tt");

        var businessTzAbbr = TimezoneConverter.GetTimezoneAbbreviation(BusinessTimezone, BusinessLocalTime);

        if (!HasDifferentTimezones || CustomerLocalTime == null)
        {
            return $"{businessTimeStr} ({businessTzAbbr})";
        }

        var customerTimeStr = includeDate
            ? CustomerLocalTime.Value.ToString("MMMM d 'at' h:mm tt")
            : CustomerLocalTime.Value.ToString("h:mm tt");

        var customerTzAbbr = TimezoneConverter.GetTimezoneAbbreviation(CustomerTimezone!, CustomerLocalTime.Value);

        return $"{businessTimeStr} {businessTzAbbr} ({customerTimeStr} your time/{customerTzAbbr})";
    }

    /// <summary>
    /// Formats for voice/spoken output.
    /// </summary>
    public string FormatForVoice(bool includeDate = false)
    {
        var businessTimeStr = includeDate
            ? BusinessLocalTime.ToString("MMMM d 'at' h:mm tt")
            : BusinessLocalTime.ToString("h:mm tt");

        if (!HasDifferentTimezones || CustomerLocalTime == null)
        {
            return businessTimeStr;
        }

        var customerTimeStr = includeDate
            ? CustomerLocalTime.Value.ToString("MMMM d 'at' h:mm tt")
            : CustomerLocalTime.Value.ToString("h:mm tt");

        var businessTzName = TimezoneConverter.GetFriendlyTimezoneName(BusinessTimezone);

        // Different date check (might be next day for large offsets)
        if (BusinessLocalTime.Date != CustomerLocalTime.Value.Date)
        {
            return $"{businessTimeStr} {businessTzName}, which is {customerTimeStr} on {CustomerLocalTime.Value:MMMM d} your time";
        }

        return $"{businessTimeStr} {businessTzName}, which is {customerTimeStr} your time";
    }
}

/// <summary>
/// A formatted time slot with dual timezone information.
/// </summary>
public record FormattedTimeSlot
{
    public DateTime UtcTime { get; init; }
    public DateTime BusinessLocalTime { get; init; }
    public DateTime? CustomerLocalTime { get; init; }
    public string DisplayText { get; init; } = string.Empty;
    public string BusinessTimeOnly { get; init; } = string.Empty;
    public string? CustomerTimeOnly { get; init; }
}
