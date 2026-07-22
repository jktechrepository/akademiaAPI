-- Script SQL pour vérifier les données de test pour l'endpoint /api/Presence/cours/{idCours}

-- 1. Vérifier les cours disponibles
SELECT 
    IdCours, 
    TitreCours, 
    Credit,
    Statut
FROM Cours 
WHERE Statut = 1
LIMIT 10;

-- 2. Vérifier les séances liées aux cours
SELECT 
    s.IdSeance,
    s.IdCours,
    c.TitreCours,
    s.DateSeance,
    s.HeureDebut,
    s.HeureFin,
    s.TypeSeance,
    s.Statut
FROM Seances s
INNER JOIN Cours c ON s.IdCours = c.IdCours
WHERE s.Statut = 1
ORDER BY s.IdCours, s.DateSeance DESC
LIMIT 20;

-- 3. Vérifier les présences par cours (simuler l'endpoint)
SELECT 
    p.IdPresence,
    p.IdEtudiant,
    e.Nom,
    e.Prenom,
    p.IdSeance,
    s.IdCours,
    c.TitreCours,
    p.DateDuJour,
    p.HeureArrivee,
    p.StatutPresence,
    p.Statut
FROM Presences p
INNER JOIN Seances s ON p.IdSeance = s.IdSeance
INNER JOIN Cours c ON s.IdCours = c.IdCours
INNER JOIN Etudiants e ON p.IdEtudiant = e.IdEtudiant
WHERE p.Statut = 1
  AND s.IdCours = 1  -- Changer l'ID du cours ici pour tester
ORDER BY p.DateDuJour DESC
LIMIT 50;

-- 4. Compter les présences par cours
SELECT 
    c.IdCours,
    c.TitreCours,
    COUNT(p.IdPresence) AS NombrePresences
FROM Cours c
LEFT JOIN Seances s ON c.IdCours = s.IdCours
LEFT JOIN Presences p ON s.IdSeance = p.IdSeance AND p.Statut = 1
WHERE c.Statut = 1
GROUP BY c.IdCours, c.TitreCours
HAVING NombrePresences > 0
ORDER BY NombrePresences DESC;

