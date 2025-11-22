using System.Collections.Generic;
using PeluqueriaPlus.Entities;

namespace PeluqueriaPlus.DAL
{
    public interface IServicioRepository
    {
        List<Servicio> GetAll();
        Servicio GetById(int id);
        void Add(Servicio s);
        void Update(Servicio s);
        void Delete(int id);
    }
}
