using System.Collections.Generic;

namespace CampManager.Models
{
    public class Bungalow : Alojamiento
    {
        public int CapacidadMaxima { get; set; }
        public decimal PrecioPorNoche { get; set; }
        public int EstanciaMinimaNoches { get; set; } = 1;
        public string Descripcion { get; set; } = string.Empty;

        public bool TieneMenaje { get; set; }
        public bool TieneMicroondas { get; set; }
        public bool TieneRopaCama { get; set; }
        public bool TieneToallas { get; set; }
        public bool TieneWiFi { get; set; }

        public List<string> Fotos { get; set; } = new List<string>();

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

