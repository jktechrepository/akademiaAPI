CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    ALTER DATABASE CHARACTER SET utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Roles` (
        `IdRole` int NOT NULL AUTO_INCREMENT,
        `Nom` longtext CHARACTER SET utf8mb4 NOT NULL,
        `Statut` tinyint(1) NOT NULL,
        `DateCreation` datetime(6) NOT NULL,
        CONSTRAINT `PK_Roles` PRIMARY KEY (`IdRole`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Universites` (
        `IdUniversite` int NOT NULL AUTO_INCREMENT,
        `Statut` tinyint(1) NOT NULL,
        `NomUniversite` longtext CHARACTER SET utf8mb4 NOT NULL,
        `Description` longtext CHARACTER SET utf8mb4 NULL,
        `Logo` longtext CHARACTER SET utf8mb4 NULL,
        `Telephone` longtext CHARACTER SET utf8mb4 NULL,
        `EmailContact` longtext CHARACTER SET utf8mb4 NULL,
        `SiteWeb` longtext CHARACTER SET utf8mb4 NULL,
        `DateCreation` datetime(6) NULL,
        CONSTRAINT `PK_Universites` PRIMARY KEY (`IdUniversite`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `AnneeAccademiques` (
        `IdAnneeAccademique` int NOT NULL AUTO_INCREMENT,
        `LibelleAnneeAccademique` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
        `DateDebut` datetime(6) NOT NULL,
        `DateFin` datetime(6) NOT NULL,
        `IdUniversite` int NULL,
        `Statut` tinyint(1) NOT NULL,
        `DateCreation` datetime(6) NOT NULL,
        CONSTRAINT `PK_AnneeAccademiques` PRIMARY KEY (`IdAnneeAccademique`),
        CONSTRAINT `FK_AnneeAccademiques_Universites_IdUniversite` FOREIGN KEY (`IdUniversite`) REFERENCES `Universites` (`IdUniversite`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Enseignants` (
        `IdEnseignant` int NOT NULL AUTO_INCREMENT,
        `Matricule` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
        `Nom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `Postnom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `Prenom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `Genre` varchar(10) CHARACTER SET utf8mb4 NOT NULL,
        `DateNaissance` datetime(6) NOT NULL,
        `TelephoneEnseignant` longtext CHARACTER SET utf8mb4 NULL,
        `EmailEnseignant` longtext CHARACTER SET utf8mb4 NULL,
        `Statut` tinyint(1) NOT NULL,
        `EtatCivil` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `Specialite` longtext CHARACTER SET utf8mb4 NULL,
        `TypeEngagement` longtext CHARACTER SET utf8mb4 NULL,
        `PhotoUrl` longtext CHARACTER SET utf8mb4 NULL,
        `IdUniversite` int NULL,
        `DateCreation` datetime(6) NOT NULL,
        `Province` longtext CHARACTER SET utf8mb4 NULL,
        `Ville` longtext CHARACTER SET utf8mb4 NULL,
        `Commune` longtext CHARACTER SET utf8mb4 NULL,
        `Quartier` longtext CHARACTER SET utf8mb4 NULL,
        `Avenue` longtext CHARACTER SET utf8mb4 NULL,
        `Numero` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_Enseignants` PRIMARY KEY (`IdEnseignant`),
        CONSTRAINT `FK_Enseignants_Universites_IdUniversite` FOREIGN KEY (`IdUniversite`) REFERENCES `Universites` (`IdUniversite`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Sites` (
        `IdSite` int NOT NULL AUTO_INCREMENT,
        `Nom` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
        `Slogan` longtext CHARACTER SET utf8mb4 NULL,
        `Longitute` longtext CHARACTER SET utf8mb4 NULL,
        `Latitude` longtext CHARACTER SET utf8mb4 NULL,
        `Description` longtext CHARACTER SET utf8mb4 NULL,
        `Type` longtext CHARACTER SET utf8mb4 NULL,
        `Logo` longtext CHARACTER SET utf8mb4 NULL,
        `Telephone` longtext CHARACTER SET utf8mb4 NULL,
        `EmailContact` longtext CHARACTER SET utf8mb4 NULL,
        `SiteWeb` longtext CHARACTER SET utf8mb4 NULL,
        `IdUniversite` int NULL,
        `Statut` tinyint(1) NOT NULL,
        `DateCreation` datetime(6) NOT NULL,
        `Province` longtext CHARACTER SET utf8mb4 NULL,
        `Ville` longtext CHARACTER SET utf8mb4 NULL,
        `Commune` longtext CHARACTER SET utf8mb4 NULL,
        `Quartier` longtext CHARACTER SET utf8mb4 NULL,
        `Avenue` longtext CHARACTER SET utf8mb4 NULL,
        `Numero` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_Sites` PRIMARY KEY (`IdSite`),
        CONSTRAINT `FK_Sites_Universites_IdUniversite` FOREIGN KEY (`IdUniversite`) REFERENCES `Universites` (`IdUniversite`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Facultes` (
        `IdFaculte` int NOT NULL AUTO_INCREMENT,
        `NomFaculte` longtext CHARACTER SET utf8mb4 NOT NULL,
        `Statut` tinyint(1) NOT NULL,
        `IdSite` int NULL,
        `DateCreation` datetime(6) NULL,
        CONSTRAINT `PK_Facultes` PRIMARY KEY (`IdFaculte`),
        CONSTRAINT `FK_Facultes_Sites_IdSite` FOREIGN KEY (`IdSite`) REFERENCES `Sites` (`IdSite`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Cours` (
        `IdCours` int NOT NULL AUTO_INCREMENT,
        `NomCours` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `Ponderation` int NULL,
        `Statut` tinyint(1) NOT NULL,
        `IdFaculte` int NOT NULL,
        `DateCreation` datetime(6) NULL,
        CONSTRAINT `PK_Cours` PRIMARY KEY (`IdCours`),
        CONSTRAINT `FK_Cours_Facultes_IdFaculte` FOREIGN KEY (`IdFaculte`) REFERENCES `Facultes` (`IdFaculte`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Departements` (
        `IdDepartement` int NOT NULL AUTO_INCREMENT,
        `NomDepartement` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `IdFaculte` int NULL,
        `Statut` tinyint(1) NOT NULL,
        `DateCreation` datetime(6) NOT NULL,
        CONSTRAINT `PK_Departements` PRIMARY KEY (`IdDepartement`),
        CONSTRAINT `FK_Departements_Facultes_IdFaculte` FOREIGN KEY (`IdFaculte`) REFERENCES `Facultes` (`IdFaculte`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `AffectationCours` (
        `IdAffectationCours` int NOT NULL AUTO_INCREMENT,
        `IdEnseignant` int NOT NULL,
        `IdCours` int NOT NULL,
        `IdAnneeAccademique` int NOT NULL,
        `DateAffectation` datetime(6) NOT NULL,
        `DateFinAffectation` datetime(6) NULL,
        `Statut` tinyint(1) NOT NULL,
        `Commentaire` varchar(500) CHARACTER SET utf8mb4 NULL,
        `DateCreation` datetime(6) NOT NULL,
        CONSTRAINT `PK_AffectationCours` PRIMARY KEY (`IdAffectationCours`),
        CONSTRAINT `FK_AffectationCours_AnneeAccademiques_IdAnneeAccademique` FOREIGN KEY (`IdAnneeAccademique`) REFERENCES `AnneeAccademiques` (`IdAnneeAccademique`) ON DELETE RESTRICT,
        CONSTRAINT `FK_AffectationCours_Cours_IdCours` FOREIGN KEY (`IdCours`) REFERENCES `Cours` (`IdCours`) ON DELETE RESTRICT,
        CONSTRAINT `FK_AffectationCours_Enseignants_IdEnseignant` FOREIGN KEY (`IdEnseignant`) REFERENCES `Enseignants` (`IdEnseignant`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `RessourcePedagogiques` (
        `IdRessourcePedagogique` int NOT NULL AUTO_INCREMENT,
        `TitreRessourcePedagogique` longtext CHARACTER SET utf8mb4 NOT NULL,
        `FormatRessourcePedagogique` longtext CHARACTER SET utf8mb4 NOT NULL,
        `UrlRessourcePedagogique` longtext CHARACTER SET utf8mb4 NOT NULL,
        `Statut` tinyint(1) NOT NULL,
        `IdCours` int NOT NULL,
        `DateCreation` datetime(6) NOT NULL,
        CONSTRAINT `PK_RessourcePedagogiques` PRIMARY KEY (`IdRessourcePedagogique`),
        CONSTRAINT `FK_RessourcePedagogiques_Cours_IdCours` FOREIGN KEY (`IdCours`) REFERENCES `Cours` (`IdCours`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Seances` (
        `IdSeance` int NOT NULL AUTO_INCREMENT,
        `Statut` tinyint(1) NOT NULL,
        `DateSeance` datetime(6) NOT NULL,
        `HeureDebut` time(6) NOT NULL,
        `HeureFin` time(6) NOT NULL,
        `TypeSeance` longtext CHARACTER SET utf8mb4 NULL,
        `Theme` longtext CHARACTER SET utf8mb4 NULL,
        `IdCours` int NOT NULL,
        `DateCreation` datetime(6) NULL,
        CONSTRAINT `PK_Seances` PRIMARY KEY (`IdSeance`),
        CONSTRAINT `FK_Seances_Cours_IdCours` FOREIGN KEY (`IdCours`) REFERENCES `Cours` (`IdCours`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Options` (
        `IdOption` int NOT NULL AUTO_INCREMENT,
        `NomOption` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `Statut` tinyint(1) NOT NULL,
        `IdDepartement` int NOT NULL,
        `DateCreation` datetime(6) NOT NULL,
        CONSTRAINT `PK_Options` PRIMARY KEY (`IdOption`),
        CONSTRAINT `FK_Options_Departements_IdDepartement` FOREIGN KEY (`IdDepartement`) REFERENCES `Departements` (`IdDepartement`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Promotions` (
        `IdPromotion` int NOT NULL AUTO_INCREMENT,
        `NomPromotion` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `Statut` tinyint(1) NOT NULL,
        `Niveau` longtext CHARACTER SET utf8mb4 NULL,
        `IdFaculte` int NULL,
        `IdDepartement` int NULL,
        `IdOption` int NULL,
        `DateCreation` datetime(6) NULL,
        CONSTRAINT `PK_Promotions` PRIMARY KEY (`IdPromotion`),
        CONSTRAINT `FK_Promotions_Departements_IdDepartement` FOREIGN KEY (`IdDepartement`) REFERENCES `Departements` (`IdDepartement`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Promotions_Facultes_IdFaculte` FOREIGN KEY (`IdFaculte`) REFERENCES `Facultes` (`IdFaculte`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Promotions_Options_IdOption` FOREIGN KEY (`IdOption`) REFERENCES `Options` (`IdOption`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `CoursPromotions` (
        `IdCoursPromotion` int NOT NULL AUTO_INCREMENT,
        `IdCours` int NOT NULL,
        `IdPromotion` int NOT NULL,
        `DateCreation` datetime(6) NOT NULL,
        `Statut` tinyint(1) NOT NULL,
        CONSTRAINT `PK_CoursPromotions` PRIMARY KEY (`IdCoursPromotion`),
        CONSTRAINT `FK_CoursPromotions_Cours_IdCours` FOREIGN KEY (`IdCours`) REFERENCES `Cours` (`IdCours`) ON DELETE CASCADE,
        CONSTRAINT `FK_CoursPromotions_Promotions_IdPromotion` FOREIGN KEY (`IdPromotion`) REFERENCES `Promotions` (`IdPromotion`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Etudiants` (
        `IdEtudiant` int NOT NULL AUTO_INCREMENT,
        `ReferenceEtudiant` char(36) COLLATE ascii_general_ci NOT NULL,
        `Matricule` longtext CHARACTER SET utf8mb4 NULL,
        `Nom` longtext CHARACTER SET utf8mb4 NULL,
        `Postnom` longtext CHARACTER SET utf8mb4 NULL,
        `Prenom` longtext CHARACTER SET utf8mb4 NULL,
        `EmailEtudiant` longtext CHARACTER SET utf8mb4 NULL,
        `NomComplet` longtext CHARACTER SET utf8mb4 NULL,
        `Genre` longtext CHARACTER SET utf8mb4 NULL,
        `DateNaissance` datetime(6) NOT NULL,
        `LieuNaissance` longtext CHARACTER SET utf8mb4 NULL,
        `PhotoUrl` longtext CHARACTER SET utf8mb4 NULL,
        `Nationalite` longtext CHARACTER SET utf8mb4 NOT NULL,
        `Commentaire` longtext CHARACTER SET utf8mb4 NULL,
        `IdPromotion` int NULL,
        `NomCompletTuteur` longtext CHARACTER SET utf8mb4 NULL,
        `TelephoneTuteur` longtext CHARACTER SET utf8mb4 NULL,
        `Statut` tinyint(1) NOT NULL,
        `SerialNumber` longtext CHARACTER SET utf8mb4 NULL,
        `DateCreation` datetime(6) NOT NULL,
        `Province` longtext CHARACTER SET utf8mb4 NULL,
        `Ville` longtext CHARACTER SET utf8mb4 NULL,
        `Commune` longtext CHARACTER SET utf8mb4 NULL,
        `Quartier` longtext CHARACTER SET utf8mb4 NULL,
        `Avenue` longtext CHARACTER SET utf8mb4 NULL,
        `Numero` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_Etudiants` PRIMARY KEY (`IdEtudiant`),
        CONSTRAINT `FK_Etudiants_Promotions_IdPromotion` FOREIGN KEY (`IdPromotion`) REFERENCES `Promotions` (`IdPromotion`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Evaluations` (
        `IdEvaluation` int NOT NULL AUTO_INCREMENT,
        `TypeEvaluation` longtext CHARACTER SET utf8mb4 NULL,
        `Coefficient` double NOT NULL,
        `IdCours` int NOT NULL,
        `IdPromotion` int NOT NULL,
        `Statut` tinyint(1) NOT NULL,
        `DateCreation` datetime(6) NULL,
        CONSTRAINT `PK_Evaluations` PRIMARY KEY (`IdEvaluation`),
        CONSTRAINT `FK_Evaluations_Cours_IdCours` FOREIGN KEY (`IdCours`) REFERENCES `Cours` (`IdCours`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Evaluations_Promotions_IdPromotion` FOREIGN KEY (`IdPromotion`) REFERENCES `Promotions` (`IdPromotion`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Frais` (
        `IdFrais` int NOT NULL AUTO_INCREMENT,
        `LibelleFrais` varchar(200) CHARACTER SET utf8mb4 NOT NULL,
        `Montant` double NOT NULL,
        `Statut` tinyint(1) NOT NULL,
        `Devise` varchar(10) CHARACTER SET utf8mb4 NOT NULL,
        `TypeFrais` longtext CHARACTER SET utf8mb4 NULL,
        `Periodicite` longtext CHARACTER SET utf8mb4 NULL,
        `Description` longtext CHARACTER SET utf8mb4 NULL,
        `IdFaculte` int NULL,
        `IdSite` int NULL,
        `IdDepartement` int NULL,
        `IdOption` int NULL,
        `IdPromotion` int NULL,
        `DateCreation` datetime(6) NOT NULL,
        CONSTRAINT `PK_Frais` PRIMARY KEY (`IdFrais`),
        CONSTRAINT `FK_Frais_Departements_IdDepartement` FOREIGN KEY (`IdDepartement`) REFERENCES `Departements` (`IdDepartement`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Frais_Facultes_IdFaculte` FOREIGN KEY (`IdFaculte`) REFERENCES `Facultes` (`IdFaculte`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Frais_Options_IdOption` FOREIGN KEY (`IdOption`) REFERENCES `Options` (`IdOption`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Frais_Promotions_IdPromotion` FOREIGN KEY (`IdPromotion`) REFERENCES `Promotions` (`IdPromotion`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Frais_Sites_IdSite` FOREIGN KEY (`IdSite`) REFERENCES `Sites` (`IdSite`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Horaires` (
        `IdHoraire` int NOT NULL AUTO_INCREMENT,
        `HeureDebut` time(6) NOT NULL,
        `HeureFin` time(6) NOT NULL,
        `HeureDebutPause` time(6) NOT NULL,
        `HeureFinPause` time(6) NOT NULL,
        `Statut` tinyint(1) NOT NULL,
        `IdPromotion` int NOT NULL,
        `DateCreation` datetime(6) NOT NULL,
        CONSTRAINT `PK_Horaires` PRIMARY KEY (`IdHoraire`),
        CONSTRAINT `FK_Horaires_Promotions_IdPromotion` FOREIGN KEY (`IdPromotion`) REFERENCES `Promotions` (`IdPromotion`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Inscriptions` (
        `IdInscription` int NOT NULL AUTO_INCREMENT,
        `Type` longtext CHARACTER SET utf8mb4 NOT NULL,
        `IdEtudiant` int NOT NULL,
        `Statut` tinyint(1) NOT NULL,
        `IdSite` int NOT NULL,
        `IdPromotion` int NOT NULL,
        `IdAnneeAccademique` int NOT NULL,
        `DateInscription` datetime(6) NOT NULL,
        `StatutInscription` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `DateCreation` datetime(6) NOT NULL,
        CONSTRAINT `PK_Inscriptions` PRIMARY KEY (`IdInscription`),
        CONSTRAINT `FK_Inscriptions_AnneeAccademiques_IdAnneeAccademique` FOREIGN KEY (`IdAnneeAccademique`) REFERENCES `AnneeAccademiques` (`IdAnneeAccademique`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Inscriptions_Etudiants_IdEtudiant` FOREIGN KEY (`IdEtudiant`) REFERENCES `Etudiants` (`IdEtudiant`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Inscriptions_Promotions_IdPromotion` FOREIGN KEY (`IdPromotion`) REFERENCES `Promotions` (`IdPromotion`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Inscriptions_Sites_IdSite` FOREIGN KEY (`IdSite`) REFERENCES `Sites` (`IdSite`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Utilisateurs` (
        `IdUtilisateur` int NOT NULL AUTO_INCREMENT,
        `ReferenceUtilisateur` char(36) COLLATE ascii_general_ci NOT NULL,
        `NomUtilisateur` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `PostNomUtilisateur` longtext CHARACTER SET utf8mb4 NULL,
        `PrenomUtilisateur` longtext CHARACTER SET utf8mb4 NULL,
        `Email` longtext CHARACTER SET utf8mb4 NULL,
        `Telephone` longtext CHARACTER SET utf8mb4 NULL,
        `DefaultUsername` varchar(255) CHARACTER SET utf8mb4 NULL,
        `PhotoUrl` longtext CHARACTER SET utf8mb4 NULL,
        `LieuNaissance` longtext CHARACTER SET utf8mb4 NULL,
        `DateNaissance` datetime(6) NULL,
        `Genre` longtext CHARACTER SET utf8mb4 NULL,
        `MotDePasseHash` longtext CHARACTER SET utf8mb4 NULL,
        `Statut` tinyint(1) NOT NULL,
        `IdRole` int NOT NULL,
        `IdUniversite` int NULL,
        `IdEtudiant` int NULL,
        `IdEnseignant` int NULL,
        `DateCreation` datetime(6) NOT NULL,
        `IsConnecte` tinyint(1) NOT NULL,
        `DoitChangerMotDePasse` tinyint(1) NOT NULL,
        `Province` longtext CHARACTER SET utf8mb4 NULL,
        `Ville` longtext CHARACTER SET utf8mb4 NULL,
        `Commune` longtext CHARACTER SET utf8mb4 NULL,
        `Quartier` longtext CHARACTER SET utf8mb4 NULL,
        `Avenue` longtext CHARACTER SET utf8mb4 NULL,
        `Numero` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_Utilisateurs` PRIMARY KEY (`IdUtilisateur`),
        CONSTRAINT `FK_Utilisateurs_Enseignants_IdEnseignant` FOREIGN KEY (`IdEnseignant`) REFERENCES `Enseignants` (`IdEnseignant`),
        CONSTRAINT `FK_Utilisateurs_Etudiants_IdEtudiant` FOREIGN KEY (`IdEtudiant`) REFERENCES `Etudiants` (`IdEtudiant`),
        CONSTRAINT `FK_Utilisateurs_Roles_IdRole` FOREIGN KEY (`IdRole`) REFERENCES `Roles` (`IdRole`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Utilisateurs_Universites_IdUniversite` FOREIGN KEY (`IdUniversite`) REFERENCES `Universites` (`IdUniversite`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Presences` (
        `IdPresence` int NOT NULL AUTO_INCREMENT,
        `IdEtudiant` int NOT NULL,
        `Statut` tinyint(1) NOT NULL,
        `HeureArrivee` time(6) NOT NULL,
        `DateDuJour` datetime(6) NOT NULL,
        `StatutPresence` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `Longitute` longtext CHARACTER SET utf8mb4 NOT NULL,
        `Latitude` longtext CHARACTER SET utf8mb4 NOT NULL,
        `IdSeance` int NOT NULL,
        `DateCreation` datetime(6) NOT NULL,
        `HoraireIdHoraire` int NULL,
        CONSTRAINT `PK_Presences` PRIMARY KEY (`IdPresence`),
        CONSTRAINT `FK_Presences_Etudiants_IdEtudiant` FOREIGN KEY (`IdEtudiant`) REFERENCES `Etudiants` (`IdEtudiant`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Presences_Horaires_HoraireIdHoraire` FOREIGN KEY (`HoraireIdHoraire`) REFERENCES `Horaires` (`IdHoraire`),
        CONSTRAINT `FK_Presences_Seances_IdSeance` FOREIGN KEY (`IdSeance`) REFERENCES `Seances` (`IdSeance`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Documents` (
        `IdDocument` int NOT NULL AUTO_INCREMENT,
        `IdEtudiant` int NOT NULL,
        `TypeDocument` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `Statut` tinyint(1) NOT NULL,
        `IdUtilisateur` int NOT NULL,
        `DateCreation` datetime(6) NOT NULL,
        CONSTRAINT `PK_Documents` PRIMARY KEY (`IdDocument`),
        CONSTRAINT `FK_Documents_Etudiants_IdEtudiant` FOREIGN KEY (`IdEtudiant`) REFERENCES `Etudiants` (`IdEtudiant`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Documents_Utilisateurs_IdUtilisateur` FOREIGN KEY (`IdUtilisateur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `GroupeMessages` (
        `IdGroupe` int NOT NULL AUTO_INCREMENT,
        `NomGroupe` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `Statut` tinyint(1) NOT NULL,
        `CreePar` int NULL,
        `IdSite` int NOT NULL,
        `DateCreation` datetime(6) NOT NULL,
        CONSTRAINT `PK_GroupeMessages` PRIMARY KEY (`IdGroupe`),
        CONSTRAINT `FK_GroupeMessages_Sites_IdSite` FOREIGN KEY (`IdSite`) REFERENCES `Sites` (`IdSite`) ON DELETE RESTRICT,
        CONSTRAINT `FK_GroupeMessages_Utilisateurs_CreePar` FOREIGN KEY (`CreePar`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Notes` (
        `IdNote` int NOT NULL AUTO_INCREMENT,
        `Session` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
        `NoteObtenue` double NOT NULL,
        `Appréciation` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
        `DateEvaluation` datetime(6) NOT NULL,
        `IdProfesseur` int NOT NULL,
        `IdEtudiant` int NOT NULL,
        `IdCours` int NOT NULL,
        `IdAnneeAccademique` int NOT NULL,
        `Statut` tinyint(1) NOT NULL,
        `DateCreation` datetime(6) NULL,
        CONSTRAINT `PK_Notes` PRIMARY KEY (`IdNote`),
        CONSTRAINT `FK_Notes_AnneeAccademiques_IdAnneeAccademique` FOREIGN KEY (`IdAnneeAccademique`) REFERENCES `AnneeAccademiques` (`IdAnneeAccademique`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Notes_Cours_IdCours` FOREIGN KEY (`IdCours`) REFERENCES `Cours` (`IdCours`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Notes_Etudiants_IdEtudiant` FOREIGN KEY (`IdEtudiant`) REFERENCES `Etudiants` (`IdEtudiant`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Notes_Utilisateurs_IdProfesseur` FOREIGN KEY (`IdProfesseur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Notifications` (
        `IdNotification` int NOT NULL AUTO_INCREMENT,
        `Titre` varchar(200) CHARACTER SET utf8mb4 NOT NULL,
        `Statut` tinyint(1) NOT NULL,
        `Contenu` varchar(1000) CHARACTER SET utf8mb4 NOT NULL,
        `TypeNotification` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
        `EstLue` tinyint(1) NOT NULL,
        `DateCreation` datetime(6) NOT NULL,
        `DateLecture` datetime(6) NULL,
        `LienAction` varchar(100) CHARACTER SET utf8mb4 NULL,
        `Icone` varchar(50) CHARACTER SET utf8mb4 NULL,
        `EstActive` tinyint(1) NOT NULL,
        `IdExpediteur` int NULL,
        `IdDestinataire` int NULL,
        `IdSite` int NULL,
        `IdPromotion` int NULL,
        `IdEtudiant` int NULL,
        `IdCours` int NULL,
        `IdAnneeAccademique` int NULL,
        CONSTRAINT `PK_Notifications` PRIMARY KEY (`IdNotification`),
        CONSTRAINT `FK_Notifications_AnneeAccademiques_IdAnneeAccademique` FOREIGN KEY (`IdAnneeAccademique`) REFERENCES `AnneeAccademiques` (`IdAnneeAccademique`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Notifications_Cours_IdCours` FOREIGN KEY (`IdCours`) REFERENCES `Cours` (`IdCours`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Notifications_Etudiants_IdEtudiant` FOREIGN KEY (`IdEtudiant`) REFERENCES `Etudiants` (`IdEtudiant`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Notifications_Promotions_IdPromotion` FOREIGN KEY (`IdPromotion`) REFERENCES `Promotions` (`IdPromotion`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Notifications_Sites_IdSite` FOREIGN KEY (`IdSite`) REFERENCES `Sites` (`IdSite`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Notifications_Utilisateurs_IdDestinataire` FOREIGN KEY (`IdDestinataire`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Notifications_Utilisateurs_IdExpediteur` FOREIGN KEY (`IdExpediteur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Paiements` (
        `IdPaiement` int NOT NULL AUTO_INCREMENT,
        `DatePaiement` datetime(6) NOT NULL,
        `Montant` double NOT NULL,
        `Statut` tinyint(1) NOT NULL,
        `Devise` longtext CHARACTER SET utf8mb4 NULL,
        `ModePaiement` longtext CHARACTER SET utf8mb4 NULL,
        `StatutPaiement` longtext CHARACTER SET utf8mb4 NOT NULL,
        `ReferenceTransaction` longtext CHARACTER SET utf8mb4 NOT NULL,
        `JustificatifUrl` longtext CHARACTER SET utf8mb4 NOT NULL,
        `Commentaire` longtext CHARACTER SET utf8mb4 NOT NULL,
        `DateEnregistrement` datetime(6) NOT NULL,
        `ReferencePaiement` longtext CHARACTER SET utf8mb4 NOT NULL,
        `IdFrais` int NULL,
        `IdEtudiant` int NULL,
        `IdUtilisateur` int NULL,
        `DateCreation` datetime(6) NOT NULL,
        CONSTRAINT `PK_Paiements` PRIMARY KEY (`IdPaiement`),
        CONSTRAINT `FK_Paiements_Etudiants_IdEtudiant` FOREIGN KEY (`IdEtudiant`) REFERENCES `Etudiants` (`IdEtudiant`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Paiements_Frais_IdFrais` FOREIGN KEY (`IdFrais`) REFERENCES `Frais` (`IdFrais`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Paiements_Utilisateurs_IdUtilisateur` FOREIGN KEY (`IdUtilisateur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `PasswordResetTokens` (
        `IdToken` int NOT NULL AUTO_INCREMENT,
        `Code` varchar(6) CHARACTER SET utf8mb4 NOT NULL,
        `Email` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        `IdUtilisateur` int NOT NULL,
        `DateCreation` datetime(6) NOT NULL,
        `DateExpiration` datetime(6) NOT NULL,
        `EstUtilise` tinyint(1) NOT NULL,
        `DateUtilisation` datetime(6) NULL,
        `AdresseIP` varchar(45) CHARACTER SET utf8mb4 NULL,
        `UserAgent` varchar(500) CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_PasswordResetTokens` PRIMARY KEY (`IdToken`),
        CONSTRAINT `FK_PasswordResetTokens_Utilisateurs_IdUtilisateur` FOREIGN KEY (`IdUtilisateur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `UserDevices` (
        `IdUserDevice` int NOT NULL AUTO_INCREMENT,
        `IdUtilisateur` int NOT NULL,
        `FcmToken` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
        `DeviceType` varchar(100) CHARACTER SET utf8mb4 NULL,
        `DeviceModel` varchar(100) CHARACTER SET utf8mb4 NULL,
        `OsVersion` varchar(100) CHARACTER SET utf8mb4 NULL,
        `DefaultDevice` varchar(50) CHARACTER SET utf8mb4 NULL,
        `Statut` tinyint(1) NOT NULL,
        `DateEnregistrement` datetime(6) NOT NULL,
        `DateDerniereUtilisation` datetime(6) NULL,
        CONSTRAINT `PK_UserDevices` PRIMARY KEY (`IdUserDevice`),
        CONSTRAINT `FK_UserDevices_Utilisateurs_IdUtilisateur` FOREIGN KEY (`IdUtilisateur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE TABLE `Messages` (
        `IdMessage` int NOT NULL AUTO_INCREMENT,
        `IdExpediteur` int NULL,
        `IdDestinateur` int NULL,
        `Statut` tinyint(1) NOT NULL,
        `IdGroupe` int NULL,
        `ContenuMessage` varchar(1000) CHARACTER SET utf8mb4 NOT NULL,
        `FichierUrl` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
        `DateEnvoi` datetime(6) NOT NULL,
        CONSTRAINT `PK_Messages` PRIMARY KEY (`IdMessage`),
        CONSTRAINT `FK_Messages_GroupeMessages_IdGroupe` FOREIGN KEY (`IdGroupe`) REFERENCES `GroupeMessages` (`IdGroupe`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Messages_Utilisateurs_IdDestinateur` FOREIGN KEY (`IdDestinateur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Messages_Utilisateurs_IdExpediteur` FOREIGN KEY (`IdExpediteur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    INSERT INTO `Roles` (`IdRole`, `DateCreation`, `Nom`, `Statut`)
    VALUES (1, TIMESTAMP '2025-10-20 16:18:55', 'Super-Admin', TRUE);
    INSERT INTO `Roles` (`IdRole`, `DateCreation`, `Nom`, `Statut`)
    VALUES (2, TIMESTAMP '2025-10-20 16:18:55', 'Admin', TRUE);
    INSERT INTO `Roles` (`IdRole`, `DateCreation`, `Nom`, `Statut`)
    VALUES (3, TIMESTAMP '2025-10-20 16:18:55', 'Enseignant', TRUE);
    INSERT INTO `Roles` (`IdRole`, `DateCreation`, `Nom`, `Statut`)
    VALUES (4, TIMESTAMP '2025-10-20 16:18:55', 'Etudiant', TRUE);
    INSERT INTO `Roles` (`IdRole`, `DateCreation`, `Nom`, `Statut`)
    VALUES (5, TIMESTAMP '2025-10-20 16:18:55', 'Parent', TRUE);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_AffectationCours_IdAnneeAccademique` ON `AffectationCours` (`IdAnneeAccademique`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_AffectationCours_IdCours` ON `AffectationCours` (`IdCours`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_AffectationCours_IdEnseignant` ON `AffectationCours` (`IdEnseignant`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_AnneeAccademiques_IdUniversite` ON `AnneeAccademiques` (`IdUniversite`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Cours_IdFaculte` ON `Cours` (`IdFaculte`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE UNIQUE INDEX `IX_CoursPromotions_IdCours_IdPromotion` ON `CoursPromotions` (`IdCours`, `IdPromotion`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_CoursPromotions_IdPromotion` ON `CoursPromotions` (`IdPromotion`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Departements_IdFaculte` ON `Departements` (`IdFaculte`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Documents_IdEtudiant` ON `Documents` (`IdEtudiant`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Documents_IdUtilisateur` ON `Documents` (`IdUtilisateur`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Enseignants_IdUniversite` ON `Enseignants` (`IdUniversite`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Etudiants_IdPromotion` ON `Etudiants` (`IdPromotion`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Evaluations_IdCours` ON `Evaluations` (`IdCours`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Evaluations_IdPromotion` ON `Evaluations` (`IdPromotion`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Facultes_IdSite` ON `Facultes` (`IdSite`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Frais_IdDepartement` ON `Frais` (`IdDepartement`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Frais_IdFaculte` ON `Frais` (`IdFaculte`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Frais_IdOption` ON `Frais` (`IdOption`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Frais_IdPromotion` ON `Frais` (`IdPromotion`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Frais_IdSite` ON `Frais` (`IdSite`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_GroupeMessages_CreePar` ON `GroupeMessages` (`CreePar`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_GroupeMessages_IdSite` ON `GroupeMessages` (`IdSite`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Horaires_IdPromotion` ON `Horaires` (`IdPromotion`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Inscriptions_IdAnneeAccademique` ON `Inscriptions` (`IdAnneeAccademique`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Inscriptions_IdEtudiant` ON `Inscriptions` (`IdEtudiant`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Inscriptions_IdPromotion` ON `Inscriptions` (`IdPromotion`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Inscriptions_IdSite` ON `Inscriptions` (`IdSite`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Messages_IdDestinateur` ON `Messages` (`IdDestinateur`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Messages_IdExpediteur` ON `Messages` (`IdExpediteur`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Messages_IdGroupe` ON `Messages` (`IdGroupe`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Notes_IdAnneeAccademique` ON `Notes` (`IdAnneeAccademique`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Notes_IdCours` ON `Notes` (`IdCours`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Notes_IdEtudiant` ON `Notes` (`IdEtudiant`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Notes_IdProfesseur` ON `Notes` (`IdProfesseur`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Notifications_IdAnneeAccademique` ON `Notifications` (`IdAnneeAccademique`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Notifications_IdCours` ON `Notifications` (`IdCours`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Notifications_IdDestinataire` ON `Notifications` (`IdDestinataire`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Notifications_IdEtudiant` ON `Notifications` (`IdEtudiant`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Notifications_IdExpediteur` ON `Notifications` (`IdExpediteur`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Notifications_IdPromotion` ON `Notifications` (`IdPromotion`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Notifications_IdSite` ON `Notifications` (`IdSite`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Options_IdDepartement` ON `Options` (`IdDepartement`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Paiements_IdEtudiant` ON `Paiements` (`IdEtudiant`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Paiements_IdFrais` ON `Paiements` (`IdFrais`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Paiements_IdUtilisateur` ON `Paiements` (`IdUtilisateur`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_PasswordResetTokens_IdUtilisateur` ON `PasswordResetTokens` (`IdUtilisateur`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Presences_HoraireIdHoraire` ON `Presences` (`HoraireIdHoraire`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Presences_IdEtudiant` ON `Presences` (`IdEtudiant`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Presences_IdSeance` ON `Presences` (`IdSeance`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Promotions_IdDepartement` ON `Promotions` (`IdDepartement`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Promotions_IdFaculte` ON `Promotions` (`IdFaculte`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Promotions_IdOption` ON `Promotions` (`IdOption`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_RessourcePedagogiques_IdCours` ON `RessourcePedagogiques` (`IdCours`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Seances_IdCours` ON `Seances` (`IdCours`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Sites_IdUniversite` ON `Sites` (`IdUniversite`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_UserDevices_FcmToken` ON `UserDevices` (`FcmToken`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_UserDevices_IdUtilisateur` ON `UserDevices` (`IdUtilisateur`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE UNIQUE INDEX `IX_Utilisateurs_DefaultUsername` ON `Utilisateurs` (`DefaultUsername`(30));

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE UNIQUE INDEX `IX_Utilisateurs_IdEnseignant` ON `Utilisateurs` (`IdEnseignant`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE UNIQUE INDEX `IX_Utilisateurs_IdEtudiant` ON `Utilisateurs` (`IdEtudiant`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Utilisateurs_IdRole` ON `Utilisateurs` (`IdRole`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    CREATE INDEX `IX_Utilisateurs_IdUniversite` ON `Utilisateurs` (`IdUniversite`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251020151855_initialCreate') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20251020151855_initialCreate', '6.0.25');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

START TRANSACTION;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251118050410_AddMultiRoleSupportOnly') THEN


                    SET @col_exists = (
                        SELECT COUNT(*) 
                        FROM information_schema.COLUMNS 
                        WHERE TABLE_SCHEMA = DATABASE() 
                        AND TABLE_NAME = 'Roles' 
                        AND COLUMN_NAME = 'Description'
                    );
                    SET @sql = IF(@col_exists = 0,
                        'ALTER TABLE `Roles` ADD `Description` longtext NULL;',
                        'SELECT ''Column Description already exists'' AS Message;'
                    );
                    PREPARE stmt FROM @sql;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251118050410_AddMultiRoleSupportOnly') THEN


                    SET @col_exists = (
                        SELECT COUNT(*) 
                        FROM information_schema.COLUMNS 
                        WHERE TABLE_SCHEMA = DATABASE() 
                        AND TABLE_NAME = 'Roles' 
                        AND COLUMN_NAME = 'Niveau'
                    );
                    SET @sql = IF(@col_exists = 0,
                        'ALTER TABLE `Roles` ADD `Niveau` int NULL;',
                        'SELECT ''Column Niveau already exists'' AS Message;'
                    );
                    PREPARE stmt FROM @sql;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251118050410_AddMultiRoleSupportOnly') THEN


                    SET @table_exists = (
                        SELECT COUNT(*) 
                        FROM information_schema.TABLES 
                        WHERE TABLE_SCHEMA = DATABASE() 
                        AND TABLE_NAME = 'UtilisateurRoles'
                    );
                    SET @sql = IF(@table_exists = 0,
                        'CREATE TABLE `UtilisateurRoles` (
                            `IdUtilisateurRole` int NOT NULL AUTO_INCREMENT,
                            `IdUtilisateur` int NOT NULL,
                            `IdRole` int NOT NULL,
                            `EstRolePrincipal` tinyint(1) NOT NULL DEFAULT 0,
                            `DateAttribution` datetime(6) NOT NULL,
                            `Statut` tinyint(1) NOT NULL DEFAULT 1,
                            PRIMARY KEY (`IdUtilisateurRole`),
                            CONSTRAINT `FK_UtilisateurRoles_Roles_IdRole` FOREIGN KEY (`IdRole`) REFERENCES `Roles` (`IdRole`) ON DELETE RESTRICT,
                            CONSTRAINT `FK_UtilisateurRoles_Utilisateurs_IdUtilisateur` FOREIGN KEY (`IdUtilisateur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE CASCADE,
                            UNIQUE KEY `UQ_UtilisateurRoles_Utilisateur_Role` (`IdUtilisateur`, `IdRole`),
                            INDEX `IX_UtilisateurRoles_IdRole` (`IdRole`),
                            INDEX `IX_UtilisateurRoles_IdUtilisateur_Statut` (`IdUtilisateur`, `Statut`)
                        ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;',
                        'SELECT ''Table UtilisateurRoles already exists'' AS Message;'
                    );
                    PREPARE stmt FROM @sql;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251118050410_AddMultiRoleSupportOnly') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20251118050410_AddMultiRoleSupportOnly', '6.0.25');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

START TRANSACTION;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251121102432_AddNotificationPreferences') THEN

    CREATE TABLE `NotificationPreferences` (
        `IdPreference` int NOT NULL AUTO_INCREMENT,
        `IdUtilisateur` int NOT NULL,
        `TypeNotification` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
        `ActiverBDD` tinyint(1) NOT NULL,
        `ActiverPush` tinyint(1) NOT NULL,
        `ActiverSignalR` tinyint(1) NOT NULL,
        `ActiverEmail` tinyint(1) NOT NULL,
        `ActiverSMS` tinyint(1) NOT NULL,
        `Frequence` varchar(20) CHARACTER SET utf8mb4 NULL,
        `HeureDebut` time(6) NULL,
        `HeureFin` time(6) NULL,
        `ActiverWeekend` tinyint(1) NOT NULL,
        `DateCreation` datetime(6) NOT NULL,
        `DateModification` datetime(6) NULL,
        `Statut` tinyint(1) NOT NULL,
        CONSTRAINT `PK_NotificationPreferences` PRIMARY KEY (`IdPreference`),
        CONSTRAINT `FK_NotificationPreferences_Utilisateurs_IdUtilisateur` FOREIGN KEY (`IdUtilisateur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251121102432_AddNotificationPreferences') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-21 12:24:31'
    WHERE `IdRole` = 1;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251121102432_AddNotificationPreferences') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-21 12:24:31'
    WHERE `IdRole` = 2;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251121102432_AddNotificationPreferences') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-21 12:24:31'
    WHERE `IdRole` = 3;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251121102432_AddNotificationPreferences') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-21 12:24:31'
    WHERE `IdRole` = 4;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251121102432_AddNotificationPreferences') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-21 12:24:31'
    WHERE `IdRole` = 5;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251121102432_AddNotificationPreferences') THEN

    CREATE INDEX `IX_NotificationPreferences_IdUtilisateur` ON `NotificationPreferences` (`IdUtilisateur`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251121102432_AddNotificationPreferences') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20251121102432_AddNotificationPreferences', '6.0.25');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

START TRANSACTION;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124043653_RenameUtilisateurRoleToUserRole') THEN


                    SET @table_exists = (
                        SELECT COUNT(*) 
                        FROM information_schema.tables 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'UtilisateurRoles'
                    );
                    SET @table_already_renamed = (
                        SELECT COUNT(*) 
                        FROM information_schema.tables 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'UserRoles'
                    );
                    SET @sql_rename = IF(@table_exists > 0 AND @table_already_renamed = 0,
                        'RENAME TABLE `UtilisateurRoles` TO `UserRoles`',
                        'SELECT ''Table already renamed or does not exist'' AS Message'
                    );
                    SET @sql = @sql_rename;
                    PREPARE stmt FROM @sql;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124043653_RenameUtilisateurRoleToUserRole') THEN


                    SET FOREIGN_KEY_CHECKS = 0;
                    
                    -- Renommer FK_UtilisateurRoles_Utilisateurs_IdUtilisateur
                    SET @fk_exists = (
                        SELECT COUNT(*) 
                        FROM information_schema.table_constraints 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'UserRoles'
                        AND constraint_name = 'FK_UtilisateurRoles_Utilisateurs_IdUtilisateur'
                    );
                    SET @sql_drop = IF(@fk_exists > 0,
                        'ALTER TABLE `UserRoles` DROP FOREIGN KEY `FK_UtilisateurRoles_Utilisateurs_IdUtilisateur`',
                        'SELECT ''FK does not exist'' AS Message'
                    );
                    PREPARE stmt FROM @sql_drop;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                    
                    SET @sql_add = IF(@fk_exists > 0,
                        'ALTER TABLE `UserRoles` ADD CONSTRAINT `FK_UserRoles_Utilisateurs_IdUtilisateur` FOREIGN KEY (`IdUtilisateur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE CASCADE',
                        'SELECT ''Skipping FK creation'' AS Message'
                    );
                    PREPARE stmt FROM @sql_add;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                    
                    -- Renommer FK_UtilisateurRoles_Roles_IdRole
                    SET @fk_exists2 = (
                        SELECT COUNT(*) 
                        FROM information_schema.table_constraints 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'UserRoles'
                        AND constraint_name = 'FK_UtilisateurRoles_Roles_IdRole'
                    );
                    SET @sql_drop2 = IF(@fk_exists2 > 0,
                        'ALTER TABLE `UserRoles` DROP FOREIGN KEY `FK_UtilisateurRoles_Roles_IdRole`',
                        'SELECT ''FK does not exist'' AS Message'
                    );
                    PREPARE stmt FROM @sql_drop2;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                    
                    SET @sql_add2 = IF(@fk_exists2 > 0,
                        'ALTER TABLE `UserRoles` ADD CONSTRAINT `FK_UserRoles_Roles_IdRole` FOREIGN KEY (`IdRole`) REFERENCES `Roles` (`IdRole`) ON DELETE RESTRICT',
                        'SELECT ''Skipping FK creation'' AS Message'
                    );
                    PREPARE stmt FROM @sql_add2;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                    
                    SET FOREIGN_KEY_CHECKS = 1;
                

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124043653_RenameUtilisateurRoleToUserRole') THEN


                    SET @index_exists = (
                        SELECT COUNT(*) 
                        FROM information_schema.statistics 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'UserRoles'
                        AND index_name = 'IX_UtilisateurRoles_IdUtilisateur_Statut'
                    );
                    SET @sql = IF(@index_exists > 0,
                        'ALTER TABLE `UserRoles` RENAME INDEX `IX_UtilisateurRoles_IdUtilisateur_Statut` TO `IX_UserRoles_IdUtilisateur_Statut`',
                        'SELECT ''Index does not exist'' AS Message'
                    );
                    PREPARE stmt FROM @sql;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124043653_RenameUtilisateurRoleToUserRole') THEN


                    SET @index_exists = (
                        SELECT COUNT(*) 
                        FROM information_schema.statistics 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'UserRoles'
                        AND index_name = 'IX_UtilisateurRoles_IdRole'
                    );
                    SET @sql = IF(@index_exists > 0,
                        'ALTER TABLE `UserRoles` RENAME INDEX `IX_UtilisateurRoles_IdRole` TO `IX_UserRoles_IdRole`',
                        'SELECT ''Index does not exist'' AS Message'
                    );
                    PREPARE stmt FROM @sql;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124043653_RenameUtilisateurRoleToUserRole') THEN


                    SET @index_exists = (
                        SELECT COUNT(*) 
                        FROM information_schema.statistics 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'UserRoles'
                        AND index_name = 'IX_UtilisateurRoles_IdUtilisateur_EstRolePrincipal'
                    );
                    SET @sql = IF(@index_exists > 0,
                        'ALTER TABLE `UserRoles` RENAME INDEX `IX_UtilisateurRoles_IdUtilisateur_EstRolePrincipal` TO `IX_UserRoles_IdUtilisateur_EstRolePrincipal`',
                        'SELECT ''Index does not exist'' AS Message'
                    );
                    PREPARE stmt FROM @sql;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124043653_RenameUtilisateurRoleToUserRole') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-24 06:36:53'
    WHERE `IdRole` = 1;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124043653_RenameUtilisateurRoleToUserRole') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-24 06:36:53'
    WHERE `IdRole` = 2;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124043653_RenameUtilisateurRoleToUserRole') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-24 06:36:53'
    WHERE `IdRole` = 3;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124043653_RenameUtilisateurRoleToUserRole') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-24 06:36:53'
    WHERE `IdRole` = 4;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124043653_RenameUtilisateurRoleToUserRole') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-24 06:36:53'
    WHERE `IdRole` = 5;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124043653_RenameUtilisateurRoleToUserRole') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20251124043653_RenameUtilisateurRoleToUserRole', '6.0.25');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

START TRANSACTION;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124051635_RenameEstRolePrincipalToIsPrimary') THEN


                    SET @index_exists = (
                        SELECT COUNT(*) 
                        FROM information_schema.statistics 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'UserRoles'
                        AND index_name = 'IX_UserRoles_IdUtilisateur_EstRolePrincipal'
                    );
                    SET @sql_drop = IF(@index_exists > 0,
                        'ALTER TABLE `UserRoles` DROP INDEX `IX_UserRoles_IdUtilisateur_EstRolePrincipal`',
                        'SELECT ''Index does not exist, skipping'' AS Message'
                    );
                    PREPARE stmt FROM @sql_drop;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124051635_RenameEstRolePrincipalToIsPrimary') THEN


                    SET @column_exists = (
                        SELECT COUNT(*) 
                        FROM information_schema.columns 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'UserRoles'
                        AND column_name = 'EstRolePrincipal'
                    );
                    SET @column_already_renamed = (
                        SELECT COUNT(*) 
                        FROM information_schema.columns 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'UserRoles'
                        AND column_name = 'IsPrimary'
                    );
                    SET @sql_rename = IF(@column_exists > 0 AND @column_already_renamed = 0,
                        'ALTER TABLE `UserRoles` CHANGE COLUMN `EstRolePrincipal` `IsPrimary` TINYINT(1) NOT NULL DEFAULT 0',
                        IF(@column_already_renamed > 0,
                            'SELECT ''Column already renamed'' AS Message',
                            'SELECT ''Column does not exist'' AS Message'
                        )
                    );
                    PREPARE stmt FROM @sql_rename;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124051635_RenameEstRolePrincipalToIsPrimary') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-24 07:16:35'
    WHERE `IdRole` = 1;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124051635_RenameEstRolePrincipalToIsPrimary') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-24 07:16:35'
    WHERE `IdRole` = 2;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124051635_RenameEstRolePrincipalToIsPrimary') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-24 07:16:35'
    WHERE `IdRole` = 3;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124051635_RenameEstRolePrincipalToIsPrimary') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-24 07:16:35'
    WHERE `IdRole` = 4;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124051635_RenameEstRolePrincipalToIsPrimary') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-24 07:16:35'
    WHERE `IdRole` = 5;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124051635_RenameEstRolePrincipalToIsPrimary') THEN


                    SET @index_exists = (
                        SELECT COUNT(*) 
                        FROM information_schema.statistics 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'UserRoles'
                        AND index_name = 'IX_UserRoles_IdUtilisateur_IsPrimary'
                    );
                    SET @sql_create = IF(@index_exists = 0,
                        'CREATE UNIQUE INDEX `IX_UserRoles_IdUtilisateur_IsPrimary` ON `UserRoles` (`IdUtilisateur`, `IsPrimary`)',
                        'SELECT ''Index already exists'' AS Message'
                    );
                    PREPARE stmt FROM @sql_create;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124051635_RenameEstRolePrincipalToIsPrimary') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20251124051635_RenameEstRolePrincipalToIsPrimary', '6.0.25');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

START TRANSACTION;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124063031_RemoveUniqueIndexFromUserRoleIsPrimary') THEN


                    SET @index_exists = (
                        SELECT COUNT(*) 
                        FROM information_schema.statistics 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'UserRoles'
                        AND index_name = 'IX_UserRoles_IdUtilisateur_IsPrimary'
                        AND non_unique = 0
                    );
                    SET @sql_drop = IF(@index_exists > 0,
                        'ALTER TABLE `UserRoles` DROP INDEX `IX_UserRoles_IdUtilisateur_IsPrimary`',
                        'SELECT ''Index does not exist or is not unique, skipping'' AS Message'
                    );
                    PREPARE stmt FROM @sql_drop;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124063031_RemoveUniqueIndexFromUserRoleIsPrimary') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-24 08:30:31'
    WHERE `IdRole` = 1;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124063031_RemoveUniqueIndexFromUserRoleIsPrimary') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-24 08:30:31'
    WHERE `IdRole` = 2;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124063031_RemoveUniqueIndexFromUserRoleIsPrimary') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-24 08:30:31'
    WHERE `IdRole` = 3;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124063031_RemoveUniqueIndexFromUserRoleIsPrimary') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-24 08:30:31'
    WHERE `IdRole` = 4;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124063031_RemoveUniqueIndexFromUserRoleIsPrimary') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-24 08:30:31'
    WHERE `IdRole` = 5;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124063031_RemoveUniqueIndexFromUserRoleIsPrimary') THEN


                    SET @index_exists = (
                        SELECT COUNT(*) 
                        FROM information_schema.statistics 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'UserRoles'
                        AND index_name = 'IX_UserRoles_IdUtilisateur_IsPrimary'
                    );
                    SET @sql_create = IF(@index_exists = 0,
                        'CREATE INDEX `IX_UserRoles_IdUtilisateur_IsPrimary` ON `UserRoles` (`IdUtilisateur`, `IsPrimary`)',
                        'SELECT ''Index already exists'' AS Message'
                    );
                    PREPARE stmt FROM @sql_create;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124063031_RemoveUniqueIndexFromUserRoleIsPrimary') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20251124063031_RemoveUniqueIndexFromUserRoleIsPrimary', '6.0.25');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

START TRANSACTION;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124064705_RenamePresenceModels') THEN


                    SET @table_exists_presences = (
                        SELECT COUNT(*) 
                        FROM information_schema.tables 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'Presences'
                    );
                    SET @table_exists_presences_personnel = (
                        SELECT COUNT(*) 
                        FROM information_schema.tables 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'PresencesPersonnel'
                    );
                    
                    SET @sql_rename_presences = IF(@table_exists_presences > 0 AND (SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = DATABASE() AND table_name = 'PresenceEtudiants') = 0,
                        'RENAME TABLE `Presences` TO `PresenceEtudiants`',
                        'SELECT ''Table Presences does not exist or PresenceEtudiants already exists, skipping rename'' AS Message'
                    );
                    PREPARE stmt FROM @sql_rename_presences;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                    
                    SET @sql_rename_presences_personnel = IF(@table_exists_presences_personnel > 0 AND (SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = DATABASE() AND table_name = 'PresenceAgents') = 0,
                        'RENAME TABLE `PresencesPersonnel` TO `PresenceAgents`',
                        'SELECT ''Table PresencesPersonnel does not exist or PresenceAgents already exists, skipping rename'' AS Message'
                    );
                    PREPARE stmt FROM @sql_rename_presences_personnel;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124064705_RenamePresenceModels') THEN


                    SET @column_exists_idpresence = (
                        SELECT COUNT(*) 
                        FROM information_schema.columns 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'PresenceEtudiants'
                        AND column_name = 'IdPresence'
                    );
                    SET @column_already_renamed = (
                        SELECT COUNT(*) 
                        FROM information_schema.columns 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'PresenceEtudiants'
                        AND column_name = 'IdPresenceEtudiants'
                    );
                    SET @sql_rename_idpresence = IF(@column_exists_idpresence > 0 AND @column_already_renamed = 0,
                        'ALTER TABLE `PresenceEtudiants` CHANGE COLUMN `IdPresence` `IdPresenceEtudiants` INT NOT NULL AUTO_INCREMENT',
                        IF(@column_already_renamed > 0,
                            'SELECT ''Column IdPresenceEtudiants already exists, skipping rename'' AS Message',
                            'SELECT ''Column IdPresence does not exist, skipping rename'' AS Message'
                        )
                    );
                    PREPARE stmt FROM @sql_rename_idpresence;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                    
                    SET @column_exists_idpresencepersonnel = (
                        SELECT COUNT(*) 
                        FROM information_schema.columns 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'PresenceAgents'
                        AND column_name = 'IdPresencePersonnel'
                    );
                    SET @column_already_renamed_agents = (
                        SELECT COUNT(*) 
                        FROM information_schema.columns 
                        WHERE table_schema = DATABASE() 
                        AND table_name = 'PresenceAgents'
                        AND column_name = 'IdPresenceAgents'
                    );
                    SET @sql_rename_idpresencepersonnel = IF(@column_exists_idpresencepersonnel > 0 AND @column_already_renamed_agents = 0,
                        'ALTER TABLE `PresenceAgents` CHANGE COLUMN `IdPresencePersonnel` `IdPresenceAgents` INT NOT NULL AUTO_INCREMENT',
                        IF(@column_already_renamed_agents > 0,
                            'SELECT ''Column IdPresenceAgents already exists, skipping rename'' AS Message',
                            'SELECT ''Column IdPresencePersonnel does not exist, skipping rename'' AS Message'
                        )
                    );
                    PREPARE stmt FROM @sql_rename_idpresencepersonnel;
                    EXECUTE stmt;
                    DEALLOCATE PREPARE stmt;
                

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251124064705_RenamePresenceModels') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20251124064705_RenamePresenceModels', '6.0.25');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

START TRANSACTION;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    CREATE TABLE `Permissions` (
        `IdPermission` int NOT NULL AUTO_INCREMENT,
        `Nom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `Resource` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
        `Action` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
        `Description` varchar(200) CHARACTER SET utf8mb4 NULL,
        `Categorie` varchar(50) CHARACTER SET utf8mb4 NULL,
        `Statut` tinyint(1) NOT NULL,
        `DateCreation` datetime(6) NOT NULL,
        `DateModification` datetime(6) NULL,
        CONSTRAINT `PK_Permissions` PRIMARY KEY (`IdPermission`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    CREATE TABLE `RolePermissions` (
        `IdRolePermission` int NOT NULL AUTO_INCREMENT,
        `IdRole` int NOT NULL,
        `IdPermission` int NOT NULL,
        `IsGranted` tinyint(1) NOT NULL,
        `DateCreation` datetime(6) NOT NULL,
        `DateModification` datetime(6) NULL,
        CONSTRAINT `PK_RolePermissions` PRIMARY KEY (`IdRolePermission`),
        CONSTRAINT `FK_RolePermissions_Permissions_IdPermission` FOREIGN KEY (`IdPermission`) REFERENCES `Permissions` (`IdPermission`) ON DELETE RESTRICT,
        CONSTRAINT `FK_RolePermissions_Roles_IdRole` FOREIGN KEY (`IdRole`) REFERENCES `Roles` (`IdRole`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    CREATE TABLE `UserPermissions` (
        `IdUserPermission` int NOT NULL AUTO_INCREMENT,
        `IdUtilisateur` int NOT NULL,
        `IdPermission` int NOT NULL,
        `IsGranted` tinyint(1) NOT NULL,
        `Scope` json NULL,
        `DateExpiration` datetime(6) NULL,
        `Commentaire` varchar(500) CHARACTER SET utf8mb4 NULL,
        `DateCreation` datetime(6) NOT NULL,
        `DateModification` datetime(6) NULL,
        CONSTRAINT `PK_UserPermissions` PRIMARY KEY (`IdUserPermission`),
        CONSTRAINT `FK_UserPermissions_Permissions_IdPermission` FOREIGN KEY (`IdPermission`) REFERENCES `Permissions` (`IdPermission`) ON DELETE RESTRICT,
        CONSTRAINT `FK_UserPermissions_Utilisateurs_IdUtilisateur` FOREIGN KEY (`IdUtilisateur`) REFERENCES `Utilisateurs` (`IdUtilisateur`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-25 16:58:36'
    WHERE `IdRole` = 1;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-25 16:58:36'
    WHERE `IdRole` = 2;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-25 16:58:36'
    WHERE `IdRole` = 3;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-25 16:58:36'
    WHERE `IdRole` = 4;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    UPDATE `Roles` SET `DateCreation` = TIMESTAMP '2025-11-25 16:58:36'
    WHERE `IdRole` = 5;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    CREATE UNIQUE INDEX `IX_Permissions_Nom` ON `Permissions` (`Nom`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    CREATE INDEX `IX_Permissions_Resource_Action` ON `Permissions` (`Resource`, `Action`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    CREATE INDEX `IX_RolePermissions_IdPermission` ON `RolePermissions` (`IdPermission`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    CREATE INDEX `IX_RolePermissions_IdRole` ON `RolePermissions` (`IdRole`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    CREATE UNIQUE INDEX `IX_RolePermissions_IdRole_IdPermission` ON `RolePermissions` (`IdRole`, `IdPermission`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    CREATE INDEX `IX_UserPermissions_DateExpiration` ON `UserPermissions` (`DateExpiration`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    CREATE INDEX `IX_UserPermissions_IdPermission` ON `UserPermissions` (`IdPermission`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    CREATE INDEX `IX_UserPermissions_IdUtilisateur` ON `UserPermissions` (`IdUtilisateur`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    CREATE UNIQUE INDEX `IX_UserPermissions_IdUtilisateur_IdPermission` ON `UserPermissions` (`IdUtilisateur`, `IdPermission`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20251125145837_AddPermissionsSystem') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20251125145837_AddPermissionsSystem', '6.0.25');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

