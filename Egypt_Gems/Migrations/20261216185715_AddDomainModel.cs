using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Egypt_Gems.Migrations;

/// <inheritdoc />
public partial class _20261216185715_AddDomainModel : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                CategoryId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categories", x => x.CategoryId);
            });

        migrationBuilder.CreateTable(
            name: "Governorates",
            columns: table => new
            {
                GovernorateId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Governorates", x => x.GovernorateId);
            });

        migrationBuilder.CreateTable(
            name: "Places",
            columns: table => new
            {
                PlaceId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                CategoryId = table.Column<int>(type: "int", nullable: false),
                GovernorateId = table.Column<int>(type: "int", nullable: false),
                City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                EntryPrice = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                OpeningHours = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                LocationUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Places", x => x.PlaceId);
                table.CheckConstraint("CK_Places_EntryPrice", "[EntryPrice] >= 0");
                table.ForeignKey(
                    name: "FK_Places_Categories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Categories",
                    principalColumn: "CategoryId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Places_Governorates_GovernorateId",
                    column: x => x.GovernorateId,
                    principalTable: "Governorates",
                    principalColumn: "GovernorateId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PlaceSuggestions",
            columns: table => new
            {
                SuggestionId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                CategoryId = table.Column<int>(type: "int", nullable: false),
                GovernorateId = table.Column<int>(type: "int", nullable: false),
                City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                EntryPrice = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                LocationUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Pending"),
                AdminNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ReviewedByAdminId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PlaceSuggestions", x => x.SuggestionId);
                table.CheckConstraint("CK_PlaceSuggestions_EntryPrice", "[EntryPrice] >= 0");
                table.CheckConstraint("CK_PlaceSuggestions_Status", "[Status] IN (N'Pending', N'Approved', N'Rejected')");
                table.ForeignKey(
                    name: "FK_PlaceSuggestions_AspNetUsers_ReviewedByAdminId",
                    column: x => x.ReviewedByAdminId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PlaceSuggestions_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PlaceSuggestions_Categories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Categories",
                    principalColumn: "CategoryId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PlaceSuggestions_Governorates_GovernorateId",
                    column: x => x.GovernorateId,
                    principalTable: "Governorates",
                    principalColumn: "GovernorateId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Favorites",
            columns: table => new
            {
                FavoriteId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                PlaceId = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Favorites", x => x.FavoriteId);
                table.ForeignKey(
                    name: "FK_Favorites_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Favorites_Places_PlaceId",
                    column: x => x.PlaceId,
                    principalTable: "Places",
                    principalColumn: "PlaceId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Reviews",
            columns: table => new
            {
                ReviewId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                PlaceId = table.Column<int>(type: "int", nullable: false),
                Rating = table.Column<int>(type: "int", nullable: false),
                Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Reviews", x => x.ReviewId);
                table.CheckConstraint("CK_Reviews_Rating", "[Rating] BETWEEN 1 AND 5");
                table.ForeignKey(
                    name: "FK_Reviews_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Reviews_Places_PlaceId",
                    column: x => x.PlaceId,
                    principalTable: "Places",
                    principalColumn: "PlaceId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            table: "Categories",
            columns: new[] { "CategoryId", "Description", "Name" },
            values: new object[,]
            {
                { 1, null, "Historical" },
                { 2, null, "Natural" },
                { 3, null, "Religious" },
                { 4, null, "Entertainment" }
            });

        migrationBuilder.InsertData(
            table: "Governorates",
            columns: new[] { "GovernorateId", "Name" },
            values: new object[,]
            {
                { 1, "Cairo" },
                { 2, "Giza" },
                { 3, "Alexandria" },
                { 4, "Dakahlia" },
                { 5, "Red Sea" },
                { 6, "Beheira" },
                { 7, "Fayoum" },
                { 8, "Gharbia" },
                { 9, "Ismailia" },
                { 10, "Monufia" },
                { 11, "Minya" },
                { 12, "Qalyubia" },
                { 13, "New Valley" },
                { 14, "Suez" },
                { 15, "Aswan" },
                { 16, "Assiut" },
                { 17, "Beni Suef" },
                { 18, "Port Said" },
                { 19, "Damietta" },
                { 20, "Sharqia" },
                { 21, "South Sinai" },
                { 22, "Kafr El Sheikh" },
                { 23, "Matrouh" },
                { 24, "Luxor" },
                { 25, "Qena" },
                { 26, "North Sinai" },
                { 27, "Sohag" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Categories_Name",
            table: "Categories",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Favorites_PlaceId",
            table: "Favorites",
            column: "PlaceId");

        migrationBuilder.CreateIndex(
            name: "IX_Favorites_UserId_PlaceId",
            table: "Favorites",
            columns: new[] { "UserId", "PlaceId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Governorates_Name",
            table: "Governorates",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Places_CategoryId",
            table: "Places",
            column: "CategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Places_GovernorateId",
            table: "Places",
            column: "GovernorateId");

        migrationBuilder.CreateIndex(
            name: "IX_PlaceSuggestions_CategoryId",
            table: "PlaceSuggestions",
            column: "CategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_PlaceSuggestions_GovernorateId",
            table: "PlaceSuggestions",
            column: "GovernorateId");

        migrationBuilder.CreateIndex(
            name: "IX_PlaceSuggestions_ReviewedByAdminId",
            table: "PlaceSuggestions",
            column: "ReviewedByAdminId");

        migrationBuilder.CreateIndex(
            name: "IX_PlaceSuggestions_UserId",
            table: "PlaceSuggestions",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Reviews_PlaceId",
            table: "Reviews",
            column: "PlaceId");

        migrationBuilder.CreateIndex(
            name: "IX_Reviews_UserId_PlaceId",
            table: "Reviews",
            columns: new[] { "UserId", "PlaceId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Favorites");

        migrationBuilder.DropTable(
            name: "PlaceSuggestions");

        migrationBuilder.DropTable(
            name: "Reviews");

        migrationBuilder.DropTable(
            name: "Places");

        migrationBuilder.DropTable(
            name: "Categories");

        migrationBuilder.DropTable(
            name: "Governorates");
    }
}
