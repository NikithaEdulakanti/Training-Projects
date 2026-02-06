using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalBedManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBedLocationToWaitingList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Beds",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastStatusUpdate",
                value: new DateTime(2026, 1, 29, 1, 35, 30, 997, DateTimeKind.Utc).AddTicks(8042));

            migrationBuilder.UpdateData(
                table: "Beds",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastStatusUpdate",
                value: new DateTime(2026, 1, 29, 1, 35, 30, 997, DateTimeKind.Utc).AddTicks(8048));

            migrationBuilder.UpdateData(
                table: "Beds",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastStatusUpdate",
                value: new DateTime(2026, 1, 29, 1, 35, 30, 997, DateTimeKind.Utc).AddTicks(8050));

            migrationBuilder.UpdateData(
                table: "Beds",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastStatusUpdate",
                value: new DateTime(2026, 1, 29, 1, 35, 30, 997, DateTimeKind.Utc).AddTicks(8052));

            migrationBuilder.UpdateData(
                table: "Beds",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastStatusUpdate",
                value: new DateTime(2026, 1, 29, 1, 35, 30, 997, DateTimeKind.Utc).AddTicks(8053));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
    }
}
