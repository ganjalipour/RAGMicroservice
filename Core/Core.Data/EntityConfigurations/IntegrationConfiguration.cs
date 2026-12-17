using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.Data.EntityConfigurations;

public class IntegrationConfiguration : IEntityTypeConfiguration<Integration>
{
    public void Configure(EntityTypeBuilder<Integration> builder)
    {
        builder.Property(x => x.EnglishName).HasMaxLength(100);
        builder.Property(x => x.Icon).HasMaxLength(35);
        builder.Property(x => x.Headline).HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(1000);

        builder
            .HasMany(x => x.IntegrationInstances)
            .WithOne(x => x.Integration)
            .HasForeignKey(x => x.IntegrationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.Key).IsUnique();

        Seed(builder);
    }

    private void Seed(EntityTypeBuilder<Integration> builder)
    {
        var integrations = new List<Integration> {
        new Integration
        {
            Id = 1,
            EnglishName = "AI",
            Headline = "Automate conversations with AI",
            Description = "Use AI agents to answer questions, assist customers, and automate support and sales conversations across channels.",
            DisplayOrder = 1,
            Key = IntegrationKey.AI,
            Enabled = true,
            Icon = "fal fa-brain",
        },
        new Integration
        {
            Id = 2,
            EnglishName = "Commerce",
            Headline = "Sell products, services and subscriptions online",
            Description = "Allow businesses to define, manage, and sell products and services, including pricing, payments, and order tracking.",
            DisplayOrder = 2,
            Key = IntegrationKey.Commerce,
            Icon = "fal fa-shopping-cart",
        },
        new Integration
        {
            Id = 3,
            EnglishName = "Booking",
            Headline = "Accept and manage bookings",
            Description = "Enable customers to book appointments or services online with availability management, confirmations, and reminders.",
            DisplayOrder = 3,
            Key = IntegrationKey.Booking,
            Icon = "fal fa-calendar-time",
        },
        new Integration
        {
            Id = 4,
            EnglishName = "CRM",
            Headline = "Manage leads and customer relationships",
            Description = "Store, track, and manage leads, customers, and interactions in a centralized CRM system across all communication channels.",
            DisplayOrder = 4,
            Key = IntegrationKey.Crm,
            Icon = "fal fa-people",
        },
        new Integration
        {
            Id = 5,
            EnglishName = "Image Gallery",
            Headline = "Showcase images and media",
            Description = "Upload and manage image galleries for businesses, including portfolios, product images, and visual branding.",
            DisplayOrder = 5,
            Key = IntegrationKey.ImageGallery,
            Icon = "fal fa-images",
        },
        new Integration
        {
            Id = 6,
            EnglishName = "Call",
            Headline = "Handle phone calls intelligently",
            Description = "Receive and manage phone calls with AI or human routing, call recording, and automated voice responses.",
            DisplayOrder = 6,
            Key = IntegrationKey.Call,
            Icon = "fal fa-phone",
        },
        new Integration
        {
            Id = 7,
            EnglishName = "SMS",
            Headline = "Send transactional and notification SMS",
            Description = "Deliver SMS messages for alerts, reminders, verification codes, and customer notifications.",
            DisplayOrder = 7,
            Key = IntegrationKey.Sms,
            Icon = "fal fa-sms",
        },
        new Integration
        {
            Id = 8,
            EnglishName = "Email",
            Headline = "Send and receive business emails",
            Description = "Integrate email communication for notifications, customer support, and transactional or automated messages.",
            DisplayOrder = 8,
            Key = IntegrationKey.Email,
            Icon = "fal fa-envelope",
        },
        new Integration
        {
            Id = 9,
            EnglishName = "Telegram",
            Headline = "Chat with customers on Telegram",
            Description = "Enable businesses to communicate with customers via Telegram, including messaging, notifications, and automated conversations.",
            DisplayOrder = 9,
            Key = IntegrationKey.Telegram,
            Enabled = true,
            Configuration = """{"botToken":"placeholder-update-in-db","webhookUrl":"https://your-domain.com/telegram/webhook"}""",
            Icon = "fab fa-telegram",

        },
        new Integration
        {
            Id = 10,
            EnglishName = "WhatsApp",
            Headline = "Reach customers on WhatsApp",
            Description = "Connect WhatsApp to send and receive customer messages, support conversations, and automated responses through official channels.",
            DisplayOrder = 10,
            Key = IntegrationKey.WhatsApp,
            Icon = "fab fa-whatsapp",

        },
        new Integration
        {
            Id = 11,
            EnglishName = "Instagram",
            Headline = "Engage with customers on Instagram",
            Description = "Connect Instagram to receive messages, respond to customer inquiries, and manage conversations from a unified inbox.\r\n",
            DisplayOrder = 11,
            Key = IntegrationKey.Instagram,
            Icon = "fab fa-instagram",
        },
        new Integration
        {
            Id = 12,
            EnglishName = "Google Calendar",
            Headline = "Sync bookings with Google Calendar",
            Description = "Automatically sync bookings and appointments with Google Calendar to keep schedules up to date and avoid conflicts.\r\n",
            DisplayOrder = 12,
            Key = IntegrationKey.GoogleCalendar,
            Icon = "fal fa-calendar",
        },
    };

        builder.HasData(integrations);
    }
}