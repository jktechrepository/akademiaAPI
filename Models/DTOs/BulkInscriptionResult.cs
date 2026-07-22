namespace akademiaAPI.Models.DTOs
{
    /// <summary>
    /// Résultat du traitement en masse des inscriptions depuis Excel
    /// </summary>
    public class BulkInscriptionResult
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
        public List<LigneErreur> LignesAvecErreurs { get; set; } = new List<LigneErreur>();
        
        /// <summary>
        /// Inscriptions créées avec succès
        /// </summary>
        public List<InscriptionCreee> InscriptionsCrees { get; set; } = new List<InscriptionCreee>();
    }
    
    /// <summary>
    /// Détails d'une ligne avec erreurs
    /// </summary>
    public class LigneErreur
    {
        public int NumeroLigne { get; set; }
        public string? NomEtudiant { get; set; }
        public string? PostnomEtudiant { get; set; }
        public string? PrenomEtudiant { get; set; }
        public List<string> Erreurs { get; set; } = new List<string>();
    }
    
    /// <summary>
    /// Détails d'une inscription créée avec succès
    /// </summary>
    public class InscriptionCreee
    {
        public bool Success { get; set; }
        public int? IdInscription { get; set; }
        public int? IdEtudiant { get; set; }
        public string? MatriculeEtudiant { get; set; }
        public string? NomCompletEtudiant { get; set; }
        public string? Message { get; set; }
    }
}

