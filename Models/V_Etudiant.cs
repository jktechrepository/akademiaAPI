using System.ComponentModel.DataAnnotations;

namespace akademiaAPI.Models
{
    public class V_Etudiant
    {
        [Key]
        public int IdEtudiant { get; set; }
        public Guid ReferenceEtudiant { get; set; }
        
        // Champs Élève
        public string? Matricule { get; set; }
        public string? Nom { get; set; }
        public string? Postnom { get; set; }
        public string? Prenom { get; set; }
        public string? NomComplet { get; set; }
        public string? Genre { get; set; }
        public DateTime DateNaissance { get; set; }
        public string? LieuNaissance { get; set; }
        public string? PhotoUrl { get; set; }
        public string Nationalite { get; set; } = string.Empty;
        public string? Commentaire { get; set; }
        public bool Statut { get; set; } // True et False
        public DateTime DateCreation { get; set; }

        // Champs Adresse Etudiant (hérités par Etudiant)
        public string? Province { get; set; }
        public string? Ville { get; set; }
        public string? Commune { get; set; }
        public string? Quartier { get; set; }
        public string? Avenue { get; set; }
        public string? Numero { get; set; }

        // Champs Promotion
        public int? IdPromotion { get; set; }
        public string? NomPromotion { get; set; }
        public DateTime? DateCreationPromotion { get; set; }

        // Champs Departement
        public int? IdDepartement { get; set; }
        public string? NomDepartement { get; set; }
        public DateTime? DateCreationDepartement { get; set; }

        // Champs Option
        public int? IdOption { get; set; }
        public string? NomOption { get; set; }
        public DateTime? DateCreationOption { get; set; }

        // Champs Tuteur
        public int? IdTuteur { get; set; }
        public string? NomCompletTuteur { get; set; }
        public string? GenreTuteur { get; set; }
        public string? TelephoneTuteur { get; set; }
        public string? PhotoTuteurUrl { get; set; }
        public string? PieceIdentiteTuteur { get; set; }
        public bool StatutTuteur { get; set; } // True et False
        public DateTime? DateCreationTuteur { get; set; }

        // Champs Site 
        public int? IdSite { get; set; }
        public string? NomSite { get; set; }
        public string? SloganSite { get; set; }
        public string? TypeSite { get; set; }
        public string? LogoUrlSite { get; set; }
        public string? TelephoneSite { get; set; }
        public string? EmailContactSite { get; set; }
        public string? SiteWebSite { get; set; }
        public string? DescriptionSite { get; set; }
        public DateTime? DateCreationSite { get; set; }

        // Champs Adresse École
        public string? ProvinceSite { get; set; }
        public string? VilleSite { get; set; }
        public string? CommuneSite { get; set; }
        public string? QuartierSite { get; set; }
        public string? AvenueSite { get; set; }
        public string? NumeroSite { get; set; }
    }
}
