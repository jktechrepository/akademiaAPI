using akademiaAPI.Models;

namespace akademiaAPI.Models
{
    // Classe pour le résultat de la création d'un enseignant
    public class EnseignantResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public Enseignant Enseignant { get; set; }
        
        // Informations du compte utilisateur créé automatiquement
        public UtilisateurInfo? CompteUtilisateur { get; set; }
    }
}

