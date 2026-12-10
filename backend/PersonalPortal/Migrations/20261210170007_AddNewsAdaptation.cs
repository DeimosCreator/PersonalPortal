using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace PersonalPortal.Migrations
{
    /// <inheritdoc />
    public partial class AddNewsAdaptation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NewsAdaptationStates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProfileKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    InterestMatchWeight = table.Column<double>(type: "double precision", nullable: false),
                    RecencyWeight = table.Column<double>(type: "double precision", nullable: false),
                    ProfileAffinityWeight = table.Column<double>(type: "double precision", nullable: false),
                    CategoryAdjustments = table.Column<string>(type: "text", nullable: false),
                    SourceAdjustments = table.Column<string>(type: "text", nullable: false),
                    KeywordAdjustments = table.Column<string>(type: "text", nullable: false),
                    PositiveFeedbackCount = table.Column<int>(type: "integer", nullable: false),
                    NegativeFeedbackCount = table.Column<int>(type: "integer", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NewsAdaptationStates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NewsFeedbacks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProfileKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ArticleId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    SourceName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Reaction = table.Column<int>(type: "integer", nullable: false),
                    Keywords = table.Column<List<string>>(type: "text[]", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NewsFeedbacks", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NewsAdaptationStates_ProfileKey",
                table: "NewsAdaptationStates",
                column: "ProfileKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NewsFeedbacks_ProfileKey_ArticleId",
                table: "NewsFeedbacks",
                columns: new[] { "ProfileKey", "ArticleId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NewsAdaptationStates");

            migrationBuilder.DropTable(
                name: "NewsFeedbacks");
        }
    }
}
