using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
namespace VatanAI.Core.Data;

public class CoreDbContext : DbContext, IDataProtectionKeyContext
{
    public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }

    public DbSet<Business> Businesses { get; set; }
    public DbSet<BusinessDataItem> BusinessDataItems { get; set; }
    public DbSet<BusinessMember> BusinessMembers { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Country> Countries { get; set; }
    public DbSet<Integration> Integrations { get; set; }
    public DbSet<IntegrationInstance> IntegrationInstances { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<SystemConfiguration> SystemConfigurations { get; set; }
    public DbSet<User> Users { get; set; }

    public DbSet<Wallet> Wallets { get; set; }
    public DbSet<WalletTransaction> WalletTransactions { get; set; }
    public DbSet<Plan> Plans { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<OperationCost> OperationCosts { get; set; }


    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<Payment> Payments { get; set; }

    public CoreDbContext() : base()
    {
    }

    public CoreDbContext(DbContextOptions<CoreDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        //options.EnableSensitiveDataLogging();

        // Suppress pending model changes warning for now
        options.ConfigureWarnings(warnings =>
            warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CoreDbContext).Assembly);
        base.OnModelCreating(modelBuilder);


        modelBuilder.HasSequence<long>(CoreDbSequenceNames.PaymentTrackingCode)
    .HasMin(10000)
    .HasMax(long.MaxValue)
    .StartsAt(10000)
    .IncrementsBy(1);
    }

    //public async Task<long> GetNextPaymentTrackingCodeAsync()
    //{
    //    return await this.GetNextPostgressSequenceValue(CoreDbSequenceNames.PaymentTrackingCode);
    //}

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
    }
}


