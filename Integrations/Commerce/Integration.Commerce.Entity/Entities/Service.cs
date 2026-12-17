using VatanAI.Shared.Common.VatanAIApplication.Enums.Integrations;

namespace VatanAI.Integrations.Commerce.Entity.Entities;

/// <summary>
/// Service - Represents a service offered by a business.
/// Can be bookable (appointments) or non-bookable (catalog only).
/// </summary>
public class Service : AppEntity
{
    /// <summary>
    /// Business ID (references Core.Business)
    /// </summary>
    public int BusinessId { get; set; }

    /// <summary>
    /// Service name (e.g., "Haircut", "Consultation", "Massage")
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the service
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Price of the service (optional - null for "call for price")
    /// </summary>
    public decimal? Price { get; set; }

    /// <summary>
    /// Currency code (e.g., "USD", "EUR"). If null, uses Business.DefaultCurrency
    /// </summary>
    public string? Currency { get; set; }

    /// <summary>
    /// Price type (Fixed, From, Free)
    /// </summary>
    public ServicePriceType PriceType { get; set; }

    /// <summary>
    /// Duration of the service in minutes
    /// </summary>
    public int DurationMinutes { get; set; }

    /// <summary>
    /// Service category ID (optional)
    /// </summary>
    public int? ServiceCategoryId { get; set; }

    /// <summary>
    /// Display order for listing services
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// Whether this service is currently active/visible
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Whether this service can be booked for appointments.
    /// If false, it's a catalog-only service (for display/pricing purposes).
    /// </summary>
    public bool IsBookable { get; set; } = true;

    /// <summary>
    /// When this service was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public ServiceCategory? ServiceCategory { get; set; }
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<TimeSlot> TimeSlots { get; set; } = new List<TimeSlot>();

    public Service()
    {
    }

    public Service(int businessId, string name, int durationMinutes) : this()
    {
        CreatedAt = DateTime.UtcNow;
        BusinessId = businessId;
        Name = name;
        DurationMinutes = durationMinutes;
    }
}