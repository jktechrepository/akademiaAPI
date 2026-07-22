namespace akademiaAPI.Models.DTOs
{
    /// <summary>
    /// Résultat du traitement en masse des paiements depuis Excel
    /// </summary>
    public class BulkPaiementResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int TotalLignes { get; set; }
        public int LignesReussies { get; set; }
        public int LignesEchouees { get; set; }
        public int DoublonsDetectes { get; set; }
        public DateTime DateTraitement { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// Lignes avec erreurs de validation
        /// </summary>
        public List<LigneErreurPaiement> LignesAvecErreurs { get; set; } = new List<LigneErreurPaiement>();
        
        /// <summary>
        /// Paiements créés avec succès
        /// </summary>
        public List<PaiementCree> PaiementsCrees { get; set; } = new List<PaiementCree>();
    }
    
    /// <summary>
    /// Détails d'une ligne avec erreurs
    /// </summary>
    public class LigneErreurPaiement
    {
        public int NumeroLigne { get; set; }
        public DateTime? DatePaiement { get; set; }
        public double? Montant { get; set; }
        public string? Devise { get; set; }
        public string? ModePaiement { get; set; }
        public string? NomCompletEtudiant { get; set; }
        public string? LibelleFrais { get; set; }
        public List<string> Erreurs { get; set; } = new List<string>();
    }
    
    /// <summary>
    /// Détails d'un paiement créé avec succès
    /// </summary>
    public class PaiementCree
    {
        public int IdPaiement { get; set; }
        public DateTime DatePaiement { get; set; }
        public double Montant { get; set; }
        public string Devise { get; set; } = string.Empty;
        public string ModePaiement { get; set; } = string.Empty;
        public int? IdEtudiant { get; set; }
        public int? IdFrais { get; set; }
        public string ReferencePaiement { get; set; } = string.Empty;
    }
}

