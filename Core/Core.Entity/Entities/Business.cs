namespace VatanAI.Core.Entity.Entities;

using NetTopologySuite.Geometries;

/// <summary>
/// Business    
/// </summary>
public class Business : AppEntity
{
    public int? CategoryId { get; set; }
    //public int? CountryId { get; set; }
    //public int? CityId { get; set; }
    public string? Name { get; set; }
    public string? Headline { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public BusinessContacts Contacts { get; set; } = new();
    public BusinessSchedule Schedule { get; set; } = new();
    public BusinessSocialNetworks SocialNetworks { get; set; } = new();
    public BusinessLocation Location { get; set; } = new();

    #region Navigation Properties
    public Category? Category { get; set; }
    public Subscription Subscription { get; set; }
    public Wallet Wallet { get; set; }
    public List<BusinessDataItem> BusinessDataItems { get; set; } = new();
    public List<BusinessMember> BusinessMembers { get; set; } = new();
    public List<Document> Documents { get; set; } = new();
    public List<IntegrationInstance> IntegrationInstances { get; set; } = new();
    public List<Invoice> Invoices { get; set; } = new();
    //public Country? Country { get; set; }
    //public City? City { get; set; }
    #endregion

    public Business()
    {
    }

    public Business(BusinessMember owner, Subscription subscription, Wallet wallet) : this()
    {
        CreatedAt = DateTime.UtcNow;
        BusinessMembers.Add(owner);
        Schedule.SetDefaults();
        Subscription = subscription;
        Wallet = wallet;
    }
}


/// <summary>
/// Business contact information
/// </summary>
public class BusinessContacts
{
    public string? PrimaryPhone { get; set; }
    public string? SecondaryPhone { get; set; }
    public string? MobileNumber { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
}

/// <summary>
/// Business weekly schedule, working hours and days
/// (Owned property)
/// </summary>
public class BusinessSchedule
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


    public void SetDefaults()
    {
        ShowToCustomers = true;

        Monday = true;
        MondayFrom = new TimeOnly(8, 30);
        MondayTo = new TimeOnly(17, 0);
        Tuesday = true;
        TuesdayFrom = new TimeOnly(8, 30);
        TuesdayTo = new TimeOnly(17, 0);
        Wednesday = true;
        WednesdayFrom = new TimeOnly(8, 30);
        WednesdayTo = new TimeOnly(17, 0);
        Thursday = true;
        ThursdayFrom = new TimeOnly(8, 30);
        ThursdayTo = new TimeOnly(17, 0);
        Friday = true;
        FridayFrom = new TimeOnly(8, 30);
        FridayTo = new TimeOnly(17, 0);

        Saturday = false;
        Sunday = false;
    }
}

/// <summary>
/// BusinessSocialNetworks
/// </summary>
public class BusinessSocialNetworks
{

    public string? Instagram { get; set; }
    public string? YouTube { get; set; }
    public string? LinkedIn { get; set; }
    public string? X { get; set; }
    public string? TelegramSupport { get; set; }
    public string? TelegramChannel { get; set; }
    public string? WhatsAppChannel { get; set; }
    public string? WhatsAppSupport { get; set; }
    public string? BaleChannel { get; set; }
    public string? BaleSupport { get; set; }
}

public class BusinessLocation
{
    public bool HasPhysicalLocation { get; set; }
    public string? Address { get; set; }
    public Point? Coordinates { get; set; }
}

