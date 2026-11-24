namespace CampManager.Models
{
    public class Actividad
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Destinatarios { get; set; } = "Ambos"; // "Niños", "Adultos", "Ambos"
        public string ZonaCamping { get; set; } = "Jardín";  // "Jardín", "Piscina", "Sala multiusos", "Entrada"
        public string Monitores { get; set; } = string.Empty;
        public string Dias { get; set; } = string.Empty;
        public string Horario { get; set; } = string.Empty;
        public int CupoMinimo { get; set; } = 4;
        public int CupoMaximo { get; set; } = 15;
        public decimal PrecioHora { get; set; }
        public decimal PrecioMes { get; set; }
        public string Materiales { get; set; } = string.Empty;

        public string PreciosResumen
        {
            get
            {
                if (PrecioHora > 0 && PrecioMes > 0)
                    return $"{PrecioHora:C0}/h · {PrecioMes:C0}/mes";
                if (PrecioHora > 0)
                    return $"{PrecioHora:C0}/h";
                if (PrecioMes > 0)
                    return $"{PrecioMes:C0}/mes";
                return "Gratuita";
            }
        }
    }
}

