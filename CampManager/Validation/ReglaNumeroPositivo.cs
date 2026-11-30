using System.Globalization;
using System.Windows.Controls;

namespace CampManager.Validation
{
    public class ReglaNumeroPositivo : ValidationRule
    {
        public bool PermitirCero { get; set; } = false;

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string texto = (value as string ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(texto))
            {
                return new ValidationResult(false, "Debe introducir un valor numérico.");
            }

            if (!decimal.TryParse(texto, NumberStyles.Any, cultureInfo, out decimal numero))
            {
                return new ValidationResult(false, "El valor introducido no es un número válido.");
            }

            if (!PermitirCero && numero <= 0)
            {
                return new ValidationResult(false, "El valor debe ser un número positivo mayor que cero.");
            }

            if (PermitirCero && numero < 0)
            {
                return new ValidationResult(false, "El valor no puede ser negativo.");
            }

            return ValidationResult.ValidResult;
        }
    }
}
