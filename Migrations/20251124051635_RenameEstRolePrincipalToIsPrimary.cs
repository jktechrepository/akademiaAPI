using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace akademiaAPI.Migrations
{
    public partial class RenameEstRolePrincipalToIsPrimary : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Supprimer l'index s'il existe (peut avoir été renommé lors de la migration précédente)
            migrationBuilder.Sql(@"
                SET @index_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.statistics 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UserRoles'
                    AND index_name = 'IX_UserRoles_IdUtilisateur_EstRolePrincipal'
                );
                SET @sql_drop = IF(@index_exists > 0,
                    'ALTER TABLE `UserRoles` DROP INDEX `IX_UserRoles_IdUtilisateur_EstRolePrincipal`',
                    'SELECT ''Index does not exist, skipping'' AS Message'
                );
                PREPARE stmt FROM @sql_drop;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

            // Renommer la colonne si elle existe
            migrationBuilder.Sql(@"
                SET @column_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.columns 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UserRoles'
                    AND column_name = 'EstRolePrincipal'
                );
                SET @column_already_renamed = (
                    SELECT COUNT(*) 
                    FROM information_schema.columns 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UserRoles'
                    AND column_name = 'IsPrimary'
                );
                SET @sql_rename = IF(@column_exists > 0 AND @column_already_renamed = 0,
                    'ALTER TABLE `UserRoles` CHANGE COLUMN `EstRolePrincipal` `IsPrimary` TINYINT(1) NOT NULL DEFAULT 0',
                    IF(@column_already_renamed > 0,
                        'SELECT ''Column already renamed'' AS Message',
                        'SELECT ''Column does not exist'' AS Message'
                    )
                );
                PREPARE stmt FROM @sql_rename;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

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

            // Créer l'index s'il n'existe pas déjà
            migrationBuilder.Sql(@"
                SET @index_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.statistics 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UserRoles'
                    AND index_name = 'IX_UserRoles_IdUtilisateur_IsPrimary'
                );
                SET @sql_create = IF(@index_exists = 0,
                    'CREATE UNIQUE INDEX `IX_UserRoles_IdUtilisateur_IsPrimary` ON `UserRoles` (`IdUtilisateur`, `IsPrimary`)',
                    'SELECT ''Index already exists'' AS Message'
                );
                PREPARE stmt FROM @sql_create;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Supprimer l'index s'il existe
            migrationBuilder.Sql(@"
                SET @index_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.statistics 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UserRoles'
                    AND index_name = 'IX_UserRoles_IdUtilisateur_IsPrimary'
                );
                SET @sql_drop = IF(@index_exists > 0,
                    'ALTER TABLE `UserRoles` DROP INDEX `IX_UserRoles_IdUtilisateur_IsPrimary`',
                    'SELECT ''Index does not exist, skipping'' AS Message'
                );
                PREPARE stmt FROM @sql_drop;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

            // Renommer la colonne si elle existe
            migrationBuilder.Sql(@"
                SET @column_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.columns 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UserRoles'
                    AND column_name = 'IsPrimary'
                );
                SET @column_already_renamed = (
                    SELECT COUNT(*) 
                    FROM information_schema.columns 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UserRoles'
                    AND column_name = 'EstRolePrincipal'
                );
                SET @sql_rename = IF(@column_exists > 0 AND @column_already_renamed = 0,
                    'ALTER TABLE `UserRoles` CHANGE COLUMN `IsPrimary` `EstRolePrincipal` TINYINT(1) NOT NULL DEFAULT 0',
                    IF(@column_already_renamed > 0,
                        'SELECT ''Column already renamed'' AS Message',
                        'SELECT ''Column does not exist'' AS Message'
                    )
                );
                PREPARE stmt FROM @sql_rename;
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

            // Créer l'index s'il n'existe pas déjà
            migrationBuilder.Sql(@"
                SET @index_exists = (
                    SELECT COUNT(*) 
                    FROM information_schema.statistics 
                    WHERE table_schema = DATABASE() 
                    AND table_name = 'UserRoles'
                    AND index_name = 'IX_UserRoles_IdUtilisateur_EstRolePrincipal'
                );
                SET @sql_create = IF(@index_exists = 0,
                    'CREATE UNIQUE INDEX `IX_UserRoles_IdUtilisateur_EstRolePrincipal` ON `UserRoles` (`IdUtilisateur`, `EstRolePrincipal`)',
                    'SELECT ''Index already exists'' AS Message'
                );
                PREPARE stmt FROM @sql_create;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");
        }
    }
}
