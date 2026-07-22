using System.ComponentModel.DataAnnotations;

namespace akademiaAPI.Models
{
    public class V_Utilisateur
    {
        [Key]
        public int IdUtilisateur { get; set; }
        public Guid ReferenceUtilisateur { get; set; }
        
        // Champs Utilisateur
        public string? NomUtilisateur { get; set; }
        public string? PostNomUtilisateur { get; set; }
        public string? PrenomUtilisateur { get; set; }
        public string? Email { get; set; }
        public string? Telephone { get; set; }
        public string? PhotoUrl { get; set; }
        public string? LieuNaissance { get; set; }
        public DateTime? DateNaissance { get; set; }
        public string? Genre { get; set; }
        public bool Statut { get; set; }
        public DateTime DateCreation { get; set; }
        public bool IsConnecte { get; set; }

        // Champs Adresse (hérités par Utilisateur)
        public string? Province { get; set; }
        public string? Ville { get; set; }
        public string? Commune { get; set; }
        public string? Quartier { get; set; }
        public string? Avenue { get; set; }
        public string? Numero { get; set; }

        // Champs Role
        public int IdRole { get; set; }
        public string NomRole { get; set; } = string.Empty;
        public DateTime DateCreationRole { get; set; }

        // Champs Université
        public int? IdUniversite { get; set; }
        public string? NomUniversite { get; set; }
        public string? DescriptionUniversite { get; set; }
        public string? LogoUrl { get; set; }
        public string? TelephoneUniversite { get; set; }
        public string? EmailContactUniversite { get; set; }
        public string? SiteWebUniversite { get; set; }
        public DateTime? DateCreationUniversite { get; set; }

        // Champs Site 
      /*  public int? IdSite { get; set; }
        public string? NomSite { get; set; }
        public string? SloganSite { get; set; }
        public string? TypeSite { get; set; }
        public string? LogoUrlSite { get; set; }
        public string? TelephoneSite { get; set; }
        public string? EmailContactSite { get; set; }
        public string? SiteWebSite { get; set; }
        public string? DescriptionSite { get; set; }
        public DateTime? DateCreationSite { get; set; }*/
    }
} 