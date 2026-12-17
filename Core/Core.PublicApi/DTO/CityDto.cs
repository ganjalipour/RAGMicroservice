namespace VatanAI.Core.PublicApi.Dto;

public class CityDto
{
    public int Id { get; set; }
    public int CountryId { get; set; }
    public string Name { get; set; }
    public int GeoNameId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public long Population { get; set; }
    public string Admin1Code { get; set; }
    public string? TimeZone { get; set; }

    public CountryDto Country { get; set; }
}

public class CityShortDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int CountryId { get; set; }
    public CountryShortDto Country { get; set; }
    public string CountryName { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
