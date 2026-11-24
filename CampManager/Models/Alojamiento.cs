namespace CampManager.Models
{
    public abstract class Alojamiento
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty; // "Parcela" o "Bungalow"
        public string Categoria { get; set; } = string.Empty;
        public double TamanoM2 { get; set; }
        public string Estado { get; set; } = "Libre"; // "Libre", "Ocupado", "En reparación", "Pendiente de limpieza"
        public string Ubicacion { get; set; } = string.Empty;

        public string EstadoBadgeColor => Estado switch
        {
            "Libre" => "#22c55e",                 // Verde
            "Ocupado" => "#ef4444",               // Rojo
            "En reparación" => "#f59e0b",         // Ámbar
            "Pendiente de limpieza" => "#06b6d4", // Azul cyan
            _ => "#94a3b8"
        };

        public abstract string ResumenCaracteristicas { get; }
        public abstract string TarifaPrincipalFormateada { get; }
    }
}

