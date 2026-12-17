using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.PublicApi.Dto;

public class BusinessDto
{
    public string? Name { get; set; }
    public string? Headline { get; set; }
    public CityShortDto? City { get; init; }
    public CountryShortDto? Country { get; init; }
    public BusinessScheduleDto Schedule { get; set; }
    //public SubscriptionDto Subscription { get; set; }
    public BusinessLocationDto Location { get; set; }
    public BusinessSocialNetworks SocialNetworks { get; set; }
    public BusinessContactsDto Contacts { get; set; }
}


public class BusinessLocationDto
{
    public bool HasPhysicalLocation { get; set; }
    public bool HasCoordinates { get; set; }
    public string? Address { get; set; }

}

public class BusinessContactsDto
{
    public string? PrimaryPhone { get; set; }
    public string? SecondaryPhone { get; set; }
    public string? MobileNumber { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
}

public class BusinessScheduleDto
{
    public bool ShowToCustomers { get; set; }

    public bool Saturday { get; set; }
    public bool Sunday { get; set; }
    public bool Monday { get; set; }
    public bool Tuesday { get; set; }
    public bool Wednesday { get; set; }
    public bool Thursday { get; set; }
    public bool Friday { get; set; }

    public TimeOnly? SaturdayFrom { get; set; }
    public TimeOnly? SaturdayTo { get; set; }

    public TimeOnly? SundayFrom { get; set; }
    public TimeOnly? SundayTo { get; set; }

    public TimeOnly? MondayFrom { get; set; }
    public TimeOnly? MondayTo { get; set; }

    public TimeOnly? TuesdayFrom { get; set; }
    public TimeOnly? TuesdayTo { get; set; }

    public TimeOnly? WednesdayFrom { get; set; }
    public TimeOnly? WednesdayTo { get; set; }

    public TimeOnly? ThursdayFrom { get; set; }
    public TimeOnly? ThursdayTo { get; set; }

    public TimeOnly? FridayFrom { get; set; }
    public TimeOnly? FridayTo { get; set; }

}


public class BusinessDataItemDto
{
    public BusinessDataItemType Type { get; set; }
    public string? Value { get; set; }

    public BusinessDataItemDto(BusinessDataItemType type, string? value)
    {
        Type = type;
        Value = value;
    }
}