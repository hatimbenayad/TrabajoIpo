using System.Collections.Generic;

namespace CampManager.Models
{
    public class Empleado
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string TelefonoAdicional { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string EmailAdicional { get; set; } = string.Empty;
        public string Foto { get; set; } = string.Empty;

        public List<string> Idiomas { get; set; } = new List<string>();
        public string Formacion { get; set; } = string.Empty;
        public string RestriccionesDisponibilidad { get; set; } = string.Empty;

        public string NombreCompleto => $"{Nombre} {Apellidos}";
        public string IdiomasTexto => Idiomas.Count > 0 ? string.Join(" / ", Idiomas) : "Sin especificar";
    }
}

