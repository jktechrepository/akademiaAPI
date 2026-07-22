using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace akademiaAPI.Migrations
{
    public partial class AddPaiementCrashed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "UserPermissions");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropIndex(
                name: "IX_UserRoles_IdUtilisateur_IsPrimary",
                table: "UserRoles");

            migrationBuilder.CreateTable(
                name: "PaiementsCrashed",
                columns: table => new
                {
                    IdPaiementCrashed = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    DatePaiement = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Montant = table.Column<double>(type: "double", nullable: true),
                    Devise = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ModePaiement = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    StatutPaiement = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NomCompletEtudiantOriginal = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LibelleFraisOriginal = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ErreursJson = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NumeroLigne = table.Column<int>(type: "int", nullable: false),
                    NomFichier = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IdUtilisateur = table.Column<int>(type: "int", nullable: true),
                    IdUniversite = table.Column<int>(type: "int", nullable: true),
                    ReferenceTransaction = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    JustificatifUrl = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Commentaire = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DateEchec = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    EstCorrige = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    DateCorrection = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    UtilisateurIdUtilisateur = table.Column<int>(type: "int", nullable: true),
                    UniversiteIdUniversite = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaiementsCrashed", x => x.IdPaiementCrashed);
                    table.ForeignKey(
                        name: "FK_PaiementsCrashed_Universites_UniversiteIdUniversite",
                        column: x => x.UniversiteIdUniversite,
                        principalTable: "Universites",
                        principalColumn: "IdUniversite");
                    table.ForeignKey(
                        name: "FK_PaiementsCrashed_Utilisateurs_UtilisateurIdUtilisateur",
                        column: x => x.UtilisateurIdUtilisateur,
                        principalTable: "Utilisateurs",
                        principalColumn: "IdUtilisateur");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 1,
                column: "DateCreation",
                value: new DateTime(2025, 12, 18, 10, 24, 12, 154, DateTimeKind.Local).AddTicks(9480));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 2,
                column: "DateCreation",
                value: new DateTime(2025, 12, 18, 10, 24, 12, 154, DateTimeKind.Local).AddTicks(9490));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 3,
                column: "DateCreation",
                value: new DateTime(2025, 12, 18, 10, 24, 12, 154, DateTimeKind.Local).AddTicks(9540));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 4,
                column: "DateCreation",
                value: new DateTime(2025, 12, 18, 10, 24, 12, 154, DateTimeKind.Local).AddTicks(9550));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 5,
                column: "DateCreation",
                value: new DateTime(2025, 12, 18, 10, 24, 12, 154, DateTimeKind.Local).AddTicks(9560));

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_IdUtilisateur_IsPrimary",
                table: "UserRoles",
                columns: new[] { "IdUtilisateur", "IsPrimary" },
                unique: true,
                filter: "IsPrimary = 1");

            migrationBuilder.CreateIndex(
                name: "IX_PaiementsCrashed_UniversiteIdUniversite",
                table: "PaiementsCrashed",
                column: "UniversiteIdUniversite");

            migrationBuilder.CreateIndex(
                name: "IX_PaiementsCrashed_UtilisateurIdUtilisateur",
                table: "PaiementsCrashed",
                column: "UtilisateurIdUtilisateur");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PaiementsCrashed");

            migrationBuilder.DropIndex(
                name: "IX_UserRoles_IdUtilisateur_IsPrimary",
                table: "UserRoles");

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    IdPermission = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Action = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Categorie = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DateCreation = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DateModification = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Description = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Nom = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Resource = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Statut = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.IdPermission);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    IdRolePermission = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdPermission = table.Column<int>(type: "int", nullable: false),
                    IdRole = table.Column<int>(type: "int", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DateModification = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    IsGranted = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => x.IdRolePermission);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_IdPermission",
                        column: x => x.IdPermission,
                        principalTable: "Permissions",
                        principalColumn: "IdPermission",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_IdRole",
                        column: x => x.IdRole,
                        principalTable: "Roles",
                        principalColumn: "IdRole",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "UserPermissions",
                columns: table => new
                {
                    IdUserPermission = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdPermission = table.Column<int>(type: "int", nullable: false),
                    IdUtilisateur = table.Column<int>(type: "int", nullable: false),
                    Commentaire = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DateCreation = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DateExpiration = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    DateModification = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    IsGranted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Scope = table.Column<string>(type: "json", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPermissions", x => x.IdUserPermission);
                    table.ForeignKey(
                        name: "FK_UserPermissions_Permissions_IdPermission",
                        column: x => x.IdPermission,
                        principalTable: "Permissions",
                        principalColumn: "IdPermission",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserPermissions_Utilisateurs_IdUtilisateur",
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
                value: new DateTime(2025, 11, 25, 16, 58, 36, 487, DateTimeKind.Local).AddTicks(3040));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 2,
                column: "DateCreation",
                value: new DateTime(2025, 11, 25, 16, 58, 36, 487, DateTimeKind.Local).AddTicks(3040));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 3,
                column: "DateCreation",
                value: new DateTime(2025, 11, 25, 16, 58, 36, 487, DateTimeKind.Local).AddTicks(3050));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 4,
                column: "DateCreation",
                value: new DateTime(2025, 11, 25, 16, 58, 36, 487, DateTimeKind.Local).AddTicks(3060));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 5,
                column: "DateCreation",
                value: new DateTime(2025, 11, 25, 16, 58, 36, 487, DateTimeKind.Local).AddTicks(3060));

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_IdUtilisateur_IsPrimary",
                table: "UserRoles",
                columns: new[] { "IdUtilisateur", "IsPrimary" });

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Nom",
                table: "Permissions",
                column: "Nom",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Resource_Action",
                table: "Permissions",
                columns: new[] { "Resource", "Action" });

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_IdPermission",
                table: "RolePermissions",
                column: "IdPermission");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_IdRole",
                table: "RolePermissions",
                column: "IdRole");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_IdRole_IdPermission",
                table: "RolePermissions",
                columns: new[] { "IdRole", "IdPermission" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissions_DateExpiration",
                table: "UserPermissions",
                column: "DateExpiration");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissions_IdPermission",
                table: "UserPermissions",
                column: "IdPermission");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissions_IdUtilisateur",
                table: "UserPermissions",
                column: "IdUtilisateur");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissions_IdUtilisateur_IdPermission",
                table: "UserPermissions",
                columns: new[] { "IdUtilisateur", "IdPermission" },
                unique: true);
        }
    }
}
