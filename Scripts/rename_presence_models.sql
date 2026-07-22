-- =====================================================
-- Script SQL pour renommer les modèles de présence
-- Date: 24 Novembre 2025
-- Description: Renomme PresencesPersonnel → PresenceAgents et Presences → PresenceEtudiants
-- =====================================================
-- Ce script est IDEMPOTENT : peut être exécuté plusieurs fois sans erreur
-- =====================================================

-- Désactiver temporairement les vérifications de clés étrangères
SET FOREIGN_KEY_CHECKS = 0;

-- =====================================================
-- 1. RENOMMER LA TABLE PresencesPersonnel → PresenceAgents
-- =====================================================
SET @table_exists_presences_personnel = (
    SELECT COUNT(*) 
    FROM information_schema.tables 
    WHERE table_schema = DATABASE() 
    AND table_name = 'PresencesPersonnel'
);
SET @table_already_renamed = (
    SELECT COUNT(*) 
    FROM information_schema.tables 
    WHERE table_schema = DATABASE() 
    AND table_name = 'PresenceAgents'
);

SET @sql_rename_presences_personnel = IF(@table_exists_presences_personnel > 0 AND @table_already_renamed = 0,
    'RENAME TABLE `PresencesPersonnel` TO `PresenceAgents`',
    IF(@table_already_renamed > 0,
        'SELECT ''Table PresenceAgents already exists, skipping rename'' AS Message',
        'SELECT ''Table PresencesPersonnel does not exist, skipping rename'' AS Message'
    )
);
PREPARE stmt FROM @sql_rename_presences_personnel;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Renommer la colonne IdPresencePersonnel → IdPresenceAgents
SET @column_exists_idpresencepersonnel = (
    SELECT COUNT(*) 
    FROM information_schema.columns 
    WHERE table_schema = DATABASE() 
    AND table_name = 'PresenceAgents'
    AND column_name = 'IdPresencePersonnel'
);
SET @column_already_renamed = (
    SELECT COUNT(*) 
    FROM information_schema.columns 
    WHERE table_schema = DATABASE() 
    AND table_name = 'PresenceAgents'
    AND column_name = 'IdPresenceAgents'
);
SET @sql_rename_idpresencepersonnel = IF(@column_exists_idpresencepersonnel > 0 AND @column_already_renamed = 0,
    'ALTER TABLE `PresenceAgents` CHANGE COLUMN `IdPresencePersonnel` `IdPresenceAgents` INT NOT NULL AUTO_INCREMENT',
    IF(@column_already_renamed > 0,
        'SELECT ''Column IdPresenceAgents already exists, skipping rename'' AS Message',
        'SELECT ''Column IdPresencePersonnel does not exist, skipping rename'' AS Message'
    )
);
PREPARE stmt FROM @sql_rename_idpresencepersonnel;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- =====================================================
-- 2. RENOMMER LA TABLE Presences → PresenceEtudiants
-- =====================================================
SET @table_exists_presences = (
    SELECT COUNT(*) 
    FROM information_schema.tables 
    WHERE table_schema = DATABASE() 
    AND table_name = 'Presences'
);
SET @table_already_renamed_etudiants = (
    SELECT COUNT(*) 
    FROM information_schema.tables 
    WHERE table_schema = DATABASE() 
    AND table_name = 'PresenceEtudiants'
);

SET @sql_rename_presences = IF(@table_exists_presences > 0 AND @table_already_renamed_etudiants = 0,
    'RENAME TABLE `Presences` TO `PresenceEtudiants`',
    IF(@table_already_renamed_etudiants > 0,
        'SELECT ''Table PresenceEtudiants already exists, skipping rename'' AS Message',
        'SELECT ''Table Presences does not exist, skipping rename'' AS Message'
    )
);
PREPARE stmt FROM @sql_rename_presences;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Renommer la colonne IdPresence → IdPresenceEtudiants
SET @column_exists_idpresence = (
    SELECT COUNT(*) 
    FROM information_schema.columns 
    WHERE table_schema = DATABASE() 
    AND table_name = 'PresenceEtudiants'
    AND column_name = 'IdPresence'
);
SET @column_already_renamed_etudiants = (
    SELECT COUNT(*) 
    FROM information_schema.columns 
    WHERE table_schema = DATABASE() 
    AND table_name = 'PresenceEtudiants'
    AND column_name = 'IdPresenceEtudiants'
);
SET @sql_rename_idpresence = IF(@column_exists_idpresence > 0 AND @column_already_renamed_etudiants = 0,
    'ALTER TABLE `PresenceEtudiants` CHANGE COLUMN `IdPresence` `IdPresenceEtudiants` INT NOT NULL AUTO_INCREMENT',
    IF(@column_already_renamed_etudiants > 0,
        'SELECT ''Column IdPresenceEtudiants already exists, skipping rename'' AS Message',
        'SELECT ''Column IdPresence does not exist, skipping rename'' AS Message'
    )
);
PREPARE stmt FROM @sql_rename_idpresence;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Réactiver les vérifications de clés étrangères
SET FOREIGN_KEY_CHECKS = 1;

-- Message de confirmation
SELECT '✅ Script exécuté avec succès. Tables renommées : PresencesPersonnel → PresenceAgents, Presences → PresenceEtudiants' AS resultat;

