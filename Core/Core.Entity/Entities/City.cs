namespace VatanAI.Core.Entity.Entities;

/// <summary>
/// City
/// </summary>
public class City : AppEntity
{
    public int CountryId { get; set; }

    /// <summary>
    /// Name of the city.
    /// </summary>
    public string EnglishName { get; set; }
    public string PersianName { get; set; }

    /// <summary>
    /// GeoNames ID.
    /// </summary>
    public int GeoNameId { get; set; }

    /// <summary>
    /// Latitude of the city.
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// Longitude of the city.
    /// </summary>
    public double Longitude { get; set; }

    /// <summary>
    /// Population of the city.
    /// </summary>
    public long Population { get; set; }

    /// <summary>
    /// Administrative division code (state/province).
    /// </summary>
    public string Admin1Code { get; set; }

    /// <summary>
    /// Time zone of the city.
    /// </summary>
    public string? TimeZone { get; set; }

    public ICollection<Business> Businesses { get; set; }
    public Country Country { get; set; }

    public City()
    {
    }

    public City(string name) : this()
    {
        EnglishName = name;
    }
}
