-- Script pour marquer la migration comme appliquée
USE akademiaDb;

-- Créer la table __EFMigrationsHistory si elle n'existe pas
CREATE TABLE IF NOT EXISTS __EFMigrationsHistory (
    MigrationId VARCHAR(150) NOT NULL,
    ProductVersion VARCHAR(32) NOT NULL,
    PRIMARY KEY (MigrationId)
);

-- Marquer la migration comme appliquée
INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion) 
VALUES ('20251017105830_InitialCreate', '6.0.25') 
ON DUPLICATE KEY UPDATE ProductVersion = '6.0.25';

-- Vérifier que l'insertion a fonctionné
SELECT * FROM __EFMigrationsHistory;
