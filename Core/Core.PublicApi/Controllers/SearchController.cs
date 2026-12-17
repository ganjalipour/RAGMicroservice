//using NetTopologySuite.Geometries;
//using VatanAI.Core.PublicApi.Common;
//using VatanAI.Core.PublicApi.Dto;
//namespace VatanAI.Core.PublicApi.Controllers;

//[Route("c/search")]
//[ApiController]
//[AllowAnonymous]
//public class SearchController(IServiceProvider serviceProvider) : AppControllerBase
//{
//    private readonly CoreDbContext _dbContext = serviceProvider.GetRequiredService<CoreDbContext>();

//    [HttpPost("businesses/location")]
//    public async Task<DataResult<BusinessSearchResultDto>> SearchBusinessesByLocation([FromBody] LocationSearchRequest request)
//    {
//        var query = _dbContext.Businesses
//            .Include(b => b.City)
//            .Include(b => b.Country)
//            //.Include(b => b.Services)
//            //.ThenInclude(s => s.ServiceCategory)
//            .AsQueryable();

//        // Filter by service category if specified (checking through services)
//        if (request.ServiceTypeId.HasValue)
//        {
//            query = query.Where(b => b.Services.Any(s => s.ServiceCategoryId == request.ServiceTypeId.Value));
//        }

//        // Filter by city if specified
//        if (request.CityId.HasValue)
//        {
//            query = query.Where(b => b.CityId == request.CityId.Value);
//        }
//        // Filter by country if specified (and no city selected)
//        else if (request.CountryId.HasValue)
//        {
//            query = query.Where(b => b.CountryId == request.CountryId.Value);
//        }

//        // Location-based filtering if coordinates provided
//        if (request.Latitude.HasValue && request.Longitude.HasValue)
//        {
//            var userPoint = new Point(request.Longitude.Value, request.Latitude.Value) { SRID = 4326 };

//            // Filter businesses to only those with locations
//            query = query.Where(b => b.Location != null);
//        }

//        // Apply sorting
//        query = request.SortBy switch
//        {
//            "distance" when request.Latitude.HasValue && request.Longitude.HasValue =>
//                query.Where(b => b.Location != null)
//                     .OrderBy(b => b.Location!.Distance(new Point(request.Longitude.Value, request.Latitude.Value) { SRID = 4326 })),
//            "newest" => query.OrderByDescending(b => b.CreateDate),
//            _ => query.OrderByDescending(b => b.CreateDate)
//        };

//        // Get all businesses from query first, then apply radius filtering
//        var allBusinesses = await query.ToListAsync();
//        var filteredBusinesses = new List<Business>();

//        if (request.Latitude.HasValue && request.Longitude.HasValue)
//        {
//            // Apply radius filtering using proper geographic distance
//            foreach (var business in allBusinesses)
//            {
//                if (business.Location != null)
//                {
//                    var distanceKm = CalculateHaversineDistance(
//                        request.Latitude.Value, request.Longitude.Value,
//                        business.Location.Y, business.Location.X);

//                    if (distanceKm <= request.RadiusKm)
//                    {
//                        filteredBusinesses.Add(business);
//                    }
//                }
//            }
//        }
//        else
//        {
//            filteredBusinesses = allBusinesses;
//        }

//        var totalCount = filteredBusinesses.Count;
//        var businesses = filteredBusinesses
//            .Skip((request.Page - 1) * request.PageSize)
//            .Take(request.PageSize)
//            .ToList();

//        var results = new List<BusinessSearchResultDto>();

//        foreach (var business in businesses)
//        {
//            var dto = CreateBusinessSearchResultDto(business);
//            if (request.Latitude.HasValue && request.Longitude.HasValue && business.Location != null)
//            {
//                // Calculate distance for display
//                var distanceKm = CalculateHaversineDistance(
//                    request.Latitude.Value, request.Longitude.Value,
//                    business.Location.Y, business.Location.X);
//                dto.DistanceKm = Math.Round(distanceKm, 2);
//            }
//            results.Add(dto);
//        }

//        return new DataResult<BusinessSearchResultDto>(
//            new DataRequest(request.Page, request.PageSize),
//            results,
//            totalCount);
//    }

//    [HttpGet("cities")]
//    public async Task<List<CityDto>> SearchCities([FromQuery] string name, [FromQuery] int limit = 50000)
//    {
//        var cities = await _dbContext.Cities
//            .Include(c => c.Country)
//            .Where(c => EF.Functions.ILike(c.Name, $"%{name}%"))
//            .OrderBy(c => c.Name)
//            .Take(limit)
//            .ToListAsync();

//        return Mapper.Map<List<CityDto>>(cities);
//    }

//    private BusinessSearchResultDto CreateBusinessSearchResultDto(Business business)
//    {
//        return new BusinessSearchResultDto
//        {
//            Id = business.Id,
//            Name = business.Name ?? "",
//            About = business.Description ?? "",
//            CityName = business.City?.Name ?? "",
//            CountryName = business.Country?.Name ?? "",
//            //ServiceTypeName = business.Services?.FirstOrDefault()?.ServiceCategory?.Name ?? "",
//            //ServiceTypeIcon = business.Services?.FirstOrDefault()?.ServiceCategory?.Icon ?? "",
//            Address = business.Address ?? "",
//            AverageRating = 4.5m, // TODO: Calculate from reviews
//            AveragePrice = 100m, // TODO: Calculate from services
//            ProfileImageUrl = "", // TODO: Get from gallery items
//            Latitude = business.Location?.Y,
//            Longitude = business.Location?.X,
//            Contacts = new SocialNetworksDto
//            {
//                Telegram = business.SocialNetworks?.Telegram,
//                Instagram = business.SocialNetworks?.Instagram,
//                LinkedIn = business.SocialNetworks?.LinkedIn,
//                YouTube = business.SocialNetworks?.YouTube
//            },
//            Statistics = new BusinessStatistics(),
//            DistanceKm = null // Will be set by the calling method if coordinates are provided
//        };
//    }

//    /// <summary>
//    /// Calculate the distance between two points on Earth using the Haversine formula
//    /// </summary>
//    /// <param name="lat1">Latitude of first point</param>
//    /// <param name="lon1">Longitude of first point</param>
//    /// <param name="lat2">Latitude of second point</param>
//    /// <param name="lon2">Longitude of second point</param>
//    /// <returns>Distance in kilometers</returns>
//    private double CalculateHaversineDistance(double lat1, double lon1, double lat2, double lon2)
//    {
//        const double R = 6371; // Earth's radius in kilometers

//        var dLat = DegreesToRadians(lat2 - lat1);
//        var dLon = DegreesToRadians(lon2 - lon1);

//        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
//                Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
//                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

//        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

//        return R * c; // Distance in kilometers
//    }

//    private double DegreesToRadians(double degrees)
//    {
//        return degrees * (Math.PI / 180);
//    }

//    [HttpGet("cities/nearby")]
//    public async Task<List<CityShortDto>> GetNearbyCities([FromQuery] double latitude, [FromQuery] double longitude, [FromQuery] int radiusKm = 50)
//    {
//        // For now, use city's lat/lng coordinates directly from the database
//        // In production, you might want to add Point geometry to City entity
//        var userLat = latitude;
//        var userLng = longitude;
//        var maxDistance = radiusKm;

//        var cities = await _dbContext.Cities
//            .Include(c => c.Country)
//            .Where(c => Math.Sqrt(Math.Pow(c.Latitude - userLat, 2) + Math.Pow(c.Longitude - userLng, 2)) <= maxDistance)
//            .OrderBy(c => Math.Sqrt(Math.Pow(c.Latitude - userLat, 2) + Math.Pow(c.Longitude - userLng, 2)))
//            .Take(10)
//            .ToListAsync();

//        return Mapper.Map<List<CityShortDto>>(cities);
//    }

//    [HttpGet("cities/by-country/{countryId}")]
//    public async Task<List<CityShortDto>> GetCitiesByCountry(int countryId)
//    {
//        var cities = await _dbContext.Cities
//            .Include(c => c.Country)
//            .Where(c => c.CountryId == countryId)
//            .OrderBy(c => c.Name)
//            .ToListAsync();

//        return Mapper.Map<List<CityShortDto>>(cities);
//    }

//    [HttpGet("countries")]
//    public async Task<List<CountryShortDto>> GetCountries()
//    {
//        var countries = await _dbContext.Countries
//            .OrderBy(c => c.Name)
//            .ToListAsync();

//        return Mapper.Map<List<CountryShortDto>>(countries);
//    }

//    [HttpPost("ip-location")]
//    public Task<IpLocationResponse> GetLocationFromIp([FromBody] IpLocationRequest request)
//    {
//        // For demo purposes, return a default location
//        // In production, you'd integrate with IP geolocation services like:
//        // - MaxMind GeoIP2
//        // - ipapi.com
//        // - ip-api.com

//        var response = new IpLocationResponse
//        {
//            Country = "United States",
//            CountryCode = "US",
//            City = "New York",
//            Latitude = 40.7128,
//            Longitude = -74.0060,
//            Accuracy = "city"
//        };

//        return Task.FromResult(response);
//    }
//}

//public class LocationSearchRequest
//{
//    public double? Latitude { get; set; }
//    public double? Longitude { get; set; }
//    public int? CityId { get; set; }
//    public int? CountryId { get; set; }
//    public int? ServiceTypeId { get; set; }
//    public double RadiusKm { get; set; } = 25;
//    public string SortBy { get; set; } = "rating"; // rating, distance, price_low, price_high, newest
//    public int Page { get; set; } = 1;
//    public int PageSize { get; set; } = 20;
//}

//public class BusinessSearchResultDto
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public string About { get; set; }
//    public double? DistanceKm { get; set; }
//    public decimal AverageRating { get; set; }
//    public decimal AveragePrice { get; set; }
//    public string Address { get; set; }
//    public string CityName { get; set; }
//    public string CountryName { get; set; }
//    public string ServiceTypeName { get; set; }
//    public string ServiceTypeIcon { get; set; }
//    public string ProfileImageUrl { get; set; }
//    public double? Latitude { get; set; }
//    public double? Longitude { get; set; }
//    public SocialNetworksDto Contacts { get; set; }
//    public BusinessStatistics Statistics { get; set; }
//}

//public class IpLocationRequest
//{
//    public string IpAddress { get; set; }
//}

//public class IpLocationResponse
//{
//    public string Country { get; set; }
//    public string CountryCode { get; set; }
//    public string City { get; set; }
//    public double Latitude { get; set; }
//    public double Longitude { get; set; }
//    public string Accuracy { get; set; }
//}

//public class CityDto
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public int CountryId { get; set; }
//    public string CountryName { get; set; }
//    public double Latitude { get; set; }
//    public double Longitude { get; set; }
//}