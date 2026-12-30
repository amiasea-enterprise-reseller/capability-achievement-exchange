using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Amiasea.Reseller.AchievementExchange.Data.Migration.Migrations;

/// <inheritdoc />
public partial class _20261229120744_InitialCreate : Microsoft.EntityFrameworkCore.Migrations.Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "Exchange");

        migrationBuilder.CreateTable(
            name: "Achievements",
            schema: "Exchange",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SourceCapability = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CorrelationId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                TraceId = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                SpanId = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Achievements", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "QualifiedListingAchievements",
            schema: "Exchange",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                ListingId = table.Column<int>(type: "int", nullable: false),
                CampaignId = table.Column<int>(type: "int", nullable: false),
                Reason = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                ItemizedProductsJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_QualifiedListingAchievements", x => x.Id);
                table.ForeignKey(
                    name: "FK_QualifiedListingAchievements_Achievements_Id",
                    column: x => x.Id,
                    principalSchema: "Exchange",
                    principalTable: "Achievements",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "QualifiedListingAchievements",
            schema: "Exchange");

        migrationBuilder.DropTable(
            name: "Achievements",
            schema: "Exchange");
    }
}
