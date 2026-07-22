using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace akademiaAPI.Migrations
{
    public partial class RemoveUniqueIndexFromUserRoleIsPrimary : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserRoles_IdUtilisateur_IsPrimary",
                table: "UserRoles");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 1,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 8, 30, 31, 210, DateTimeKind.Local).AddTicks(6740));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 2,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 8, 30, 31, 210, DateTimeKind.Local).AddTicks(6750));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 3,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 8, 30, 31, 210, DateTimeKind.Local).AddTicks(6750));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 4,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 8, 30, 31, 210, DateTimeKind.Local).AddTicks(6900));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 5,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 8, 30, 31, 210, DateTimeKind.Local).AddTicks(6900));

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_IdUtilisateur_IsPrimary",
                table: "UserRoles",
                columns: new[] { "IdUtilisateur", "IsPrimary" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserRoles_IdUtilisateur_IsPrimary",
                table: "UserRoles");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 1,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 7, 16, 35, 434, DateTimeKind.Local).AddTicks(9050));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 2,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 7, 16, 35, 434, DateTimeKind.Local).AddTicks(9050));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 3,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 7, 16, 35, 434, DateTimeKind.Local).AddTicks(9060));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 4,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 7, 16, 35, 434, DateTimeKind.Local).AddTicks(9060));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 5,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 7, 16, 35, 434, DateTimeKind.Local).AddTicks(9060));

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_IdUtilisateur_IsPrimary",
                table: "UserRoles",
                columns: new[] { "IdUtilisateur", "IsPrimary" },
                unique: true,
                filter: "IsPrimary = 1");
        }
    }
}
