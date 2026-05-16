using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SyncSyntax.Migrations
{
    /// <inheritdoc />
    public partial class seedingInittialDataaa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FeatureImagePath", "publishDate" },
                values: new object[] { "tech-image-Jpg", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FeatureImagePath", "publishDate" },
                values: new object[] { "Healthy-image-Jp", new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FeatureImagePath", "publishDate" },
                values: new object[] { "lifeStyle-image-Jp", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FeatureImagePath", "publishDate" },
                values: new object[] { "", new DateTime(2026, 5, 2, 17, 9, 2, 412, DateTimeKind.Local).AddTicks(3175) });

            migrationBuilder.UpdateData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FeatureImagePath", "publishDate" },
                values: new object[] { "", new DateTime(2026, 5, 2, 17, 9, 2, 416, DateTimeKind.Local).AddTicks(7125) });

            migrationBuilder.UpdateData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FeatureImagePath", "publishDate" },
                values: new object[] { "", new DateTime(2026, 5, 2, 17, 9, 2, 416, DateTimeKind.Local).AddTicks(7154) });
        }
    }
}
