using PeluqueriaPlus.Entities.PeluqueriaPlus.Entities;
using System.Collections.Generic;

namespace PeluqueriaPlus.Entities
{
    public class Cliente : Usuario
    {
        public List<Cita> HistorialCitas { get; set; } = new List<Cita>();
        public decimal SaldoPendiente { get; set; }

        public override string ToString() => $"{IdUsuario} - {Nombre} {Apellido}";
    }
}
