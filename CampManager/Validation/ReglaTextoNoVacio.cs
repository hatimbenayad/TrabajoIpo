using System.Globalization;
using System.Windows.Controls;

namespace CampManager.Validation
{
    public class ReglaTextoNoVacio : ValidationRule
    {
        public string MensajeError { get; set; } = "Este campo no puede estar vacío.";

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string texto = value as string ?? string.Empty;
            if (string.IsNullOrWhiteSpace(texto))
            {
                return new ValidationResult(false, MensajeError);
            }
            return ValidationResult.ValidResult;
        }
    }
}
