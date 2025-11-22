using PeluqueriaPlus.Entities;
using PeluqueriaPlus.Entities.PeluqueriaPlus.Entities;
using System.Collections.Generic;

namespace PeluqueriaPlus.DAL
{
    public interface ICitaRepository
    {
        List<Cita> GetAll();
        Cita GetById(int id);
        void Add(Cita cita);
        void Update(Cita cita);
        void Delete(int id);
    }
}