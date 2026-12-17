namespace VatanAI.Integrations.Commerce.Data;

public class CommerceDbContext : DbContext
{
    public DbSet<ServiceCategory> ServiceCategories { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<TimeSlot> TimeSlots { get; set; }

    public CommerceDbContext() : base()
    {
    }

    public CommerceDbContext(DbContextOptions<CommerceDbContext> options) : base(options)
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
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CommerceDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
    }

    //public async Task<long> GetSequenceNextValue(string sequenceName)
    //{
    //    var connection = Database.GetDbConnection();
    //    using (DbCommand cmd = connection.CreateCommand())
    //    {
    //        if (connection.State == System.Data.ConnectionState.Closed)
    //        {
    //            await Database.OpenConnectionAsync();
    //        }

    //        cmd.CommandText = $"select nextval('\"{sequenceName}\"')";
    //        DbDataReader reader = await cmd.ExecuteReaderAsync();
    //        await reader.ReadAsync();
    //        var next = (long)reader.GetValue(0);
    //        await connection.CloseAsync();
    //        return next;
    //    }
    //}
}


