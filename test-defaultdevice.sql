-- Test de la colonne DefaultDevice
-- 1. Vérifier la structure de la table UserDevices
DESCRIBE UserDevices;

-- 2. Insérer un test avec DefaultDevice
INSERT INTO UserDevices (
    IdUtilisateur,
    FcmToken,
    DeviceType,
    DeviceModel,
    OsVersion,
    DefaultDevice,
    Statut,
    DateEnregistrement
) VALUES (
    10, -- ID de l'utilisateur superadmin
    'test-fcm-token-default',
    'Web',
    'Chrome Browser',
    'Windows 10',
    'true', -- DefaultDevice = true (appareil par défaut)
    1,
    NOW()
);

-- 3. Vérifier l'insertion
SELECT 
    IdUserDevice,
    IdUtilisateur,
    DeviceType,
    DeviceModel,
    DefaultDevice,
    Statut
FROM UserDevices 
WHERE FcmToken = 'test-fcm-token-default';
