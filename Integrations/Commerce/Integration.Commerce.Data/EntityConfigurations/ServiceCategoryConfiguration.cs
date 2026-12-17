namespace VatanAI.Integrations.Commerce.Data.EntityConfigurations;

public class ServiceCategoryConfiguration : IEntityTypeConfiguration<ServiceCategory>
{
    public void Configure(EntityTypeBuilder<ServiceCategory> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(100);
        builder.Property(x => x.Description).HasMaxLength(200);
        builder.Property(x => x.Slug).HasMaxLength(50);
        builder.Property(x => x.Icon).HasMaxLength(50);

        builder.HasMany(x => x.Children)
            .WithOne(x => x.Parent)
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder
            .HasMany(x => x.Services)
            .WithOne(x => x.ServiceCategory)
            .HasForeignKey(x => x.ServiceCategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => x.Name).IsUnique();
        builder.HasIndex(x => x.Slug).IsUnique();

        Seed(builder);
    }

    private void Seed(EntityTypeBuilder<ServiceCategory> builder)
    {
        var categories = new List<ServiceCategory>
        {
            // ===============================
            // 1000 — HEALTH & BEAUTY
            // ===============================
            new() { Id = 1000, Name = "Health & Beauty", ParentId = null, Slug = "health-beauty", Icon = "fas fa-heart-pulse" },

            new() { Id = 1001, Name = "Hair Salon", ParentId = 1000, Slug = "health-beauty/hair-salon", Icon = "fas fa-scissors" },
            new() { Id = 1002, Name = "Nail Salon", ParentId = 1000, Slug = "health-beauty/nail-salon", Icon = "fas fa-hand-sparkles" },
            new() { Id = 1003, Name = "Spa & Wellness", ParentId = 1000, Slug = "health-beauty/spa", Icon = "fas fa-spa" },
            new() { Id = 1004, Name = "Massage Therapy", ParentId = 1000, Slug = "health-beauty/massage", Icon = "fas fa-hand-holding-heart" },
            new() { Id = 1005, Name = "Barber", ParentId = 1000, Slug = "health-beauty/barber", Icon = "fas fa-user" },
            new() { Id = 1006, Name = "Cosmetic & Skin Care", ParentId = 1000, Slug = "health-beauty/skin-care", Icon = "fas fa-droplet" },
            new() { Id = 1007, Name = "Makeup Artists", ParentId = 1000, Slug = "health-beauty/makeup", Icon = "fas fa-brush" },
            new() { Id = 1008, Name = "Tattoo Artists", ParentId = 1000, Slug = "health-beauty/tattoo", Icon = "fas fa-pen-nib" },

            // ===============================
            // 2000 — FITNESS & SPORTS
            // ===============================
            new() { Id = 2000, Name = "Fitness & Sports", ParentId = null, Slug = "fitness-sports", Icon = "fas fa-dumbbell" },

            new() { Id = 2001, Name = "Gym", ParentId = 2000, Slug = "fitness-sports/gym", Icon = "fas fa-dumbbell" },
            new() { Id = 2002, Name = "Personal Training", ParentId = 2000, Slug = "fitness-sports/personal-training", Icon = "fas fa-user" },
            new() { Id = 2003, Name = "Yoga", ParentId = 2000, Slug = "fitness-sports/yoga", Icon = "fas fa-child" },
            new() { Id = 2004, Name = "Pilates", ParentId = 2000, Slug = "fitness-sports/pilates", Icon = "fas fa-person-walking" },
            new() { Id = 2005, Name = "Martial Arts", ParentId = 2000, Slug = "fitness-sports/martial-arts", Icon = "fas fa-shield-halved" },
            new() { Id = 2006, Name = "Dance Studio", ParentId = 2000, Slug = "fitness-sports/dance", Icon = "fas fa-music" },

            // ===============================
            // 3000 — MEDICAL & WELLNESS
            // ===============================
            new() { Id = 3000, Name = "Medical & Wellness", ParentId = null, Slug = "medical-wellness", Icon = "fas fa-stethoscope" },

            new() { Id = 3001, Name = "Dentist", ParentId = 3000, Slug = "medical-wellness/dentist", Icon = "fas fa-tooth" },
            new() { Id = 3002, Name = "Chiropractor", ParentId = 3000, Slug = "medical-wellness/chiropractor", Icon = "fas fa-person" },
            new() { Id = 3003, Name = "Physiotherapy", ParentId = 3000, Slug = "medical-wellness/physiotherapy", Icon = "fas fa-person-walking" },
            new() { Id = 3004, Name = "Acupuncture", ParentId = 3000, Slug = "medical-wellness/acupuncture", Icon = "fas fa-needle" },
            new() { Id = 3005, Name = "Mental Health & Counseling", ParentId = 3000, Slug = "medical-wellness/mental-health", Icon = "fas fa-brain" },
            new() { Id = 3006, Name = "Nutritionists", ParentId = 3000, Slug = "medical-wellness/nutrition", Icon = "fas fa-apple-whole" },

            // ===============================
            // 4000 — EDUCATION & LEARNING
            // ===============================
            new() { Id = 4000, Name = "Education & Learning", ParentId = null, Slug = "education-learning", Icon = "fas fa-book-open" },

            new() { Id = 4001, Name = "Tutoring", ParentId = 4000, Slug = "education-learning/tutoring", Icon = "fas fa-chalkboard" },
            new() { Id = 4002, Name = "Language Schools", ParentId = 4000, Slug = "education-learning/language", Icon = "fas fa-language" },
            new() { Id = 4003, Name = "Music Lessons", ParentId = 4000, Slug = "education-learning/music", Icon = "fas fa-guitar" },
            new() { Id = 4004, Name = "Art Classes", ParentId = 4000, Slug = "education-learning/art", Icon = "fas fa-palette" },
            new() { Id = 4005, Name = "Driving Schools", ParentId = 4000, Slug = "education-learning/driving", Icon = "fas fa-car" },
            new() { Id = 4006, Name = "Exam Prep", ParentId = 4000, Slug = "education-learning/exam-prep", Icon = "fas fa-graduation-cap" },

            // ===============================
            // 5000 — EVENTS & CELEBRATIONS
            // ===============================
            new() { Id = 5000, Name = "Events & Celebrations", ParentId = null, Slug = "events", Icon = "fas fa-calendar-days" },

            new() { Id = 5001, Name = "Event Planners", ParentId = 5000, Slug = "events/planners", Icon = "fas fa-calendar-check" },
            new() { Id = 5002, Name = "Caterers", ParentId = 5000, Slug = "events/caterers", Icon = "fas fa-utensils" },
            new() { Id = 5003, Name = "Party Venues", ParentId = 5000, Slug = "events/venues", Icon = "fas fa-champagne-glasses" },
            new() { Id = 5004, Name = "Wedding Services", ParentId = 5000, Slug = "events/wedding", Icon = "fas fa-ring" },

            // ===============================
            // 6000 — ENTERTAINMENT & MEDIA
            // ===============================
            new() { Id = 6000, Name = "Entertainment & Media", ParentId = null, Slug = "entertainment", Icon = "fas fa-film" },

            new() { Id = 6001, Name = "Photographers", ParentId = 6000, Slug = "entertainment/photographers", Icon = "fas fa-camera" },
            new() { Id = 6002, Name = "DJs & Music", ParentId = 6000, Slug = "entertainment/djs", Icon = "fas fa-music" },
            new() { Id = 6003, Name = "Performers & Shows", ParentId = 6000, Slug = "entertainment/performers", Icon = "fas fa-mask" },
            new() { Id = 6004, Name = "Film & Video Services", ParentId = 6000, Slug = "entertainment/video", Icon = "fas fa-video" },

            // ===============================
            // 7000 — PETS & ANIMALS
            // ===============================
            new() { Id = 7000, Name = "Pets & Animals", ParentId = null, Slug = "pets", Icon = "fas fa-paw" },

            new() { Id = 7001, Name = "Pet Grooming", ParentId = 7000, Slug = "pets/grooming", Icon = "fas fa-scissors" },
            new() { Id = 7002, Name = "Veterinarians", ParentId = 7000, Slug = "pets/veterinarians", Icon = "fas fa-kit-medical" },
            new() { Id = 7003, Name = "Dog Training", ParentId = 7000, Slug = "pets/dog-training", Icon = "fas fa-bone" },
            new() { Id = 7004, Name = "Pet Sitting", ParentId = 7000, Slug = "pets/sitting", Icon = "fas fa-house" },

            // ===============================
            // 8000 — HOME SERVICES & REPAIRS
            // ===============================
            new() { Id = 8000, Name = "Home Services & Repairs", ParentId = null, Slug = "home-services", Icon = "fas fa-house" },

            new() { Id = 8001, Name = "Plumbing", ParentId = 8000, Slug = "home-services/plumbing", Icon = "fas fa-faucet" },
            new() { Id = 8002, Name = "Electricians", ParentId = 8000, Slug = "home-services/electrician", Icon = "fas fa-bolt" },
            new() { Id = 8003, Name = "Cleaning Services", ParentId = 8000, Slug = "home-services/cleaning", Icon = "fas fa-broom" },
            new() { Id = 8004, Name = "Handyman", ParentId = 8000, Slug = "home-services/handyman", Icon = "fas fa-screwdriver-wrench" },
            new() { Id = 8005, Name = "Moving Services", ParentId = 8000, Slug = "home-services/moving", Icon = "fas fa-truck" },
            new() { Id = 8999, Name = "Home Services & Repairs (General)", ParentId = 1000, Slug = "home-services/other", Icon = "fas fa-globe" },

            // ===============================
            // 9000 — BUSINESS SERVICES
            // ===============================
            new() { Id = 9000, Name = "Business Services", ParentId = null, Slug = "business-services", Icon = "fas fa-briefcase" },

            new() { Id = 9001, Name = "Marketing Agencies", ParentId = 9000, Slug = "business-services/marketing", Icon = "fas fa-bullhorn" },
            new() { Id = 9002, Name = "Copywriters", ParentId = 9000, Slug = "business-services/copywriting", Icon = "fas fa-pen" },
            new() { Id = 9003, Name = "Virtual Assistants", ParentId = 9000, Slug = "business-services/virtual-assistant", Icon = "fas fa-headset" },
            new() { Id = 9004, Name = "Business Consultants", ParentId = 9000, Slug = "business-services/consulting", Icon = "fas fa-user-tie" },

            // ===============================
            // 10000 — LEGAL & FINANCIAL
            // ===============================
            new() { Id = 10000, Name = "Legal & Financial Services", ParentId = null, Slug = "legal-financial", Icon = "fas fa-scale-balanced" },

            new() { Id = 10001, Name = "Lawyers", ParentId = 10000, Slug = "legal-financial/lawyers", Icon = "fas fa-gavel" },
            new() { Id = 10002, Name = "Accountants", ParentId = 10000, Slug = "legal-financial/accountants", Icon = "fas fa-calculator" },
            new() { Id = 10003, Name = "Tax Advisors", ParentId = 10000, Slug = "legal-financial/tax-advisor", Icon = "fas fa-file-invoice-dollar" },
            new() { Id = 10004, Name = "Notaries", ParentId = 10000, Slug = "legal-financial/notary", Icon = "fas fa-stamp" },

            // ===============================
            // 11000 — PROFESSIONAL CONSULTING
            // ===============================
            new() { Id = 11000, Name = "Professional Consulting", ParentId = null, Slug = "professional-consulting", Icon = "fas fa-user-tie" },

            new() { Id = 11001, Name = "Business Coaching", ParentId = 11000, Slug = "professional-consulting/business-coach", Icon = "fas fa-chart-line" },
            new() { Id = 11002, Name = "Life Coaching", ParentId = 11000, Slug = "professional-consulting/life-coach", Icon = "fas fa-heart" },
            new() { Id = 11003, Name = "Career Coaching", ParentId = 11000, Slug = "professional-consulting/career", Icon = "fas fa-briefcase" },

            // ===============================
            // 12000 — AUTOMOTIVE
            // ===============================
            new() { Id = 12000, Name = "Automotive Services", ParentId = null, Slug = "automotive", Icon = "fas fa-car" },

            new() { Id = 12001, Name = "Car Repair", ParentId = 12000, Slug = "automotive/repair", Icon = "fas fa-wrench" },
            new() { Id = 12002, Name = "Car Wash", ParentId = 12000, Slug = "automotive/wash", Icon = "fas fa-soap" },
            new() { Id = 12003, Name = "Tire Services", ParentId = 12000, Slug = "automotive/tires", Icon = "fas fa-circle-dot" },
            new() { Id = 12004, Name = "Auto Detailing", ParentId = 12000, Slug = "automotive/detailing", Icon = "fas fa-spray-can-sparkles" },

            // ===============================
            // 13000 — REAL ESTATE
            // ===============================
            new() { Id = 13000, Name = "Real Estate & Property", ParentId = null, Slug = "real-estate", Icon = "fas fa-building" },

            new() { Id = 13001, Name = "Real Estate Agents", ParentId = 13000, Slug = "real-estate/agents", Icon = "fas fa-house-circle-check" },
            new() { Id = 13002, Name = "Property Management", ParentId = 13000, Slug = "real-estate/management", Icon = "fas fa-clipboard" },
            new() { Id = 13003, Name = "Home Inspectors", ParentId = 13000, Slug = "real-estate/home-inspection", Icon = "fas fa-search" },

            // ===============================
            // 14000 — TECHNOLOGY & IT
            // ===============================
            new() { Id = 14000, Name = "Technology & IT", ParentId = null, Slug = "technology-it", Icon = "fas fa-computer" },

            new() { Id = 14001, Name = "IT Support", ParentId = 14000, Slug = "technology-it/it-support", Icon = "fas fa-screwdriver-wrench" },
            new() { Id = 14002, Name = "Web Developers", ParentId = 14000, Slug = "technology-it/web-dev", Icon = "fas fa-code" },
            new() { Id = 14003, Name = "Graphic Designers", ParentId = 14000, Slug = "technology-it/graphic-design", Icon = "fas fa-image" },
            new() { Id = 14004, Name = "SEO Experts", ParentId = 14000, Slug = "technology-it/seo", Icon = "fas fa-magnifying-glass" },

            // ===============================
            // 1000000000 — Other
            // ===============================
            new() { Id = 1000000000, Name = "Other", ParentId = null, Slug = "other", Icon = "fas fa-ellipsis-h" },
        };

        builder.HasData(categories);
    }
}