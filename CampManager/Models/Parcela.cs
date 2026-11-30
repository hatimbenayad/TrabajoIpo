using System.Collections.Generic;

namespace CampManager.Models
{
    public class Parcela : Alojamiento
    {
        private decimal _tarifaTemporadaBaja;
        private decimal _tarifaTemporadaMedia;
        private decimal _tarifaTemporadaAlta;
        private bool _tieneTomaAgua;
        private bool _tieneDesague;
        private bool _tieneZonaSombra;
        private bool _delimitadaPorSetos;
        private bool _tieneElectricidad;

        public decimal TarifaTemporadaBaja
        {
            get => _tarifaTemporadaBaja;
            set { _tarifaTemporadaBaja = value; OnPropertyChanged(); }
        }

        public decimal TarifaTemporadaMedia
        {
            get => _tarifaTemporadaMedia;
            set { _tarifaTemporadaMedia = value; OnPropertyChanged(); OnPropertyChanged(nameof(TarifaPrincipalFormateada)); }
        }

        public decimal TarifaTemporadaAlta
        {
            get => _tarifaTemporadaAlta;
            set { _tarifaTemporadaAlta = value; OnPropertyChanged(); }
        }

        public bool TieneTomaAgua
        {
            get => _tieneTomaAgua;
            set { _tieneTomaAgua = value; OnPropertyChanged(); OnPropertyChanged(nameof(ResumenCaracteristicas)); }
        }

        public bool TieneDesague
        {
            get => _tieneDesague;
            set { _tieneDesague = value; OnPropertyChanged(); OnPropertyChanged(nameof(ResumenCaracteristicas)); }
        }

        public bool TieneZonaSombra
        {
            get => _tieneZonaSombra;
            set { _tieneZonaSombra = value; OnPropertyChanged(); OnPropertyChanged(nameof(ResumenCaracteristicas)); }
        }

        public bool DelimitadaPorSetos
        {
            get => _delimitadaPorSetos;
            set { _delimitadaPorSetos = value; OnPropertyChanged(); OnPropertyChanged(nameof(ResumenCaracteristicas)); }
        }

        public bool TieneElectricidad
        {
            get => _tieneElectricidad;
            set { _tieneElectricidad = value; OnPropertyChanged(); OnPropertyChanged(nameof(ResumenCaracteristicas)); }
        }

        public Parcela()
        {
            Tipo = "Parcela";
        }

        public override string TarifaPrincipalFormateada => $"{TarifaTemporadaMedia:C0} / noche (media)";

        public string TarifasCompletasFormateadas => $"Baja: {TarifaTemporadaBaja:C0} · Media: {TarifaTemporadaMedia:C0} · Alta: {TarifaTemporadaAlta:C0}";

        public override string FotoPrincipal => "/Resources/Images/bungalow1.jpg"; // Placeholder o recurso gráfico

        public override string ResumenCaracteristicas
        {
            get
            {
                var servicios = new List<string>();
                if (TieneElectricidad) servicios.Add("Luz");
                if (TieneTomaAgua) servicios.Add("Agua");
                if (TieneDesague) servicios.Add("Desagüe");
                if (TieneZonaSombra) servicios.Add("Sombra");
                if (DelimitadaPorSetos) servicios.Add("Setos");
                return servicios.Count > 0 ? string.Join(", ", servicios) : "Sin servicios adicionales";
            }
        }
    }
}
