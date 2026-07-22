namespace akademiaAPI.Models.DTOs
{
    /// <summary>
    /// DTO pour les données Excel enrichies avec les IDs trouvés via recherche intelligente
    /// </summary>
    public class PaiementExcelDto
    {
        public int NumeroLigne { get; set; }
        
        // Données du paiement
        public DateTime DatePaiement { get; set; }
        public double Montant { get; set; }
        public string Devise { get; set; } = "USD";
        public string ModePaiement { get; set; } = "Cash";
        public string StatutPaiement { get; set; } = "Confirmé";
        
        // IDs trouvés via recherche intelligente
        public int? IdEtudiant { get; set; }
        public int? IdFrais { get; set; }
        public int IdUtilisateur { get; set; }
        
        // Données originales du fichier Excel (pour sauvegarde en cas d'échec)
        public string NomCompletEtudiantOriginal { get; set; } = string.Empty;
        public string LibelleFraisOriginal { get; set; } = string.Empty;
        
        // Colonnes optionnelles
        public string? ReferenceTransaction { get; set; }
        public string? JustificatifUrl { get; set; }
        public string? Commentaire { get; set; }
        
        // Validation
        public List<string> Erreurs { get; set; } = new List<string>();
        public bool EstValide => Erreurs.Count == 0;
        
        // Informations de recherche (pour logging)
        public string? MethodeRechercheEtudiant { get; set; } // "exacte" ou "par_mots"
        public string? MethodeRechercheFrais { get; set; } // "exacte" ou "par_mots"
    }
}

