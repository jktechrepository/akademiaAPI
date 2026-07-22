-- =====================================================
-- Script SQL pour créer la table UserRoles
-- Date: 24 Novembre 2025
-- Description: Table de liaison many-to-many entre Utilisateurs et Roles
--              Permet à un utilisateur d'avoir plusieurs rôles avec un rôle principal
-- =====================================================
-- Ce script est IDEMPOTENT : peut être exécuté plusieurs fois sans erreur
-- =====================================================

-- Désactiver temporairement les vérifications de clés étrangères
SET FOREIGN_KEY_CHECKS = 0;

-- Créer la table uniquement si elle n'existe pas
CREATE TABLE IF NOT EXISTS `UserRoles` (
    `IdUtilisateurRole` int NOT NULL AUTO_INCREMENT,
    
    -- RELATIONS
    `IdUtilisateur` int NOT NULL COMMENT 'Référence vers l''utilisateur',
    `IdRole` int NOT NULL COMMENT 'Référence vers le rôle',
    
    -- INFORMATIONS DU RÔLE
    `IsPrimary` tinyint(1) NOT NULL DEFAULT 0 COMMENT 'Indique si ce rôle est le rôle principal (un seul par utilisateur)',
    `DateAttribution` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) COMMENT 'Date d''attribution du rôle',
    `Statut` tinyint(1) NOT NULL DEFAULT 1 COMMENT 'Statut actif du rôle pour cet utilisateur',
    
    CONSTRAINT `PK_UserRoles` PRIMARY KEY (`IdUtilisateurRole`),
    CONSTRAINT `FK_UserRoles_Utilisateurs_IdUtilisateur` 
        FOREIGN KEY (`IdUtilisateur`) 
        REFERENCES `Utilisateurs` (`IdUtilisateur`) 
        ON DELETE CASCADE,
    CONSTRAINT `FK_UserRoles_Roles_IdRole` 
        FOREIGN KEY (`IdRole`) 
        REFERENCES `Roles` (`IdRole`) 
        ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

-- Réactiver les vérifications de clés étrangères
SET FOREIGN_KEY_CHECKS = 1;

-- =====================================================
-- CRÉATION DES INDEX POUR AMÉLIORER LES PERFORMANCES
-- =====================================================

-- Procédure pour créer les index s'ils n'existent pas
DROP PROCEDURE IF EXISTS CreateUserRolesIndexesIfNotExist;
DELIMITER //
CREATE PROCEDURE CreateUserRolesIndexesIfNotExist()
BEGIN
    DECLARE index_exists INT DEFAULT 0;
    
    -- Index composite sur (IdUtilisateur, IsPrimary) pour les recherches de rôle principal
    -- Note: Non-unique car MySQL/MariaDB ne supporte pas les index uniques filtrés
    -- La contrainte d'unicité est gérée au niveau applicatif
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'UserRoles' 
    AND index_name = 'IX_UserRoles_IdUtilisateur_IsPrimary';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_UserRoles_IdUtilisateur_IsPrimary` 
        ON `UserRoles` (`IdUtilisateur`, `IsPrimary`);
    END IF;
    
    -- Index composite sur (IdUtilisateur, Statut) pour les recherches de rôles actifs
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'UserRoles' 
    AND index_name = 'IX_UserRoles_IdUtilisateur_Statut';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_UserRoles_IdUtilisateur_Statut` 
        ON `UserRoles` (`IdUtilisateur`, `Statut`);
    END IF;
    
    -- Index sur IdRole pour les recherches par rôle
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'UserRoles' 
    AND index_name = 'IX_UserRoles_IdRole';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_UserRoles_IdRole` 
        ON `UserRoles` (`IdRole`);
    END IF;
    
    -- Index unique composite sur (IdUtilisateur, IdRole) pour éviter les doublons
    -- Un utilisateur ne peut pas avoir le même rôle assigné plusieurs fois
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'UserRoles' 
    AND index_name = 'IX_UserRoles_IdUtilisateur_IdRole';
    
    IF index_exists = 0 THEN
        CREATE UNIQUE INDEX `IX_UserRoles_IdUtilisateur_IdRole` 
        ON `UserRoles` (`IdUtilisateur`, `IdRole`);
    END IF;
    
    -- Index sur DateAttribution pour les recherches par date
    SELECT COUNT(*) INTO index_exists
    FROM information_schema.statistics 
    WHERE table_schema = DATABASE() 
    AND table_name = 'UserRoles' 
    AND index_name = 'IX_UserRoles_DateAttribution';
    
    IF index_exists = 0 THEN
        CREATE INDEX `IX_UserRoles_DateAttribution` 
        ON `UserRoles` (`DateAttribution`);
    END IF;
END //
DELIMITER ;

-- Exécuter la procédure pour créer les index
CALL CreateUserRolesIndexesIfNotExist();

-- Supprimer la procédure temporaire
DROP PROCEDURE IF EXISTS CreateUserRolesIndexesIfNotExist;

-- =====================================================
-- NOTES IMPORTANTES
-- =====================================================
-- 1. CONTRAINTE D'UNICITÉ DU RÔLE PRINCIPAL
--    - MySQL/MariaDB ne supporte pas les index uniques filtrés (WHERE IsPrimary = 1)
--    - La contrainte "un seul rôle principal par utilisateur" est gérée au niveau applicatif
--    - Le service UserRoleService garantit cette contrainte lors de l'assignation
--
-- 2. CONTRAINTE D'UNICITÉ (IdUtilisateur, IdRole)
--    - Un utilisateur ne peut pas avoir le même rôle assigné plusieurs fois
--    - Cette contrainte est garantie par l'index unique IX_UserRoles_IdUtilisateur_IdRole
--
-- 3. CASCADE DELETE
--    - Si un utilisateur est supprimé, tous ses rôles dans UserRoles sont automatiquement supprimés
--    - Si un rôle est supprimé, la suppression est RESTRICT (empêche la suppression si des utilisateurs ont ce rôle)
--
-- 4. MIGRATION DES DONNÉES EXISTANTES
--    - Si vous avez déjà des utilisateurs avec des rôles dans la table Utilisateurs.IdRole,
--    - utilisez le script migrate_utilisateurs_to_user_roles.sql pour migrer les données
-- =====================================================

-- Message de confirmation
SELECT '✅ Script exécuté avec succès. Table UserRoles créée ou déjà existante avec tous les index.' AS resultat;

