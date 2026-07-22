-- =====================================================
-- Script SQL pour créer la table Agents
-- Date: 24 Novembre 2025
-- Description: Table pour gérer les agents (personnel administratif, technique, sécurité, etc.)
-- =====================================================
-- Ce script est IDEMPOTENT : peut être exécuté plusieurs fois sans erreur
-- =====================================================

-- Désactiver temporairement les vérifications de clés étrangères
SET FOREIGN_KEY_CHECKS = 0;

-- Créer la table uniquement si elle n'existe pas
CREATE TABLE IF NOT EXISTS `Agents` (
    `IdAgent` int NOT NULL AUTO_INCREMENT,
    
    -- INFORMATIONS IDENTITAIRES
    `Matricule` varchar(50) CHARACTER SET utf8mb4 NOT NULL COMMENT 'Matricule unique de l''agent',
    `Nom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `Postnom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `Prenom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `Genre` varchar(10) CHARACTER SET utf8mb4 NOT NULL COMMENT 'M ou F',
    `DateNaissance` datetime(6) NOT NULL,
    `LieuNaissance` longtext CHARACTER SET utf8mb4 NULL,
    
    -- COORDONNÉES
    `Telephone` longtext CHARACTER SET utf8mb4 NULL,
    `Email` longtext CHARACTER SET utf8mb4 NULL,
    
    -- ÉTAT CIVIL
    `EtatCivil` varchar(20) CHARACTER SET utf8mb4 NULL COMMENT 'Célibataire, Marié(e), Divorcé(e), Veuf(ve)',
    
    -- INFORMATIONS SPÉCIFIQUES AUX AGENTS
    `TypeAgent` varchar(50) CHARACTER SET utf8mb4 NOT NULL COMMENT 'Administratif, Technique, Sécurité, Comptabilité, RH, Secrétariat, Maintenance, Bibliothèque, Laboratoire, Autre',
    `Fonction` varchar(100) CHARACTER SET utf8mb4 NULL COMMENT 'Directeur, Secrétaire, Comptable, Technicien, etc.',
    `Departement` varchar(100) CHARACTER SET utf8mb4 NULL COMMENT 'RH, Finances, IT, Services Généraux, etc.',
    `TypeContrat` varchar(50) CHARACTER SET utf8mb4 NULL COMMENT 'Permanent, CDD, CDI, Stagiaire, Temporaire',
    `DateEmbauche` datetime(6) NULL,
    `DateFinContrat` datetime(6) NULL COMMENT 'Pour les CDD',
    `NumeroContrat` longtext CHARACTER SET utf8mb4 NULL,
    `PhotoUrl` longtext CHARACTER SET utf8mb4 NULL,
    
    -- RELATIONS
    `IdUniversite` int NULL,
    `IdSite` int NULL COMMENT 'Agent peut être affecté à un site spécifique',
    
    -- INFORMATIONS COMPLÉMENTAIRES
    `Competences` longtext CHARACTER SET utf8mb4 NULL COMMENT 'Compétences techniques, certifications',
    `NiveauEtudes` longtext CHARACTER SET utf8mb4 NULL COMMENT 'Niveau d''études',
    `Diplome` longtext CHARACTER SET utf8mb4 NULL,
    `NumeroSecuriteSociale` longtext CHARACTER SET utf8mb4 NULL,
    `NumeroIdentiteNationale` longtext CHARACTER SET utf8mb4 NULL,
    `ContactUrgence` longtext CHARACTER SET utf8mb4 NULL COMMENT 'Nom + Téléphone',
    `Commentaire` longtext CHARACTER SET utf8mb4 NULL,
    
    -- ADRESSE (héritée de la classe Adresse)
    `Province` longtext CHARACTER SET utf8mb4 NULL,
    `Ville` longtext CHARACTER SET utf8mb4 NULL,
    `Commune` longtext CHARACTER SET utf8mb4 NULL,
    `Quartier` longtext CHARACTER SET utf8mb4 NULL,
    `Avenue` longtext CHARACTER SET utf8mb4 NULL,
    `Numero` longtext CHARACTER SET utf8mb4 NULL COMMENT 'Numéro de l''adresse',
    
    -- STATUT ET DATES TECHNIQUES
    `Statut` tinyint(1) NOT NULL DEFAULT 1,
    `DateCreation` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `DateModification` datetime(6) NULL,
    
    CONSTRAINT `PK_Agents` PRIMARY KEY (`IdAgent`),
    CONSTRAINT `FK_Agents_Universites_IdUniversite` 
        FOREIGN KEY (`IdUniversite`) 
        REFERENCES `Universites` (`IdUniversite`) 
        ON DELETE RESTRICT,
    CONSTRAINT `FK_Agents_Sites_IdSite` 
        FOREIGN KEY (`IdSite`) 
        REFERENCES `Sites` (`IdSite`) 
        ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

-- Réactiver les vérifications de clés étrangères
SET FOREIGN_KEY_CHECKS = 1;

-- =====================================================
-- CRÉATION DES INDEX POUR AMÉLIORER LES PERFORMANCES
-- =====================================================

-- Procédure pour créer les index s'ils n'existent pas
DROP PROCEDURE IF EXISTS CreateAgentsIndexesIfNotExist;
DELIMITER //
CREATE PROCEDURE CreateAgentsIndexesIfNotExist()
BEGIN
    DECLARE index_exists INT DEFAULT 0;
    
    -- Index unique sur Matricule (contrainte d'unicité)
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'Agents' 
    AND index_name = 'IX_Agents_Matricule';
    
    IF index_exists = 0 THEN
        CREATE UNIQUE INDEX `IX_Agents_Matricule` 
        ON `Agents` (`Matricule`);
    END IF;
    
    -- Index sur IdUniversite
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'Agents' 
    AND index_name = 'IX_Agents_IdUniversite';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_Agents_IdUniversite` 
        ON `Agents` (`IdUniversite`);
    END IF;
    
    -- Index sur IdSite
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'Agents' 
    AND index_name = 'IX_Agents_IdSite';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_Agents_IdSite` 
        ON `Agents` (`IdSite`);
    END IF;
    
    -- Index sur TypeAgent pour les recherches par type
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'Agents' 
    AND index_name = 'IX_Agents_TypeAgent';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_Agents_TypeAgent` 
        ON `Agents` (`TypeAgent`);
    END IF;
    
    -- Index sur Departement pour les recherches par département
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'Agents' 
    AND index_name = 'IX_Agents_Departement';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_Agents_Departement` 
        ON `Agents` (`Departement`);
    END IF;
    
    -- Index sur Statut pour les recherches actives/inactives
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'Agents' 
    AND index_name = 'IX_Agents_Statut';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_Agents_Statut` 
        ON `Agents` (`Statut`);
    END IF;
    
    -- Index composite sur Nom, Postnom, Prenom pour les recherches de noms
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'Agents' 
    AND index_name = 'IX_Agents_Nom_Postnom_Prenom';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_Agents_Nom_Postnom_Prenom` 
        ON `Agents` (`Nom`, `Postnom`, `Prenom`);
    END IF;
    
    -- Index sur Email pour les recherches par email (si non null)
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'Agents' 
    AND index_name = 'IX_Agents_Email';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_Agents_Email` 
        ON `Agents` (`Email`(255));
    END IF;
END //
DELIMITER ;

-- Exécuter la procédure pour créer les index
CALL CreateAgentsIndexesIfNotExist();

-- Supprimer la procédure temporaire
DROP PROCEDURE IF EXISTS CreateAgentsIndexesIfNotExist;

-- Message de confirmation
SELECT '✅ Script exécuté avec succès. Table Agents créée ou déjà existante avec tous les index.' AS resultat;
