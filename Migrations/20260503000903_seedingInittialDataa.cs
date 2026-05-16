using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SyncSyntax.Migrations
{
    /// <inheritdoc />
    public partial class seedingInittialDataa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "ss", "Technology" },
                    { 2, "mm", "Health" },
                    { 3, "aa", "Lifestyle" }
                });

            migrationBuilder.InsertData(
                table: "Posts",
                columns: new[] { "Id", "Author", "CategoryId", "Content", "FeatureImagePath", "Title", "myProperty", "publishDate" },
                values: new object[,]
                {
                    { 1, "John Doe", 1, "Artificial Intelligence is transforming the world...", "", "The Future of AI", 0, new DateTime(2026, 5, 2, 17, 9, 2, 412, DateTimeKind.Local).AddTicks(3175) },
                    { 2, "Jane Smith", 2, "Maintaining a healthy lifestyle is crucial...", "", "Healthy Living Tips", 0, new DateTime(2026, 5, 2, 17, 9, 2, 416, DateTimeKind.Local).AddTicks(7125) },
                    { 3, "Emily Johnson", 3, "Discover the best travel spots for the upcoming year...", "", "Top Travel Destinations for 2024", 0, new DateTime(2026, 5, 2, 17, 9, 2, 416, DateTimeKind.Local).AddTicks(7154) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
