namespace VatanAI.Core.Data.EntityConfigurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.Property(x => x.ObjectKey).HasMaxLength(500);
        //builder.Property(x => x.Title).HasMaxLength(200);
        //builder.Property(x => x.Tag).HasMaxLength(100);
        //builder.Property(x => x.Description).HasMaxLength(500);
    }
}