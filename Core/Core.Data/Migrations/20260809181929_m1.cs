using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VatanAI.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class m1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:postgis", ",,");

            migrationBuilder.CreateSequence(
                name: "PaymentTrackingCode",
                startValue: 10000L,
                minValue: 10000L,
                maxValue: 9223372036854775807L);

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EnglishName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    PersianName = table.Column<string>(type: "text", nullable: true),
                    Icon = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CurrencyId = table.Column<int>(type: "integer", nullable: true),
                    GeoNameId = table.Column<int>(type: "integer", nullable: false),
                    EnglishName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PersianName = table.Column<string>(type: "text", nullable: false),
                    IsoCode2 = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    IsoCode3 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    IsoNumericCode = table.Column<int>(type: "integer", nullable: false),
                    Fips = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Capital = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Area = table.Column<int>(type: "integer", nullable: true),
                    Population = table.Column<long>(type: "bigint", nullable: true),
                    Continent = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    TopLevelDomain = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    PhoneCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PostalCodeFormat = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    PostalCodeRegex = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Languages = table.Column<string[]>(type: "text[]", nullable: false),
                    Neighbours = table.Column<string[]>(type: "text[]", nullable: false),
                    EquivalentFipsCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DataProtectionKeys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FriendlyName = table.Column<string>(type: "text", nullable: true),
                    Xml = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataProtectionKeys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Integrations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EnglishName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PersianName = table.Column<string>(type: "text", nullable: true),
                    Headline = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    EnglishDescription = table.Column<string>(type: "text", nullable: true),
                    PersianDescription = table.Column<string>(type: "text", nullable: true),
                    Key = table.Column<int>(type: "integer", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    Enabled = table.Column<bool>(type: "boolean", nullable: false),
                    Icon = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    Configuration = table.Column<string>(type: "text", nullable: true),
                    InstanceCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Integrations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OperationCosts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Tag = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    IntegrationKey = table.Column<int>(type: "integer", nullable: true),
                    TokenUsage = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationCosts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Plans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Key = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Price = table.Column<long>(type: "bigint", nullable: false),
                    BaseTokens = table.Column<decimal>(type: "numeric", nullable: false),
                    BonusPercent = table.Column<decimal>(type: "numeric", nullable: false),
                    ObjectStorageItemsQuota = table.Column<int>(type: "integer", nullable: false),
                    ObjectStorageBytesQuota = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ClaimName = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemConfigurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Key = table.Column<int>(type: "integer", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GoogleUserId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LinkedinUserId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    FacebookUserId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    BaleUserId = table.Column<long>(type: "bigint", nullable: true),
                    FirstName = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    LastName = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Email = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsEmailVerified = table.Column<bool>(type: "boolean", nullable: false),
                    MobileNumber = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    AvatarObjectKey = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LastOtp = table.Column<int>(type: "integer", nullable: true),
                    OtpExpireDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastLoginDate = table.Column<DateTime>(type: "timestamp(2) with time zone", precision: 2, nullable: true),
                    IsLockedOut = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTime>(type: "timestamp(2) with time zone", precision: 2, nullable: true),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CountryId = table.Column<int>(type: "integer", nullable: false),
                    EnglishName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PersianName = table.Column<string>(type: "text", nullable: false),
                    GeoNameId = table.Column<int>(type: "integer", nullable: false),
                    Latitude = table.Column<double>(type: "double precision", nullable: false),
                    Longitude = table.Column<double>(type: "double precision", nullable: false),
                    Population = table.Column<long>(type: "bigint", nullable: false),
                    Admin1Code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    TimeZone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cities_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "RoleUser",
                columns: table => new
                {
                    RolesId = table.Column<int>(type: "integer", nullable: false),
                    UsersId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleUser", x => new { x.RolesId, x.UsersId });
                    table.ForeignKey(
                        name: "FK_RoleUser_Roles_RolesId",
                        column: x => x.RolesId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoleUser_Users_UsersId",
                        column: x => x.UsersId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Businesses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CategoryId = table.Column<int>(type: "integer", nullable: true),
                    Name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Headline = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Contacts_PrimaryPhone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Contacts_SecondaryPhone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Contacts_MobileNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Contacts_Email = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Contacts_Website = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Schedule_ShowToCustomers = table.Column<bool>(type: "boolean", nullable: false),
                    Schedule_Saturday = table.Column<bool>(type: "boolean", nullable: false),
                    Schedule_Sunday = table.Column<bool>(type: "boolean", nullable: false),
                    Schedule_Monday = table.Column<bool>(type: "boolean", nullable: false),
                    Schedule_Tuesday = table.Column<bool>(type: "boolean", nullable: false),
                    Schedule_Wednesday = table.Column<bool>(type: "boolean", nullable: false),
                    Schedule_Thursday = table.Column<bool>(type: "boolean", nullable: false),
                    Schedule_Friday = table.Column<bool>(type: "boolean", nullable: false),
                    Schedule_SaturdayFrom = table.Column<TimeOnly>(type: "time(0) without time zone", nullable: true),
                    Schedule_SaturdayTo = table.Column<TimeOnly>(type: "time(0) without time zone", nullable: true),
                    Schedule_SundayFrom = table.Column<TimeOnly>(type: "time(0) without time zone", nullable: true),
                    Schedule_SundayTo = table.Column<TimeOnly>(type: "time(0) without time zone", nullable: true),
                    Schedule_MondayFrom = table.Column<TimeOnly>(type: "time(0) without time zone", nullable: true),
                    Schedule_MondayTo = table.Column<TimeOnly>(type: "time(0) without time zone", nullable: true),
                    Schedule_TuesdayFrom = table.Column<TimeOnly>(type: "time(0) without time zone", nullable: true),
                    Schedule_TuesdayTo = table.Column<TimeOnly>(type: "time(0) without time zone", nullable: true),
                    Schedule_WednesdayFrom = table.Column<TimeOnly>(type: "time(0) without time zone", nullable: true),
                    Schedule_WednesdayTo = table.Column<TimeOnly>(type: "time(0) without time zone", nullable: true),
                    Schedule_ThursdayFrom = table.Column<TimeOnly>(type: "time(0) without time zone", nullable: true),
                    Schedule_ThursdayTo = table.Column<TimeOnly>(type: "time(0) without time zone", nullable: true),
                    Schedule_FridayFrom = table.Column<TimeOnly>(type: "time(0) without time zone", nullable: true),
                    Schedule_FridayTo = table.Column<TimeOnly>(type: "time(0) without time zone", nullable: true),
                    SocialNetworks_Instagram = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SocialNetworks_YouTube = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SocialNetworks_LinkedIn = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SocialNetworks_X = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SocialNetworks_TelegramSupport = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SocialNetworks_TelegramChannel = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SocialNetworks_WhatsAppChannel = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SocialNetworks_WhatsAppSupport = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SocialNetworks_BaleChannel = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SocialNetworks_BaleSupport = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Location_HasPhysicalLocation = table.Column<bool>(type: "boolean", nullable: false),
                    Location_Address = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Location_Coordinates = table.Column<Point>(type: "geometry (point)", nullable: true),
                    CityId = table.Column<int>(type: "integer", nullable: true),
                    CountryId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Businesses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Businesses_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Businesses_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Businesses_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BusinessDataItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BusinessId = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Value = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessDataItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BusinessDataItems_Businesses_BusinessId",
                        column: x => x.BusinessId,
                        principalTable: "Businesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BusinessMembers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BusinessId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Role = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BusinessMembers_Businesses_BusinessId",
                        column: x => x.BusinessId,
                        principalTable: "Businesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BusinessMembers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Documents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BusinessId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsProcessedByAI = table.Column<bool>(type: "boolean", nullable: false),
                    IsPublic = table.Column<bool>(type: "boolean", nullable: false),
                    ObjectKey = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    FileName = table.Column<string>(type: "text", nullable: true),
                    MimeType = table.Column<string>(type: "text", nullable: true),
                    Size = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Documents_Businesses_BusinessId",
                        column: x => x.BusinessId,
                        principalTable: "Businesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IntegrationInstances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BusinessId = table.Column<int>(type: "integer", nullable: false),
                    IntegrationId = table.Column<int>(type: "integer", nullable: false),
                    IntegrationKey = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Data = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IntegrationInstances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IntegrationInstances_Businesses_BusinessId",
                        column: x => x.BusinessId,
                        principalTable: "Businesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IntegrationInstances_Integrations_IntegrationId",
                        column: x => x.IntegrationId,
                        principalTable: "Integrations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Invoices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BusinessId = table.Column<int>(type: "integer", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ProcessDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    IsPaid = table.Column<bool>(type: "boolean", nullable: false),
                    Currency = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<long>(type: "bigint", nullable: false),
                    Description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Data = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Invoices_Businesses_BusinessId",
                        column: x => x.BusinessId,
                        principalTable: "Businesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Subscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BusinessId = table.Column<int>(type: "integer", nullable: false),
                    PlanId = table.Column<int>(type: "integer", nullable: false),
                    PlanKey = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Tokens = table.Column<decimal>(type: "numeric", nullable: false),
                    UsedTokens = table.Column<decimal>(type: "numeric", nullable: false),
                    ObjectStorageItemsQuota = table.Column<int>(type: "integer", nullable: false),
                    ObjectStorageBytesQuota = table.Column<long>(type: "bigint", nullable: false),
                    ObjectStorageItems = table.Column<int>(type: "integer", nullable: false),
                    ObjectStorageBytes = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subscriptions_Businesses_BusinessId",
                        column: x => x.BusinessId,
                        principalTable: "Businesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Subscriptions_Plans_PlanId",
                        column: x => x.PlanId,
                        principalTable: "Plans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Wallets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BusinessId = table.Column<int>(type: "integer", nullable: false),
                    Balance = table.Column<long>(type: "bigint", nullable: false),
                    Blocked = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wallets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Wallets_Businesses_BusinessId",
                        column: x => x.BusinessId,
                        principalTable: "Businesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BusinessId = table.Column<int>(type: "integer", nullable: false),
                    BusinessMemberId = table.Column<int>(type: "integer", nullable: true),
                    InvoiceId = table.Column<int>(type: "integer", nullable: true),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Ipg = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Purpose = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<long>(type: "bigint", nullable: false),
                    TrackingCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IpgTrackingCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SecurityToken = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    PlanKey = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_BusinessMembers_BusinessMemberId",
                        column: x => x.BusinessMemberId,
                        principalTable: "BusinessMembers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Payments_Businesses_BusinessId",
                        column: x => x.BusinessId,
                        principalTable: "Businesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Payments_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WalletTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    WalletId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Amount = table.Column<long>(type: "bigint", nullable: false),
                    IsDebit = table.Column<bool>(type: "boolean", nullable: false),
                    BalanceSnapshot = table.Column<long>(type: "bigint", nullable: false),
                    Description = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WalletTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WalletTransactions_Wallets_WalletId",
                        column: x => x.WalletId,
                        principalTable: "Wallets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "EnglishName", "Icon", "PersianName" },
                values: new object[,]
                {
                    { 100, "Beauty & Personal Care", "fas fa-heart-pulse", "زیبایی و مراقبت" },
                    { 200, "Sports", "fas fa-dumbbell", "ورزش" },
                    { 300, "Medical & Healthcare", "fas fa-stethoscope", "پزشکی و سلامت" },
                    { 400, "Education", "fas fa-book-open", "آموزش" },
                    { 500, "Events & Celebrations", "fas fa-calendar-days", "رویدادها و جشن‌ها" },
                    { 600, "Entertainment & Media", "fas fa-film", "سرگرمی و رسانه" },
                    { 700, "Pets & Animals", "fas fa-paw", "حیوانات خانگی" },
                    { 800, "Home Services & Repairs", "fas fa-house", "خدمات خانه و تعمیرات" },
                    { 900, "Business Services", "fas fa-briefcase", "خدمات کسب‌وکار" },
                    { 1000, "Legal & Financial Services", "fas fa-scale-balanced", "خدمات حقوقی و مالی" },
                    { 1100, "Professional Consulting", "fas fa-user-tie", "مشاوره حرفه‌ای" },
                    { 1200, "Automotive Services", "fas fa-car", "خدمات خودرو" },
                    { 1300, "Real Estate & Property", "fas fa-building", "املاک و املاک" },
                    { 1400, "Technology & IT", "fas fa-computer", "فناوری اطلاعات و ارتباطات" },
                    { 1000000, "Other", "fas fa-ellipsis-h", "سایر" }
                });

            migrationBuilder.InsertData(
                table: "Integrations",
                columns: new[] { "Id", "Configuration", "Description", "DisplayOrder", "Enabled", "EnglishDescription", "EnglishName", "Headline", "Icon", "InstanceCount", "Key", "PersianDescription", "PersianName" },
                values: new object[,]
                {
                    { 1, null, "Use AI agents to answer questions, assist customers, and automate support and sales conversations across channels.", 1, true, null, "AI", "Automate conversations with AI", "fal fa-brain", 0, 1, null, null },
                    { 2, null, "Allow businesses to define, manage, and sell products and services, including pricing, payments, and order tracking.", 2, false, null, "Commerce", "Sell products, services and subscriptions online", "fal fa-shopping-cart", 0, 2, null, null },
                    { 3, null, "Enable customers to book appointments or services online with availability management, confirmations, and reminders.", 3, false, null, "Booking", "Accept and manage bookings", "fal fa-calendar-time", 0, 3, null, null },
                    { 4, null, "Store, track, and manage leads, customers, and interactions in a centralized CRM system across all communication channels.", 4, false, null, "CRM", "Manage leads and customer relationships", "fal fa-people", 0, 4, null, null },
                    { 5, null, "Upload and manage image galleries for businesses, including portfolios, product images, and visual branding.", 5, false, null, "Image Gallery", "Showcase images and media", "fal fa-images", 0, 5, null, null },
                    { 6, null, "Receive and manage phone calls with AI or human routing, call recording, and automated voice responses.", 6, false, null, "Call", "Handle phone calls intelligently", "fal fa-phone", 0, 6, null, null },
                    { 7, null, "Deliver SMS messages for alerts, reminders, verification codes, and customer notifications.", 7, false, null, "SMS", "Send transactional and notification SMS", "fal fa-sms", 0, 7, null, null },
                    { 8, null, "Integrate email communication for notifications, customer support, and transactional or automated messages.", 8, false, null, "Email", "Send and receive business emails", "fal fa-envelope", 0, 8, null, null },
                    { 9, "{\"botToken\":\"placeholder-update-in-db\",\"webhookUrl\":\"https://your-domain.com/telegram/webhook\"}", "Enable businesses to communicate with customers via Telegram, including messaging, notifications, and automated conversations.", 9, true, null, "Telegram", "Chat with customers on Telegram", "fab fa-telegram", 0, 9, null, null },
                    { 10, null, "Connect WhatsApp to send and receive customer messages, support conversations, and automated responses through official channels.", 10, false, null, "WhatsApp", "Reach customers on WhatsApp", "fab fa-whatsapp", 0, 10, null, null },
                    { 11, null, "Connect Instagram to receive messages, respond to customer inquiries, and manage conversations from a unified inbox.\r\n", 11, false, null, "Instagram", "Engage with customers on Instagram", "fab fa-instagram", 0, 11, null, null },
                    { 12, null, "Automatically sync bookings and appointments with Google Calendar to keep schedules up to date and avoid conflicts.\r\n", 12, false, null, "Google Calendar", "Sync bookings with Google Calendar", "fal fa-calendar", 0, 12, null, null }
                });

            migrationBuilder.InsertData(
                table: "OperationCosts",
                columns: new[] { "Id", "Description", "IntegrationKey", "Name", "Tag", "TokenUsage", "Type" },
                values: new object[,]
                {
                    { 10100, "Token usage for OpenAI embedding small model per token", 1, "OpenAI text-embedding-3-smal ", "ai.openai.embedding", 1m, 10100 },
                    { 10101, "Token usage for OpenAI embedding large model (per 1000 AI tokens)", 1, "OpenAI Embedding Large", "ai.openai.embedding", 130.00m, 10101 },
                    { 10102, "Token usage for OpenAI embedding Ada model (per 1000 AI tokens)", 1, "OpenAI Embedding Ada", "ai.openai.embedding", 100.0m, 10102 },
                    { 10110, "Input token usage for OpenAI GPT-4o (per 1000 AI tokens)", 1, "OpenAI GPT-4o Input", "ai.openai.input", 2.5000m, 10110 },
                    { 10111, "Output token usage for OpenAI GPT-4o (per 1000 AI tokens)", 1, "OpenAI GPT-4o Output", "ai.openai.output", 10.00m, 10111 },
                    { 10112, "Input token usage for OpenAI GPT-4.1 mini Mini (per  tokens) toman", 1, "OpenAI GPT-4.1 Mini Input", "ai.openai.input", 1m, 10112 },
                    { 10113, "Output token usage for OpenAI GPT-4o Mini (per tokens) toman", 1, "OpenAI GPT-4.1 Mini Output", "ai.openai.output", 2m, 10113 },
                    { 10114, "Input token usage for OpenAI GPT-4 Turbo (per 1000 AI tokens)", 1, "OpenAI GPT-4 Turbo Input", "ai.openai.input", 10.00m, 10114 },
                    { 10115, "Output token usage for OpenAI GPT-4 Turbo (per 1000 AI tokens)", 1, "OpenAI GPT-4 Turbo Output", "ai.openai.output", 30.00m, 10115 },
                    { 10116, "Input token usage for OpenAI GPT-4 (per 1000 AI tokens)", 1, "OpenAI GPT-4 Input", "ai.openai.input", 30.00m, 10116 },
                    { 10117, "Output token usage for OpenAI GPT-4 (per 1000 AI tokens)", 1, "OpenAI GPT-4 Output", "ai.openai.output", 60.00m, 10117 },
                    { 10118, "Input token usage for OpenAI GPT-3.5 Turbo (per 1000 AI tokens)", 1, "OpenAI GPT-3.5 Turbo Input", "ai.openai.input", 0.5000m, 10118 },
                    { 10119, "Output token usage for OpenAI GPT-3.5 Turbo (per 1000 AI tokens)", 1, "OpenAI GPT-3.5 Turbo Output", "ai.openai.output", 1.5000m, 10119 },
                    { 10120, "Input token usage for OpenAI O1 model (per 1000 AI tokens)", 1, "OpenAI O1 Input", "ai.openai.input", 15.000m, 10120 },
                    { 10121, "Output token usage for OpenAI O1 model (per 1000 AI tokens)", 1, "OpenAI O1 Output", "ai.openai.output", 60.00m, 10121 },
                    { 10122, "Input token usage for OpenAI O1 Mini model (per 1000 AI tokens)", 1, "OpenAI O1 Mini Input", "ai.openai.input", 3.000m, 10122 },
                    { 10123, "Output token usage for OpenAI O1 Mini model (per 1000 AI tokens)", 1, "OpenAI O1 Mini Output", "ai.openai.output", 12.000m, 10123 }
                });

            migrationBuilder.InsertData(
                table: "Plans",
                columns: new[] { "Id", "BaseTokens", "BonusPercent", "DisplayOrder", "IsActive", "Key", "Name", "ObjectStorageBytesQuota", "ObjectStorageItemsQuota", "Price" },
                values: new object[,]
                {
                    { 1, 0m, 0m, 4, true, 1, "رایگان", 31457280L, 3, 0L },
                    { 2, 1000000m, 0m, 1, true, 2, "اکو", 209715200L, 20, 10000000L },
                    { 3, 48800000m, 10m, 2, false, 3, "حرفه‌ای", 524288000L, 50, 48000000L },
                    { 4, 9500000m, 25m, 3, false, 4, "سازمانی", 524288000L, 50, 95000000L }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "ClaimName", "Code", "Name" },
                values: new object[,]
                {
                    { 1, "sa", 1, "مدیر سامانه" },
                    { 2, "srv", 2, "گزارشگر" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BusinessDataItems_BusinessId",
                table: "BusinessDataItems",
                column: "BusinessId");

            migrationBuilder.CreateIndex(
                name: "IX_Businesses_CategoryId",
                table: "Businesses",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Businesses_CityId",
                table: "Businesses",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Businesses_CountryId",
                table: "Businesses",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Businesses_Name",
                table: "Businesses",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessMembers_BusinessId",
                table: "BusinessMembers",
                column: "BusinessId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessMembers_UserId",
                table: "BusinessMembers",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cities_CountryId",
                table: "Cities",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_EnglishName",
                table: "Cities",
                column: "EnglishName");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_Latitude",
                table: "Cities",
                column: "Latitude");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_Longitude",
                table: "Cities",
                column: "Longitude");

            migrationBuilder.CreateIndex(
                name: "IX_Countries_EnglishName",
                table: "Countries",
                column: "EnglishName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Countries_PhoneCode",
                table: "Countries",
                column: "PhoneCode");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_BusinessId",
                table: "Documents",
                column: "BusinessId");

            migrationBuilder.CreateIndex(
                name: "IX_IntegrationInstances_BusinessId_IntegrationId",
                table: "IntegrationInstances",
                columns: new[] { "BusinessId", "IntegrationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IntegrationInstances_BusinessId_IntegrationKey",
                table: "IntegrationInstances",
                columns: new[] { "BusinessId", "IntegrationKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IntegrationInstances_IntegrationId",
                table: "IntegrationInstances",
                column: "IntegrationId");

            migrationBuilder.CreateIndex(
                name: "IX_Integrations_Key",
                table: "Integrations",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_BusinessId",
                table: "Invoices",
                column: "BusinessId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationCosts_Tag",
                table: "OperationCosts",
                column: "Tag");

            migrationBuilder.CreateIndex(
                name: "IX_OperationCosts_Type",
                table: "OperationCosts",
                column: "Type",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_BusinessId",
                table: "Payments",
                column: "BusinessId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_BusinessMemberId",
                table: "Payments",
                column: "BusinessMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_InvoiceId",
                table: "Payments",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_TrackingCode",
                table: "Payments",
                column: "TrackingCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoleUser_UsersId",
                table: "RoleUser",
                column: "UsersId");

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_BusinessId",
                table: "Subscriptions",
                column: "BusinessId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_PlanId",
                table: "Subscriptions",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Users_FacebookUserId",
                table: "Users",
                column: "FacebookUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_GoogleUserId",
                table: "Users",
                column: "GoogleUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_LinkedinUserId",
                table: "Users",
                column: "LinkedinUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_MobileNumber",
                table: "Users",
                column: "MobileNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Wallets_BusinessId",
                table: "Wallets",
                column: "BusinessId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WalletTransactions_WalletId",
                table: "WalletTransactions",
                column: "WalletId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BusinessDataItems");

            migrationBuilder.DropTable(
                name: "DataProtectionKeys");

            migrationBuilder.DropTable(
                name: "Documents");

            migrationBuilder.DropTable(
                name: "IntegrationInstances");

            migrationBuilder.DropTable(
                name: "OperationCosts");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "RoleUser");

            migrationBuilder.DropTable(
                name: "Subscriptions");

            migrationBuilder.DropTable(
                name: "SystemConfigurations");

            migrationBuilder.DropTable(
                name: "WalletTransactions");

            migrationBuilder.DropTable(
                name: "Integrations");

            migrationBuilder.DropTable(
                name: "BusinessMembers");

            migrationBuilder.DropTable(
                name: "Invoices");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Plans");

            migrationBuilder.DropTable(
                name: "Wallets");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Businesses");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Cities");

            migrationBuilder.DropTable(
                name: "Countries");

            migrationBuilder.DropSequence(
                name: "PaymentTrackingCode");
        }
    }
}
