using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace akademiaAPI.Migrations
{
    public partial class AddMultiRoleSupport : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Ajouter IdAgent seulement s'il n'existe pas déjà
            migrationBuilder.Sql(@"
                SET @col_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.COLUMNS 
                    WHERE TABLE_SCHEMA = DATABASE() 
                    AND TABLE_NAME = 'Utilisateurs' 
                    AND COLUMN_NAME = 'IdAgent'
                );
                SET @sql = IF(@col_exists = 0,
                    'ALTER TABLE `Utilisateurs` ADD `IdAgent` int NULL;',
                    'SELECT ''Column IdAgent already exists'' AS Message;'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

            // Ajouter Description seulement si elle n'existe pas déjà
            migrationBuilder.Sql(@"
                SET @col_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.COLUMNS 
                    WHERE TABLE_SCHEMA = DATABASE() 
                    AND TABLE_NAME = 'Roles' 
                    AND COLUMN_NAME = 'Description'
                );
                SET @sql = IF(@col_exists = 0,
                    'ALTER TABLE `Roles` ADD `Description` longtext NULL;',
                    'SELECT ''Column Description already exists'' AS Message;'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

            // Ajouter Niveau seulement s'il n'existe pas déjà
            migrationBuilder.Sql(@"
                SET @col_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.COLUMNS 
                    WHERE TABLE_SCHEMA = DATABASE() 
                    AND TABLE_NAME = 'Roles' 
                    AND COLUMN_NAME = 'Niveau'
                );
                SET @sql = IF(@col_exists = 0,
                    'ALTER TABLE `Roles` ADD `Niveau` int NULL;',
                    'SELECT ''Column Niveau already exists'' AS Message;'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

            // Créer la table Agents seulement si elle n'existe pas déjà
            migrationBuilder.Sql(@"
                SET @table_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.TABLES 
                    WHERE TABLE_SCHEMA = DATABASE() 
                    AND TABLE_NAME = 'Agents'
                );
                SET @sql = IF(@table_exists = 0,
                    'CREATE TABLE `Agents` (
                        `IdAgent` int NOT NULL AUTO_INCREMENT,
                        `Matricule` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
                        `Nom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
                        `Postnom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
                        `Prenom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
                        `Genre` varchar(10) CHARACTER SET utf8mb4 NOT NULL,
                        `DateNaissance` datetime(6) NOT NULL,
                        `LieuNaissance` longtext CHARACTER SET utf8mb4 NULL,
                        `Telephone` longtext CHARACTER SET utf8mb4 NULL,
                        `Email` longtext CHARACTER SET utf8mb4 NULL,
                        `EtatCivil` varchar(20) CHARACTER SET utf8mb4 NULL,
                        `TypeAgent` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
                        `Fonction` varchar(100) CHARACTER SET utf8mb4 NULL,
                        `Departement` varchar(100) CHARACTER SET utf8mb4 NULL,
                        `TypeContrat` varchar(50) CHARACTER SET utf8mb4 NULL,
                        `DateEmbauche` datetime(6) NULL,
                        `DateFinContrat` datetime(6) NULL,
                        `NumeroContrat` longtext CHARACTER SET utf8mb4 NULL,
                        `PhotoUrl` longtext CHARACTER SET utf8mb4 NULL,
                        `IdUniversite` int NULL,
                        `IdSite` int NULL,
                        `Competences` longtext CHARACTER SET utf8mb4 NULL,
                        `NiveauEtudes` longtext CHARACTER SET utf8mb4 NULL,
                        `Diplome` longtext CHARACTER SET utf8mb4 NULL,
                        `NumeroSecuriteSociale` longtext CHARACTER SET utf8mb4 NULL,
                        `NumeroIdentiteNationale` longtext CHARACTER SET utf8mb4 NULL,
                        `ContactUrgence` longtext CHARACTER SET utf8mb4 NULL,
                        `Commentaire` longtext CHARACTER SET utf8mb4 NULL,
                        `Statut` tinyint(1) NOT NULL,
                        `DateCreation` datetime(6) NOT NULL,
                        `DateModification` datetime(6) NULL,
                        `Province` longtext CHARACTER SET utf8mb4 NULL,
                        `Ville` longtext CHARACTER SET utf8mb4 NULL,
                        `Commune` longtext CHARACTER SET utf8mb4 NULL,
                        `Quartier` longtext CHARACTER SET utf8mb4 NULL,
                        `Avenue` longtext CHARACTER SET utf8mb4 NULL,
                        `Numero` longtext CHARACTER SET utf8mb4 NULL,
                        PRIMARY KEY (`IdAgent`),
                        CONSTRAINT `FK_Agents_Sites_IdSite` FOREIGN KEY (`IdSite`) REFERENCES `Sites` (`IdSite`) ON DELETE RESTRICT,
                        CONSTRAINT `FK_Agents_Universites_IdUniversite` FOREIGN KEY (`IdUniversite`) REFERENCES `Universites` (`IdUniversite`) ON DELETE RESTRICT
                    ) CHARACTER SET utf8mb4;',
                    'SELECT ''Table Agents already exists'' AS Message;'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

            migrationBuilder.CreateTable(
                name: "Agents",
                columns: table => new
                {
                    IdAgent = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Matricule = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Nom = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Postnom = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Prenom = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Genre = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DateNaissance = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    LieuNaissance = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Telephone = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EtatCivil = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TypeAgent = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Fonction = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Departement = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TypeContrat = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DateEmbauche = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    DateFinContrat = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    NumeroContrat = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhotoUrl = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IdUniversite = table.Column<int>(type: "int", nullable: true),
                    IdSite = table.Column<int>(type: "int", nullable: true),
                    Competences = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NiveauEtudes = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Diplome = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NumeroSecuriteSociale = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NumeroIdentiteNationale = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ContactUrgence = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Commentaire = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Statut = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DateModification = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Province = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Ville = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Commune = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Quartier = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Avenue = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Numero = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agents", x => x.IdAgent);
                    table.ForeignKey(
                        name: "FK_Agents_Sites_IdSite",
                        column: x => x.IdSite,
                        principalTable: "Sites",
                        principalColumn: "IdSite",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Agents_Universites_IdUniversite",
                        column: x => x.IdUniversite,
                        principalTable: "Universites",
                        principalColumn: "IdUniversite",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            // Créer la table UtilisateurRoles seulement si elle n'existe pas déjà
            migrationBuilder.Sql(@"
                SET @table_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.TABLES 
                    WHERE TABLE_SCHEMA = DATABASE() 
                    AND TABLE_NAME = 'UtilisateurRoles'
                );
                SET @sql = IF(@table_exists = 0,
                    'CREATE TABLE `UtilisateurRoles` (
                        `IdUtilisateurRole` int NOT NULL AUTO_INCREMENT,
                        `IdUtilisateur` int NOT NULL,
                        `IdRole` int NOT NULL,
                        `EstRolePrincipal` tinyint(1) NOT NULL,
                        `DateAttribution` datetime(6) NOT NULL,
                        `Statut` tinyint(1) NOT NULL,
                        PRIMARY KEY (`IdUtilisateurRole`),
                        CONSTRAINT `FK_UtilisateurRoles_Roles_IdRole` FOREIGN KEY (`IdRole`) REFERENCES `Roles` (`IdRole`) ON DELETE RESTRICT,
                        CONSTRAINT `FK_UtilisateurRoles_Utilisateurs_IdUtilisateur` FOREIGN KEY (`IdUtilisateur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE CASCADE
                    ) CHARACTER SET utf8mb4;',
                    'SELECT ''Table UtilisateurRoles already exists'' AS Message;'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

            migrationBuilder.CreateTable(
                name: "UtilisateurRoles",
                columns: table => new
                {
                    IdUtilisateurRole = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdUtilisateur = table.Column<int>(type: "int", nullable: false),
                    IdRole = table.Column<int>(type: "int", nullable: false),
                    EstRolePrincipal = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    DateAttribution = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Statut = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UtilisateurRoles", x => x.IdUtilisateurRole);
                    table.ForeignKey(
                        name: "FK_UtilisateurRoles_Roles_IdRole",
                        column: x => x.IdRole,
                        principalTable: "Roles",
                        principalColumn: "IdRole",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UtilisateurRoles_Utilisateurs_IdUtilisateur",
                        column: x => x.IdUtilisateur,
                        principalTable: "Utilisateurs",
                        principalColumn: "IdUtilisateur",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            // Créer la table PresencesPersonnel seulement si elle n'existe pas déjà
            migrationBuilder.Sql(@"
                SET @table_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.TABLES 
                    WHERE TABLE_SCHEMA = DATABASE() 
                    AND TABLE_NAME = 'PresencesPersonnel'
                );
                SET @sql = IF(@table_exists = 0,
                    'CREATE TABLE `PresencesPersonnel` (
                        `IdPresencePersonnel` int NOT NULL AUTO_INCREMENT,
                        `IdEnseignant` int NULL,
                        `IdAgent` int NULL,
                        `TypePersonnel` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
                        `DatePresence` datetime(6) NOT NULL,
                        `HeureArrivee` time(6) NOT NULL,
                        `HeureDepart` time(6) NULL,
                        `StatutPresence` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
                        `Motif` varchar(500) CHARACTER SET utf8mb4 NULL,
                        `Longitude` longtext CHARACTER SET utf8mb4 NULL,
                        `Latitude` longtext CHARACTER SET utf8mb4 NULL,
                        `ModePointage` varchar(30) CHARACTER SET utf8mb4 NULL,
                        `ReferencePointage` longtext CHARACTER SET utf8mb4 NULL,
                        `IdSite` int NULL,
                        `EstValide` tinyint(1) NOT NULL,
                        `IdValidateur` int NULL,
                        `DateValidation` datetime(6) NULL,
                        `CommentaireValidateur` varchar(500) CHARACTER SET utf8mb4 NULL,
                        `MinutesTravaillees` int NULL,
                        `MinutesRetard` int NULL,
                        `EstJustifie` tinyint(1) NOT NULL,
                        `DocumentJustificatifUrl` longtext CHARACTER SET utf8mb4 NULL,
                        `Statut` tinyint(1) NOT NULL,
                        `DateCreation` datetime(6) NOT NULL,
                        `DateModification` datetime(6) NULL,
                        PRIMARY KEY (`IdPresencePersonnel`),
                        CONSTRAINT `FK_PresencesPersonnel_Agents_IdAgent` FOREIGN KEY (`IdAgent`) REFERENCES `Agents` (`IdAgent`) ON DELETE RESTRICT,
                        CONSTRAINT `FK_PresencesPersonnel_Enseignants_IdEnseignant` FOREIGN KEY (`IdEnseignant`) REFERENCES `Enseignants` (`IdEnseignant`) ON DELETE RESTRICT,
                        CONSTRAINT `FK_PresencesPersonnel_Sites_IdSite` FOREIGN KEY (`IdSite`) REFERENCES `Sites` (`IdSite`) ON DELETE RESTRICT,
                        CONSTRAINT `FK_PresencesPersonnel_Utilisateurs_IdValidateur` FOREIGN KEY (`IdValidateur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE RESTRICT
                    ) CHARACTER SET utf8mb4;',
                    'SELECT ''Table PresencesPersonnel already exists'' AS Message;'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

            migrationBuilder.CreateTable(
                name: "PresencesPersonnel",
                columns: table => new
                {
                    IdPresencePersonnel = table.Column<int>(type: "int", nullable: false)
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
                value: new DateTime(2025, 11, 18, 7, 0, 4, 827, DateTimeKind.Local).AddTicks(3760));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 2,
                column: "DateCreation",
                value: new DateTime(2025, 11, 18, 7, 0, 4, 827, DateTimeKind.Local).AddTicks(3770));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 3,
                column: "DateCreation",
                value: new DateTime(2025, 11, 18, 7, 0, 4, 827, DateTimeKind.Local).AddTicks(3820));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 4,
                column: "DateCreation",
                value: new DateTime(2025, 11, 18, 7, 0, 4, 827, DateTimeKind.Local).AddTicks(3820));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 5,
                column: "DateCreation",
                value: new DateTime(2025, 11, 18, 7, 0, 4, 827, DateTimeKind.Local).AddTicks(3830));

            migrationBuilder.CreateIndex(
                name: "IX_Utilisateurs_IdAgent",
                table: "Utilisateurs",
                column: "IdAgent",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Agents_IdSite",
                table: "Agents",
                column: "IdSite");

            migrationBuilder.CreateIndex(
                name: "IX_Agents_IdUniversite",
                table: "Agents",
                column: "IdUniversite");

            migrationBuilder.CreateIndex(
                name: "IX_Agents_Matricule",
                table: "Agents",
                column: "Matricule",
                unique: true);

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

            migrationBuilder.CreateIndex(
                name: "IX_UtilisateurRoles_IdRole",
                table: "UtilisateurRoles",
                column: "IdRole");

            migrationBuilder.CreateIndex(
                name: "IX_UtilisateurRoles_IdUtilisateur_EstRolePrincipal",
                table: "UtilisateurRoles",
                columns: new[] { "IdUtilisateur", "EstRolePrincipal" },
                unique: true,
                filter: "EstRolePrincipal = 1");

            migrationBuilder.CreateIndex(
                name: "IX_UtilisateurRoles_IdUtilisateur_Statut",
                table: "UtilisateurRoles",
                columns: new[] { "IdUtilisateur", "Statut" });

            migrationBuilder.AddForeignKey(
                name: "FK_Utilisateurs_Agents_IdAgent",
                table: "Utilisateurs",
                column: "IdAgent",
                principalTable: "Agents",
                principalColumn: "IdAgent",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Utilisateurs_Agents_IdAgent",
                table: "Utilisateurs");

            migrationBuilder.DropTable(
                name: "PresencesPersonnel");

            migrationBuilder.DropTable(
                name: "UtilisateurRoles");

            migrationBuilder.DropTable(
                name: "Agents");

            migrationBuilder.DropIndex(
                name: "IX_Utilisateurs_IdAgent",
                table: "Utilisateurs");

            migrationBuilder.DropColumn(
                name: "IdAgent",
                table: "Utilisateurs");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "Niveau",
                table: "Roles");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 1,
                column: "DateCreation",
                value: new DateTime(2025, 10, 20, 16, 18, 55, 657, DateTimeKind.Local).AddTicks(9437));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 2,
                column: "DateCreation",
                value: new DateTime(2025, 10, 20, 16, 18, 55, 657, DateTimeKind.Local).AddTicks(9439));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 3,
                column: "DateCreation",
                value: new DateTime(2025, 10, 20, 16, 18, 55, 657, DateTimeKind.Local).AddTicks(9440));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 4,
                column: "DateCreation",
                value: new DateTime(2025, 10, 20, 16, 18, 55, 657, DateTimeKind.Local).AddTicks(9449));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 5,
                column: "DateCreation",
                value: new DateTime(2025, 10, 20, 16, 18, 55, 657, DateTimeKind.Local).AddTicks(9450));
        }
    }
}
