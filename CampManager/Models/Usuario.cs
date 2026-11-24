using System;

namespace CampManager.Models
{
    public class Usuario
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Cargo { get; set; } = string.Empty;
        public DateTime UltimoAcceso { get; set; } = DateTime.Now;
        public string FotoPerfil { get; set; } = string.Empty;

        public string NombreCompleto => $"{Nombre} {Apellidos}";
        public string UltimoAccesoFormateado => UltimoAcceso.ToString("dd/MM/yyyy, HH:mm");
    }
}

