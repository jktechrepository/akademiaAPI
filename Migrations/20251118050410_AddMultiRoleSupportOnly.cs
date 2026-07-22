using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace akademiaAPI.Migrations
{
    public partial class AddMultiRoleSupportOnly : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                        `EstRolePrincipal` tinyint(1) NOT NULL DEFAULT 0,
                        `DateAttribution` datetime(6) NOT NULL,
                        `Statut` tinyint(1) NOT NULL DEFAULT 1,
                        PRIMARY KEY (`IdUtilisateurRole`),
                        CONSTRAINT `FK_UtilisateurRoles_Roles_IdRole` FOREIGN KEY (`IdRole`) REFERENCES `Roles` (`IdRole`) ON DELETE RESTRICT,
                        CONSTRAINT `FK_UtilisateurRoles_Utilisateurs_IdUtilisateur` FOREIGN KEY (`IdUtilisateur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE CASCADE,
                        UNIQUE KEY `UQ_UtilisateurRoles_Utilisateur_Role` (`IdUtilisateur`, `IdRole`),
                        INDEX `IX_UtilisateurRoles_IdRole` (`IdRole`),
                        INDEX `IX_UtilisateurRoles_IdUtilisateur_Statut` (`IdUtilisateur`, `Statut`)
                    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;',
                    'SELECT ''Table UtilisateurRoles already exists'' AS Message;'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

            // Note: L'index unique pour le rôle principal sera créé par EF Core si nécessaire
            // MySQL ne supporte pas les index filtrés avec WHERE dans toutes les versions
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UtilisateurRoles");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "Niveau",
                table: "Roles");
        }
    }
}
