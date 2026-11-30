using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CampManager.Models
{
    public class Empleado : INotifyPropertyChanged
    {
        private string _codigo = string.Empty;
        private string _nombre = string.Empty;
        private string _apellidos = string.Empty;
        private string _telefono = string.Empty;
        private string _telefonoAdicional = string.Empty;
        private string _email = string.Empty;
        private string _emailAdicional = string.Empty;
        private string _foto = "/Resources/Images/avatar_marta.png";
        private List<string> _idiomas = new List<string>();
        private string _formacion = string.Empty;
        private string _restriccionesDisponibilidad = string.Empty;

        public string Codigo
        {
            get => _codigo;
            set { _codigo = value; OnPropertyChanged(); }
        }

        public string Nombre
        {
            get => _nombre;
            set { _nombre = value; OnPropertyChanged(); OnPropertyChanged(nameof(NombreCompleto)); }
        }

        public string Apellidos
        {
            get => _apellidos;
            set { _apellidos = value; OnPropertyChanged(); OnPropertyChanged(nameof(NombreCompleto)); }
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

        public string EmailAdicional
        {
            get => _emailAdicional;
            set { _emailAdicional = value; OnPropertyChanged(); }
        }

        public string Foto
        {
            get => _foto;
            set { _foto = value; OnPropertyChanged(); }
        }

        public List<string> Idiomas
        {
            get => _idiomas;
            set { _idiomas = value; OnPropertyChanged(); OnPropertyChanged(nameof(IdiomasTexto)); }
        }

        public string Formacion
        {
            get => _formacion;
            set { _formacion = value; OnPropertyChanged(); }
        }

        public string RestriccionesDisponibilidad
        {
            get => _restriccionesDisponibilidad;
            set { _restriccionesDisponibilidad = value; OnPropertyChanged(); }
        }

        public string NombreCompleto => $"{Nombre} {Apellidos}";
        public string IdiomasTexto => Idiomas != null && Idiomas.Count > 0 ? string.Join(" / ", Idiomas) : "Sin especificar";

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
