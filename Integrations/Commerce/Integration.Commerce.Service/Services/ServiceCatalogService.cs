using Microsoft.Extensions.Logging;

namespace VatanAI.Integrations.Commerce.Service.Services;

/// <summary>
/// Service for managing the service catalog (including bookable services)
/// </summary>
public class ServiceCatalogService(
    CommerceDbContext db,
    ILogger<ServiceCatalogService> logger)
{
    /// <summary>
    /// Get all services for a business
    /// </summary>
    public async Task<List<Entity.Entities.Service>> GetServicesAsync(
        int businessId, bool activeOnly = true, bool? bookableOnly = null,
        CancellationToken ct = default)
    {
        var query = db.Services.Where(s => s.BusinessId == businessId);

        if (activeOnly)
            query = query.Where(s => s.IsActive);

        if (bookableOnly.HasValue)
            query = query.Where(s => s.IsBookable == bookableOnly.Value);

        return await query.OrderBy(s => s.SortOrder).ThenBy(s => s.Name).ToListAsync(ct);
    }

    /// <summary>
    /// Get bookable services for a business
    /// </summary>
    public async Task<List<Entity.Entities.Service>> GetBookableServicesAsync(
        int businessId, bool activeOnly = true, CancellationToken ct = default)
    {
        return await GetServicesAsync(businessId, activeOnly, bookableOnly: true, ct);
    }

    /// <summary>
    /// Get service by ID
    /// </summary>
    public async Task<Entity.Entities.Service?> GetByIdAsync(
        int id, int businessId, CancellationToken ct = default)
        => await db.Services.FirstOrDefaultAsync(s => s.Id == id && s.BusinessId == businessId, ct);

    /// <summary>
    /// Create a new service
    /// </summary>
    public async Task<Entity.Entities.Service> CreateAsync(
        int businessId, string name, int durationMinutes,
        string? description = null, decimal? price = null, string? currency = null,
        int sortOrder = 0, bool isBookable = true, CancellationToken ct = default)
    {
        var service = new Entity.Entities.Service(businessId, name, durationMinutes)
        {
            Description = description,
            Price = price,
            Currency = currency,
            SortOrder = sortOrder,
            IsBookable = isBookable
        };

        db.Services.Add(service);
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Created service {ServiceId} '{Name}' for business {BusinessId}",
            service.Id, name, businessId);

        return service;
    }

    /// <summary>
    /// Update an existing service
    /// </summary>
    public async Task<Entity.Entities.Service?> UpdateAsync(
        int id, int businessId,
        string? name = null, string? description = null, int? durationMinutes = null,
        decimal? price = null, string? currency = null, bool? isActive = null,
        bool? isBookable = null, int? sortOrder = null, CancellationToken ct = default)
    {
        var service = await GetByIdAsync(id, businessId, ct);
        if (service == null) return null;

        if (name != null) service.Name = name;
        if (description != null) service.Description = description;
        if (durationMinutes.HasValue) service.DurationMinutes = durationMinutes.Value;
        if (price.HasValue) service.Price = price.Value;
        if (currency != null) service.Currency = currency;
        if (isActive.HasValue) service.IsActive = isActive.Value;
        if (isBookable.HasValue) service.IsBookable = isBookable.Value;
        if (sortOrder.HasValue) service.SortOrder = sortOrder.Value;

        await db.SaveChangesAsync(ct);
        return service;
    }

    /// <summary>
    /// Soft delete a service (set IsActive = false)
    /// </summary>
    public async Task<bool> DeleteAsync(int id, int businessId, CancellationToken ct = default)
    {
        var service = await GetByIdAsync(id, businessId, ct);
        if (service == null) return false;

        service.IsActive = false;
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Deactivated service {ServiceId} for business {BusinessId}", id, businessId);
        return true;
    }
}