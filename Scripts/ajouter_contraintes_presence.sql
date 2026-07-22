-- =====================================================================
-- CONTRAINTES D’UNICITÉ ET INDEX - Pointage Étudiants & Personnel
-- Environnements: MySQL 8.x / MariaDB 10.x
-- Effet: empêche les doublons et accélère les requêtes clés
-- Mode: Idempotent (réexécutable sans casser l’existant)
-- =====================================================================

-- ==============================
-- 1) PRESENCES (Étudiants)
-- Unicité: (IdEtudiant, IdSeance, DateDuJour[date], Statut)
-- Note: on utilise une colonne générée DATE pour ignorer l'heure
-- ==============================

-- 1.1) Ajouter colonne générée DateDuJourDate (DATE) si absente
SET @col_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
  WHERE TABLE_SCHEMA = DATABASE()
    AND TABLE_NAME = 'Presences'
    AND COLUMN_NAME = 'DateDuJourDate'
);
SET @sql := IF(@col_exists = 0,
  'ALTER TABLE Presences ADD COLUMN DateDuJourDate DATE GENERATED ALWAYS AS (DATE(DateDuJour)) STORED',
  'SELECT ''DateDuJourDate already exists'''
);
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- 1.2) Créer index unique composite (IdEtudiant, IdSeance, DateDuJourDate, Statut)
--     Permet plusieurs enregistrements si Statut diffère (soft delete = false)
SET @idx_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS
  WHERE TABLE_SCHEMA = DATABASE()
    AND TABLE_NAME = 'Presences'
    AND INDEX_NAME = 'IX_Presences_UQ_StudentSeanceDateStatut'
);
SET @sql := IF(@idx_exists = 0,
  'CREATE UNIQUE INDEX IX_Presences_UQ_StudentSeanceDateStatut ON Presences (IdEtudiant, IdSeance, DateDuJourDate, Statut)',
  'SELECT ''IX_Presences_UQ_StudentSeanceDateStatut already exists'''
);
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- 1.3) Index de performance (recommandés)
-- DateDuJour
SET @idx_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS
  WHERE TABLE_SCHEMA = DATABASE()
    AND TABLE_NAME = 'Presences'
    AND INDEX_NAME = 'IX_Presences_DateDuJour'
);
SET @sql := IF(@idx_exists = 0,
  'CREATE INDEX IX_Presences_DateDuJour ON Presences (DateDuJour)',
  'SELECT ''IX_Presences_DateDuJour already exists'''
);
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- IdSeance
SET @idx_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS
  WHERE TABLE_SCHEMA = DATABASE()
    AND TABLE_NAME = 'Presences'
    AND INDEX_NAME = 'IX_Presences_IdSeance'
);
SET @sql := IF(@idx_exists = 0,
  'CREATE INDEX IX_Presences_IdSeance ON Presences (IdSeance)',
  'SELECT ''IX_Presences_IdSeance already exists'''
);
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- IdEtudiant
SET @idx_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS
  WHERE TABLE_SCHEMA = DATABASE()
    AND TABLE_NAME = 'Presences'
    AND INDEX_NAME = 'IX_Presences_IdEtudiant'
);
SET @sql := IF(@idx_exists = 0,
  'CREATE INDEX IX_Presences_IdEtudiant ON Presences (IdEtudiant)',
  'SELECT ''IX_Presences_IdEtudiant already exists'''
);
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- ==============================
-- 2) PRESENCESPERSONNEL (Enseignants/Agents)
-- Unicité: (TypePersonnel, IdPersonnel, DatePresence, Statut)
-- Note: on ajoute IdPersonnel = COALESCE(IdEnseignant, IdAgent)
-- ==============================

-- 2.1) Ajouter colonne générée IdPersonnel (INT) si absente
SET @col_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
  WHERE TABLE_SCHEMA = DATABASE()
    AND TABLE_NAME = 'PresencesPersonnel'
    AND COLUMN_NAME = 'IdPersonnel'
);
SET @sql := IF(@col_exists = 0,
  'ALTER TABLE PresencesPersonnel ADD COLUMN IdPersonnel INT GENERATED ALWAYS AS (COALESCE(IdEnseignant, IdAgent)) STORED',
  'SELECT ''IdPersonnel already exists'''
);
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- 2.2) Créer index unique composite (TypePersonnel, IdPersonnel, DatePresence, Statut)
SET @idx_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS
  WHERE TABLE_SCHEMA = DATABASE()
    AND TABLE_NAME = 'PresencesPersonnel'
    AND INDEX_NAME = 'IX_PresPers_UQ_TypeIdDateStatut'
);
SET @sql := IF(@idx_exists = 0,
  'CREATE UNIQUE INDEX IX_PresPers_UQ_TypeIdDateStatut ON PresencesPersonnel (TypePersonnel, IdPersonnel, DatePresence, Statut)',
  'SELECT ''IX_PresPers_UQ_TypeIdDateStatut already exists'''
);
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- 2.3) Index de performance (recommandés)
-- DatePresence
SET @idx_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS
  WHERE TABLE_SCHEMA = DATABASE()
    AND TABLE_NAME = 'PresencesPersonnel'
    AND INDEX_NAME = 'IX_PresPers_DatePresence'
);
SET @sql := IF(@idx_exists = 0,
  'CREATE INDEX IX_PresPers_DatePresence ON PresencesPersonnel (DatePresence)',
  'SELECT ''IX_PresPers_DatePresence already exists'''
);
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- IdSite
SET @idx_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS
  WHERE TABLE_SCHEMA = DATABASE()
    AND TABLE_NAME = 'PresencesPersonnel'
    AND INDEX_NAME = 'IX_PresPers_IdSite'
);
SET @sql := IF(@idx_exists = 0,
  'CREATE INDEX IX_PresPers_IdSite ON PresencesPersonnel (IdSite)',
  'SELECT ''IX_PresPers_IdSite already exists'''
);
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- IdEnseignant
SET @idx_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS
  WHERE TABLE_SCHEMA = DATABASE()
    AND TABLE_NAME = 'PresencesPersonnel'
    AND INDEX_NAME = 'IX_PresPers_IdEnseignant'
);
SET @sql := IF(@idx_exists = 0,
  'CREATE INDEX IX_PresPers_IdEnseignant ON PresencesPersonnel (IdEnseignant)',
  'SELECT ''IX_PresPers_IdEnseignant already exists'''
);
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- IdAgent
SET @idx_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS
  WHERE TABLE_SCHEMA = DATABASE()
    AND TABLE_NAME = 'PresencesPersonnel'
    AND INDEX_NAME = 'IX_PresPers_IdAgent'
);
SET @sql := IF(@idx_exists = 0,
  'CREATE INDEX IX_PresPers_IdAgent ON PresencesPersonnel (IdAgent)',
  'SELECT ''IX_PresPers_IdAgent already exists'''
);
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- =====================================================================
-- FIN
-- =====================================================================

