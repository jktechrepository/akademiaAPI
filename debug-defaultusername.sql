-- Script de débogage pour DefaultUsername
-- Vérifier la structure de la table Utilisateurs

-- 1. Vérifier si la colonne DefaultUsername existe
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_SCHEMA = DATABASE() 
AND TABLE_NAME = 'Utilisateurs' 
AND COLUMN_NAME = 'DefaultUsername';

-- 2. Vérifier l'utilisateur test
SELECT 
    IdUtilisateur,
    Email,
    DefaultUsername,
    Statut,
    MotDePasseHash,
    IdRole,
    DateCreation
FROM Utilisateurs 
WHERE DefaultUsername = 'jk2025' 
   OR Email LIKE '%jk2025%'
   OR Email LIKE '%admin%';

-- 3. Lister tous les utilisateurs avec leur DefaultUsername
SELECT 
    IdUtilisateur,
    Email,
    DefaultUsername,
    Statut,
    IdRole
FROM Utilisateurs 
ORDER BY DateCreation DESC
LIMIT 10;

-- 4. Vérifier les index sur la table Utilisateurs
SHOW INDEX FROM Utilisateurs WHERE Key_name LIKE '%DefaultUsername%';
