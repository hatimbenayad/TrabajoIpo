using System.Collections.Generic;
using System.Linq;

namespace CampManager.Models
{
    public class Bungalow : Alojamiento
    {
        private int _capacidadMaxima = 4;
        private decimal _precioPorNoche = 80m;
        private int _estanciaMinimaNoches = 1;
        private string _descripcion = string.Empty;
        private bool _tieneMenaje = true;
        private bool _tieneMicroondas = true;
        private bool _tieneRopaCama = true;
        private bool _tieneToallas = true;
        private bool _tieneWiFi = true;
        private List<string> _fotos = new List<string>();

        public int CapacidadMaxima
        {
            get => _capacidadMaxima;
            set { _capacidadMaxima = value; OnPropertyChanged(); OnPropertyChanged(nameof(ResumenCaracteristicas)); }
        }

        public decimal PrecioPorNoche
        {
            get => _precioPorNoche;
            set { _precioPorNoche = value; OnPropertyChanged(); OnPropertyChanged(nameof(TarifaPrincipalFormateada)); }
        }

        public int EstanciaMinimaNoches
        {
            get => _estanciaMinimaNoches;
            set { _estanciaMinimaNoches = value; OnPropertyChanged(); }
        }

        public string Descripcion
        {
            get => _descripcion;
            set { _descripcion = value; OnPropertyChanged(); }
        }

        public bool TieneMenaje
        {
            get => _tieneMenaje;
            set { _tieneMenaje = value; OnPropertyChanged(); OnPropertyChanged(nameof(ResumenCaracteristicas)); }
        }

        public bool TieneMicroondas
        {
            get => _tieneMicroondas;
            set { _tieneMicroondas = value; OnPropertyChanged(); OnPropertyChanged(nameof(ResumenCaracteristicas)); }
        }

        public bool TieneRopaCama
        {
            get => _tieneRopaCama;
            set { _tieneRopaCama = value; OnPropertyChanged(); OnPropertyChanged(nameof(ResumenCaracteristicas)); }
        }

        public bool TieneToallas
        {
            get => _tieneToallas;
            set { _tieneToallas = value; OnPropertyChanged(); OnPropertyChanged(nameof(ResumenCaracteristicas)); }
        }

        public bool TieneWiFi
        {
            get => _tieneWiFi;
            set { _tieneWiFi = value; OnPropertyChanged(); OnPropertyChanged(nameof(ResumenCaracteristicas)); }
        }

        public List<string> Fotos
        {
            get => _fotos;
            set { _fotos = value; OnPropertyChanged(); OnPropertyChanged(nameof(FotoPrincipal)); }
        }

        public override string FotoPrincipal => Fotos.FirstOrDefault() ?? "/Resources/Images/bungalow1.jpg";

        public Bungalow()
        {
            Tipo = "Bungalow";
        }

        public override string TarifaPrincipalFormateada => $"{PrecioPorNoche:C0} / noche";

        public override string ResumenCaracteristicas
        {
            get
            {
                var equip = new List<string>();
                equip.Add($"Capacidad: {CapacidadMaxima} pers.");
                if (TieneWiFi) equip.Add("Wi-Fi");
                if (TieneMicroondas) equip.Add("Microondas");
                if (TieneRopaCama) equip.Add("Ropa cama");
                if (TieneToallas) equip.Add("Toallas");
                if (TieneMenaje) equip.Add("Menaje");
                return string.Join(", ", equip);
            }
        }
    }
}
