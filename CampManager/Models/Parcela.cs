using System.Collections.Generic;

namespace CampManager.Models
{
    public class Parcela : Alojamiento
    {
        public decimal TarifaTemporadaBaja { get; set; }
        public decimal TarifaTemporadaMedia { get; set; }
        public decimal TarifaTemporadaAlta { get; set; }

        public bool TieneTomaAgua { get; set; }
        public bool TieneDesague { get; set; }
        public bool TieneZonaSombra { get; set; }
        public bool DelimitadaPorSetos { get; set; }
        public bool TieneElectricidad { get; set; }

        public Parcela()
        {
            Tipo = "Parcela";
        }

        public override string TarifaPrincipalFormateada => $"{TarifaTemporadaMedia:C0} / noche (media)";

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

