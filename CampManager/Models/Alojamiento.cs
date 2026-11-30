using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CampManager.Models
{
    public abstract class Alojamiento : INotifyPropertyChanged
    {
        private string _codigo = string.Empty;
        private string _nombre = string.Empty;
        private string _tipo = string.Empty;
        private string _categoria = string.Empty;
        private double _tamanoM2;
        private string _estado = "Libre";
        private string _ubicacion = string.Empty;

        public string Codigo
        {
            get => _codigo;
            set { _codigo = value; OnPropertyChanged(); }
        }

        public string Nombre
        {
            get => _nombre;
            set { _nombre = value; OnPropertyChanged(); }
        }

        public string Tipo
        {
            get => _tipo;
            set { _tipo = value; OnPropertyChanged(); }
        }

        public string Categoria
        {
            get => _categoria;
            set { _categoria = value; OnPropertyChanged(); }
        }

        public double TamanoM2
        {
            get => _tamanoM2;
            set { _tamanoM2 = value; OnPropertyChanged(); }
        }

        public string Estado
        {
            get => _estado;
            set
            {
                _estado = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(EstadoBadgeColor));
            }
        }

        public string Ubicacion
        {
            get => _ubicacion;
            set { _ubicacion = value; OnPropertyChanged(); }
        }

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
        public abstract string FotoPrincipal { get; }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
