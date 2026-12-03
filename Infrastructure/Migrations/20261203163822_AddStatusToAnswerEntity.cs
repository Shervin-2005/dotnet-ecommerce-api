using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStatusToAnswerEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "ProductQuestionAnswer",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_ProductQuestionAnswer_ProductQuestionId_Status_CreatedAt",
                table: "ProductQuestionAnswer",
                columns: new[] { "ProductQuestionId", "Status", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductQuestionAnswer_ProductQuestionId_Status_CreatedAt",
                table: "ProductQuestionAnswer");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "ProductQuestionAnswer");
        }
    }
}
