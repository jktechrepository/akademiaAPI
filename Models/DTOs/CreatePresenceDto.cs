using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace akademiaAPI.Models.DTOs
{
    public class CreatePresenceDto
    {
        [Required]
        public int IdEtudiant { get; set; }

        [Required]
        public string HeureArrivee { get; set; } = string.Empty;

        [Required]
        public DateTime DateDuJour { get; set; }

        [Required]
        [MaxLength(20)]
        public string Statut { get; set; } = string.Empty; // Present, Absent, Justifie

        public string? Longitute { get; set; }
        public string? Latitude { get; set; }

        [Required]
        public int IdSeance { get; set; }

        public TimeSpan GetHeureArrivee()
        {
            return ParseTime(HeureArrivee);
        }

        private TimeSpan ParseTime(string timeString)
        {
            // Nettoyer la chaîne
            timeString = timeString.Trim().ToLower();

            // Remplacer "h" par ":" pour le format "7h30" -> "7:30"
            if (timeString.Contains("h"))
            {
                timeString = timeString.Replace("h", ":");
            }

            // Essayer de parser avec différents formats
            string[] formats = { "HH:mm", "H:mm", "HH:mm:ss", "H:mm:ss" };

            foreach (var format in formats)
            {
                if (TimeOnly.TryParseExact(timeString, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly result))
                {
                    return result.ToTimeSpan();
                }
            }

            // Essayer le parsing standard
            if (TimeOnly.TryParse(timeString, out TimeOnly standardResult))
            {
                return standardResult.ToTimeSpan();
            }

            throw new ArgumentException($"Format de temps invalide: {timeString}. Utilisez le format HH:mm (ex: 07:30) ou HHhmm (ex: 7h30)");
        }
    }
}
