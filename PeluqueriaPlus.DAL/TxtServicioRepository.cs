using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PeluqueriaPlus.Entities;

namespace PeluqueriaPlus.DAL
{
    public class TxtServicioRepository : IServicioRepository
    {
        private readonly OracleServicioRepository _oracleRepo;
        private readonly string _filePath;

        public TxtServicioRepository(string filePath) { _filePath = filePath; EnsureFile(); _oracleRepo = new OracleServicioRepository(); }
        private void EnsureFile() { var dir = Path.GetDirectoryName(_filePath); if (!Directory.Exists(dir)) Directory.CreateDirectory(dir); if (!File.Exists(_filePath)) File.WriteAllText(_filePath, string.Empty); }

        public List<Servicio> GetAll()
        {
            return _oracleRepo.GetAll();
        }




        public Servicio GetById(int id) => GetAll().FirstOrDefault(s => s.IdServicio == id);

        public void Add(Servicio s) { var list = GetAll(); var next = list.Any() ? list.Max(x => x.IdServicio) + 1 : 1; s.IdServicio = next; list.Add(s); SaveAll(list); }
        public void Update(Servicio s) { var list = GetAll(); var idx = list.FindIndex(x => x.IdServicio == s.IdServicio); if (idx>=0){ list[idx]=s; SaveAll(list);} }
        public void Delete(int id) { var list = GetAll(); var idx = list.FindIndex(x => x.IdServicio == id); if (idx>=0){ list.RemoveAt(idx); SaveAll(list); } }
        private void SaveAll(List<Servicio> list) { var lines = list.Select(s => $"{s.IdServicio}|{s.Nombre}|{s.Descripcion}|{s.Precio}"); File.WriteAllLines(_filePath, lines); }
    }
}
