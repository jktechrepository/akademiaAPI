using akademiaAPI.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class Site : Adresse
    {
        [Key]
        public int IdSite { get; set; }
        [Required]
        [MaxLength(150)]
        public string? Nom { get; set; }
        public string? Slogan { get; set; }
        public string? Longitute { get; set; }
        public string? Latitude { get; set; }
        public string? Description { get; set; } 
        public string? Type { get; set; }
        public string? Logo { get; set; }
        public string? Telephone { get; set; }
        public string? EmailContact { get; set; }
        public string? SiteWeb { get; set; }
        public int? IdUniversite { get; set; }
        public bool Statut { get; set; } = true;

        // Attributs Techniques
        [JsonIgnore]
        public DateTime DateCreation { get; set; } = DateTime.Now;

        //Attributs de Navigation
        [JsonIgnore]
        [ValidateNever]
        public Universite? Universite { get; set; }

        // Navigation properties
        
        [JsonIgnore]
        [ValidateNever]
        public ICollection<Faculte> Facultes { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public ICollection<GroupeMessage> GroupesMessages { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public ICollection<Inscription> Inscriptions { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public ICollection<Notification> Notifications { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Frais> Frais { get; set; }
    }
}