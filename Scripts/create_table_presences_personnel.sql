-- =====================================================================
-- CREATION TABLE: PresencesPersonnel
-- Contexte: MySQL 8.x / MariaDB 10.x
-- Objet: Gérer le pointage de présence du personnel (Enseignants et Agents)
-- Mode: Idempotent (CRÉER SI ABSENT), avec index et contrainte d’unicité
-- =====================================================================

-- 0) Créer la table si elle n'existe pas
CREATE TABLE IF NOT EXISTS `PresencesPersonnel` (
  `IdPresencePersonnel` INT NOT NULL AUTO_INCREMENT,

  -- Références polymorphes
  `IdEnseignant` INT NULL,
  `IdAgent` INT NULL,
  `TypePersonnel` VARCHAR(20) NOT NULL, -- 'Enseignant' ou 'Agent'

  -- Informations de pointage
  `DatePresence` DATE NOT NULL,
  `HeureArrivee` TIME NOT NULL,
  `HeureDepart` TIME NULL,

  `StatutPresence` VARCHAR(20) NOT NULL, -- Present, Absent, Retard, Congé, Permission, Mission, Maladie, Formation
  `Motif` VARCHAR(500) NULL,

  -- Géolocalisation
  `Longitude` VARCHAR(50) NULL,
  `Latitude` VARCHAR(50) NULL,

  -- Mode de pointage et référence
  `ModePointage` VARCHAR(30) NULL, -- Badge, Biométrique, Manuel, QRCode, Mobile, Web
  `ReferencePointage` VARCHAR(100) NULL,

  -- Site
  `IdSite` INT NULL,

  -- Validation par superviseur
  `EstValide` TINYINT(1) NOT NULL DEFAULT 1,
  `IdValidateur` INT NULL,
  `DateValidation` DATETIME NULL,
  `CommentaireValidateur` VARCHAR(500) NULL,

  -- Calculs
  `MinutesTravaillees` INT NULL,
  `MinutesRetard` INT NULL,
  `EstJustifie` TINYINT(1) NOT NULL DEFAULT 0,
  `DocumentJustificatifUrl` VARCHAR(1000) NULL,

  -- Statut & dates techniques
  `Statut` TINYINT(1) NOT NULL DEFAULT 1,
  `DateCreation` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `DateModification` DATETIME NULL,

  PRIMARY KEY (`IdPresencePersonnel`)
)
ENGINE=InnoDB
DEFAULT CHARSET=utf8mb4
COLLATE=utf8mb4_general_ci;

-- 1) Ajouter colonne générée IdPersonnel si absente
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

-- 2) Contraintes de clés étrangères (ajout idempotent)
-- NB: Les FKs seront ajoutées si elles n'existent pas déjà

-- FK vers Enseignants
SET @fk_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS
  WHERE CONSTRAINT_SCHEMA = DATABASE()
    AND CONSTRAINT_NAME = 'FK_PresPers_Enseignant'
);
SET @sql := IF(@fk_exists = 0,
  'ALTER TABLE PresencesPersonnel ADD CONSTRAINT FK_PresPers_Enseignant FOREIGN KEY (IdEnseignant) REFERENCES Enseignants(IdEnseignant) ON DELETE SET NULL ON UPDATE CASCADE',
  'SELECT ''FK_PresPers_Enseignant already exists'''
);
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- FK vers Agents
SET @fk_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS
  WHERE CONSTRAINT_SCHEMA = DATABASE()
    AND CONSTRAINT_NAME = 'FK_PresPers_Agent'
);
SET @sql := IF(@fk_exists = 0,
  'ALTER TABLE PresencesPersonnel ADD CONSTRAINT FK_PresPers_Agent FOREIGN KEY (IdAgent) REFERENCES Agents(IdAgent) ON DELETE SET NULL ON UPDATE CASCADE',
  'SELECT ''FK_PresPers_Agent already exists'''
);
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- FK vers Sites
SET @fk_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS
  WHERE CONSTRAINT_SCHEMA = DATABASE()
    AND CONSTRAINT_NAME = 'FK_PresPers_Site'
);
SET @sql := IF(@fk_exists = 0,
  'ALTER TABLE PresencesPersonnel ADD CONSTRAINT FK_PresPers_Site FOREIGN KEY (IdSite) REFERENCES Sites(IdSite) ON DELETE SET NULL ON UPDATE CASCADE',
  'SELECT ''FK_PresPers_Site already exists'''
);
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- FK vers Utilisateurs (Validateur)
SET @fk_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS
  WHERE CONSTRAINT_SCHEMA = DATABASE()
    AND CONSTRAINT_NAME = 'FK_PresPers_Validateur'
);
SET @sql := IF(@fk_exists = 0,
  'ALTER TABLE PresencesPersonnel ADD CONSTRAINT FK_PresPers_Validateur FOREIGN KEY (IdValidateur) REFERENCES Utilisateurs(IdUtilisateur) ON DELETE SET NULL ON UPDATE CASCADE',
  'SELECT ''FK_PresPers_Validateur already exists'''
);
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- 3) Index & contrainte d’unicité

-- 3.1) Unicité: (TypePersonnel, IdPersonnel, DatePresence, Statut)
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

-- 3.2) Index: DatePresence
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

-- 3.3) Index: IdSite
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

-- 3.4) Index: IdEnseignant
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

-- 3.5) Index: IdAgent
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

