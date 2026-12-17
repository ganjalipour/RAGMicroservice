namespace VatanAI.Integration.Bale.Common.Data;

using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using VatanAI.Integration.Bale.Common.Entities;

public class BaleDbContext : DbContext, IDataProtectionKeyContext
{
    public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }

    public DbSet<AdminBotChat> AdminBotChats { get; set; }
    public DbSet<PlatformBotChat> PlatformBotChats { get; set; }
    public DbSet<BusinessBotChat> BusinessBotChats { get; set; }
    public DbSet<BusinessConfiguration> BusinessConfigurations { get; set; }

    public BaleDbContext() : base()
    {
    }

    public BaleDbContext(DbContextOptions<BaleDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        // Suppress pending model changes warning - we manually manage migrations
        options.ConfigureWarnings(warnings =>
            warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BaleDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
    }
}