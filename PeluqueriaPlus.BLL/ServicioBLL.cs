using System.Collections.Generic;
using PeluqueriaPlus.Entities;
using PeluqueriaPlus.DAL;

namespace PeluqueriaPlus.BLL
{
    public class ServicioBLL
    {
        private readonly IServicioRepository _repo;
        public ServicioBLL(IServicioRepository repo) { _repo = repo; }
        public List<Servicio> ObtenerTodos() => _repo.GetAll();
        public Servicio ObtenerPorId(int id) => _repo.GetById(id);
        public void Registrar(Servicio s) { if (string.IsNullOrWhiteSpace(s.Nombre)) return; _repo.Add(s); }
        public void Actualizar(Servicio s) { if (s.IdServicio<=0) return; _repo.Update(s); }
        public void Eliminar(int id) => _repo.Delete(id);
    }
}
