using System;
using System.Windows.Forms;
using PeluqueriaPlus.BLL;
using PeluqueriaPlus.DAL;

namespace PeluqueriaPlus.UI.WinForms
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ✅ INICIAR EL BOT DE TELEGRAM AL INICIO
            IniciarBot();

            // Mostrar formulario de login primero
            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // ✅ Pasar el usuario al MainForm
                    Application.Run(new MainForm(loginForm.UsuarioAutenticado));
                }
                else
                {
                    // Si el usuario canceló el login, salir de la aplicación
                    Application.Exit();
                }
            }
        }

        /// <summary>
        /// Inicia el bot de Telegram en segundo plano
        /// </summary>
        private static void IniciarBot()
        {
            try
            {
                // Token de tu bot de Telegram
                string tokenBot = "8285899180:AAGaiiiTSFGWy7isnO1UAEAI3gtG35ElCqE";

                // Obtener la cadena de conexión de Oracle
                string cadenaConexion = ConexionOracle.ObtenerCadenaConexion();

                // Crear e iniciar el bot
                var bot = new Serviciobot(tokenBot, cadenaConexion);
                bot.Start();

                Console.WriteLine("✅ Bot de Telegram iniciado correctamente");
            }
            catch (Exception ex)
            {
                // Si el bot falla, mostrar mensaje pero continuar con la aplicación
                MessageBox.Show(
                    $"⚠️ No se pudo iniciar el bot de Telegram:\n\n{ex.Message}\n\nLa aplicación continuará funcionando normalmente.",
                    "Advertencia - Bot de Telegram",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
    }
}