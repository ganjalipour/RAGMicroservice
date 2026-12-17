namespace VatanAI.Core.PublicApi.Dto;

public class CountryDto
{
    public int Id { get; set; }
    public int? CurrencyId { get; set; }
    public CurrencyDto? Currency { get; set; }
    public int GeoNameId { get; set; }
    public string Name { get; set; }
    public string IsoCode2 { get; set; }
    public string IsoCode3 { get; set; }
    public int IsoNumericCode { get; set; }
    public string Fips { get; set; }
    public string Capital { get; set; }
    public int? Area { get; set; }
    public long? Population { get; set; }
    public string Continent { get; set; }
    public string TopLevelDomain { get; set; }
    public string PhoneCode { get; set; }
    public string PostalCodeFormat { get; set; }
    public string PostalCodeRegex { get; set; }
    public ICollection<string> Languages { get; set; }
    public ICollection<string> Neighbours { get; set; }
    public string EquivalentFipsCode { get; set; }
}

public class CountryShortDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
}
