namespace VatanAI.Integration.AI2.RAG.Data;

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.Property(j => j.BusinessId).IsRequired();

        //builder.Property(j => j.ObjectMetadataId).IsRequired();

        // Indexes
        builder.HasIndex(j => j.BusinessId);
        builder.HasIndex(j => j.UserId);
        builder.HasIndex(j => new { j.BusinessId, j.UserId });
        builder.HasIndex(j => j.Key);
    }
}
