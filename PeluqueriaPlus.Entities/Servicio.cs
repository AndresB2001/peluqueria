using System;

namespace PeluqueriaPlus.Entities
{
    public class Servicio
    {
        public int IdServicio { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public TimeSpan Duracion { get; set; }
        public decimal Precio { get; set; }

        public decimal CalcularCostoConDescuento(double porcentaje)
        {
            if (porcentaje <= 0) return Precio;
            if (porcentaje > 100) porcentaje = 100;
            var descuento = (decimal)(porcentaje / 100.0);
            return Precio - (Precio * descuento);
        }

        public override string ToString() => $"{IdServicio} - {Nombre} ({Precio:C})";
    }
}
