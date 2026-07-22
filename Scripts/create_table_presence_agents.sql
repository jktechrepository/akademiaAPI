-- =====================================================
-- Script SQL pour créer la table PresenceAgents
-- Date: 24 Novembre 2025
-- Description: Table pour gérer le pointage de présence du personnel (Enseignants et Agents)
-- =====================================================
-- Ce script est IDEMPOTENT : peut être exécuté plusieurs fois sans erreur
-- =====================================================

-- Désactiver temporairement les vérifications de clés étrangères
SET FOREIGN_KEY_CHECKS = 0;

-- Créer la table uniquement si elle n'existe pas
CREATE TABLE IF NOT EXISTS `PresenceAgents` (
    `IdPresenceAgents` int NOT NULL AUTO_INCREMENT,
    
    -- RÉFÉRENCE POLYMORPHE (Enseignant OU Agent)
    `IdEnseignant` int NULL,
    `IdAgent` int NULL,
    `TypePersonnel` varchar(20) CHARACTER SET utf8mb4 NOT NULL COMMENT 'Enseignant ou Agent',
    
    -- INFORMATIONS DE POINTAGE
    `DatePresence` datetime(6) NOT NULL,
    `HeureArrivee` time(6) NOT NULL,
    `HeureDepart` time(6) NULL COMMENT 'Null si pas encore pointé le départ',
    
    -- STATUT DE PRÉSENCE
    `StatutPresence` varchar(20) CHARACTER SET utf8mb4 NOT NULL COMMENT 'Present, Absent, Retard, Congé, Permission, Mission, Maladie, Formation',
    `Motif` varchar(500) CHARACTER SET utf8mb4 NULL COMMENT 'Justification si absent/retard/permission',
    
    -- GÉOLOCALISATION
    `Longitude` longtext CHARACTER SET utf8mb4 NULL,
    `Latitude` longtext CHARACTER SET utf8mb4 NULL,
    
    -- MODE DE POINTAGE
    `ModePointage` varchar(30) CHARACTER SET utf8mb4 NULL COMMENT 'Badge, Biométrique, Manuel, QRCode, Mobile, Web',
    `ReferencePointage` longtext CHARACTER SET utf8mb4 NULL COMMENT 'ID du badge, empreinte digitale, etc.',
    
    -- SITE DE POINTAGE
    `IdSite` int NULL,
    
    -- VALIDATION PAR SUPERVISEUR
    `EstValide` tinyint(1) NOT NULL DEFAULT 1 COMMENT 'Par défaut validé',
    `IdValidateur` int NULL COMMENT 'ID de l''utilisateur qui a validé',
    `DateValidation` datetime(6) NULL,
    `CommentaireValidateur` varchar(500) CHARACTER SET utf8mb4 NULL,
    
    -- CALCULS AUTOMATIQUES
    `MinutesTravaillees` int NULL COMMENT 'Calculé: HeureDepart - HeureArrivee',
    `MinutesRetard` int NULL COMMENT 'Si arrivé après heure prévue',
    `EstJustifie` tinyint(1) NOT NULL DEFAULT 0 COMMENT 'Si absence/retard est justifié',
    
    -- DOCUMENTS JUSTIFICATIFS
    `DocumentJustificatifUrl` longtext CHARACTER SET utf8mb4 NULL COMMENT 'Certificat médical, autorisation, etc.',
    
    -- STATUT ET DATES TECHNIQUES
    `Statut` tinyint(1) NOT NULL DEFAULT 1,
    `DateCreation` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `DateModification` datetime(6) NULL,
    
    CONSTRAINT `PK_PresenceAgents` PRIMARY KEY (`IdPresenceAgents`),
    CONSTRAINT `FK_PresenceAgents_Enseignants_IdEnseignant` 
        FOREIGN KEY (`IdEnseignant`) 
        REFERENCES `Enseignants` (`IdEnseignant`) 
        ON DELETE RESTRICT,
    CONSTRAINT `FK_PresenceAgents_Agents_IdAgent` 
        FOREIGN KEY (`IdAgent`) 
        REFERENCES `Agents` (`IdAgent`) 
        ON DELETE RESTRICT,
    CONSTRAINT `FK_PresenceAgents_Sites_IdSite` 
        FOREIGN KEY (`IdSite`) 
        REFERENCES `Sites` (`IdSite`) 
        ON DELETE RESTRICT,
    CONSTRAINT `FK_PresenceAgents_Utilisateurs_IdValidateur` 
        FOREIGN KEY (`IdValidateur`) 
        REFERENCES `Utilisateurs` (`IdUtilisateur`) 
        ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

-- Réactiver les vérifications de clés étrangères
SET FOREIGN_KEY_CHECKS = 1;

-- =====================================================
-- CRÉATION DES INDEX POUR AMÉLIORER LES PERFORMANCES
-- =====================================================

-- Procédure pour créer les index s'ils n'existent pas
DROP PROCEDURE IF EXISTS CreatePresenceAgentsIndexesIfNotExist;
DELIMITER //
CREATE PROCEDURE CreatePresenceAgentsIndexesIfNotExist()
BEGIN
    DECLARE index_exists INT DEFAULT 0;
    
    -- Index sur IdEnseignant
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'PresenceAgents' 
    AND index_name = 'IX_PresenceAgents_IdEnseignant';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_PresenceAgents_IdEnseignant` 
        ON `PresenceAgents` (`IdEnseignant`);
    END IF;
    
    -- Index sur IdAgent
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'PresenceAgents' 
    AND index_name = 'IX_PresenceAgents_IdAgent';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_PresenceAgents_IdAgent` 
        ON `PresenceAgents` (`IdAgent`);
    END IF;
    
    -- Index sur IdSite
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'PresenceAgents' 
    AND index_name = 'IX_PresenceAgents_IdSite';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_PresenceAgents_IdSite` 
        ON `PresenceAgents` (`IdSite`);
    END IF;
    
    -- Index sur IdValidateur
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'PresenceAgents' 
    AND index_name = 'IX_PresenceAgents_IdValidateur';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_PresenceAgents_IdValidateur` 
        ON `PresenceAgents` (`IdValidateur`);
    END IF;
    
    -- Index composite sur DatePresence et IdEnseignant
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'PresenceAgents' 
    AND index_name = 'IX_PresenceAgents_DatePresence_IdEnseignant';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_PresenceAgents_DatePresence_IdEnseignant` 
        ON `PresenceAgents` (`DatePresence`, `IdEnseignant`);
    END IF;
    
    -- Index composite sur DatePresence et IdAgent
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'PresenceAgents' 
    AND index_name = 'IX_PresenceAgents_DatePresence_IdAgent';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_PresenceAgents_DatePresence_IdAgent` 
        ON `PresenceAgents` (`DatePresence`, `IdAgent`);
    END IF;
    
    -- Index composite sur DatePresence et IdSite
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'PresenceAgents' 
    AND index_name = 'IX_PresenceAgents_DatePresence_IdSite';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_PresenceAgents_DatePresence_IdSite` 
        ON `PresenceAgents` (`DatePresence`, `IdSite`);
    END IF;
    
    -- Index sur StatutPresence pour les recherches par statut
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'PresenceAgents' 
    AND index_name = 'IX_PresenceAgents_StatutPresence';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_PresenceAgents_StatutPresence` 
        ON `PresenceAgents` (`StatutPresence`);
    END IF;
    
    -- Index sur Statut pour les recherches actives/inactives
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'PresenceAgents' 
    AND index_name = 'IX_PresenceAgents_Statut';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_PresenceAgents_Statut` 
        ON `PresenceAgents` (`Statut`);
    END IF;
END //
DELIMITER ;

-- Exécuter la procédure pour créer les index
CALL CreatePresenceAgentsIndexesIfNotExist();

-- Supprimer la procédure temporaire
DROP PROCEDURE IF EXISTS CreatePresenceAgentsIndexesIfNotExist;

-- Message de confirmation
SELECT '✅ Script exécuté avec succès. Table PresenceAgents créée ou déjà existante avec tous les index.' AS resultat;

