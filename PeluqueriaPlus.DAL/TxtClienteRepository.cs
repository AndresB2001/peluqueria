using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PeluqueriaPlus.Entities;

namespace PeluqueriaPlus.DAL
{
    public class TxtClienteRepository : IClienteRepository
    {
        private readonly string _filePath;
        private readonly OracleClienteRepository _oracleRepo;
        public TxtClienteRepository(string filePath) { _filePath = filePath; EnsureFile(); _oracleRepo = new OracleClienteRepository(); }

        private void EnsureFile()
        {
            var dir = Path.GetDirectoryName(_filePath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            if (!File.Exists(_filePath)) File.WriteAllText(_filePath, string.Empty);
        }

        public List<Cliente> GetAll()
        {
            return _oracleRepo.GetAll();
            
        }

        public Cliente GetById(int id) => GetAll().FirstOrDefault(c => c.IdUsuario == id);

        public void Add(Cliente cliente)
        {
            var list = GetAll();
            var next = list.Any() ? list.Max(x => x.IdUsuario) + 1 : 1;
            cliente.IdUsuario = next;
            list.Add(cliente);
            SaveAll(list);
        }

        public void Update(Cliente cliente)
        {
            var list = GetAll();
            var idx = list.FindIndex(x => x.IdUsuario == cliente.IdUsuario);
            if (idx >= 0) { list[idx] = cliente; SaveAll(list); }
        }

        public void Delete(int id)
        {
            var list = GetAll();
            var idx = list.FindIndex(x => x.IdUsuario == id);
            if (idx >= 0) { list.RemoveAt(idx); SaveAll(list); }
        }

        private void SaveAll(List<Cliente> list)
        {
            var lines = list.Select(c => $"{c.IdUsuario}|{c.Nombre}|{c.Apellido}|{c.Correo}|{c.Telefono}|{c.SaldoPendiente}");
            File.WriteAllLines(_filePath, lines);
        }
    }
}
