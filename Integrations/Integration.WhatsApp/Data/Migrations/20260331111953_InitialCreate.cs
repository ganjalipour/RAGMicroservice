using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace VatanAI.Integration.WhatsApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "whatsapp_conversations",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    business_id = table.Column<int>(type: "integer", nullable: false),
                    customer_phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    customer_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ai_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    is_handoff = table.Column<bool>(type: "boolean", nullable: false),
                    assigned_user_id = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    last_message_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    resolved_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    unread_count = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_whatsapp_conversations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "whatsapp_messages",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    conversation_id = table.Column<int>(type: "integer", nullable: false),
                    direction = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    whatsapp_message_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    message_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    content = table.Column<string>(type: "text", nullable: true),
                    media_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    media_mime_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    media_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    caption = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    interactive_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    interactive_title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    sent_by_user_id = table.Column<int>(type: "integer", nullable: true),
                    sent_by_ai = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    delivered_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    read_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    error_message = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_whatsapp_messages", x => x.id);
                    table.ForeignKey(
                        name: "FK_whatsapp_messages_whatsapp_conversations_conversation_id",
                        column: x => x.conversation_id,
                        principalTable: "whatsapp_conversations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppConversations_Business_Phone",
                table: "whatsapp_conversations",
                columns: new[] { "business_id", "customer_phone" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppConversations_Business_Status_LastMessage",
                table: "whatsapp_conversations",
                columns: new[] { "business_id", "status", "last_message_at" });

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppConversations_BusinessId",
                table: "whatsapp_conversations",
                column: "business_id");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppConversations_LastMessageAt",
                table: "whatsapp_conversations",
                column: "last_message_at");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppConversations_Status",
                table: "whatsapp_conversations",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppMessages_ConversationId",
                table: "whatsapp_messages",
                column: "conversation_id");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppMessages_CreatedAt",
                table: "whatsapp_messages",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppMessages_WhatsAppMessageId",
                table: "whatsapp_messages",
                column: "whatsapp_message_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "whatsapp_messages");

            migrationBuilder.DropTable(
                name: "whatsapp_conversations");
        }
    }
}
