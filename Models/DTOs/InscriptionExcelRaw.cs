namespace akademiaAPI.Models.DTOs
{
    /// <summary>
    /// DTO pour les données brutes lues depuis le fichier Excel
    /// </summary>
    public class InscriptionExcelRaw
    {
        public int NumeroLigne { get; set; }
        
        // Colonnes obligatoires
        public DateTime? DateInscription { get; set; }
        public string? NomEtudiant { get; set; }
        public string? PostnomEtudiant { get; set; }
        public string? PrenomEtudiant { get; set; }
        public string? GenreEtudiant { get; set; }
        public DateTime? DateNaissanceEtudiant { get; set; }
        public string? LieuNaissanceEtudiant { get; set; }
        public string? NationaliteEtudiant { get; set; }
        public string? NomCompletTuteur { get; set; }
        public string? GenreTuteur { get; set; }
        
        // Colonnes optionnelles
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
        public string? EmailTuteur { get; set; }
        public string? TelephoneTuteur { get; set; }
        public string? NomCompletRepresentant { get; set; }
        public string? TelephoneRepresentant { get; set; }
    }
}

