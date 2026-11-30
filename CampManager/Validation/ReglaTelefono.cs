using System.Globalization;
using System.Linq;
using System.Windows.Controls;

namespace CampManager.Validation
{
    public class ReglaTelefono : ValidationRule
    {
        public int LongitudMinima { get; set; } = 9;

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string texto = (value as string ?? string.Empty).Trim().Replace(" ", "");
            if (string.IsNullOrWhiteSpace(texto))
            {
                return new ValidationResult(false, "El teléfono de contacto es obligatorio.");
            }

            if (texto.Length < LongitudMinima || !texto.All(char.IsDigit))
            {
                return new ValidationResult(false, $"El teléfono debe contener al menos {LongitudMinima} dígitos numéricos.");
            }

            return ValidationResult.ValidResult;
        }
    }
}
