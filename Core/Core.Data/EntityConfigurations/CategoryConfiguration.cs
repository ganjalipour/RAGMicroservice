namespace VatanAI.Core.Data.EntityConfigurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.Property(x => x.EnglishName).HasMaxLength(50);

        builder.HasMany(x => x.Businesses)
            .WithOne(x => x.Category)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        Seed(builder);
    }

    private void Seed(EntityTypeBuilder<Category> builder)
    {
        var categories = new List<Category>
        {
            new() { Id = 100, EnglishName = "Beauty & Personal Care", PersianName = "زیبایی و مراقبت",  Icon = "fas fa-heart-pulse" },
            new() { Id = 200, EnglishName = "Sports", PersianName = "ورزش", Icon = "fas fa-dumbbell" },
            new() { Id = 300, EnglishName = "Medical & Healthcare", PersianName = "پزشکی و سلامت", Icon = "fas fa-stethoscope" },
            new() { Id = 400, EnglishName = "Education", PersianName = "آموزش", Icon = "fas fa-book-open" },
            new() { Id = 500, EnglishName = "Events & Celebrations", PersianName = "رویدادها و جشن‌ها", Icon = "fas fa-calendar-days" },
            new() { Id = 600, EnglishName = "Entertainment & Media", PersianName = "سرگرمی و رسانه", Icon = "fas fa-film" },
            new() { Id = 700, EnglishName = "Pets & Animals", PersianName = "حیوانات خانگی", Icon = "fas fa-paw" },
            new() { Id = 800, EnglishName = "Home Services & Repairs", PersianName = "خدمات خانه و تعمیرات", Icon = "fas fa-house" },
            new() { Id = 900, EnglishName = "Business Services", PersianName = "خدمات کسب‌وکار", Icon = "fas fa-briefcase" },
            new() { Id = 1000, EnglishName = "Legal & Financial Services", PersianName = "خدمات حقوقی و مالی", Icon = "fas fa-scale-balanced" },
            new() { Id = 1100, EnglishName = "Professional Consulting", PersianName = "مشاوره حرفه‌ای", Icon = "fas fa-user-tie" },
            new() { Id = 1200, EnglishName = "Automotive Services", PersianName = "خدمات خودرو", Icon = "fas fa-car" },
            new() { Id = 1300, EnglishName = "Real Estate & Property", PersianName = "املاک و املاک", Icon = "fas fa-building" },
            new() { Id = 1400, EnglishName = "Technology & IT", PersianName = "فناوری اطلاعات و ارتباطات", Icon = "fas fa-computer" },
            new() { Id = 1000000, EnglishName = "Other", PersianName = "سایر", Icon = "fas fa-ellipsis-h" },
        };

        builder.HasData(categories);
    }
}