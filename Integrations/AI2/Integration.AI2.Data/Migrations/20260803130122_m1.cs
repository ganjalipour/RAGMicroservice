using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using Pgvector;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VatanAI.Integration.AI2.Data.Migrations
{
    /// <inheritdoc />
    public partial class m1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:postgis", ",,")
                .Annotation("Npgsql:PostgresExtension:vector", ",,");

            migrationBuilder.CreateTable(
                name: "AiProviders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Key = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AiProviders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Conversations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BusinessId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: true),
                    Key = table.Column<string>(type: "text", nullable: false),
                    ConversationId = table.Column<string>(type: "text", nullable: true),
                    Summary = table.Column<string>(type: "text", nullable: true),
                    LastConversationDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastSummarizationDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conversations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Documents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Content = table.Column<string>(type: "text", nullable: false),
                    Embedding = table.Column<Vector>(type: "vector(1536)", nullable: false),
                    NormalizedContent = table.Column<string>(type: "text", nullable: false),
                    Source = table.Column<int>(type: "integer", nullable: false),
                    BusinessId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AiModels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AiProviderId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Discriminator = table.Column<string>(type: "character varying(34)", maxLength: 34, nullable: false),
                    OperationType = table.Column<int>(type: "integer", nullable: true),
                    ImageGenerationOperationType = table.Column<int>(type: "integer", nullable: true),
                    SpeechToTextOperationType = table.Column<int>(type: "integer", nullable: true),
                    TextToSpeechOperationType = table.Column<int>(type: "integer", nullable: true),
                    InputOperationType = table.Column<int>(type: "integer", nullable: true),
                    OutputOperationType = table.Column<int>(type: "integer", nullable: true),
                    VisionOperationType = table.Column<int>(type: "integer", nullable: true),
                    VideoGenerationOperationType = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AiModels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AiModels_AiProviders_AiProviderId",
                        column: x => x.AiProviderId,
                        principalTable: "AiProviders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BusinessAIConfigurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BusinessId = table.Column<int>(type: "integer", nullable: false),
                    TextAiModelId = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    SummarizeConversations = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessAIConfigurations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BusinessAIConfigurations_AiModels_TextAiModelId",
                        column: x => x.TextAiModelId,
                        principalTable: "AiModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AiProviders",
                columns: new[] { "Id", "IsActive", "Key", "Name" },
                values: new object[,]
                {
                    { 1, true, 1, "OpenAI" },
                    { 2, true, 3, "Anthropic" },
                    { 3, true, 2, "Google" },
                    { 4, true, 6, "Mistral" },
                    { 5, true, 5, "Groq" },
                    { 6, true, 4, "DeepSeek" }
                });

            migrationBuilder.InsertData(
                table: "AiModels",
                columns: new[] { "Id", "AiProviderId", "Discriminator", "DisplayName", "IsActive", "Name", "OperationType" },
                values: new object[,]
                {
                    { 1000, 1, "EmbeddingAiModel", "Text Embedding 3 Small", true, "text-embedding-3-small", 10100 },
                    { 1001, 1, "EmbeddingAiModel", "Text Embedding 3 Large", true, "text-embedding-3-large", 10101 },
                    { 1002, 1, "EmbeddingAiModel", "Text Embedding Ada 002", true, "text-embedding-ada-002", 10102 }
                });

            migrationBuilder.InsertData(
                table: "AiModels",
                columns: new[] { "Id", "AiProviderId", "Discriminator", "DisplayName", "InputOperationType", "IsActive", "Name", "OutputOperationType", "VisionOperationType" },
                values: new object[,]
                {
                    { 1003, 1, "TextAiModel", "GPT-4o", 10110, true, "gpt-4o", 10111, 10150 },
                    { 1004, 1, "TextAiModel", "GPT-4.1 Mini", 10112, true, "gpt-4.1-mini", 10113, 10151 },
                    { 1005, 1, "TextAiModel", "GPT-4 Turbo", 10114, true, "gpt-4-turbo", 10115, null },
                    { 1006, 1, "TextAiModel", "GPT-4", 10116, true, "gpt-4", 10117, null },
                    { 1007, 1, "TextAiModel", "GPT-3.5 Turbo", 10118, true, "gpt-3.5-turbo", 10119, null },
                    { 1008, 1, "TextAiModel", "o1", 10120, true, "o1", 10121, null },
                    { 1009, 1, "TextAiModel", "o1 Mini", 10122, true, "o1-mini", 10123, null },
                    { 2000, 2, "TextAiModel", "Gemini 2.5 Flash", 10200, true, "gemini-2.5-flash", 10201, null },
                    { 2001, 2, "TextAiModel", "Gemini 2.5 Pro", 10202, true, "gemini-2.5-pro", 10203, null },
                    { 2401, 6, "TextAiModel", "Mistral Small", 10602, true, "mistral-small", 10603, null },
                    { 3000, 3, "TextAiModel", "Claude Sonnet", 10300, true, "claude-sonnet", 10301, 10350 },
                    { 3001, 3, "TextAiModel", "Claude Opus", 10302, true, "claude-opus", 10303, 10350 },
                    { 3002, 3, "TextAiModel", "Claude Haiku", 10304, true, "claude-haiku", 10305, 10350 },
                    { 4000, 4, "TextAiModel", "DeepSeek Chat", 10400, true, "deepseek-chat", 10401, null },
                    { 4001, 4, "TextAiModel", "DeepSeek Reasoner", 10402, true, "deepseek-reasoner", 10403, null },
                    { 5000, 5, "TextAiModel", "Grok 2", 10500, true, "grok-2", 10501, null },
                    { 5001, 5, "TextAiModel", "Grok 2 Mini", 10502, true, "grok-2-mini", 10503, null },
                    { 6000, 6, "TextAiModel", "Mistral Large", 10600, true, "mistral-large", 10601, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AiModels_AiProviderId",
                table: "AiModels",
                column: "AiProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessAIConfigurations_BusinessId",
                table: "BusinessAIConfigurations",
                column: "BusinessId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BusinessAIConfigurations_TextAiModelId",
                table: "BusinessAIConfigurations",
                column: "TextAiModelId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_BusinessId",
                table: "Conversations",
                column: "BusinessId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_BusinessId_UserId",
                table: "Conversations",
                columns: new[] { "BusinessId", "UserId" });

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_Key",
                table: "Conversations",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_UserId",
                table: "Conversations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_BusinessId",
                table: "Documents",
                column: "BusinessId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BusinessAIConfigurations");

            migrationBuilder.DropTable(
                name: "Conversations");

            migrationBuilder.DropTable(
                name: "Documents");

            migrationBuilder.DropTable(
                name: "AiModels");

            migrationBuilder.DropTable(
                name: "AiProviders");
        }
    }
}
