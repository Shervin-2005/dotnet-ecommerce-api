using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddQAndAWithReactionEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReviewReactions_ProductReview_ProductReviewId",
                table: "ReviewReactions");

            migrationBuilder.DropForeignKey(
                name: "FK_ReviewReports_ProductReview_ProductReviewId",
                table: "ReviewReports");

            migrationBuilder.DropTable(
                name: "ProductReview");

            migrationBuilder.CreateTable(
                name: "ProductQuestion",
                columns: table => new
                {
                    ProductQuestionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProductId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Question = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ProductId1 = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductQuestion", x => x.ProductQuestionId);
                    table.ForeignKey(
                        name: "FK_ProductQuestion_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductQuestion_Products_ProductId1",
                        column: x => x.ProductId1,
                        principalTable: "Products",
                        principalColumn: "ProductId");
                    table.ForeignKey(
                        name: "FK_ProductQuestion_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Review",
                columns: table => new
                {
                    ProductReviewId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProductId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Rating = table.Column<int>(type: "integer", nullable: false),
                    Comment = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Review", x => x.ProductReviewId);
                    table.CheckConstraint("CK_ProductReview_Rating_Range", "\"Rating\" >= 1 AND \"Rating\" <= 5");
                    table.ForeignKey(
                        name: "FK_Review_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Review_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductQuestionAnswer",
                columns: table => new
                {
                    ProductQuestionAnswerId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProductQuestionId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Answer = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    IsOfficial = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductQuestionAnswer", x => x.ProductQuestionAnswerId);
                    table.ForeignKey(
                        name: "FK_ProductQuestionAnswer_ProductQuestion_ProductQuestionId",
                        column: x => x.ProductQuestionId,
                        principalTable: "ProductQuestion",
                        principalColumn: "ProductQuestionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductQuestionAnswer_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductQuestionReactions",
                columns: table => new
                {
                    ProductQuestionReactionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProductQuestionId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    IsLike = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductQuestionReactions", x => x.ProductQuestionReactionId);
                    table.ForeignKey(
                        name: "FK_ProductQuestionReactions_ProductQuestion_ProductQuestionId",
                        column: x => x.ProductQuestionId,
                        principalTable: "ProductQuestion",
                        principalColumn: "ProductQuestionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductQuestionReactions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductQuestionAnswerReactions",
                columns: table => new
                {
                    ProductQuestionAnswerReactionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProductQuestionAnswerId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    IsLike = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductQuestionAnswerReactions", x => x.ProductQuestionAnswerReactionId);
                    table.ForeignKey(
                        name: "FK_ProductQuestionAnswerReactions_ProductQuestionAnswer_Produc~",
                        column: x => x.ProductQuestionAnswerId,
                        principalTable: "ProductQuestionAnswer",
                        principalColumn: "ProductQuestionAnswerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductQuestionAnswerReactions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductQuestion_ProductId_Status_CreatedAt",
                table: "ProductQuestion",
                columns: new[] { "ProductId", "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductQuestion_ProductId1",
                table: "ProductQuestion",
                column: "ProductId1");

            migrationBuilder.CreateIndex(
                name: "IX_ProductQuestion_UserId",
                table: "ProductQuestion",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductQuestionAnswer_ProductQuestionId_CreatedAt",
                table: "ProductQuestionAnswer",
                columns: new[] { "ProductQuestionId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductQuestionAnswer_UserId",
                table: "ProductQuestionAnswer",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductQuestionAnswerReactions_ProductQuestionAnswerId_IsLi~",
                table: "ProductQuestionAnswerReactions",
                columns: new[] { "ProductQuestionAnswerId", "IsLike" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductQuestionAnswerReactions_ProductQuestionAnswerId_User~",
                table: "ProductQuestionAnswerReactions",
                columns: new[] { "ProductQuestionAnswerId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductQuestionAnswerReactions_UserId",
                table: "ProductQuestionAnswerReactions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductQuestionReactions_ProductQuestionId_IsLike",
                table: "ProductQuestionReactions",
                columns: new[] { "ProductQuestionId", "IsLike" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductQuestionReactions_ProductQuestionId_UserId",
                table: "ProductQuestionReactions",
                columns: new[] { "ProductQuestionId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductQuestionReactions_UserId",
                table: "ProductQuestionReactions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Review_ProductId_UserId",
                table: "Review",
                columns: new[] { "ProductId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Review_UserId",
                table: "Review",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewReactions_Review_ProductReviewId",
                table: "ReviewReactions",
                column: "ProductReviewId",
                principalTable: "Review",
                principalColumn: "ProductReviewId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewReports_Review_ProductReviewId",
                table: "ReviewReports",
                column: "ProductReviewId",
                principalTable: "Review",
                principalColumn: "ProductReviewId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReviewReactions_Review_ProductReviewId",
                table: "ReviewReactions");

            migrationBuilder.DropForeignKey(
                name: "FK_ReviewReports_Review_ProductReviewId",
                table: "ReviewReports");

            migrationBuilder.DropTable(
                name: "ProductQuestionAnswerReactions");

            migrationBuilder.DropTable(
                name: "ProductQuestionReactions");

            migrationBuilder.DropTable(
                name: "Review");

            migrationBuilder.DropTable(
                name: "ProductQuestionAnswer");

            migrationBuilder.DropTable(
                name: "ProductQuestion");

            migrationBuilder.CreateTable(
                name: "ProductReview",
                columns: table => new
                {
                    ProductReviewId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProductId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Comment = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Rating = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductReview", x => x.ProductReviewId);
                    table.CheckConstraint("CK_ProductReview_Rating_Range", "\"Rating\" >= 1 AND \"Rating\" <= 5");
                    table.ForeignKey(
                        name: "FK_ProductReview_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductReview_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductReview_ProductId_UserId",
                table: "ProductReview",
                columns: new[] { "ProductId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductReview_UserId",
                table: "ProductReview",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewReactions_ProductReview_ProductReviewId",
                table: "ReviewReactions",
                column: "ProductReviewId",
                principalTable: "ProductReview",
                principalColumn: "ProductReviewId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewReports_ProductReview_ProductReviewId",
                table: "ReviewReports",
                column: "ProductReviewId",
                principalTable: "ProductReview",
                principalColumn: "ProductReviewId",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
