using PeluqueriaPlus.DAL;

namespace PeluqueriaPlus.UI.WinForms
{
    public static class RepositoryConfig
    {
        // Cambiar a true para usar Oracle, false para usar archivos TXT
        public static bool UsarOracle { get; set; } = true;

        private static string DataPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

        public static IClienteRepository ObtenerClienteRepository()
        {
            if (UsarOracle)
                return new OracleClienteRepository();
            else
                return new TxtClienteRepository(Path.Combine(DataPath, "Clientes.txt"));
        }

        public static IServicioRepository ObtenerServicioRepository()
        {
            if (UsarOracle)
                return new OracleServicioRepository();
            else
                return new TxtServicioRepository(Path.Combine(DataPath, "Servicios.txt"));
        }

        public static ICitaRepository ObtenerCitaRepository()
        {
            if (UsarOracle)
                return new OracleCitaRepository();
            else
                return new TxtCitaRepository(Path.Combine(DataPath, "Citas.txt"));
        }
    }
}
