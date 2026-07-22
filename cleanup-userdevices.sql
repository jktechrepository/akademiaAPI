-- ========================================
-- 🧹 NETTOYAGE DES DONNÉES CORROMPUES FCM
-- ========================================
-- Date: 11 Octobre 2025
-- Objectif: Nettoyer les enregistrements avec valeurs "string"

USE akademiadb;

-- ========================================
-- 1. VÉRIFIER LES DONNÉES CORROMPUES
-- ========================================

SELECT 
    IdUserDevice,
    IdUtilisateur,
    FcmToken,
    DeviceType,
    DeviceModel,
    OsVersion,
    Statut,
    DateEnregistrement,
    DateDerniereUtilisation
FROM userdevices 
WHERE 
    FcmToken = 'string' OR 
    DeviceType = 'string' OR 
    DeviceModel = 'string' OR 
    OsVersion = 'string' OR
    FcmToken = 'null' OR 
    DeviceType = 'null' OR 
    DeviceModel = 'null' OR 
    OsVersion = 'null';

-- ========================================
-- 2. SUPPRIMER LES DONNÉES CORROMPUES
-- ========================================

-- ⚠️ ATTENTION: Cette commande supprime les enregistrements corrompus
-- Exécutez d'abord la requête SELECT ci-dessus pour voir ce qui sera supprimé

DELETE FROM userdevices 
WHERE 
    FcmToken = 'string' OR 
    DeviceType = 'string' OR 
    DeviceModel = 'string' OR 
    OsVersion = 'string' OR
    FcmToken = 'null' OR 
    DeviceType = 'null' OR 
    DeviceModel = 'null' OR 
    OsVersion = 'null';

-- ========================================
-- 3. VÉRIFIER LE RÉSULTAT
-- ========================================

SELECT 
    COUNT(*) as 'Nombre d\'enregistrements restants',
    COUNT(CASE WHEN FcmToken IS NOT NULL AND FcmToken != '' THEN 1 END) as 'Avec FCM Token valide',
    COUNT(CASE WHEN DeviceType IS NOT NULL AND DeviceType != '' THEN 1 END) as 'Avec Device Type valide'
FROM userdevices;

-- ========================================
-- 4. AFFICHER LES DONNÉES RESTANTES
-- ========================================

SELECT 
    IdUserDevice,
    IdUtilisateur,
    FcmToken,
    DeviceType,
    DeviceModel,
    OsVersion,
    Statut,
    DateEnregistrement,
    DateDerniereUtilisation
FROM userdevices 
ORDER BY DateEnregistrement DESC;

-- ========================================
-- NOTES D'UTILISATION
-- ========================================
--
-- 1. Exécutez d'abord la requête SELECT (section 1) pour voir les données corrompues
-- 2. Si vous êtes d'accord, exécutez le DELETE (section 2)
-- 3. Vérifiez le résultat avec les requêtes des sections 3 et 4
--
-- ⚠️ ATTENTION: Cette opération est irréversible !
-- Faites une sauvegarde avant si nécessaire.
--
-- ========================================
