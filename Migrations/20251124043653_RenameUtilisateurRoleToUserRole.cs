using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace akademiaAPI.Migrations
{
    public partial class RenameUtilisateurRoleToUserRole : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Renommer la table UtilisateurRoles en UserRoles (sans perte de données)
            migrationBuilder.Sql(@"
                SET @table_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.tables 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UtilisateurRoles'
                );
                SET @table_already_renamed = (
                    SELECT COUNT(*) 
                    FROM information_schema.tables 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UserRoles'
                );
                SET @sql_rename = IF(@table_exists > 0 AND @table_already_renamed = 0,
                    'RENAME TABLE `UtilisateurRoles` TO `UserRoles`',
                    'SELECT ''Table already renamed or does not exist'' AS Message'
                );
                SET @sql = @sql_rename;
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

            // Renommer les contraintes de clé étrangère
            migrationBuilder.Sql(@"
                SET FOREIGN_KEY_CHECKS = 0;
                
                -- Renommer FK_UtilisateurRoles_Utilisateurs_IdUtilisateur
                SET @fk_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.table_constraints 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UserRoles'
                    AND constraint_name = 'FK_UtilisateurRoles_Utilisateurs_IdUtilisateur'
                );
                SET @sql_drop = IF(@fk_exists > 0,
                    'ALTER TABLE `UserRoles` DROP FOREIGN KEY `FK_UtilisateurRoles_Utilisateurs_IdUtilisateur`',
                    'SELECT ''FK does not exist'' AS Message'
                );
                PREPARE stmt FROM @sql_drop;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
                
                SET @sql_add = IF(@fk_exists > 0,
                    'ALTER TABLE `UserRoles` ADD CONSTRAINT `FK_UserRoles_Utilisateurs_IdUtilisateur` FOREIGN KEY (`IdUtilisateur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE CASCADE',
                    'SELECT ''Skipping FK creation'' AS Message'
                );
                PREPARE stmt FROM @sql_add;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
                
                -- Renommer FK_UtilisateurRoles_Roles_IdRole
                SET @fk_exists2 = (
                    SELECT COUNT(*) 
                    FROM information_schema.table_constraints 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UserRoles'
                    AND constraint_name = 'FK_UtilisateurRoles_Roles_IdRole'
                );
                SET @sql_drop2 = IF(@fk_exists2 > 0,
                    'ALTER TABLE `UserRoles` DROP FOREIGN KEY `FK_UtilisateurRoles_Roles_IdRole`',
                    'SELECT ''FK does not exist'' AS Message'
                );
                PREPARE stmt FROM @sql_drop2;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
                
                SET @sql_add2 = IF(@fk_exists2 > 0,
                    'ALTER TABLE `UserRoles` ADD CONSTRAINT `FK_UserRoles_Roles_IdRole` FOREIGN KEY (`IdRole`) REFERENCES `Roles` (`IdRole`) ON DELETE RESTRICT',
                    'SELECT ''Skipping FK creation'' AS Message'
                );
                PREPARE stmt FROM @sql_add2;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
                
                SET FOREIGN_KEY_CHECKS = 1;
            ");

            // Renommer les index
            migrationBuilder.Sql(@"
                SET @index_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.statistics 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UserRoles'
                    AND index_name = 'IX_UtilisateurRoles_IdUtilisateur_Statut'
                );
                SET @sql = IF(@index_exists > 0,
                    'ALTER TABLE `UserRoles` RENAME INDEX `IX_UtilisateurRoles_IdUtilisateur_Statut` TO `IX_UserRoles_IdUtilisateur_Statut`',
                    'SELECT ''Index does not exist'' AS Message'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

            migrationBuilder.Sql(@"
                SET @index_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.statistics 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UserRoles'
                    AND index_name = 'IX_UtilisateurRoles_IdRole'
                );
                SET @sql = IF(@index_exists > 0,
                    'ALTER TABLE `UserRoles` RENAME INDEX `IX_UtilisateurRoles_IdRole` TO `IX_UserRoles_IdRole`',
                    'SELECT ''Index does not exist'' AS Message'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

            migrationBuilder.Sql(@"
                SET @index_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.statistics 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UserRoles'
                    AND index_name = 'IX_UtilisateurRoles_IdUtilisateur_EstRolePrincipal'
                );
                SET @sql = IF(@index_exists > 0,
                    'ALTER TABLE `UserRoles` RENAME INDEX `IX_UtilisateurRoles_IdUtilisateur_EstRolePrincipal` TO `IX_UserRoles_IdUtilisateur_EstRolePrincipal`',
                    'SELECT ''Index does not exist'' AS Message'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 1,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 6, 36, 53, 383, DateTimeKind.Local).AddTicks(3900));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 2,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 6, 36, 53, 383, DateTimeKind.Local).AddTicks(3910));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 3,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 6, 36, 53, 383, DateTimeKind.Local).AddTicks(3910));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 4,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 6, 36, 53, 383, DateTimeKind.Local).AddTicks(3910));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "IdRole",
                keyValue: 5,
                column: "DateCreation",
                value: new DateTime(2025, 11, 24, 6, 36, 53, 383, DateTimeKind.Local).AddTicks(3920));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Renommer la table UserRoles en UtilisateurRoles (rollback)
            migrationBuilder.Sql(@"
                SET @table_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.tables 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UserRoles'
                );
                SET @table_already_renamed = (
                    SELECT COUNT(*) 
                    FROM information_schema.tables 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UtilisateurRoles'
                );
                SET @sql_rename = IF(@table_exists > 0 AND @table_already_renamed = 0,
                    'RENAME TABLE `UserRoles` TO `UtilisateurRoles`',
                    'SELECT ''Table already renamed or does not exist'' AS Message'
                );
                SET @sql = @sql_rename;
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

            // Renommer les contraintes de clé étrangère (rollback)
            migrationBuilder.Sql(@"
                SET FOREIGN_KEY_CHECKS = 0;
                
                -- Renommer FK_UserRoles_Utilisateurs_IdUtilisateur
                SET @fk_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.table_constraints 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UtilisateurRoles'
                    AND constraint_name = 'FK_UserRoles_Utilisateurs_IdUtilisateur'
                );
                SET @sql_drop = IF(@fk_exists > 0,
                    'ALTER TABLE `UtilisateurRoles` DROP FOREIGN KEY `FK_UserRoles_Utilisateurs_IdUtilisateur`',
                    'SELECT ''FK does not exist'' AS Message'
                );
                PREPARE stmt FROM @sql_drop;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
                
                SET @sql_add = IF(@fk_exists > 0,
                    'ALTER TABLE `UtilisateurRoles` ADD CONSTRAINT `FK_UtilisateurRoles_Utilisateurs_IdUtilisateur` FOREIGN KEY (`IdUtilisateur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE CASCADE',
                    'SELECT ''Skipping FK creation'' AS Message'
                );
                PREPARE stmt FROM @sql_add;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
                
                -- Renommer FK_UserRoles_Roles_IdRole
                SET @fk_exists2 = (
                    SELECT COUNT(*) 
                    FROM information_schema.table_constraints 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UtilisateurRoles'
                    AND constraint_name = 'FK_UserRoles_Roles_IdRole'
                );
                SET @sql_drop2 = IF(@fk_exists2 > 0,
                    'ALTER TABLE `UtilisateurRoles` DROP FOREIGN KEY `FK_UserRoles_Roles_IdRole`',
                    'SELECT ''FK does not exist'' AS Message'
                );
                PREPARE stmt FROM @sql_drop2;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
                
                SET @sql_add2 = IF(@fk_exists2 > 0,
                    'ALTER TABLE `UtilisateurRoles` ADD CONSTRAINT `FK_UtilisateurRoles_Roles_IdRole` FOREIGN KEY (`IdRole`) REFERENCES `Roles` (`IdRole`) ON DELETE RESTRICT',
                    'SELECT ''Skipping FK creation'' AS Message'
                );
                PREPARE stmt FROM @sql_add2;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
                
                SET FOREIGN_KEY_CHECKS = 1;
            ");

            // Renommer les index (rollback)
            migrationBuilder.Sql(@"
                SET @index_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.statistics 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UtilisateurRoles'
                    AND index_name = 'IX_UserRoles_IdUtilisateur_Statut'
                );
                SET @sql = IF(@index_exists > 0,
                    'ALTER TABLE `UtilisateurRoles` RENAME INDEX `IX_UserRoles_IdUtilisateur_Statut` TO `IX_UtilisateurRoles_IdUtilisateur_Statut`',
                    'SELECT ''Index does not exist'' AS Message'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

            migrationBuilder.Sql(@"
                SET @index_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.statistics 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UtilisateurRoles'
                    AND index_name = 'IX_UserRoles_IdRole'
                );
                SET @sql = IF(@index_exists > 0,
                    'ALTER TABLE `UtilisateurRoles` RENAME INDEX `IX_UserRoles_IdRole` TO `IX_UtilisateurRoles_IdRole`',
                    'SELECT ''Index does not exist'' AS Message'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

            migrationBuilder.Sql(@"
                SET @index_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.statistics 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UtilisateurRoles'
                    AND index_name = 'IX_UserRoles_IdUtilisateur_EstRolePrincipal'
                );
                SET @sql = IF(@index_exists > 0,
                    'ALTER TABLE `UtilisateurRoles` RENAME INDEX `IX_UserRoles_IdUtilisateur_EstRolePrincipal` TO `IX_UtilisateurRoles_IdUtilisateur_EstRolePrincipal`',
                    'SELECT ''Index does not exist'' AS Message'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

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
        }
    }
}
