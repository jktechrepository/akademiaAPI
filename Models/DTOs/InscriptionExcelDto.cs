namespace akademiaAPI.Models.DTOs
{
    /// <summary>
    /// DTO pour les données Excel enrichies avec les IDs et validations
    /// </summary>
    public class InscriptionExcelDto
    {
        public int NumeroLigne { get; set; }
        
        // IDs enrichis (depuis les paramètres de la requête)
        public int IdSite { get; set; }
        public int IdPromotion { get; set; }
        public int IdAnneeAccademique { get; set; }
        public string Type { get; set; } = "Inscription";
        
        // Données de l'étudiant
        public DateTime DateInscription { get; set; }
        public string NomEtudiant { get; set; } = string.Empty;
        public string PostnomEtudiant { get; set; } = string.Empty;
        public string PrenomEtudiant { get; set; } = string.Empty;
        public string GenreEtudiant { get; set; } = string.Empty;
        public DateTime DateNaissanceEtudiant { get; set; }
        public string LieuNaissanceEtudiant { get; set; } = string.Empty;
        public string NationaliteEtudiant { get; set; } = string.Empty;
        
        // Données optionnelles
        public string? ProvinceEtudiant { get; set; }
        public string? VilleEtudiant { get; set; }
        public string? CommuneEtudiant { get; set; }
        public string? QuartierEtudiant { get; set; }
        public string? AvenueEtudiant { get; set; }
        public string? NumeroEtudiant { get; set; }
        public string? CommentaireEtudiant { get; set; }
        public string? PhotoEtudiantUrl { get; set; }
        public string? MatriculeEtudiant { get; set; }
        public string? EmailEtudiant { get; set; }
        
        // Données du tuteur
        public string NomCompletTuteur { get; set; } = string.Empty;
        public string? GenreTuteur { get; set; }
        public string? EmailTuteur { get; set; }
        public string? TelephoneTuteur { get; set; }
        
        // Données du représentant (optionnel)
        public string? NomCompletRepresentant { get; set; }
        public string? TelephoneRepresentant { get; set; }
        
        // Validation
        public List<string> Erreurs { get; set; } = new List<string>();
        public bool EstValide => Erreurs.Count == 0;
    }
}

