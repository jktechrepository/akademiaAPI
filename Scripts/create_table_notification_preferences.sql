-- =====================================================
-- Script SQL pour créer la table NotificationPreferences
-- Date: 18 Novembre 2025
-- Description: Table pour gérer les préférences de notification des utilisateurs
-- =====================================================
-- Ce script est IDEMPOTENT : peut être exécuté plusieurs fois sans erreur
-- =====================================================

-- Désactiver temporairement les vérifications de clés étrangères pour éviter les erreurs
SET FOREIGN_KEY_CHECKS = 0;

-- Créer la table uniquement si elle n'existe pas
CREATE TABLE IF NOT EXISTS `NotificationPreferences` (
    `IdPreference` int NOT NULL AUTO_INCREMENT,
    `IdUtilisateur` int NOT NULL,
    `TypeNotification` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
    `ActiverBDD` tinyint(1) NOT NULL DEFAULT 1,
    `ActiverPush` tinyint(1) NOT NULL DEFAULT 1,
    `ActiverSignalR` tinyint(1) NOT NULL DEFAULT 1,
    `ActiverEmail` tinyint(1) NOT NULL DEFAULT 0,
    `ActiverSMS` tinyint(1) NOT NULL DEFAULT 0,
    `Frequence` varchar(20) CHARACTER SET utf8mb4 NULL DEFAULT 'immediat',
    `HeureDebut` time(6) NULL DEFAULT '08:00:00',
    `HeureFin` time(6) NULL DEFAULT '22:00:00',
    `ActiverWeekend` tinyint(1) NOT NULL DEFAULT 0,
    `DateCreation` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `DateModification` datetime(6) NULL,
    `Statut` tinyint(1) NOT NULL DEFAULT 1,
    CONSTRAINT `PK_NotificationPreferences` PRIMARY KEY (`IdPreference`),
    CONSTRAINT `FK_NotificationPreferences_Utilisateurs_IdUtilisateur` 
        FOREIGN KEY (`IdUtilisateur`) 
        REFERENCES `Utilisateurs` (`IdUtilisateur`) 
        ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

-- Réactiver les vérifications de clés étrangères
SET FOREIGN_KEY_CHECKS = 1;

-- Créer l'index sur IdUtilisateur si il n'existe pas
-- Note: CREATE INDEX IF NOT EXISTS n'est pas supporté par MySQL, on utilise une procédure
DROP PROCEDURE IF EXISTS CreateIndexesIfNotExist;
DELIMITER //
CREATE PROCEDURE CreateIndexesIfNotExist()
BEGIN
    DECLARE index_exists INT DEFAULT 0;
    DECLARE unique_index_exists INT DEFAULT 0;
    
    -- Vérifier si l'index simple existe
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'NotificationPreferences' 
    AND index_name = 'IX_NotificationPreferences_IdUtilisateur';
    
    -- Créer l'index simple si il n'existe pas
    IF index_exists = 0 THEN
        CREATE INDEX `IX_NotificationPreferences_IdUtilisateur` 
        ON `NotificationPreferences` (`IdUtilisateur`);
    END IF;
    
    -- Vérifier si l'index unique existe
    SELECT COUNT(*) INTO unique_index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'NotificationPreferences' 
    AND index_name = 'IX_NotificationPreferences_Utilisateur_Type';
    
    -- Créer l'index unique si il n'existe pas
    IF unique_index_exists = 0 THEN
        CREATE UNIQUE INDEX `IX_NotificationPreferences_Utilisateur_Type` 
        ON `NotificationPreferences` (`IdUtilisateur`, `TypeNotification`);
    END IF;
END //
DELIMITER ;

CALL CreateIndexesIfNotExist();
DROP PROCEDURE CreateIndexesIfNotExist;

-- Message de confirmation
SELECT '✅ Script exécuté avec succès. Table NotificationPreferences créée ou déjà existante.' AS resultat;

