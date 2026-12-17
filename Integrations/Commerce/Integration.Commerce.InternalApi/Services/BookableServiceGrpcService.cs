using Grpc.Core;
using VatanAI.Integrations.Commerce.Service.Services;
using VatanAI.Shared.Grpc.Core;
using ServiceEntity = VatanAI.Integrations.Commerce.Entity.Entities.Service;

namespace VatanAI.Integrations.Commerce.InternalApi.Services;

/// <summary>
/// gRPC service for managing bookable services (service catalog)
/// </summary>
public class BookableServiceGrpcService(
    ServiceCatalogService services,
    ILogger<BookableServiceGrpcService> logger) : BookableServiceGrpc.BookableServiceGrpcBase
{
    public override async Task<GetServicesResponse> GetServices(GetServicesRequest request, ServerCallContext context)
    {
        var items = await services.GetBookableServicesAsync(
            request.BusinessId, request.ActiveOnly, context.CancellationToken);

        var response = new GetServicesResponse();
        response.Services.AddRange(items.Select(ToDto));
        return response;
    }

    public override async Task<BookableServiceDto> GetService(GetServiceRequest request, ServerCallContext context)
    {
        var service = await services.GetByIdAsync(request.Id, request.BusinessId, context.CancellationToken);
        return service == null ? new BookableServiceDto { Found = false } : ToDto(service);
    }

    public override async Task<BookableServiceDto> CreateService(CreateServiceRequest request, ServerCallContext context)
    {
        logger.LogDebug("Creating service '{Name}' for business {BusinessId}", request.Name, request.BusinessId);

        var service = await services.CreateAsync(
            request.BusinessId, request.Name, request.DurationMinutes,
            NullIfEmpty(request.Description),
            TryParseDecimal(request.Price),
            NullIfEmpty(request.Currency),
            request.SortOrder,
            isBookable: true, // Always create as bookable through this endpoint
            context.CancellationToken);

        return ToDto(service);
    }

    public override async Task<BookableServiceDto> UpdateService(UpdateServiceRequest request, ServerCallContext context)
    {
        var service = await services.UpdateAsync(
            request.Id, request.BusinessId,
            NullIfEmpty(request.Name), NullIfEmpty(request.Description),
            request.DurationMinutes > 0 ? request.DurationMinutes : null,
            TryParseDecimal(request.Price), NullIfEmpty(request.Currency),
            request.IsActive, null, // isBookable not exposed in this proto
            request.SortOrder > 0 ? request.SortOrder : null,
            context.CancellationToken)
            ?? throw new RpcException(new Status(StatusCode.NotFound, "Service not found"));

        return ToDto(service);
    }

    public override async Task<DeleteServiceResponse> DeleteService(DeleteServiceRequest request, ServerCallContext context)
    {
        var success = await services.DeleteAsync(request.Id, request.BusinessId, context.CancellationToken);
        return new DeleteServiceResponse
        {
            Success = success,
            Message = success ? "Service deactivated" : "Service not found"
        };
    }

    private static BookableServiceDto ToDto(ServiceEntity s) => new()
    {
        Id = s.Id,
        BusinessId = s.BusinessId,
        Name = s.Name,
        Description = s.Description ?? "",
        DurationMinutes = s.DurationMinutes,
        Price = s.Price?.ToString() ?? "",
        Currency = s.Currency ?? "",
        IsActive = s.IsActive,
        SortOrder = s.SortOrder,
        CreatedAt = s.CreatedAt.ToString("O"),
        Found = true
    };

    private static string? NullIfEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;
    private static decimal? TryParseDecimal(string? value) =>
        !string.IsNullOrEmpty(value) && decimal.TryParse(value, out var d) ? d : null;
}
