using Microsoft.EntityFrameworkCore;
using VatanAI.Integration.WhatsApp.Entities;

namespace VatanAI.Integration.WhatsApp.Data;

public class WhatsAppDbContext : DbContext
{
    public WhatsAppDbContext(DbContextOptions<WhatsAppDbContext> options) : base(options)
    {
    }

    public DbSet<WhatsAppConversation> Conversations { get; set; } = null!;
    public DbSet<WhatsAppMessage> Messages { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Conversation configuration
        modelBuilder.Entity<WhatsAppConversation>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => new { e.BusinessId, e.CustomerPhone })
                .IsUnique()
                .HasDatabaseName("IX_WhatsAppConversations_Business_Phone");

            entity.HasIndex(e => e.BusinessId)
                .HasDatabaseName("IX_WhatsAppConversations_BusinessId");

            entity.HasIndex(e => e.Status)
                .HasDatabaseName("IX_WhatsAppConversations_Status");

            entity.HasIndex(e => e.LastMessageAt)
                .HasDatabaseName("IX_WhatsAppConversations_LastMessageAt");

            entity.HasIndex(e => new { e.BusinessId, e.Status, e.LastMessageAt })
                .HasDatabaseName("IX_WhatsAppConversations_Business_Status_LastMessage");

            entity.Property(e => e.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.HasMany(e => e.Messages)
                .WithOne(m => m.Conversation)
                .HasForeignKey(m => m.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Message configuration
        modelBuilder.Entity<WhatsAppMessage>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.ConversationId)
                .HasDatabaseName("IX_WhatsAppMessages_ConversationId");

            entity.HasIndex(e => e.WhatsAppMessageId)
                .HasDatabaseName("IX_WhatsAppMessages_WhatsAppMessageId");

            entity.HasIndex(e => e.CreatedAt)
                .HasDatabaseName("IX_WhatsAppMessages_CreatedAt");

            entity.Property(e => e.Direction)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(e => e.MessageType)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.Property(e => e.Status)
                .HasConversion<string>()
                .HasMaxLength(20);
        });
    }
}
