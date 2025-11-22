using System;

namespace PeluqueriaPlus.Entities
{
    namespace PeluqueriaPlus.Entities
    {
        public class Cita{
            public int IdCita { get; set; }
            public DateTime Fecha { get; set; }
            public TimeSpan Hora { get; set; }
            public string Estado { get; set; } = "Pendiente";
            public string? Observaciones { get; set; }  // Permite NULL
            public Cliente? Cliente { get; set; }       // Permite NULL
            public Empleado? Empleado { get; set; }     // Permite NULL
            public Servicio? Servicio { get; set; }     // Permite NULL

            public override string ToString() =>
                $"{IdCita} - {Fecha:yyyy-MM-dd} {Hora} - {Servicio?.Nombre ?? "Sin servicio"} - {Estado}";
        }
    }
}