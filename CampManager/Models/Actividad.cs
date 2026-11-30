using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CampManager.Models
{
    public class Actividad : INotifyPropertyChanged
    {
        private string _codigo = string.Empty;
        private string _nombre = string.Empty;
        private string _descripcion = string.Empty;
        private string _destinatarios = "Ambos"; // "Niños", "Adultos", "Ambos"
        private string _zonaCamping = "Jardín";  // "Jardín", "Piscina", "Sala multiusos", "Entrada"
        private string _monitores = string.Empty;
        private string _dias = string.Empty;
        private string _horario = string.Empty;
        private int _cupoMinimo = 4;
        private int _cupoMaximo = 15;
        private decimal _precioHora;
        private decimal _precioMes;
        private string _materiales = string.Empty;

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

        public string Descripcion
        {
            get => _descripcion;
            set { _descripcion = value; OnPropertyChanged(); }
        }

        public string Destinatarios
        {
            get => _destinatarios;
            set { _destinatarios = value; OnPropertyChanged(); }
        }

        public string ZonaCamping
        {
            get => _zonaCamping;
            set { _zonaCamping = value; OnPropertyChanged(); }
        }

        public string Monitores
        {
            get => _monitores;
            set { _monitores = value; OnPropertyChanged(); }
        }

        public string Dias
        {
            get => _dias;
            set { _dias = value; OnPropertyChanged(); }
        }

        public string Horario
        {
            get => _horario;
            set { _horario = value; OnPropertyChanged(); }
        }

        public int CupoMinimo
        {
            get => _cupoMinimo;
            set { _cupoMinimo = value; OnPropertyChanged(); }
        }

        public int CupoMaximo
        {
            get => _cupoMaximo;
            set { _cupoMaximo = value; OnPropertyChanged(); }
        }

        public decimal PrecioHora
        {
            get => _precioHora;
            set { _precioHora = value; OnPropertyChanged(); OnPropertyChanged(nameof(PreciosResumen)); }
        }

        public decimal PrecioMes
        {
            get => _precioMes;
            set { _precioMes = value; OnPropertyChanged(); OnPropertyChanged(nameof(PreciosResumen)); }
        }

        public string Materiales
        {
            get => _materiales;
            set { _materiales = value; OnPropertyChanged(); }
        }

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

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
