using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PeluqueriaPlus.Entities;
using PeluqueriaPlus.Entities.PeluqueriaPlus.Entities;

namespace PeluqueriaPlus.DAL
{
    public class TxtCitaRepository : ICitaRepository
    {
        private readonly string _filePath;
        private readonly OracleCitaRepository _oracleRepo;

        public TxtCitaRepository(string filePath)
        {
            _filePath = filePath;
            EnsureFile();
            _oracleRepo = new OracleCitaRepository();
        }

        private void EnsureFile()
        {
            try
            {
                var dir = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                if (!File.Exists(_filePath))
                    File.WriteAllText(_filePath, string.Empty);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al crear archivo: {ex.Message}");
                // No lanzar excepcion, el archivo de texto es solo respaldo
            }
        }

        public List<Cita> GetAll()
        {
            // SIEMPRE obtener desde Oracle (fuente de verdad)
            return _oracleRepo.GetAll();
        }

        public Cita GetById(int id)
        {
            // Obtener desde Oracle
            return _oracleRepo.GetById(id);
        }

        public void Add(Cita c)
        {
            // SOLO guardar en Oracle - el archivo de texto es opcional
            System.Diagnostics.Debug.WriteLine("=== TxtCitaRepository.Add - INICIO ===");

            try
            {
                _oracleRepo.Add(c);
                System.Diagnostics.Debug.WriteLine($"Cita guardada en Oracle con ID: {c.IdCita}");

                // Intentar guardar respaldo, pero no fallar si esto falla
                try
                {
                    var list = GetAll();
                    SaveAll(list);
                    System.Diagnostics.Debug.WriteLine("Respaldo en archivo actualizado");
                }
                catch (Exception exBackup)
                {
                    System.Diagnostics.Debug.WriteLine($"Error en respaldo (no critico): {exBackup.Message}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR CRITICO: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                throw;
            }
        }

        public void Update(Cita c)
        {
            try
            {
                _oracleRepo.Update(c);

                // Intentar actualizar respaldo
                try
                {
                    var list = GetAll();
                    SaveAll(list);
                }
                catch
                {
                    // Ignorar errores de respaldo
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar cita: " + ex.Message, ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                _oracleRepo.Delete(id);

                // Intentar actualizar respaldo
                try
                {
                    var list = GetAll();
                    SaveAll(list);
                }
                catch
                {
                    // Ignorar errores de respaldo
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar cita: " + ex.Message, ex);
            }
        }

        private void SaveAll(List<Cita> list)
        {
            try
            {
                var lines = list.Select(c =>
                    $"{c.IdCita}|{c.Fecha:O}|{c.Hora}|{c.Servicio?.IdServicio ?? 0}|{c.Cliente?.IdUsuario ?? 0}|{c.Empleado?.IdUsuario ?? 0}|{c.Estado}|{c.Observaciones}");
                File.WriteAllLines(_filePath, lines);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al guardar archivo de respaldo: {ex.Message}");
                // No lanzar excepcion
            }
        }
    }
}