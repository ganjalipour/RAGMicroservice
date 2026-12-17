using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.Service.Models;

public class BusinessSetupModel
{
    [Required]
    [Length(5, 40)]
    //@Matches(/^([a - z][a - z0 - 9]{ 3,24})$/i)
    public string Name { get; set; }

    [MaxLength(50)]
    public string? Headline { get; set; }
}

public class BusinessBasicInfoUpdateModel
{
    [Required]
    [Length(3, 50)]
    public string Name { get; set; }
    //public int? BusinessCategoryId { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(120)]
    public string? Headline { get; set; }

    //[MaxLength(50)]
    //public string? WebsiteUrl { get; set; }

    //[MaxLength(20)]
    //public string? PhoneNumber { get; set; }

    //[MaxLength(50)]
    //public string? Email { get; set; }
}



public class BusinessLocationUpdateModel
{
    public bool HasPhysicalLocation { get; set; }
    public string? Address { get; set; }
}

public class BusinessWorkingHoursUpdateModel
{
    public BusinessSchedule WorkingHours { get; set; }
}

public class BusinessContactsUpdateModel
{
    [MaxLength(30)]
    public string? PrimaryPhone { get; set; }

    [MaxLength(30)]
    public string? SecondaryPhone { get; set; }

    [MaxLength(30)]
    public string? MobileNumber { get; set; }

    [MaxLength(30)]
    public string? Email { get; set; }

    [MaxLength(30)]
    public string? Website { get; set; }
}

public class BusinessDataItemUpdateModel
{
    public BusinessDataItemType Type { get; set; }

    [MaxLength(4000)]
    public string? Value { get; set; }
}


public class BusinessSocialNetworksUpdateModel
{
    [MaxLength(50)]
    public string? Instagram { get; set; }

    [MaxLength(50)]
    public string? YouTube { get; set; }

    [MaxLength(50)]
    public string? LinkedIn { get; set; }

    [MaxLength(50)]
    public string? X { get; set; }

    [MaxLength(50)]
    public string? TelegramSupport { get; set; }

    [MaxLength(50)]
    public string? TelegramChannel { get; set; }

    [MaxLength(50)]
    public string? WhatsAppChannel { get; set; }

    [MaxLength(50)]
    public string? WhatsAppSupport { get; set; }

    [MaxLength(50)]
    public string? BaleChannel { get; set; }

    [MaxLength(50)]
    public string? BaleSupport { get; set; }
}

public class BusinessProfileUpdateModel
{
    public bool IsPublished { get; set; }
}

public class BusinessUpdateModelForAdmin
{
    public int Id { get; set; }

    [Required]
    [Length(4, 50)]
    public string Name { get; set; }

    [Required]
    [Length(4, 25)]
    public string Slug { get; set; }

    public int? CityId { get; set; }
    public int? CountryId { get; set; }

    public int? CategoryId { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(120)]
    public string? Headline { get; set; }

    [MaxLength(50)]
    public string? Website { get; set; }

    [MaxLength(20)]
    public string? PhoneNumber { get; set; }


    public bool HasPhysicalLocation { get; set; }

    public BusinessSchedule WorkingHours { get; set; }
}