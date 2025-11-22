using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using PeluqueriaPlus.DAL;
using PeluqueriaPlus.Entities;

namespace PeluqueriaPlus.BLL
{
    public class Serviciobot
    {
        private readonly TelegramBotClient _botcliente;
        private readonly UsuarioBLL _usuarioBLL;
        private CancellationTokenSource _cancellationTokenSource;

        // Diccionario para mantener el estado de registro de cada usuario
        private readonly Dictionary<long, EstadoRegistro> _estadosRegistro;

        // Propiedad para saber si el bot está activo
        public bool BotActivo { get; private set; }

        // Enum para los pasos del registro
        private enum PasoRegistro
        {
            Ninguno,
            EsperandoNombre,
            EsperandoApellido,
            EsperandoCorreo,
            EsperandoTelefono,
            EsperandoNombreUsuario,
            EsperandoPassword
        }

        // Clase interna para mantener el estado de registro
        private class EstadoRegistro
        {
            public PasoRegistro PasoActual { get; set; } = PasoRegistro.Ninguno;
            public Usuario UsuarioTemporal { get; set; } = new Usuario();
        }

        /// <summary>
        /// Constructor del bot de Telegram
        /// </summary>
        /// <param name="tokenBot">Token del bot de Telegram</param>
        /// <param name="cadenaConexion">Cadena de conexión a Oracle (opcional, usa la del Singleton si no se proporciona)</param>
        public Serviciobot(string tokenBot, string cadenaConexion = null)
        {
            if (string.IsNullOrWhiteSpace(tokenBot))
                throw new ArgumentException("El token del bot es requerido", nameof(tokenBot));

            _botcliente = new TelegramBotClient(tokenBot);

            // Si no se proporciona cadena de conexión, usar la del singleton
            if (string.IsNullOrWhiteSpace(cadenaConexion))
            {
                cadenaConexion = ConexionOracle.ObtenerCadenaConexion();
            }

            // Inicializar el repositorio y BLL
            var repositorio = new OracleUsuarioRepository(cadenaConexion);
            _usuarioBLL = new UsuarioBLL(repositorio);

            _estadosRegistro = new Dictionary<long, EstadoRegistro>();
            BotActivo = false;
        }

        /// <summary>
        /// Inicia el bot en segundo plano
        /// </summary>
        public void Start()
        {
            if (BotActivo)
            {
                Console.WriteLine("⚠️ El bot ya está activo");
                return;
            }

            _cancellationTokenSource = new CancellationTokenSource();

            _botcliente.StartReceiving(
                HandleUpdateAsync,
                HandleErrorAsync,
                cancellationToken: _cancellationTokenSource.Token
            );

            BotActivo = true;
            Console.WriteLine("🤖 Bot iniciado y escuchando mensajes...");
        }

        /// <summary>
        /// Detiene el bot
        /// </summary>
        public void Stop()
        {
            if (!BotActivo)
            {
                Console.WriteLine("⚠️ El bot no está activo");
                return;
            }

            _cancellationTokenSource?.Cancel();
            BotActivo = false;
            Console.WriteLine("🛑 Bot detenido");
        }

        private async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            if (update.Type != UpdateType.Message || update.Message?.Text == null)
                return;

            long chatId = update.Message.Chat.Id;
            string mensaje = update.Message.Text.Trim();

            try
            {
                // Verificar si el usuario está en proceso de registro
                if (_estadosRegistro.ContainsKey(chatId) && _estadosRegistro[chatId].PasoActual != PasoRegistro.Ninguno)
                {
                    await ProcesarPasoRegistro(chatId, mensaje);
                }
                else
                {
                    // Procesar comandos normales
                    await ProcesarComando(chatId, mensaje);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error procesando mensaje: {ex.Message}");
                await SendMessage(chatId, "❌ Ocurrió un error. Por favor intenta nuevamente.");
            }
        }

        private Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
        {
            string errorMessage = exception is ApiRequestException apiRequestException
                ? $"Telegram API Error: [{apiRequestException.ErrorCode}] {apiRequestException.Message}"
                : exception.ToString();

            Console.WriteLine($"❌ Error del bot: {errorMessage}");
            return Task.CompletedTask;
        }

        private async Task ProcesarComando(long chatId, string mensaje)
        {
            string mensajeLower = mensaje.ToLower();

            switch (mensajeLower)
            {
                case "/start":
                    await MostrarMenuPrincipal(chatId);
                    break;

                case "registrar":
                case "/registrar":
                    await IniciarRegistro(chatId);
                    break;

                case "cancelar":
                case "/cancelar":
                    await CancelarRegistro(chatId);
                    break;

                case "iniciar sesión":
                case "/login":
                    await SendMessage(chatId, "🔐 Funcionalidad de inicio de sesión próximamente...");
                    break;

                default:
                    await SendMessage(chatId, "❓ No entiendo ese comando. Usa /start para ver las opciones.");
                    break;
            }
        }

        private async Task MostrarMenuPrincipal(long chatId)
        {
            var opciones = new List<KeyboardButton[]>
            {
                new KeyboardButton[] { new KeyboardButton("Registrar"), new KeyboardButton("Iniciar Sesión") }
            };

            var replyKeyboard = new ReplyKeyboardMarkup(opciones)
            {
                ResizeKeyboard = true,
                OneTimeKeyboard = false
            };

            string mensajeBienvenida = "🌟 <b>¡Bienvenido a BeautySalon!</b> 🌟\n\n" +
                                      "Soy tu asistente virtual. ¿Qué deseas hacer?\n\n" +
                                      "🆕 <b>Registrar</b> - Crear una nueva cuenta\n" +
                                      "🔐 <b>Iniciar Sesión</b> - Acceder a tu cuenta\n\n" +
                                      "Selecciona una opción del menú 👇";

            await _botcliente.SendMessage(
                chatId,
                mensajeBienvenida,
                parseMode: ParseMode.Html,
                replyMarkup: replyKeyboard
            );
        }

        private async Task IniciarRegistro(long chatId)
        {
            // Inicializar o reiniciar el estado de registro
            if (!_estadosRegistro.ContainsKey(chatId))
            {
                _estadosRegistro[chatId] = new EstadoRegistro();
            }
            else
            {
                _estadosRegistro[chatId].PasoActual = PasoRegistro.Ninguno;
                _estadosRegistro[chatId].UsuarioTemporal = new Usuario();
            }

            _estadosRegistro[chatId].PasoActual = PasoRegistro.EsperandoNombre;

            var cancelButton = new ReplyKeyboardMarkup(new[]
            {
                new KeyboardButton[] { new KeyboardButton("Cancelar") }
            })
            {
                ResizeKeyboard = true,
                OneTimeKeyboard = false
            };

            await _botcliente.SendMessage(
                chatId,
                "📝 <b>Registro de Usuario</b>\n\n" +
                "Vamos a crear tu cuenta paso a paso.\n" +
                "Puedes escribir 'Cancelar' en cualquier momento.\n\n" +
                "👤 Por favor, ingresa tu <b>nombre</b>:",
                parseMode: ParseMode.Html,
                replyMarkup: cancelButton
            );
        }

        private async Task ProcesarPasoRegistro(long chatId, string respuesta)
        {
            if (respuesta.ToLower() == "cancelar")
            {
                await CancelarRegistro(chatId);
                return;
            }

            var estado = _estadosRegistro[chatId];

            switch (estado.PasoActual)
            {
                case PasoRegistro.EsperandoNombre:
                    await ProcesarNombre(chatId, respuesta);
                    break;

                case PasoRegistro.EsperandoApellido:
                    await ProcesarApellido(chatId, respuesta);
                    break;

                case PasoRegistro.EsperandoCorreo:
                    await ProcesarCorreo(chatId, respuesta);
                    break;

                case PasoRegistro.EsperandoTelefono:
                    await ProcesarTelefono(chatId, respuesta);
                    break;

                case PasoRegistro.EsperandoNombreUsuario:
                    await ProcesarNombreUsuario(chatId, respuesta);
                    break;

                case PasoRegistro.EsperandoPassword:
                    await ProcesarPassword(chatId, respuesta);
                    break;
            }
        }

        private async Task ProcesarNombre(long chatId, string nombre)
        {
            nombre = nombre.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                await SendMessage(chatId, "❌ El nombre no puede estar vacío. Intenta nuevamente:");
                return;
            }

            if (nombre.Length < 2 || nombre.Length > 100)
            {
                await SendMessage(chatId, "❌ El nombre debe tener entre 2 y 100 caracteres. Intenta nuevamente:");
                return;
            }

            _estadosRegistro[chatId].UsuarioTemporal.Nombre = nombre;
            _estadosRegistro[chatId].PasoActual = PasoRegistro.EsperandoApellido;

            await SendMessage(chatId, $"✅ Nombre: {EscapeHtml(nombre)}\n\n👤 Ahora, ingresa tu <b>apellido</b>:");
        }

        private async Task ProcesarApellido(long chatId, string apellido)
        {
            apellido = apellido.Trim();

            if (string.IsNullOrWhiteSpace(apellido))
            {
                await SendMessage(chatId, "❌ El apellido no puede estar vacío. Intenta nuevamente:");
                return;
            }

            if (apellido.Length < 2 || apellido.Length > 100)
            {
                await SendMessage(chatId, "❌ El apellido debe tener entre 2 y 100 caracteres. Intenta nuevamente:");
                return;
            }

            _estadosRegistro[chatId].UsuarioTemporal.Apellido = apellido;
            _estadosRegistro[chatId].PasoActual = PasoRegistro.EsperandoCorreo;

            await SendMessage(chatId, $"✅ Apellido: {EscapeHtml(apellido)}\n\n📧 Ingresa tu <b>correo electrónico</b>:");
        }

        private async Task ProcesarCorreo(long chatId, string correo)
        {
            correo = correo.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(correo))
            {
                await SendMessage(chatId, "❌ El correo no puede estar vacío. Intenta nuevamente:");
                return;
            }

            if (!correo.Contains("@") || !correo.Contains("."))
            {
                await SendMessage(chatId, "❌ El formato del correo no es válido. Debe contener @ y un dominio. Intenta nuevamente:");
                return;
            }

            _estadosRegistro[chatId].UsuarioTemporal.Correo = correo;
            _estadosRegistro[chatId].PasoActual = PasoRegistro.EsperandoTelefono;

            var skipButton = new ReplyKeyboardMarkup(new[]
            {
                new KeyboardButton[] { new KeyboardButton("Omitir"), new KeyboardButton("Cancelar") }
            })
            {
                ResizeKeyboard = true,
                OneTimeKeyboard = false
            };

            await _botcliente.SendMessage(
                chatId,
                $"✅ Correo: {EscapeHtml(correo)}\n\n📱 Ingresa tu <b>teléfono</b> (o escribe 'Omitir' si no deseas agregarlo):",
                parseMode: ParseMode.Html,
                replyMarkup: skipButton
            );
        }

        private async Task ProcesarTelefono(long chatId, string telefono)
        {
            telefono = telefono.Trim();

            if (telefono.ToLower() == "omitir")
            {
                _estadosRegistro[chatId].UsuarioTemporal.Telefono = null;
            }
            else
            {
                if (telefono.Length < 7 || telefono.Length > 20)
                {
                    await SendMessage(chatId, "❌ El teléfono debe tener entre 7 y 20 caracteres. Intenta nuevamente (o escribe 'Omitir'):");
                    return;
                }
                _estadosRegistro[chatId].UsuarioTemporal.Telefono = telefono;
            }

            _estadosRegistro[chatId].PasoActual = PasoRegistro.EsperandoNombreUsuario;

            var cancelButton = new ReplyKeyboardMarkup(new[]
            {
                new KeyboardButton[] { new KeyboardButton("Cancelar") }
            })
            {
                ResizeKeyboard = true,
                OneTimeKeyboard = false
            };

            string mensajeTelefono = telefono.ToLower() == "omitir" ? "⏭️ Teléfono omitido" : $"✅ Teléfono: {EscapeHtml(telefono)}";

            await _botcliente.SendMessage   (
                chatId,
                $"{mensajeTelefono}\n\n🆔 Ingresa tu <b>nombre de usuario</b> (mínimo 4 caracteres):",
                parseMode: ParseMode.Html,
                replyMarkup: cancelButton
            );
        }

        private async Task ProcesarNombreUsuario(long chatId, string nombreUsuario)
        {
            nombreUsuario = nombreUsuario.Trim();

            if (string.IsNullOrWhiteSpace(nombreUsuario))
            {
                await SendMessage(chatId, "❌ El nombre de usuario no puede estar vacío. Intenta nuevamente:");
                return;
            }

            if (nombreUsuario.Length < 4 || nombreUsuario.Length > 50)
            {
                await SendMessage(chatId, "❌ El nombre de usuario debe tener entre 4 y 50 caracteres. Intenta nuevamente:");
                return;
            }

            _estadosRegistro[chatId].UsuarioTemporal.NombreUsuario = nombreUsuario;
            _estadosRegistro[chatId].PasoActual = PasoRegistro.EsperandoPassword;

            await SendMessage(chatId, $"✅ Nombre de usuario: {EscapeHtml(nombreUsuario)}\n\n🔒 Finalmente, ingresa tu <b>contraseña</b> (mínimo 6 caracteres):");
        }

        private async Task ProcesarPassword(long chatId, string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                await SendMessage(chatId, "❌ La contraseña no puede estar vacía. Intenta nuevamente:");
                return;
            }

            if (password.Length < 6)
            {
                await SendMessage(chatId, "❌ La contraseña debe tener al menos 6 caracteres. Intenta nuevamente:");
                return;
            }

            _estadosRegistro[chatId].UsuarioTemporal.Password = password;
            _estadosRegistro[chatId].UsuarioTemporal.Rol = "Cliente"; // ✅ CORREGIDO: Cliente en lugar de Usuario

            // Guardar en la base de datos
            await GuardarUsuario(chatId);
        }

        private async Task GuardarUsuario(long chatId)
        {
            var estado = _estadosRegistro[chatId];
            var usuario = estado.UsuarioTemporal;

            // Mostrar mensaje de procesamiento
            await _botcliente.SendMessage(chatId, "⏳ Guardando tu información...");

            try
            {
                // Registrar usuario usando BLL
                var (exito, mensaje, idUsuario) = _usuarioBLL.RegistrarUsuario(usuario);

                if (exito)
                {
                    // ✅ Usuario creado correctamente - USAR HTML EN LUGAR DE MARKDOWN
                    string mensajeExito = "✅ <b>¡Usuario creado correctamente!</b>\n\n" +
                                         $"📋 <b>Resumen de tu cuenta:</b>\n" +
                                         $"👤 Nombre: {EscapeHtml(usuario.Nombre)} {EscapeHtml(usuario.Apellido)}\n" +
                                         $"📧 Correo: {EscapeHtml(usuario.Correo)}\n" +
                                         $"📱 Teléfono: {EscapeHtml(usuario.Telefono ?? "No proporcionado")}\n" +
                                         $"🆔 Usuario: {EscapeHtml(usuario.NombreUsuario)}\n" +
                                         $"🎭 Rol: {EscapeHtml(usuario.Rol)}\n" +
                                         $"🔢 ID: {idUsuario}\n\n" +
                                         "Ahora puedes iniciar sesión con tu usuario y contraseña. 🎉";

                    // Limpiar estado de registro
                    _estadosRegistro[chatId].PasoActual = PasoRegistro.Ninguno;

                    await _botcliente.SendMessage(
                        chatId,
                        mensajeExito,
                        parseMode: ParseMode.Html  // ✅ HTML es más robusto que Markdown
                    );

                    // Mostrar menú principal nuevamente
                    await Task.Delay(1000); // Pequeña pausa para mejor UX
                    await MostrarMenuPrincipal(chatId);
                }
                else
                {
                    // ❌ Error al registrar
                    string mensajeError = $"❌ <b>Error al registrar usuario:</b>\n\n{EscapeHtml(mensaje)}\n\nIntenta nuevamente con /registrar";

                    await _botcliente.SendMessage(
                        chatId,
                        mensajeError,
                        parseMode: ParseMode.Html
                    );

                    // Limpiar estado
                    _estadosRegistro[chatId].PasoActual = PasoRegistro.Ninguno;

                    await Task.Delay(1000);
                    await MostrarMenuPrincipal(chatId);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al guardar usuario: {ex.Message}");
                string mensajeError = $"❌ <b>Error del sistema:</b>\n\n{EscapeHtml(ex.Message)}\n\nPor favor contacta al administrador.";

                await _botcliente.SendMessage(
                    chatId,
                    mensajeError,
                    parseMode: ParseMode.Html
                );

                // Limpiar estado
                _estadosRegistro[chatId].PasoActual = PasoRegistro.Ninguno;
            }
        }

        private async Task CancelarRegistro(long chatId)
        {
            if (_estadosRegistro.ContainsKey(chatId))
            {
                _estadosRegistro[chatId].PasoActual = PasoRegistro.Ninguno;
                _estadosRegistro[chatId].UsuarioTemporal = new Usuario();
            }

            await SendMessage(chatId, "❌ Registro cancelado.\n\nPuedes iniciar un nuevo registro cuando quieras.");
            await Task.Delay(1000);
            await MostrarMenuPrincipal(chatId);
        }

        private async Task SendMessage(long chatId, string mensaje, ReplyKeyboardMarkup replyKeyboard = null)
        {
            await _botcliente.SendMessage(
                chatId,
                mensaje,
                parseMode: ParseMode.Html,
                replyMarkup: replyKeyboard
            );
        }

        /// <summary>
        /// Escapa caracteres especiales para HTML en Telegram
        /// </summary>
        private string EscapeHtml(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            return text
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;");
        }
    }
}