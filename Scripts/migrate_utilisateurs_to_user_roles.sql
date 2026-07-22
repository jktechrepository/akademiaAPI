-- =====================================================
-- Script SQL pour migrer les utilisateurs existants vers UserRoles
-- Date: 24 Novembre 2025
-- Description: Migration des rôles des utilisateurs depuis la table Utilisateurs vers UserRoles
-- =====================================================
-- Ce script est IDEMPOTENT : peut être exécuté plusieurs fois sans erreur
-- =====================================================
-- IMPORTANT: Le champ s'appelle IsPrimary dans le modèle UserRole
-- =====================================================

-- Désactiver temporairement les vérifications de clés étrangères
SET FOREIGN_KEY_CHECKS = 0;

-- Vérifier que la table UserRoles existe
SET @table_exists = (
    SELECT COUNT(*) 
    FROM information_schema.tables 
    WHERE table_schema = DATABASE() 
    AND table_name = 'UserRoles'
);

-- Si la table n'existe pas, afficher un message d'erreur
SET @sql_check = IF(@table_exists = 0,
    'SELECT ''❌ ERREUR: La table UserRoles n''existe pas. Veuillez d''abord exécuter le script de renommage de table.'' AS Message',
    'SELECT ''✅ Table UserRoles trouvée, migration en cours...'' AS Message'
);

PREPARE stmt FROM @sql_check;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Migrer les utilisateurs existants vers UserRoles
-- Chaque utilisateur aura son rôle actuel comme rôle principal (IsPrimary = 1)
INSERT INTO `UserRoles` (
    `IdUtilisateur`, 
    `IdRole`, 
    `IsPrimary`,
    `DateAttribution`, 
    `Statut`
)
SELECT 
    `IdUtilisateur`,
    `IdRole`,
    1 AS `IsPrimary`,  -- Tous les rôles existants deviennent le rôle principal
    `DateCreation` AS `DateAttribution`,  -- Utiliser la date de création de l'utilisateur
    1 AS `Statut`  -- Tous actifs
FROM `Utilisateurs`
WHERE `IdRole` IS NOT NULL
  AND `IdRole` > 0  -- S'assurer que le rôle est valide
  AND `Statut` = 1  -- Seulement les utilisateurs actifs
  AND NOT EXISTS (
      -- Éviter les doublons si le script est réexécuté
      SELECT 1 
      FROM `UserRoles` ur 
      WHERE ur.`IdUtilisateur` = `Utilisateurs`.`IdUtilisateur` 
        AND ur.`IdRole` = `Utilisateurs`.`IdRole`
  );

-- Compter le nombre d'utilisateurs migrés
SET @migrated_count = (
    SELECT COUNT(*) 
    FROM `UserRoles` 
    WHERE `IsPrimary` = 1
);

-- Compter le nombre total d'utilisateurs avec un rôle
SET @total_users = (
    SELECT COUNT(*) 
    FROM `Utilisateurs` 
    WHERE `IdRole` IS NOT NULL 
      AND `IdRole` > 0 
      AND `Statut` = 1
);

-- Réactiver les vérifications de clés étrangères
SET FOREIGN_KEY_CHECKS = 1;

-- Afficher le résultat de la migration
SELECT 
    CASE 
        WHEN @table_exists = 0 THEN '❌ ERREUR: La table UserRoles n''existe pas'
        WHEN @migrated_count = @total_users THEN CONCAT('✅ Migration réussie: ', @migrated_count, ' utilisateur(s) migré(s) vers UserRoles')
        WHEN @migrated_count < @total_users THEN CONCAT('⚠️ Migration partielle: ', @migrated_count, ' utilisateur(s) migré(s) sur ', @total_users, ' total')
        ELSE CONCAT('ℹ️ Aucune migration nécessaire: ', @migrated_count, ' utilisateur(s) déjà présent(s) dans UserRoles')
    END AS resultat,
    @migrated_count AS utilisateurs_migres,
    @total_users AS utilisateurs_totaux;

-- Vérifier s'il y a des utilisateurs qui n'ont pas été migrés
SELECT 
    COUNT(*) AS utilisateurs_non_migres,
    GROUP_CONCAT(DISTINCT CONCAT('ID: ', IdUtilisateur, ' (', Email, ')') SEPARATOR ', ') AS liste_utilisateurs
FROM `Utilisateurs` u
WHERE u.`IdRole` IS NOT NULL 
  AND u.`IdRole` > 0 
  AND u.`Statut` = 1
  AND NOT EXISTS (
      SELECT 1 
      FROM `UserRoles` ur 
      WHERE ur.`IdUtilisateur` = u.`IdUtilisateur` 
        AND ur.`IdRole` = u.`IdRole`
  );

