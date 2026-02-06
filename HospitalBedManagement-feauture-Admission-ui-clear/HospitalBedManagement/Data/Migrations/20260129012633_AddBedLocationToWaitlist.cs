using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalBedManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBedLocationToWaitlist : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BedLocation",
                table: "WaitingList",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Beds",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastStatusUpdate",
                value: new DateTime(2026, 1, 29, 1, 26, 33, 69, DateTimeKind.Utc).AddTicks(1056));

            migrationBuilder.UpdateData(
                table: "Beds",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastStatusUpdate",
                value: new DateTime(2026, 1, 29, 1, 26, 33, 69, DateTimeKind.Utc).AddTicks(1063));

            migrationBuilder.UpdateData(
                table: "Beds",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastStatusUpdate",
                value: new DateTime(2026, 1, 29, 1, 26, 33, 69, DateTimeKind.Utc).AddTicks(1066));

            migrationBuilder.UpdateData(
                table: "Beds",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastStatusUpdate",
                value: new DateTime(2026, 1, 29, 1, 26, 33, 69, DateTimeKind.Utc).AddTicks(1067));

            migrationBuilder.UpdateData(
                table: "Beds",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastStatusUpdate",
                value: new DateTime(2026, 1, 29, 1, 26, 33, 69, DateTimeKind.Utc).AddTicks(1069));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BedLocation",
                table: "WaitingList");

            migrationBuilder.UpdateData(
                table: "Beds",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastStatusUpdate",
                value: new DateTime(2026, 1, 27, 17, 15, 59, 153, DateTimeKind.Utc).AddTicks(8541));

            migrationBuilder.UpdateData(
                table: "Beds",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastStatusUpdate",
                value: new DateTime(2026, 1, 27, 17, 15, 59, 153, DateTimeKind.Utc).AddTicks(8548));

            migrationBuilder.UpdateData(
                table: "Beds",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastStatusUpdate",
                value: new DateTime(2026, 1, 27, 17, 15, 59, 153, DateTimeKind.Utc).AddTicks(8550));

            migrationBuilder.UpdateData(
                table: "Beds",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastStatusUpdate",
                value: new DateTime(2026, 1, 27, 17, 15, 59, 153, DateTimeKind.Utc).AddTicks(8551));

            migrationBuilder.UpdateData(
                table: "Beds",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastStatusUpdate",
                value: new DateTime(2026, 1, 27, 17, 15, 59, 153, DateTimeKind.Utc).AddTicks(8553));
        }
    }
}
