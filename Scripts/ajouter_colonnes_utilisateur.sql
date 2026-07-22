-- =====================================================================
-- AJOUT DES COLONNES MANQUANTES À LA TABLE Utilisateurs
-- Script pour synchroniser le schéma de la base de données avec le modèle
-- =====================================================================

-- Vérifier et ajouter la colonne IdAgent si elle n'existe pas
SET @col_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
  WHERE TABLE_SCHEMA = DATABASE()
    AND TABLE_NAME = 'Utilisateurs'
    AND COLUMN_NAME = 'IdAgent'
);

SET @sql := IF(@col_exists = 0,
  'ALTER TABLE Utilisateurs ADD COLUMN IdAgent INT NULL AFTER IdEnseignant',
  'SELECT ''Colonne IdAgent existe déjà'' AS Message');

PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Vérifier et ajouter la colonne IdEnseignant si elle n'existe pas
SET @col_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
  WHERE TABLE_SCHEMA = DATABASE()
    AND TABLE_NAME = 'Utilisateurs'
    AND COLUMN_NAME = 'IdEnseignant'
);

SET @sql := IF(@col_exists = 0,
  'ALTER TABLE Utilisateurs ADD COLUMN IdEnseignant INT NULL AFTER IdEtudiant',
  'SELECT ''Colonne IdEnseignant existe déjà'' AS Message');

PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Vérifier et ajouter la colonne IdEtudiant si elle n'existe pas
SET @col_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
  WHERE TABLE_SCHEMA = DATABASE()
    AND TABLE_NAME = 'Utilisateurs'
    AND COLUMN_NAME = 'IdEtudiant'
);

SET @sql := IF(@col_exists = 0,
  'ALTER TABLE Utilisateurs ADD COLUMN IdEtudiant INT NULL AFTER IdUniversite',
  'SELECT ''Colonne IdEtudiant existe déjà'' AS Message');

PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Ajouter les clés étrangères si elles n'existent pas
-- Clé étrangère vers Agents
SET @fk_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
  WHERE TABLE_SCHEMA = DATABASE()
    AND TABLE_NAME = 'Utilisateurs'
    AND CONSTRAINT_NAME = 'FK_Utilisateurs_Agents_IdAgent'
);

SET @sql := IF(@fk_exists = 0,
  'ALTER TABLE Utilisateurs ADD CONSTRAINT FK_Utilisateurs_Agents_IdAgent FOREIGN KEY (IdAgent) REFERENCES Agents(IdAgent) ON DELETE RESTRICT',
  'SELECT ''Contrainte FK_Utilisateurs_Agents_IdAgent existe déjà'' AS Message');

PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Clé étrangère vers Enseignants
SET @fk_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
  WHERE TABLE_SCHEMA = DATABASE()
    AND TABLE_NAME = 'Utilisateurs'
    AND CONSTRAINT_NAME = 'FK_Utilisateurs_Enseignants_IdEnseignant'
);

SET @sql := IF(@fk_exists = 0,
  'ALTER TABLE Utilisateurs ADD CONSTRAINT FK_Utilisateurs_Enseignants_IdEnseignant FOREIGN KEY (IdEnseignant) REFERENCES Enseignants(IdEnseignant) ON DELETE RESTRICT',
  'SELECT ''Contrainte FK_Utilisateurs_Enseignants_IdEnseignant existe déjà'' AS Message');

PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Clé étrangère vers Etudiants
SET @fk_exists := (
  SELECT COUNT(*) FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
  WHERE TABLE_SCHEMA = DATABASE()
    AND TABLE_NAME = 'Utilisateurs'
    AND CONSTRAINT_NAME = 'FK_Utilisateurs_Etudiants_IdEtudiant'
);

SET @sql := IF(@fk_exists = 0,
  'ALTER TABLE Utilisateurs ADD CONSTRAINT FK_Utilisateurs_Etudiants_IdEtudiant FOREIGN KEY (IdEtudiant) REFERENCES Etudiants(IdEtudiant) ON DELETE RESTRICT',
  'SELECT ''Contrainte FK_Utilisateurs_Etudiants_IdEtudiant existe déjà'' AS Message');

PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- =====================================================================
-- FIN
-- =====================================================================

