using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace akademiaAPI.Models
{
    public class TimeOnlyValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            if (value is TimeOnly)
                return ValidationResult.Success;

            if (value is string stringValue)
            {
                // Formats acceptés
                string[] formats = { "HH:mm", "H:mm", "HH:mm:ss", "H:mm:ss", "HHhmm", "Hhmm" };
                
                foreach (var format in formats)
                {
                    if (TimeOnly.TryParseExact(stringValue, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                    {
                        return ValidationResult.Success;
                    }
                }

                // Essayer de parser avec le format standard
                if (TimeOnly.TryParse(stringValue, out _))
                {
                    return ValidationResult.Success;
                }
            }

            return new ValidationResult("Format de temps invalide. Utilisez le format HH:mm (ex: 07:30) ou HHhmm (ex: 7h30)");
        }
    }
}
