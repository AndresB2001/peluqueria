using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PeluqueriaPlus.DAL;
using PeluqueriaPlus.Entities;

namespace PeluqueriaPlus.UI.WinForms
{
    using UsuarioBLL = PeluqueriaPlus.BLL.UsuarioBLL;

    public class RegistroForm : Form
    {
        private UsuarioBLL usuarioBLL;
        public Usuario UsuarioCreado { get; private set; }

        // Controles (mismos nombres que el original)
        private Panel panelPrincipal;
        private Label lblTitulo;
        private Label lblSubtitulo;

        private Label lblNombre;
        private TextBox txtNombre;

        private Label lblApellido;
        private TextBox txtApellido;

        private Label lblCorreo;
        private TextBox txtCorreo;

        private Label lblTelefono;
        private TextBox txtTelefono;

        private Label lblUsuario;
        private TextBox txtUsuario;

        private Label lblPassword;
        private TextBox txtPassword;

        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;

        private Label lblRol;
        private ComboBox cmbRol;

        private CheckBox chkTerminos;
        private Button btnRegistrar;
        private Button btnCancelar;

        private PictureBox picLogo;

        public RegistroForm()
        {
            // Inicializar BLL (sin cambios)
            var connectionString = ConexionOracle.ObtenerCadenaConexion();
            var repositorio = new OracleUsuarioRepository(connectionString);
            usuarioBLL = new UsuarioBLL(repositorio);

            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Configuración del formulario
            this.Text = "PeluqueriaPlus - Registro de Usuario";
            this.Size = new Size(550, 850);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.Black;

            // Panel de fondo negro
            Panel panelFondo = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Black
            };

            // Panel principal con gradiente púrpura
            panelPrincipal = new Panel
            {
                Location = new Point(75, 40),
                Size = new Size(400, 770),
                BackColor = Color.FromArgb(60, 50, 120),
                AutoScroll = true
            };
            panelPrincipal.Paint += PanelPrincipal_Paint;

            // Logo circular
            picLogo = new PictureBox
            {
                Size = new Size(80, 80),
                Location = new Point(160, 20),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            picLogo.Paint += PicLogo_Paint;

            // Título
            lblTitulo = new Label
            {
                Text = "Crear Cuenta",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(80, 115),
                Size = new Size(240, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Subtítulo
            lblSubtitulo = new Label
            {
                Text = "Únete al sistema de gestión",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(200, 200, 220),
                Location = new Point(80, 155),
                Size = new Size(240, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            int yPos = 200;
            int spacing = 75;

            // Nombre
            lblNombre = CrearLabel("Nombre Completo *", yPos);
            txtNombre = CrearTextBox(yPos + 22);
            var panelNombre = CrearPanelTexto(txtNombre, yPos + 22);
            yPos += spacing;

            // Apellido
            lblApellido = CrearLabel("Apellido *", yPos);
            txtApellido = CrearTextBox(yPos + 22);
            var panelApellido = CrearPanelTexto(txtApellido, yPos + 22);
            yPos += spacing;

            // Correo
            lblCorreo = CrearLabel("Correo Electrónico *", yPos);
            txtCorreo = CrearTextBox(yPos + 22);
            txtCorreo.KeyPress += TxtCorreo_KeyPress;
            var panelCorreo = CrearPanelTexto(txtCorreo, yPos + 22);
            yPos += spacing;

            // Teléfono
            lblTelefono = CrearLabel("Teléfono", yPos);
            txtTelefono = CrearTextBox(yPos + 22);
            txtTelefono.KeyPress += TxtTelefono_KeyPress;
            var panelTelefono = CrearPanelTexto(txtTelefono, yPos + 22);
            yPos += spacing;

            // Usuario
            lblUsuario = CrearLabel("Nombre de Usuario *", yPos);
            txtUsuario = CrearTextBox(yPos + 22);
            var panelUsuario = CrearPanelTexto(txtUsuario, yPos + 22);
            yPos += spacing;

            // Rol
            lblRol = CrearLabel("Tipo de Usuario", yPos);
            cmbRol = new ComboBox
            {
                Location = new Point(30, yPos + 22),
                Size = new Size(340, 40),
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White,
                ForeColor = Color.Black
            };
            cmbRol.Items.AddRange(new string[] { "Cliente", "Empleado", "Administrador" });
            cmbRol.SelectedIndex = 0;
            var panelRol = new Panel
            {
                Location = new Point(30, yPos + 22),
                Size = new Size(340, 40),
                BackColor = Color.White
            };
            cmbRol.Parent = panelRol;
            cmbRol.Dock = DockStyle.Fill;
            cmbRol.FlatStyle = FlatStyle.Flat;
            yPos += spacing;

            // Password
            lblPassword = CrearLabel("Contraseña * (mínimo 6 caracteres)", yPos);
            txtPassword = CrearTextBox(yPos + 22);
            txtPassword.PasswordChar = '●';
            var panelPassword = CrearPanelTexto(txtPassword, yPos + 22);
            yPos += spacing;

            // Confirm Password
            lblConfirmPassword = CrearLabel("Confirmar Contraseña *", yPos);
            txtConfirmPassword = CrearTextBox(yPos + 22);
            txtConfirmPassword.PasswordChar = '●';
            var panelConfirmPassword = CrearPanelTexto(txtConfirmPassword, yPos + 22);
            yPos += 60;

            // CheckBox términos (oculto visualmente pero funcional)
            chkTerminos = new CheckBox
            {
                Text = "",
                Location = new Point(30, yPos),
                Size = new Size(20, 20),
                Checked = true, // Auto-checked para simplificar UX
                Visible = false
            };

            // Botón Registrar
            btnRegistrar = new Button
            {
                Text = "Crear Cuenta",
                Location = new Point(30, yPos + 10),
                Size = new Size(340, 50),
                BackColor = Color.FromArgb(130, 110, 240),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.Paint += BtnRegistrar_Paint;
            btnRegistrar.Click += BtnRegistrar_Click;
            yPos += 70;

            // Link "¿Ya tienes cuenta?"
            btnCancelar = new Button
            {
                Text = "¿Ya tienes cuenta? Inicia sesión aquí",
                Location = new Point(70, yPos),
                Size = new Size(260, 30),
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(150, 130, 250),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnCancelar.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            // Agregar controles al panel
            panelPrincipal.Controls.Add(btnCancelar);
            panelPrincipal.Controls.Add(btnRegistrar);
            panelPrincipal.Controls.Add(chkTerminos);
            panelPrincipal.Controls.Add(panelConfirmPassword);
            panelPrincipal.Controls.Add(lblConfirmPassword);
            panelPrincipal.Controls.Add(panelPassword);
            panelPrincipal.Controls.Add(lblPassword);
            panelPrincipal.Controls.Add(panelRol);
            panelPrincipal.Controls.Add(lblRol);
            panelPrincipal.Controls.Add(panelUsuario);
            panelPrincipal.Controls.Add(lblUsuario);
            panelPrincipal.Controls.Add(panelTelefono);
            panelPrincipal.Controls.Add(lblTelefono);
            panelPrincipal.Controls.Add(panelCorreo);
            panelPrincipal.Controls.Add(lblCorreo);
            panelPrincipal.Controls.Add(panelApellido);
            panelPrincipal.Controls.Add(lblApellido);
            panelPrincipal.Controls.Add(panelNombre);
            panelPrincipal.Controls.Add(lblNombre);
            panelPrincipal.Controls.Add(lblSubtitulo);
            panelPrincipal.Controls.Add(lblTitulo);
            panelPrincipal.Controls.Add(picLogo);

            panelFondo.Controls.Add(panelPrincipal);
            this.Controls.Add(panelFondo);

            // Enfocar el campo nombre al cargar
            this.Load += (s, e) => txtNombre.Focus();

            // Hacer formulario arrastrable
            HacerFormularioArrastrable();
        }

        private void PanelPrincipal_Paint(object sender, PaintEventArgs e)
        {
            // Gradiente púrpura
            using (LinearGradientBrush brush = new LinearGradientBrush(
                panelPrincipal.ClientRectangle,
                Color.FromArgb(70, 55, 130),
                Color.FromArgb(50, 40, 100),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, panelPrincipal.ClientRectangle);
            }
        }

        private void PicLogo_Paint(object sender, PaintEventArgs e)
        {
            // Logo circular con gradiente
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (LinearGradientBrush brush = new LinearGradientBrush(
                picLogo.ClientRectangle,
                Color.FromArgb(130, 110, 240),
                Color.FromArgb(100, 80, 200),
                LinearGradientMode.ForwardDiagonal))
            {
                e.Graphics.FillEllipse(brush, 5, 5, 70, 70);
            }

            // Icono estrella
            using (Pen pen = new Pen(Color.White, 3))
            {
                e.Graphics.DrawLine(pen, 40, 20, 40, 60);
                e.Graphics.DrawLine(pen, 20, 40, 60, 40);
                e.Graphics.DrawLine(pen, 27, 27, 53, 53);
                e.Graphics.DrawLine(pen, 53, 27, 27, 53);
            }
        }

        private void BtnRegistrar_Paint(object sender, PaintEventArgs e)
        {
            // Gradiente para el botón
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (LinearGradientBrush brush = new LinearGradientBrush(
                btnRegistrar.ClientRectangle,
                Color.FromArgb(130, 110, 240),
                Color.FromArgb(100, 80, 210),
                LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(brush, btnRegistrar.ClientRectangle);
            }

            TextRenderer.DrawText(e.Graphics, btnRegistrar.Text, btnRegistrar.Font,
                btnRegistrar.ClientRectangle, btnRegistrar.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private Label CrearLabel(string texto, int y)
        {
            return new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(220, 220, 240),
                Location = new Point(30, y),
                AutoSize = true
            };
        }

        private TextBox CrearTextBox(int y)
        {
            return new TextBox
            {
                Location = new Point(30, y),
                Size = new Size(340, 40),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                ForeColor = Color.Black
            };
        }

        private Panel CrearPanelTexto(TextBox txt, int y)
        {
            Panel panel = new Panel
            {
                Location = new Point(30, y),
                Size = new Size(340, 40),
                BackColor = Color.White,
                Padding = new Padding(10, 10, 10, 10)
            };
            txt.Dock = DockStyle.Fill;
            txt.Parent = panel;
            return panel;
        }

        private void HacerFormularioArrastrable()
        {
            bool mouseDown = false;
            Point lastLocation = Point.Empty;

            panelPrincipal.MouseDown += (s, e) =>
            {
                mouseDown = true;
                lastLocation = e.Location;
            };

            panelPrincipal.MouseMove += (s, e) =>
            {
                if (mouseDown)
                {
                    this.Location = new Point(
                        (this.Location.X - lastLocation.X) + e.X,
                        (this.Location.Y - lastLocation.Y) + e.Y);
                    this.Update();
                }
            };

            panelPrincipal.MouseUp += (s, e) => { mouseDown = false; };
        }

        // ===== MÉTODOS FUNCIONALES (SIN CAMBIOS) =====

        private void TxtCorreo_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir letras, números, @ y .
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '@' && e.KeyChar != '.' &&
                e.KeyChar != (char)Keys.Back && e.KeyChar != '_' && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        private void TxtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo permitir números y teclas de control
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != '+' && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar campos vacíos
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("El nombre es requerido", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtApellido.Text))
                {
                    MessageBox.Show("El apellido es requerido", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtApellido.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCorreo.Text))
                {
                    MessageBox.Show("El correo electrónico es requerido", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCorreo.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                {
                    MessageBox.Show("El nombre de usuario es requerido", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsuario.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("La contraseña es requerida", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return;
                }

                if (txtPassword.Text != txtConfirmPassword.Text)
                {
                    MessageBox.Show("Las contraseñas no coinciden", "Error de Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfirmPassword.Focus();
                    return;
                }

                if (!chkTerminos.Checked)
                {
                    MessageBox.Show("Debe aceptar los términos y condiciones", "Términos y Condiciones",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Crear objeto usuario (de Entities)
                var usuario = new Usuario
                {
                    Nombre = txtNombre.Text.Trim(),
                    Apellido = txtApellido.Text.Trim(),
                    Correo = txtCorreo.Text.Trim().ToLower(),
                    Telefono = txtTelefono.Text.Trim(),
                    NombreUsuario = txtUsuario.Text.Trim().ToLower(),
                    Password = txtPassword.Text,
                    Rol = cmbRol.SelectedItem.ToString(),
                    Estado = true
                };

                // Deshabilitar botón mientras se procesa
                btnRegistrar.Enabled = false;
                btnRegistrar.Text = "Registrando...";
                Application.DoEvents();

                // Registrar usuario
                var resultado = usuarioBLL.RegistrarUsuario(usuario);

                btnRegistrar.Enabled = true;
                btnRegistrar.Text = "Crear Cuenta";

                if (resultado.exito)
                {
                    usuario.IdUsuario = resultado.idUsuario;
                    UsuarioCreado = usuario;

                    MessageBox.Show($"Usuario registrado exitosamente.\n\nID: {resultado.idUsuario}\n" +
                        $"Usuario: {usuario.NombreUsuario}\n\nYa puede iniciar sesión.",
                        "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(resultado.mensaje, "Error de Registro",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                btnRegistrar.Enabled = true;
                btnRegistrar.Text = "Crear Cuenta";

                MessageBox.Show($"Error al registrar usuario:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}