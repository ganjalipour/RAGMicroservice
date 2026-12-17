using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VatanAI.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class m2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Users_BaleUserId",
                table: "Users",
                column: "BaleUserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_BaleUserId",
                table: "Users");
        }
    }
}
