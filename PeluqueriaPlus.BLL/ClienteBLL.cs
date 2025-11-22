using System.Collections.Generic;
using PeluqueriaPlus.Entities;
using PeluqueriaPlus.DAL;

namespace PeluqueriaPlus.BLL
{
    public class ClienteBLL
    {
        private readonly IClienteRepository _repo;
        public ClienteBLL(IClienteRepository repo) { _repo = repo; }
        public List<Cliente> ObtenerTodos() => _repo.GetAll();
        public Cliente ObtenerPorId(int id) => _repo.GetById(id);
        public void Registrar(Cliente c) { if (string.IsNullOrWhiteSpace(c.Nombre)) return; _repo.Add(c); }
        public void Actualizar(Cliente c) { if (c.IdUsuario<=0) return; _repo.Update(c); }
        public void Eliminar(int id) => _repo.Delete(id);
    }
}
