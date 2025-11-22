using System.Collections.Generic;
using PeluqueriaPlus.Entities;
using PeluqueriaPlus.DAL;
using PeluqueriaPlus.Entities.PeluqueriaPlus.Entities;

namespace PeluqueriaPlus.BLL
{
    public class CitaBLL
    {
        private readonly ICitaRepository _repo;
        public CitaBLL(ICitaRepository repo) { _repo = repo; }
        public List<Cita> ObtenerTodos() => _repo.GetAll();
        public Cita ObtenerPorId(int id) => _repo.GetById(id);
        public void Registrar(Cita c) { _repo.Add(c); }
        public void Actualizar(Cita c) { if (c.IdCita<=0) return; _repo.Update(c); }
        public void Eliminar(int id) => _repo.Delete(id);
    }
}
