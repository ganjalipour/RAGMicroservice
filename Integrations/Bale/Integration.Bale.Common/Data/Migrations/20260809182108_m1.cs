using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace VatanAI.Integration.Bale.Common.Data.Migrations
{
    /// <inheritdoc />
    public partial class m1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:postgis", ",,");

            migrationBuilder.CreateTable(
                name: "AdminBotChats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CoreUserId = table.Column<int>(type: "integer", nullable: false),
                    BaleUserId = table.Column<long>(type: "bigint", nullable: false),
                    ChatId = table.Column<long>(type: "bigint", nullable: false),
                    MobileNumber = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    UserName = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    FirstName = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp(2) with time zone", precision: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminBotChats", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BusinessBotChats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp(2) with time zone", precision: 2, nullable: false),
                    ChatId = table.Column<long>(type: "bigint", nullable: false),
                    BaleUserId = table.Column<long>(type: "bigint", nullable: false),
                    UserName = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    FirstName = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessBotChats", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BusinessConfigurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BusinessId = table.Column<int>(type: "integer", nullable: false),
                    BotToken = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    IsStarted = table.Column<bool>(type: "boolean", nullable: false),
                    BotStatusChangedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CustomerWelcomeMessage = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    BotVisits = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessConfigurations", x => x.Id);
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
                name: "PlatformBotChats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp(2) with time zone", precision: 2, nullable: false),
                    ChatId = table.Column<long>(type: "bigint", nullable: false),
                    BaleUserId = table.Column<long>(type: "bigint", nullable: false),
                    MobileNumber = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    UserName = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    FirstName = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    BusinessId = table.Column<int>(type: "integer", nullable: true),
                    BusinessMemberId = table.Column<int>(type: "integer", nullable: true),
                    State = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlatformBotChats", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdminBotChats_BaleUserId",
                table: "AdminBotChats",
                column: "BaleUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdminBotChats_CoreUserId",
                table: "AdminBotChats",
                column: "CoreUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdminBotChats_MobileNumber",
                table: "AdminBotChats",
                column: "MobileNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BusinessBotChats_BaleUserId",
                table: "BusinessBotChats",
                column: "BaleUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BusinessConfigurations_BotToken",
                table: "BusinessConfigurations",
                column: "BotToken",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BusinessConfigurations_BusinessId",
                table: "BusinessConfigurations",
                column: "BusinessId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlatformBotChats_BaleUserId",
                table: "PlatformBotChats",
                column: "BaleUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlatformBotChats_BusinessMemberId",
                table: "PlatformBotChats",
                column: "BusinessMemberId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlatformBotChats_MobileNumber",
                table: "PlatformBotChats",
                column: "MobileNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdminBotChats");

            migrationBuilder.DropTable(
                name: "BusinessBotChats");

            migrationBuilder.DropTable(
                name: "BusinessConfigurations");

            migrationBuilder.DropTable(
                name: "DataProtectionKeys");

            migrationBuilder.DropTable(
                name: "PlatformBotChats");
        }
    }
}
