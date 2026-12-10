using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace PersonalPortal.Migrations
{
    /// <inheritdoc />
    public partial class AddEntertainmentLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DailyTarotDraws",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProfileKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    CardId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CardName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ArcanaNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    IsReversed = table.Column<bool>(type: "boolean", nullable: false),
                    Meaning = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Advice = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    DrawCount = table.Column<int>(type: "integer", nullable: false),
                    DrawnAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyTarotDraws", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DiceRollLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProfileKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Sides = table.Column<int>(type: "integer", nullable: false),
                    Value = table.Column<int>(type: "integer", nullable: false),
                    Interpretation = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    RolledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiceRollLogs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DailyTarotDraws_ProfileKey_Date",
                table: "DailyTarotDraws",
                columns: new[] { "ProfileKey", "Date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DiceRollLogs_ProfileKey_Date",
                table: "DiceRollLogs",
                columns: new[] { "ProfileKey", "Date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DailyTarotDraws");

            migrationBuilder.DropTable(
                name: "DiceRollLogs");
        }
    }
}
