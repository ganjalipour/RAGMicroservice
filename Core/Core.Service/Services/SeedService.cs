using System.Text.Json;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.Service.Services;

[AutoRegister]
public class SeedService(IServiceProvider serviceProvider) : CoreServiceBase<User>(serviceProvider)
{
    private const int MaxParentDirectoryDepth = 5;
    private const string EnvFileName = ".env";

    private Dictionary<string, string>? _envCache;

    /// <summary>
    /// Updates integration configurations from environment variables or .env file.
    /// Called on application startup to override seed placeholders with actual values.
    /// Updates both system-level Integration configs and per-business IntegrationInstance configs.
    /// </summary>
    /// 

    // ------------ Mehdi:
    // You should react to integration Activation/Deactivation in their microservices, not here!
    // In integration "Setup" method, you can do anything like initializing IntegrationInstance configs.
    // I Disable this, because this logic belongs to AI integration not Core.

    public async Task UpdateIntegrationConfigsFromEnvironmentAsync()
    {
        var hasChanges = false;

        // Update system-level Integration configs (shared API keys, default settings)
        hasChanges |= await UpdateSystemIntegrationConfigsAsync();

        // Update per-business IntegrationInstance configs (custom system prompts, overrides)
        hasChanges |= await UpdateBusinessIntegrationInstancesAsync();

        if (hasChanges)
            await DbContext.SaveChangesAsync();
    }

    /// <summary>
    /// Updates system-level Integration configurations with API keys and defaults.
    /// These are fallback configs used when no IntegrationInstance exists for a business.
    /// </summary>
    private async Task<bool> UpdateSystemIntegrationConfigsAsync()
    {
        // var updates = new (IntegrationKey Key, Func<object?> ConfigFactory)[]
        // {
        //     (IntegrationKey.AI, BuildDefaultAiConfig),
        //     (IntegrationKey.Telegram, BuildTelegramConfig)
        // };

        var hasChanges = false;

        // foreach (var (key, configFactory) in updates)
        // {
        //     var config = configFactory();
        //     if (config == null) continue;

        //     var integration = await DbContext.Integrations.FirstOrDefaultAsync(x => x.Key == key);
        //     if (integration == null) continue;

        //     integration.Configuration = JsonSerializer.Serialize(config);
        //     hasChanges = true;
        // }

        return hasChanges;
    }

    /// <summary>
    /// Updates or creates per-business IntegrationInstance configurations.
    /// This allows each business to have custom settings (e.g., different system prompts).
    /// </summary>
    private async Task<bool> UpdateBusinessIntegrationInstancesAsync()
    {
        var hasChanges = false;

        // Get all businesses that need AI integration instances
        var businesses = await DbContext.Businesses.ToListAsync();
        var aiIntegration = await DbContext.Integrations.FirstOrDefaultAsync(x => x.Key == IntegrationKey.AI);

        if (aiIntegration == null) return false;

        foreach (var business in businesses)
        {
            var existingInstance = await DbContext.IntegrationInstances
                .FirstOrDefaultAsync(x => x.BusinessId == business.Id && x.IntegrationKey == IntegrationKey.AI);

            var instanceConfig = BuildBusinessAiConfig(business);
            if (instanceConfig == null) continue;

            if (existingInstance == null)
            {
                // Create new IntegrationInstance for this business
                DbContext.IntegrationInstances.Add(new IntegrationInstance
                {
                    IntegrationId = aiIntegration.Id,
                    BusinessId = business.Id,
                    IntegrationKey = IntegrationKey.AI,
                    IsActive = true,
                    Data = JsonSerializer.Serialize(instanceConfig)
                });
                hasChanges = true;
            }
            else
            {
                // Update existing IntegrationInstance configuration
                existingInstance.Data = JsonSerializer.Serialize(instanceConfig);
                hasChanges = true;
            }
        }

        return hasChanges;
    }

    /// <summary>
    /// Builds default AI config for system-level Integration.
    /// Contains API keys and default settings used as fallback.
    /// </summary>
    // private object? BuildDefaultAiConfig()
    // {
    //     var apiKey = GetEnv("OPENAI_API_KEY");
    //     if (string.IsNullOrEmpty(apiKey) || apiKey.Contains("placeholder"))
    //         return null;

    //     return new
    //     {
    //         provider = "openai",
    //         apiKey,
    //         model = GetEnv("OPENAI_MODEL") ?? "gpt-4o-mini",
    //         // Default system prompt for businesses without custom config
    //         systemPrompt = GetEnv("AI_SYSTEM_PROMPT") ?? "You are a helpful AI assistant."
    //     };
    // }

    /// <summary>
    /// Builds per-business AI config for IntegrationInstance.
    /// Each business can have its own system prompt and settings.
    /// Initial seeding uses the default AI_SYSTEM_PROMPT; businesses can customize via database.
    /// </summary>
    private object? BuildBusinessAiConfig(Business business)
    {
        // Use default system prompt for initial seeding
        // Businesses can customize their systemPrompt directly in the database (IntegrationInstance.Configuration)
        var systemPrompt = GetEnv("AI_SYSTEM_PROMPT") ?? "You are a helpful AI assistant.";

        return new
        {
            // Note: API key is inherited from system-level Integration config
            // Only business-specific overrides are stored here
            systemPrompt,
            model = GetEnv("OPENAI_MODEL") ?? "gpt-4o-mini"
        };
    }

    // private object? BuildTelegramConfig()
    // {
    //     var botToken = GetEnv("TELEGRAM_BOT_TOKEN");
    //     if (string.IsNullOrEmpty(botToken) || botToken.Contains("placeholder"))
    //         return null;

    //     return new
    //     {
    //         botToken,
    //         webhookUrl = GetEnv("TELEGRAM_WEBHOOK_URL") ?? "https://your-domain.com/telegram/webhook"
    //     };
    // }

    /// <summary>
    /// Gets a value from environment variables (priority) or .env file.
    /// </summary>
    private string? GetEnv(string key)
    {
        var envValue = Environment.GetEnvironmentVariable(key);
        if (!string.IsNullOrEmpty(envValue))
            return envValue;

        _envCache ??= LoadEnvFile();
        return _envCache.TryGetValue(key, out var value) ? value : null;
    }

    /// <summary>
    /// Loads and parses .env file from current or parent directories.
    /// </summary>
    private static Dictionary<string, string> LoadEnvFile()
    {
        var envFilePath = Enumerable.Range(0, MaxParentDirectoryDepth + 1)
            .Select(i => Path.Combine(string.Concat(Enumerable.Repeat("../", i)), EnvFileName))
            .FirstOrDefault(File.Exists);

        if (envFilePath == null)
            return new Dictionary<string, string>();

        return File.ReadAllLines(envFilePath)
            .Where(line => !string.IsNullOrWhiteSpace(line) && !line.StartsWith('#'))
            .Select(ParseEnvLine)
            .Where(kvp => kvp.Key != null)
            .ToDictionary(kvp => kvp.Key!, kvp => kvp.Value);
    }

    private static (string? Key, string Value) ParseEnvLine(string line)
    {
        var equalsIndex = line.IndexOf('=');
        if (equalsIndex <= 0)
            return (null, string.Empty);

        var key = line[..equalsIndex].Trim();
        var value = line[(equalsIndex + 1)..].Trim();

        // Remove surrounding quotes
        if (value.Length >= 2 &&
            ((value[0] == '"' && value[^1] == '"') || (value[0] == '\'' && value[^1] == '\'')))
        {
            value = value[1..^1];
        }

        return (key, value);
    }

    public async Task SeedDatabaseAsync()
    {
        if (DbContext.Countries.Any())
            throw new BusinessException("InvalidOperation"); // Already seeded

        //var currencies = await ReadCurrenciesAsync("./Data/currencies.csv");
        //var countries = await ReadCountriesAsync("./Data/countries.csv", currencies);
        //var cities = await ReadCitiesAsync("./Data/cities15000.zip", countries);

        //DbContext.Currencies.AddRange(currencies);
        //DbContext.Countries.AddRange(countries);
        //DbContext.Cities.AddRange(cities);

        // Note: Integrations, VatanAI business, and default configs are seeded via EF Core HasData
        // in IntegrationConfiguration and BusinessConfiguration

        await DbContext.SaveChangesAsync();
    }

    //async Task<IEnumerable<Currency>> ReadCurrenciesAsync(string filePath)
    //{
    //    var currencies = new List<Currency>();
    //    IEnumerable<string> lines = await File.ReadAllLinesAsync(filePath);

    //    // Skip header line
    //    lines = lines.Skip(1);

    //    foreach (var line in lines)
    //    {
    //        if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
    //            continue;

    //        var parts = line.Split(',');

    //        var country = new Currency()
    //        {
    //            Code = parts[0],
    //            NumericCode = int.Parse(parts[1]),
    //            EnglishName = parts[2],
    //            Symbol = parts[3],
    //            FractionDigits = parts[4].Length
    //        };

    //        currencies.Add(country);
    //    }

    //    return currencies;
    //}

    //async Task<IEnumerable<Country>> ReadCountriesAsync(string filePath, IEnumerable<Currency> currencies)
    //{
    //    var continentNames = new string[]
    //        { "Africa", "Asia", "Europe", "North America", "South America", "Oceania", "Antarctica" };
    //    var countries = new List<Country>();
    //    IEnumerable<string> lines = await File.ReadAllLinesAsync(filePath);

    //    // Skip header line
    //    lines = lines.Skip(1);

    //    foreach (var line in lines)
    //    {
    //        if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
    //            continue;

    //        var parts = line.Split('\t');
    //        var name = parts[4];

    //        if (continentNames.Contains(name)) continue;

    //        var currency = currencies.SingleOrDefault(x => x.Code == parts[10]);

    //        var country = new Country
    //        {
    //            Currency = currency,
    //            IsoCode2 = parts[0],
    //            IsoCode3 = parts[1],
    //            IsoNumericCode = int.TryParse(parts[2], out var isoNum) ? isoNum : 0,
    //            Fips = parts[3],
    //            EnglishName = name,
    //            Capital = parts[5],
    //            Area = int.TryParse(parts[6], out var area) ? area : null,
    //            Population = long.TryParse(parts[7], out var pop) ? pop : null,
    //            Continent = parts[8],
    //            TopLevelDomain = parts[9],
    //            // CurrencyCode = parts[10],
    //            // CurrencyName = parts[11],
    //            PhoneCode = parts[12],
    //            PostalCodeFormat = parts.Length > 13 ? parts[13] : null,
    //            PostalCodeRegex = parts.Length > 14 ? parts[14] : null,
    //            Languages = parts.Length > 15 ? parts[15].Split(",") : null,
    //            GeoNameId = parts.Length > 16 && int.TryParse(parts[16], out var gid) ? gid : 0,
    //            Neighbours = parts.Length > 17 ? parts[17].Split(",") : null,
    //            EquivalentFipsCode = parts.Length > 18 ? parts[18] : null
    //        };

    //        countries.Add(country);
    //    }

    //    return countries;
    //}

    //async Task<IEnumerable<City>> ReadCitiesAsync(string zipFilePath, IEnumerable<Country> countries)
    //{
    //    using var archive = ZipFile.OpenRead(zipFilePath);
    //    var entry = archive.Entries.FirstOrDefault(e => e.FullName.EndsWith(".txt"));
    //    if (entry == null)
    //    {
    //        throw new FileNotFoundException("No .txt file found inside the zip.");
    //    }

    //    var cities = new List<City>();
    //    using var stream = entry.Open();
    //    using var reader = new StreamReader(stream);

    //    while (!reader.EndOfStream)
    //    {
    //        var line = await reader.ReadLineAsync();
    //        if (string.IsNullOrWhiteSpace(line)) continue;

    //        // GeoNames fields are tab-separated
    //        var fields = line.Split('\t');
    //        // Refer to GeoNames format: http://download.geonames.org/export/dump/readme.txt
    //        // 0: geonameid, 1: name, 2: asciiname, 3: alternatenames, 4: latitude, 5: longitude
    //        // 8: country code, 10: admin1 code, 14: population, 17: timezone
    //        if (fields.Length < 19) continue;

    //        var city = new City
    //        {
    //            GeoNameId = int.Parse(fields[0]),
    //            EnglishName = fields[1],
    //            Latitude = double.Parse(fields[4], System.Globalization.CultureInfo.InvariantCulture),
    //            Longitude = double.Parse(fields[5], System.Globalization.CultureInfo.InvariantCulture),
    //            Country = countries.Single(x => x.IsoCode2 == fields[8]),
    //            // CountryCode = fields[8],
    //            Admin1Code = fields[10],
    //            Population = long.Parse(fields[14]),
    //            TimeZone = fields[17]
    //        };

    //        cities.Add(city);
    //    }

    //    return cities;
    //}
}