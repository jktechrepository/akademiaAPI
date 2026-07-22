using akademiaAPI.Models;

namespace akademiaAPI.Models
{
    // Promotion pour le résultat de l'inscription
    public class InscriptionResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int? IdInscription { get; set; }
        public int? IdEtudiant { get; set; }
        public int? IdTuteur { get; set; }
        public Inscription Inscription { get; set; }
        
        // Informations du compte utilisateur créé automatiquement
        public UtilisateurInfo? CompteUtilisateur { get; set; }
    }
    
    // Classe pour les informations du compte utilisateur créé
    public class UtilisateurInfo
    {
        public int IdUtilisateur { get; set; }
        public int? IdEnseignant { get; set; }
        public int? IdEtudiant { get; set; }
        public string Email { get; set; }
        public string DefaultUsername { get; set; }
        public string Telephone { get; set; }
        public string MotDePasseParDefaut { get; set; }
        public string NomComplet { get; set; }
        public string Role { get; set; }
    }
}
