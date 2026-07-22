-- =====================================================
-- Script SQL pour renommer la colonne EstRolePrincipal en IsPrimary
-- Date: 24 Novembre 2025
-- Description: Renommage de la colonne EstRolePrincipal en IsPrimary dans la table UserRoles
-- =====================================================
-- Ce script est IDEMPOTENT : peut être exécuté plusieurs fois sans erreur
-- =====================================================

-- Désactiver temporairement les vérifications de clés étrangères
SET FOREIGN_KEY_CHECKS = 0;

-- Vérifier si la colonne EstRolePrincipal existe
SET @column_exists = (
    SELECT COUNT(*) 
    FROM information_schema.columns 
    WHERE table_schema = DATABASE() 
    AND table_name = 'UserRoles'
    AND column_name = 'EstRolePrincipal'
);

-- Vérifier si la colonne IsPrimary existe déjà
SET @column_already_renamed = (
    SELECT COUNT(*) 
    FROM information_schema.columns 
    WHERE table_schema = DATABASE() 
    AND table_name = 'UserRoles'
    AND column_name = 'IsPrimary'
);

-- Renommer la colonne si elle existe et n'a pas déjà été renommée
SET @sql_rename = IF(@column_exists > 0 AND @column_already_renamed = 0,
    'ALTER TABLE `UserRoles` CHANGE COLUMN `EstRolePrincipal` `IsPrimary` TINYINT(1) NOT NULL DEFAULT 0',
    IF(@column_already_renamed > 0,
        'SELECT ''✅ Colonne IsPrimary existe déjà, aucune action nécessaire'' AS Message',
        'SELECT ''⚠️ Colonne EstRolePrincipal n''existe pas, aucune action nécessaire'' AS Message'
    )
);

PREPARE stmt FROM @sql_rename;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Renommer l'index si nécessaire
-- Index IX_UserRoles_IdUtilisateur_EstRolePrincipal -> IX_UserRoles_IdUtilisateur_IsPrimary
SET @index_exists = (
    SELECT COUNT(*) 
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'UserRoles'
    AND index_name = 'IX_UserRoles_IdUtilisateur_EstRolePrincipal'
);

SET @index_already_renamed = (
    SELECT COUNT(*) 
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'UserRoles'
    AND index_name = 'IX_UserRoles_IdUtilisateur_IsPrimary'
);

SET @sql_rename_index = IF(@index_exists > 0 AND @index_already_renamed = 0,
    'ALTER TABLE `UserRoles` RENAME INDEX `IX_UserRoles_IdUtilisateur_EstRolePrincipal` TO `IX_UserRoles_IdUtilisateur_IsPrimary`',
    IF(@index_already_renamed > 0,
        'SELECT ''✅ Index IX_UserRoles_IdUtilisateur_IsPrimary existe déjà'' AS Message',
        'SELECT ''⚠️ Index IX_UserRoles_IdUtilisateur_EstRolePrincipal n''existe pas'' AS Message'
    )
);

PREPARE stmt FROM @sql_rename_index;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Réactiver les vérifications de clés étrangères
SET FOREIGN_KEY_CHECKS = 1;

-- Message de confirmation
SELECT 
    CASE 
        WHEN @column_already_renamed > 0 THEN '✅ Colonne IsPrimary existe déjà, aucune action nécessaire'
        WHEN @column_exists > 0 THEN '✅ Colonne EstRolePrincipal renommée en IsPrimary avec succès'
        ELSE '⚠️ Colonne EstRolePrincipal n''existe pas, aucune action nécessaire'
    END AS resultat;

