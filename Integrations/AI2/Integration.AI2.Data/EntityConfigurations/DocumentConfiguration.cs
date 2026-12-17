namespace VatanAI.Integration.AI2.RAG.Data;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        // builder.Property(x => x.Embedding).HasColumnType("vector(1536)");
        builder.Property(x => x.Embedding).HasColumnType("vector(1536)");

        builder.HasIndex(j => j.BusinessId);


    }
}
