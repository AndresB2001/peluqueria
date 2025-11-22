using System.Collections.Generic;

namespace PeluqueriaPlus.Entities
{
    public class Empleado : Usuario
    {
        public string Especialidad { get; set; }
        public List<Servicio> ServiciosAsignados { get; set; } = new List<Servicio>();
    }
}
