-- Créer un utilisateur test avec DefaultUsername
INSERT INTO Utilisateurs (
    ReferenceUtilisateur,
    Email, 
    MotDePasseHash, 
    DefaultUsername, 
    Statut, 
    IdRole, 
    DateCreation,
    NomUtilisateur,
    PostNomUtilisateur,
    PrenomUtilisateur
) VALUES (
    UUID(), -- Générer un UUID unique pour ReferenceUtilisateur
    'test@akademia.cd',
    '$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', -- mot de passe: "Admin"
    'jk2025',
    1, -- actif
    1, -- Super-Admin
    NOW(),
    'Test',
    'User',
    'DefaultUsername'
);
