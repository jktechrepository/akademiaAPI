-- Script pour ajouter la colonne DefaultUsername et son index unique
-- Ce script gère l'ajout de manière sécurisée

-- Vérifier si la colonne existe déjà, sinon l'ajouter
SET @column_exists = (SELECT COUNT(*) 
                     FROM INFORMATION_SCHEMA.COLUMNS 
                     WHERE TABLE_SCHEMA = DATABASE() 
                     AND TABLE_NAME = 'Utilisateurs' 
                     AND COLUMN_NAME = 'DefaultUsername');

SET @sql_add_column = IF(@column_exists = 0,
    'ALTER TABLE Utilisateurs ADD COLUMN DefaultUsername VARCHAR(50) NOT NULL DEFAULT ''''',
    'SELECT ''Column DefaultUsername already exists'' AS Message');

PREPARE stmt FROM @sql_add_column;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Vérifier si l'index existe déjà, sinon le créer
SET @index_exists = (SELECT COUNT(*) 
                    FROM INFORMATION_SCHEMA.STATISTICS 
                    WHERE TABLE_SCHEMA = DATABASE() 
                    AND TABLE_NAME = 'Utilisateurs' 
                    AND INDEX_NAME = 'IX_Utilisateurs_DefaultUsername');

SET @sql_add_index = IF(@index_exists = 0,
    'CREATE UNIQUE INDEX IX_Utilisateurs_DefaultUsername ON Utilisateurs(DefaultUsername(50))',
    'SELECT ''Index IX_Utilisateurs_DefaultUsername already exists'' AS Message');

PREPARE stmt FROM @sql_add_index;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SELECT 'Migration terminée avec succès' AS Status;

