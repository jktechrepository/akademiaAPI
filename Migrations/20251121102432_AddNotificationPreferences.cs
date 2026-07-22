using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace akademiaAPI.Migrations
{
    public partial class AddNotificationPreferences : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NotificationPreferences",
                columns: table => new
                {
                    IdPreference = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdUtilisateur = table.Column<int>(type: "int", nullable: false),
                    TypeNotification = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ActiverBDD = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ActiverPush = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ActiverSignalR = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ActiverEmail = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ActiverSMS = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Frequence = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    HeureDebut = table.Column<TimeSpan>(type: "time(6)", nullable: true),
                    HeureFin = table.Column<TimeSpan>(type: "time(6)", nullable: true),
                    ActiverWeekend = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DateModification = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Statut = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificationPreferences", x => x.IdPreference);
                    table.ForeignKey(
                        name: "FK_NotificationPreferences_Utilisateurs_IdUtilisateur",
                        column: x => x.IdUtilisateur,
                        principalTable: "Utilisateurs",
                        principalColumn: "IdUtilisateur",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 1,
                column: "DateCreation",
                value: new DateTime(2025, 11, 21, 12, 24, 31, 412, DateTimeKind.Local).AddTicks(380));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 2,
                column: "DateCreation",
                value: new DateTime(2025, 11, 21, 12, 24, 31, 412, DateTimeKind.Local).AddTicks(390));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 3,
                column: "DateCreation",
                value: new DateTime(2025, 11, 21, 12, 24, 31, 412, DateTimeKind.Local).AddTicks(390));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 4,
                column: "DateCreation",
                value: new DateTime(2025, 11, 21, 12, 24, 31, 412, DateTimeKind.Local).AddTicks(400));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 5,
                column: "DateCreation",
                value: new DateTime(2025, 11, 21, 12, 24, 31, 412, DateTimeKind.Local).AddTicks(400));

            migrationBuilder.CreateIndex(
                name: "IX_NotificationPreferences_IdUtilisateur",
                table: "NotificationPreferences",
                column: "IdUtilisateur");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NotificationPreferences");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 1,
                column: "DateCreation",
                value: new DateTime(2025, 11, 18, 7, 4, 9, 635, DateTimeKind.Local).AddTicks(5280));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 2,
                column: "DateCreation",
                value: new DateTime(2025, 11, 18, 7, 4, 9, 635, DateTimeKind.Local).AddTicks(5280));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 3,
                column: "DateCreation",
                value: new DateTime(2025, 11, 18, 7, 4, 9, 635, DateTimeKind.Local).AddTicks(5290));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 4,
                column: "DateCreation",
                value: new DateTime(2025, 11, 18, 7, 4, 9, 635, DateTimeKind.Local).AddTicks(5290));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 5,
                column: "DateCreation",
                value: new DateTime(2025, 11, 18, 7, 4, 9, 635, DateTimeKind.Local).AddTicks(5300));
        }
    }
}
