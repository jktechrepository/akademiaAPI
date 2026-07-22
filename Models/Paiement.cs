using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace akademiaAPI.Models
{
    public class Paiement
    {
        [Key]
        public int IdPaiement { get; set; }
        public DateTime DatePaiement { get; set; }
        public double Montant { get; set; }
        public bool Statut { get; set; } = true;
        public string? Devise { get; set; } = "USD";
        public string? ModePaiement { get; set; }  // Par défaut, "Cash, Carte, Mobile Money"
        public string StatutPaiement { get; set; } // En attente, Confirmé, Échoué
        public string ReferenceTransaction { get; set; }
        public string JustificatifUrl { get; set; }
        public string Commentaire { get; set; }
        public DateTime DateEnregistrement { get; set; } = DateTime.Now;
        public string ReferencePaiement { get; set; } = DateTime.Now.TimeOfDay.ToString().Replace(":", "").Replace(".","");
        public int? IdFrais { get; set; }
        public int? IdEtudiant { get; set; }
        public int? IdUtilisateur { get; set; }

        // Attributs Techniques
        [JsonIgnore]
        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Navigation properties
        [JsonIgnore]
        [ValidateNever]
        public Utilisateur? Utilisateur { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public Etudiant? Etudiant { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public Frais? Frais { get; set; }
    }
}