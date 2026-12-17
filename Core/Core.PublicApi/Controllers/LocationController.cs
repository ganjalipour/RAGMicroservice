using VatanAI.Shared.Common.VatanAIApplication.Mvc;

namespace VatanAI.Core.PublicApi.Controllers;

[ApiController]
[AllowAnonymous]
[Route("core/location")]
public class LocationController(CityService cityService, CountryService countryService) : AppControllerBase
{
    [HttpGet("countries")]
    public async Task<DataResult<CountryShortDto>> ReadCountries([FromQuery] DataRequest request)
    {
        request.Sort = new DataRequestSort("Name");
        var result = await countryService.ReadPageAsync(request);
        return Mapper.MapDataResult<Country, CountryShortDto>(result);
    }

    [HttpGet("cities")]
    public async Task<DataResult<CityShortDto>> ReadCities([FromQuery] DataRequest request)
    {
        request.Sort = new DataRequestSort("Name");
        var result = await cityService.ReadPageAsync(request, qm => qm.Include(x => x.Country));
        return Mapper.MapDataResult<City, CityShortDto>(result);
    }
}