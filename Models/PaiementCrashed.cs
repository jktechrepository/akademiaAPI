using System.ComponentModel.DataAnnotations;

namespace akademiaAPI.Models
{
    /// <summary>
    /// Modèle pour sauvegarder les paiements échoués lors de l'import Excel
    /// Permet de corriger les erreurs et réimporter plus tard
    /// </summary>
    public class PaiementCrashed
    {
        [Key]
        public int IdPaiementCrashed { get; set; }
        
        // Données du paiement original
        public DateTime? DatePaiement { get; set; }
        public double? Montant { get; set; }
        public string? Devise { get; set; }
        public string? ModePaiement { get; set; }
        public string? StatutPaiement { get; set; }
        
        // Données originales du fichier Excel (pour recherche)
        public string NomCompletEtudiantOriginal { get; set; } = string.Empty;
        public string LibelleFraisOriginal { get; set; } = string.Empty;
        
        // Informations sur l'échec
        public string ErreursJson { get; set; } = string.Empty; // Liste des erreurs sérialisée en JSON
        public int NumeroLigne { get; set; }
        public string NomFichier { get; set; } = string.Empty;
        
        // Informations contextuelles
        public int? IdUtilisateur { get; set; }
        public int? IdUniversite { get; set; }
        
        // Colonnes optionnelles
        public string? ReferenceTransaction { get; set; }
        public string? JustificatifUrl { get; set; }
        public string? Commentaire { get; set; }
        
        // Attributs techniques
        public DateTime DateEchec { get; set; } = DateTime.Now;
        public bool EstCorrige { get; set; } = false;
        public DateTime? DateCorrection { get; set; }
        
        // Navigation
        public Utilisateur? Utilisateur { get; set; }
        public Universite? Universite { get; set; }
    }
}

