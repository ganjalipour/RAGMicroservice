namespace VatanAI.Core.Entity.Entities;

/// <summary>
/// Represents a country with geographical, political, and currency information.
/// </summary>
public class Country : AppEntity
{
    /// <summary>
    /// The default currency of the country. some cuntries may use multiple currencies.
    /// </summary>
    public int? CurrencyId { get; set; }

    /// <summary>
    /// The GeoNames ID for the country.
    /// https://geonames.org/
    /// </summary>
    public int GeoNameId { get; set; }

    /// <summary>
    /// The name of the country (e.g., "United States").
    /// </summary>
    public string EnglishName { get; set; }
    public string PersianName { get; set; }

    /// <summary>
    /// The ISO 3166-1 alpha-2 code of the country (2 letters, e.g., "US").
    /// </summary>
    public string IsoCode2 { get; set; }

    /// <summary>
    /// The ISO 3166-1 alpha-3 code of the country (3 letters, e.g., "USA").
    /// </summary>
    public string IsoCode3 { get; set; }

    /// <summary>
    /// The ISO 3166-1 numeric code of the country (e.g., 840 for the United States).
    /// </summary>
    public int IsoNumericCode { get; set; }

    /// <summary>
    /// The FIPS country code.
    /// </summary>
    public string Fips { get; set; }

    /// <summary>
    /// The capital city of the country.
    /// </summary>
    public string Capital { get; set; }

    /// <summary>
    /// The total area of the country in square kilometers.
    /// </summary>
    public int? Area { get; set; }

    /// <summary>
    /// The population of the country.
    /// </summary>
    public long? Population { get; set; }

    /// <summary>
    /// The continent the country belongs to (e.g., "NA" for North America).
    /// </summary>
    public string Continent { get; set; }

    /// <summary>
    /// The top-level domain (TLD) for the country (e.g., ".us").
    /// </summary>
    public string TopLevelDomain { get; set; }

    /// <summary>
    /// The international dialing code for the country (e.g., "1" for the US).
    /// </summary>
    public string PhoneCode { get; set; }

    /// <summary>
    /// The postal code format of the country (e.g., "#####").
    /// </summary>
    public string PostalCodeFormat { get; set; }

    /// <summary>
    /// The regular expression used to validate postal codes.
    /// </summary>
    public string PostalCodeRegex { get; set; }

    /// <summary>
    /// A collection of official languages spoken in the country (ISO 639-1 codes).
    /// </summary>
    public ICollection<string> Languages { get; set; }

    /// <summary>
    /// A collection of ISO codes of neighboring countries.
    /// </summary>
    public ICollection<string> Neighbours { get; set; }

    /// <summary>
    /// The equivalent FIPS code for historical or alternate codes.
    /// </summary>
    public string EquivalentFipsCode { get; set; }

    public ICollection<City> Cities { get; set; }
    public ICollection<Business> Businesses { get; set; }
}