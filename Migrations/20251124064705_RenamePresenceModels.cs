using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace akademiaAPI.Migrations
{
    public partial class RenamePresenceModels : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Presences");

            migrationBuilder.DropTable(
                name: "PresencesPersonnel");

            migrationBuilder.CreateTable(
                name: "PresenceAgents",
                columns: table => new
                {
                    IdPresenceAgents = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdEnseignant = table.Column<int>(type: "int", nullable: true),
                    IdAgent = table.Column<int>(type: "int", nullable: true),
                    TypePersonnel = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DatePresence = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    HeureArrivee = table.Column<TimeSpan>(type: "time(6)", nullable: false),
                    HeureDepart = table.Column<TimeSpan>(type: "time(6)", nullable: true),
                    StatutPresence = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Motif = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Longitude = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Latitude = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ModePointage = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ReferencePointage = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IdSite = table.Column<int>(type: "int", nullable: true),
                    EstValide = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IdValidateur = table.Column<int>(type: "int", nullable: true),
                    DateValidation = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CommentaireValidateur = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MinutesTravaillees = table.Column<int>(type: "int", nullable: true),
                    MinutesRetard = table.Column<int>(type: "int", nullable: true),
                    EstJustifie = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    DocumentJustificatifUrl = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Statut = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DateModification = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PresenceAgents", x => x.IdPresenceAgents);
                    table.ForeignKey(
                        name: "FK_PresenceAgents_Agents_IdAgent",
                        column: x => x.IdAgent,
                        principalTable: "Agents",
                        principalColumn: "IdAgent",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PresenceAgents_Enseignants_IdEnseignant",
                        column: x => x.IdEnseignant,
                        principalTable: "Enseignants",
                        principalColumn: "IdEnseignant",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PresenceAgents_Sites_IdSite",
                        column: x => x.IdSite,
                        principalTable: "Sites",
                        principalColumn: "IdSite",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PresenceAgents_Utilisateurs_IdValidateur",
                        column: x => x.IdValidateur,
                        principalTable: "Utilisateurs",
                        principalColumn: "IdUtilisateur",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PresenceEtudiants",
                columns: table => new
                {
                    IdPresenceEtudiants = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdEtudiant = table.Column<int>(type: "int", nullable: false),
                    Statut = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    HeureArrivee = table.Column<TimeSpan>(type: "time(6)", nullable: false),
                    DateDuJour = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    StatutPresence = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Longitute = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Latitude = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IdSeance = table.Column<int>(type: "int", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    HoraireIdHoraire = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PresenceEtudiants", x => x.IdPresenceEtudiants);
                    table.ForeignKey(
                        name: "FK_PresenceEtudiants_Etudiants_IdEtudiant",
                        column: x => x.IdEtudiant,
                        principalTable: "Etudiants",
                        principalColumn: "IdEtudiant",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PresenceEtudiants_Horaires_HoraireIdHoraire",
                        column: x => x.HoraireIdHoraire,
                        principalTable: "Horaires",
                        principalColumn: "IdHoraire");
                    table.ForeignKey(
                        name: "FK_PresenceEtudiants_Seances_IdSeance",
                        column: x => x.IdSeance,
                        principalTable: "Seances",
                        principalColumn: "IdSeance",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 1,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 8, 47, 4, 800, DateTimeKind.Local).AddTicks(7260));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 2,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 8, 47, 4, 800, DateTimeKind.Local).AddTicks(7260));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 3,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 8, 47, 4, 800, DateTimeKind.Local).AddTicks(7270));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 4,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 8, 47, 4, 800, DateTimeKind.Local).AddTicks(7270));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 5,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 8, 47, 4, 800, DateTimeKind.Local).AddTicks(7270));

            migrationBuilder.CreateIndex(
                name: "IX_PresenceAgents_DatePresence_IdAgent",
                table: "PresenceAgents",
                columns: new[] { "DatePresence", "IdAgent" });

            migrationBuilder.CreateIndex(
                name: "IX_PresenceAgents_DatePresence_IdEnseignant",
                table: "PresenceAgents",
                columns: new[] { "DatePresence", "IdEnseignant" });

            migrationBuilder.CreateIndex(
                name: "IX_PresenceAgents_DatePresence_IdSite",
                table: "PresenceAgents",
                columns: new[] { "DatePresence", "IdSite" });

            migrationBuilder.CreateIndex(
                name: "IX_PresenceAgents_IdAgent",
                table: "PresenceAgents",
                column: "IdAgent");

            migrationBuilder.CreateIndex(
                name: "IX_PresenceAgents_IdEnseignant",
                table: "PresenceAgents",
                column: "IdEnseignant");

            migrationBuilder.CreateIndex(
                name: "IX_PresenceAgents_IdSite",
                table: "PresenceAgents",
                column: "IdSite");

            migrationBuilder.CreateIndex(
                name: "IX_PresenceAgents_IdValidateur",
                table: "PresenceAgents",
                column: "IdValidateur");

            migrationBuilder.CreateIndex(
                name: "IX_PresenceEtudiants_HoraireIdHoraire",
                table: "PresenceEtudiants",
                column: "HoraireIdHoraire");

            migrationBuilder.CreateIndex(
                name: "IX_PresenceEtudiants_IdEtudiant",
                table: "PresenceEtudiants",
                column: "IdEtudiant");

            migrationBuilder.CreateIndex(
                name: "IX_PresenceEtudiants_IdSeance",
                table: "PresenceEtudiants",
                column: "IdSeance");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PresenceAgents");

            migrationBuilder.DropTable(
                name: "PresenceEtudiants");

            migrationBuilder.CreateTable(
                name: "Presences",
                columns: table => new
                {
                    IdPresence = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdEtudiant = table.Column<int>(type: "int", nullable: false),
                    IdSeance = table.Column<int>(type: "int", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DateDuJour = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    HeureArrivee = table.Column<TimeSpan>(type: "time(6)", nullable: false),
                    HoraireIdHoraire = table.Column<int>(type: "int", nullable: true),
                    Latitude = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Longitute = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Statut = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    StatutPresence = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Presences", x => x.IdPresence);
                    table.ForeignKey(
                        name: "FK_Presences_Etudiants_IdEtudiant",
                        column: x => x.IdEtudiant,
                        principalTable: "Etudiants",
                        principalColumn: "IdEtudiant",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Presences_Horaires_HoraireIdHoraire",
                        column: x => x.HoraireIdHoraire,
                        principalTable: "Horaires",
                        principalColumn: "IdHoraire");
                    table.ForeignKey(
                        name: "FK_Presences_Seances_IdSeance",
                        column: x => x.IdSeance,
                        principalTable: "Seances",
                        principalColumn: "IdSeance",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PresencesPersonnel",
                columns: table => new
                {
                    IdPresencePersonnel = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdAgent = table.Column<int>(type: "int", nullable: true),
                    IdEnseignant = table.Column<int>(type: "int", nullable: true),
                    IdSite = table.Column<int>(type: "int", nullable: true),
                    IdValidateur = table.Column<int>(type: "int", nullable: true),
                    CommentaireValidateur = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DateCreation = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DateModification = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    DatePresence = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DateValidation = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    DocumentJustificatifUrl = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EstJustifie = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    EstValide = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    HeureArrivee = table.Column<TimeSpan>(type: "time(6)", nullable: false),
                    HeureDepart = table.Column<TimeSpan>(type: "time(6)", nullable: true),
                    Latitude = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Longitude = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MinutesRetard = table.Column<int>(type: "int", nullable: true),
                    MinutesTravaillees = table.Column<int>(type: "int", nullable: true),
                    ModePointage = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Motif = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ReferencePointage = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Statut = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    StatutPresence = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TypePersonnel = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PresencesPersonnel", x => x.IdPresencePersonnel);
                    table.ForeignKey(
                        name: "FK_PresencesPersonnel_Agents_IdAgent",
                        column: x => x.IdAgent,
                        principalTable: "Agents",
                        principalColumn: "IdAgent",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PresencesPersonnel_Enseignants_IdEnseignant",
                        column: x => x.IdEnseignant,
                        principalTable: "Enseignants",
                        principalColumn: "IdEnseignant",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PresencesPersonnel_Sites_IdSite",
                        column: x => x.IdSite,
                        principalTable: "Sites",
                        principalColumn: "IdSite",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PresencesPersonnel_Utilisateurs_IdValidateur",
                        column: x => x.IdValidateur,
                        principalTable: "Utilisateurs",
                        principalColumn: "IdUtilisateur",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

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
                name: "IX_Presences_HoraireIdHoraire",
                table: "Presences",
                column: "HoraireIdHoraire");

            migrationBuilder.CreateIndex(
                name: "IX_Presences_IdEtudiant",
                table: "Presences",
                column: "IdEtudiant");

            migrationBuilder.CreateIndex(
                name: "IX_Presences_IdSeance",
                table: "Presences",
                column: "IdSeance");

            migrationBuilder.CreateIndex(
                name: "IX_PresencesPersonnel_DatePresence_IdAgent",
                table: "PresencesPersonnel",
                columns: new[] { "DatePresence", "IdAgent" });

            migrationBuilder.CreateIndex(
                name: "IX_PresencesPersonnel_DatePresence_IdEnseignant",
                table: "PresencesPersonnel",
                columns: new[] { "DatePresence", "IdEnseignant" });

            migrationBuilder.CreateIndex(
                name: "IX_PresencesPersonnel_DatePresence_IdSite",
                table: "PresencesPersonnel",
                columns: new[] { "DatePresence", "IdSite" });

            migrationBuilder.CreateIndex(
                name: "IX_PresencesPersonnel_IdAgent",
                table: "PresencesPersonnel",
                column: "IdAgent");

            migrationBuilder.CreateIndex(
                name: "IX_PresencesPersonnel_IdEnseignant",
                table: "PresencesPersonnel",
                column: "IdEnseignant");

            migrationBuilder.CreateIndex(
                name: "IX_PresencesPersonnel_IdSite",
                table: "PresencesPersonnel",
                column: "IdSite");

            migrationBuilder.CreateIndex(
                name: "IX_PresencesPersonnel_IdValidateur",
                table: "PresencesPersonnel",
                column: "IdValidateur");
        }
    }
}
