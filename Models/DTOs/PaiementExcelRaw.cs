namespace akademiaAPI.Models.DTOs
{
    /// <summary>
    /// DTO pour les données brutes lues depuis le fichier Excel
    /// </summary>
    public class PaiementExcelRaw
    {
        public int NumeroLigne { get; set; }
        
        // Colonnes obligatoires
        public DateTime? DatePaiement { get; set; }
        public double? Montant { get; set; }
        public string? Devise { get; set; }
        public string? ModePaiement { get; set; }
        public string? NomCompletEtudiant { get; set; }
        public string? LibelleFrais { get; set; }
        
        // Colonnes optionnelles
        public string? ReferenceTransaction { get; set; }
        public string? JustificatifUrl { get; set; }
        public string? Commentaire { get; set; }
    }
}

