-- =====================================================
-- Script SQL pour créer la table UtilisateurRoles
-- Système Multi-Rôle : Permet à un utilisateur d'avoir plusieurs rôles
-- =====================================================
-- Date: 2025-01-XX
-- Description: Création de la table de liaison many-to-many entre Utilisateurs et Roles
-- =====================================================

-- Vérifier si la table existe déjà
SET @table_exists = (
    SELECT COUNT(*) 
    FROM information_schema.TABLES 
    WHERE TABLE_SCHEMA = DATABASE() 
    AND TABLE_NAME = 'UtilisateurRoles'
);

-- Créer la table uniquement si elle n'existe pas
SET @sql = IF(@table_exists = 0,
    'CREATE TABLE `UtilisateurRoles` (
        `IdUtilisateurRole` INT NOT NULL AUTO_INCREMENT,
        `IdUtilisateur` INT NOT NULL,
        `IdRole` INT NOT NULL,
        `EstRolePrincipal` TINYINT(1) NOT NULL DEFAULT 0 COMMENT ''Indique si ce rôle est le rôle principal de l''utilisateur'',
        `DateAttribution` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT ''Date d''attribution du rôle'',
        `Statut` TINYINT(1) NOT NULL DEFAULT 1 COMMENT ''Statut actif du rôle pour cet utilisateur'',
        
        PRIMARY KEY (`IdUtilisateurRole`),
        
        -- Clé étrangère vers Utilisateurs
        CONSTRAINT `FK_UtilisateurRoles_Utilisateurs` 
            FOREIGN KEY (`IdUtilisateur`) 
            REFERENCES `Utilisateurs` (`IdUtilisateur`) 
            ON DELETE CASCADE 
            ON UPDATE CASCADE,
        
        -- Clé étrangère vers Roles
        CONSTRAINT `FK_UtilisateurRoles_Roles` 
            FOREIGN KEY (`IdRole`) 
            REFERENCES `Roles` (`IdRole`) 
            ON DELETE RESTRICT 
            ON UPDATE CASCADE,
        
        -- Index pour améliorer les performances
        INDEX `IX_UtilisateurRoles_IdUtilisateur_Statut` (`IdUtilisateur`, `Statut`),
        INDEX `IX_UtilisateurRoles_IdRole` (`IdRole`),
        
        -- Contrainte d''unicité : un utilisateur ne peut avoir qu''un seul rôle principal
        -- Note: MySQL ne supporte pas les index filtrés directement, on utilisera un trigger ou une logique applicative
        UNIQUE INDEX `UQ_UtilisateurRoles_Utilisateur_Role` (`IdUtilisateur`, `IdRole`)
        
    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci 
    COMMENT=''Table de liaison pour la relation many-to-many entre Utilisateurs et Roles'';',
    'SELECT ''Table UtilisateurRoles existe déjà, aucune action nécessaire'' AS Message;'
);

PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- =====================================================
-- Migration des données existantes
-- =====================================================
-- Migrer les rôles existants depuis Utilisateurs.IdRole vers UtilisateurRoles
-- Cette migration marque le rôle existant comme rôle principal

INSERT INTO `UtilisateurRoles` (`IdUtilisateur`, `IdRole`, `EstRolePrincipal`, `DateAttribution`, `Statut`)
SELECT 
    `IdUtilisateur`,
    `IdRole`,
    1 AS `EstRolePrincipal`, -- Marquer comme rôle principal
    `DateCreation` AS `DateAttribution`,
    1 AS `Statut`
FROM `Utilisateurs`
WHERE `IdRole` IS NOT NULL
  AND `Statut` = 1
  AND NOT EXISTS (
      -- Éviter les doublons si la migration a déjà été effectuée
      SELECT 1 
      FROM `UtilisateurRoles` ur 
      WHERE ur.`IdUtilisateur` = `Utilisateurs`.`IdUtilisateur` 
        AND ur.`IdRole` = `Utilisateurs`.`IdRole`
  );

-- =====================================================
-- Création d'un trigger pour garantir qu'un seul rôle principal existe par utilisateur
-- =====================================================

-- Supprimer le trigger s'il existe déjà
DROP TRIGGER IF EXISTS `TRG_UtilisateurRoles_OnePrincipalPerUser_BeforeInsert`;
DROP TRIGGER IF EXISTS `TRG_UtilisateurRoles_OnePrincipalPerUser_BeforeUpdate`;

-- Trigger BEFORE INSERT : S'assurer qu'un seul rôle principal existe
DELIMITER $$

CREATE TRIGGER `TRG_UtilisateurRoles_OnePrincipalPerUser_BeforeInsert`
BEFORE INSERT ON `UtilisateurRoles`
FOR EACH ROW
BEGIN
    -- Si on essaie d'insérer un rôle principal, désactiver les autres
    IF NEW.`EstRolePrincipal` = 1 THEN
        UPDATE `UtilisateurRoles`
        SET `EstRolePrincipal` = 0
        WHERE `IdUtilisateur` = NEW.`IdUtilisateur`
          AND `IdUtilisateurRole` != NEW.`IdUtilisateurRole`
          AND `EstRolePrincipal` = 1;
    END IF;
END$$

-- Trigger BEFORE UPDATE : S'assurer qu'un seul rôle principal existe
CREATE TRIGGER `TRG_UtilisateurRoles_OnePrincipalPerUser_BeforeUpdate`
BEFORE UPDATE ON `UtilisateurRoles`
FOR EACH ROW
BEGIN
    -- Si on essaie de définir un rôle comme principal, désactiver les autres
    IF NEW.`EstRolePrincipal` = 1 AND OLD.`EstRolePrincipal` = 0 THEN
        UPDATE `UtilisateurRoles`
        SET `EstRolePrincipal` = 0
        WHERE `IdUtilisateur` = NEW.`IdUtilisateur`
          AND `IdUtilisateurRole` != NEW.`IdUtilisateurRole`
          AND `EstRolePrincipal` = 1;
    END IF;
END$$

DELIMITER ;

-- =====================================================
-- Vérification et affichage des résultats
-- =====================================================

SELECT 
    'Table UtilisateurRoles créée avec succès' AS Message,
    COUNT(*) AS NombreDeRolesAttribues
FROM `UtilisateurRoles`;

SELECT 
    'Résumé des rôles par utilisateur' AS Info,
    `IdUtilisateur`,
    COUNT(*) AS NombreDeRoles,
    SUM(CASE WHEN `EstRolePrincipal` = 1 THEN 1 ELSE 0 END) AS NombreDeRolesPrincipaux
FROM `UtilisateurRoles`
WHERE `Statut` = 1
GROUP BY `IdUtilisateur`
ORDER BY `IdUtilisateur`;

