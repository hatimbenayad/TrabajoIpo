using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CampManager.Models
{
    public class Reserva : INotifyPropertyChanged
    {
        private string _codigo = string.Empty;
        private DateTime _fechaEntrada = DateTime.Today;
        private DateTime _fechaSalida = DateTime.Today.AddDays(2);
        private string _horaEstimadaEntrada = "12:00";
        private string _horaEstimadaSalida = "14:00";
        private int _numeroOcupantes = 2;
        private string _tipoAlojamiento = "Parcela";
        private string _alojamientoCodigo = string.Empty;
        private string _alojamientoNombre = string.Empty;
        private string _nombreCliente = string.Empty;
        private string _telefono = string.Empty;
        private string _telefonoAdicional = string.Empty;
        private string _email = string.Empty;
        private string _solicitudesEspeciales = string.Empty;
        private string _estado = "Confirmada";

        public string Codigo
        {
            get => _codigo;
            set { _codigo = value; OnPropertyChanged(); }
        }

        public DateTime FechaEntrada
        {
            get => _fechaEntrada;
            set
            {
                _fechaEntrada = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FechaEntradaFormateada));
                OnPropertyChanged(nameof(RangoFechasFormateado));
            }
        }

        public DateTime FechaSalida
        {
            get => _fechaSalida;
            set
            {
                _fechaSalida = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FechaSalidaFormateada));
                OnPropertyChanged(nameof(RangoFechasFormateado));
            }
        }

        public string HoraEstimadaEntrada
        {
            get => _horaEstimadaEntrada;
            set { _horaEstimadaEntrada = value; OnPropertyChanged(); }
        }

        public string HoraEstimadaSalida
        {
            get => _horaEstimadaSalida;
            set { _horaEstimadaSalida = value; OnPropertyChanged(); }
        }

        public int NumeroOcupantes
        {
            get => _numeroOcupantes;
            set { _numeroOcupantes = value; OnPropertyChanged(); }
        }

        public string TipoAlojamiento
        {
            get => _tipoAlojamiento;
            set { _tipoAlojamiento = value; OnPropertyChanged(); }
        }

        public string AlojamientoCodigo
        {
            get => _alojamientoCodigo;
            set { _alojamientoCodigo = value; OnPropertyChanged(); }
        }

        public string AlojamientoNombre
        {
            get => _alojamientoNombre;
            set { _alojamientoNombre = value; OnPropertyChanged(); }
        }

        public string NombreCliente
        {
            get => _nombreCliente;
            set { _nombreCliente = value; OnPropertyChanged(); }
        }

        public string Telefono
        {
            get => _telefono;
            set { _telefono = value; OnPropertyChanged(); }
        }

        public string TelefonoAdicional
        {
            get => _telefonoAdicional;
            set { _telefonoAdicional = value; OnPropertyChanged(); }
        }

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public string SolicitudesEspeciales
        {
            get => _solicitudesEspeciales;
            set { _solicitudesEspeciales = value; OnPropertyChanged(); }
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

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
