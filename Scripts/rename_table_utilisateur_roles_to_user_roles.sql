-- =====================================================
-- Script SQL pour renommer la table UtilisateurRoles en UserRoles
-- Date: 24 Novembre 2025
-- Description: Renommage de la table UtilisateurRoles en UserRoles
-- =====================================================
-- Ce script est IDEMPOTENT : peut être exécuté plusieurs fois sans erreur
-- =====================================================

-- Désactiver temporairement les vérifications de clés étrangères
SET FOREIGN_KEY_CHECKS = 0;

-- Vérifier si la table UtilisateurRoles existe et la renommer en UserRoles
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

-- Renommer la table si elle existe et n'a pas déjà été renommée
SET @sql_rename = IF(@table_exists > 0 AND @table_already_renamed = 0,
    'RENAME TABLE `UtilisateurRoles` TO `UserRoles`',
    IF(@table_already_renamed > 0,
        'SELECT ''Table UserRoles already exists, no action needed'' AS Message',
        'SELECT ''Table UtilisateurRoles does not exist, no action needed'' AS Message'
    )
);

PREPARE stmt FROM @sql_rename;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Renommer les contraintes de clé étrangère si elles existent
-- Note: MySQL/MariaDB ne permet pas de renommer directement les contraintes,
-- il faut les supprimer et les recréer

-- Vérifier et renommer la contrainte FK_UtilisateurRoles_Utilisateurs_IdUtilisateur
SET @fk_exists = (
    SELECT COUNT(*) 
    FROM information_schema.table_constraints 
    WHERE table_schema = DATABASE() 
    AND table_name = 'UserRoles'
    AND constraint_name = 'FK_UtilisateurRoles_Utilisateurs_IdUtilisateur'
);

SET @sql_drop_fk1 = IF(@fk_exists > 0,
    'ALTER TABLE `UserRoles` DROP FOREIGN KEY `FK_UtilisateurRoles_Utilisateurs_IdUtilisateur`',
    'SELECT ''Foreign key FK_UtilisateurRoles_Utilisateurs_IdUtilisateur does not exist'' AS Message'
);

PREPARE stmt FROM @sql_drop_fk1;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql_add_fk1 = IF(@fk_exists > 0,
    'ALTER TABLE `UserRoles` ADD CONSTRAINT `FK_UserRoles_Utilisateurs_IdUtilisateur` FOREIGN KEY (`IdUtilisateur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE CASCADE',
    'SELECT ''Skipping FK creation'' AS Message'
);

PREPARE stmt FROM @sql_add_fk1;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Vérifier et renommer la contrainte FK_UtilisateurRoles_Roles_IdRole
SET @fk_exists2 = (
    SELECT COUNT(*) 
    FROM information_schema.table_constraints 
    WHERE table_schema = DATABASE() 
    AND table_name = 'UserRoles'
    AND constraint_name = 'FK_UtilisateurRoles_Roles_IdRole'
);

SET @sql_drop_fk2 = IF(@fk_exists2 > 0,
    'ALTER TABLE `UserRoles` DROP FOREIGN KEY `FK_UtilisateurRoles_Roles_IdRole`',
    'SELECT ''Foreign key FK_UtilisateurRoles_Roles_IdRole does not exist'' AS Message'
);

PREPARE stmt FROM @sql_drop_fk2;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql_add_fk2 = IF(@fk_exists2 > 0,
    'ALTER TABLE `UserRoles` ADD CONSTRAINT `FK_UserRoles_Roles_IdRole` FOREIGN KEY (`IdRole`) REFERENCES `Roles` (`IdRole`) ON DELETE RESTRICT',
    'SELECT ''Skipping FK creation'' AS Message'
);

PREPARE stmt FROM @sql_add_fk2;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Renommer les index si nécessaire
-- Index IX_UtilisateurRoles_IdUtilisateur_Statut -> IX_UserRoles_IdUtilisateur_Statut
SET @index_exists = (
    SELECT COUNT(*) 
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'UserRoles'
    AND index_name = 'IX_UtilisateurRoles_IdUtilisateur_Statut'
);

SET @sql_rename_index1 = IF(@index_exists > 0,
    'ALTER TABLE `UserRoles` RENAME INDEX `IX_UtilisateurRoles_IdUtilisateur_Statut` TO `IX_UserRoles_IdUtilisateur_Statut`',
    'SELECT ''Index IX_UtilisateurRoles_IdUtilisateur_Statut does not exist'' AS Message'
);

PREPARE stmt FROM @sql_rename_index1;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Index IX_UtilisateurRoles_IdRole -> IX_UserRoles_IdRole
SET @index_exists2 = (
    SELECT COUNT(*) 
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'UserRoles'
    AND index_name = 'IX_UtilisateurRoles_IdRole'
);

SET @sql_rename_index2 = IF(@index_exists2 > 0,
    'ALTER TABLE `UserRoles` RENAME INDEX `IX_UtilisateurRoles_IdRole` TO `IX_UserRoles_IdRole`',
    'SELECT ''Index IX_UtilisateurRoles_IdRole does not exist'' AS Message'
);

PREPARE stmt FROM @sql_rename_index2;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Index IX_UtilisateurRoles_IdUtilisateur_IsPrimary -> IX_UserRoles_IdUtilisateur_IsPrimary
SET @index_exists3 = (
    SELECT COUNT(*) 
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'UserRoles'
    AND (index_name = 'IX_UtilisateurRoles_IdUtilisateur_EstRolePrincipal' OR index_name = 'IX_UserRoles_IdUtilisateur_IsPrimary')
);

SET @sql_rename_index3 = IF(@index_exists3 > 0,
    'ALTER TABLE `UserRoles` RENAME INDEX `IX_UtilisateurRoles_IdUtilisateur_EstRolePrincipal` TO `IX_UserRoles_IdUtilisateur_IsPrimary`',
    'SELECT ''Index does not exist or already renamed'' AS Message'
);

PREPARE stmt FROM @sql_rename_index3;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Index unique UQ_UtilisateurRoles_Utilisateur_Role -> UQ_UserRoles_Utilisateur_Role
SET @index_exists4 = (
    SELECT COUNT(*) 
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'UserRoles'
    AND index_name = 'UQ_UtilisateurRoles_Utilisateur_Role'
);

SET @sql_rename_index4 = IF(@index_exists4 > 0,
    'ALTER TABLE `UserRoles` RENAME INDEX `UQ_UtilisateurRoles_Utilisateur_Role` TO `UQ_UserRoles_Utilisateur_Role`',
    'SELECT ''Index UQ_UtilisateurRoles_Utilisateur_Role does not exist'' AS Message'
);

PREPARE stmt FROM @sql_rename_index4;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Réactiver les vérifications de clés étrangères
SET FOREIGN_KEY_CHECKS = 1;

-- Message de confirmation
SELECT 
    CASE 
        WHEN @table_already_renamed > 0 THEN '✅ Table UserRoles existe déjà, aucune action nécessaire'
        WHEN @table_exists > 0 THEN '✅ Table UtilisateurRoles renommée en UserRoles avec succès'
        ELSE '⚠️ Table UtilisateurRoles n''existe pas, aucune action nécessaire'
    END AS resultat;

