using VatanAI.Integration.AI2.Entity.Entites.AiModels;

namespace VatanAI.Integrations.AI2.Data;

public class AI2DbContext : DbContext
{
    public DbSet<Document> Documents { get; set; }
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<AiProvider> AiProviders { get; set; }
    public DbSet<AiModel> AiModels { get; set; }
    public DbSet<EmbeddingAiModel> EmbeddingAiModels { get; set; }
    public DbSet<ImageGenerationAiModel> ImageGenerationAiModels { get; set; }
    public DbSet<SpeechAiModel> SpeechAiModels { get; set; }
    public DbSet<TextAiModel> TextAiModels { get; set; }
    public DbSet<VideoGenerationAiModel> VideoGenerationAiModels { get; set; }
    public DbSet<BusinessAIConfiguration> BusinessAIConfigurations { get; set; }

    public AI2DbContext() : base()
    {
    }

    public AI2DbContext(DbContextOptions<AI2DbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        //options.EnableSensitiveDataLogging();
        // Suppress pending model changes warning for now
        //options.ConfigureWarnings(warnings =>
        //    warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AI2DbContext).Assembly);

        modelBuilder.HasPostgresExtension("vector");


        base.OnModelCreating(modelBuilder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
    }
}
