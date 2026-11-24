using System;

namespace CampManager.Models
{
    public class Reserva
    {
        public string Codigo { get; set; } = string.Empty;
        public DateTime FechaEntrada { get; set; } = DateTime.Today;
        public DateTime FechaSalida { get; set; } = DateTime.Today.AddDays(2);
        public string HoraEstimadaEntrada { get; set; } = "12:00";
        public string HoraEstimadaSalida { get; set; } = "14:00";
        public int NumeroOcupantes { get; set; } = 2;

        public string TipoAlojamiento { get; set; } = "Parcela"; // "Parcela" o "Bungalow"
        public string AlojamientoCodigo { get; set; } = string.Empty;
        public string AlojamientoNombre { get; set; } = string.Empty;

        public string NombreCliente { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string TelefonoAdicional { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SolicitudesEspeciales { get; set; } = string.Empty;

        public string Estado { get; set; } = "Confirmada"; // "Confirmada", "Pendiente", "Cancelada"

        public string RangoFechasFormateado => $"{FechaEntrada:dd/MM/yyyy} - {FechaSalida:dd/MM/yyyy}";
        public string FechaEntradaFormateada => FechaEntrada.ToString("dd/MM/yyyy");
        public string FechaSalidaFormateada => FechaSalida.ToString("dd/MM/yyyy");

        public string EstadoBadgeColor => Estado switch
        {
            "Confirmada" => "#22c55e",
            "Pendiente" => "#f59e0b",
            "Cancelada" => "#ef4444",
            _ => "#94a3b8"
        };
    }
}

