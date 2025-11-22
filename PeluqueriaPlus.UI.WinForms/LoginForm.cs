using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PeluqueriaPlus.DAL;
using PeluqueriaPlus.Entities;

namespace PeluqueriaPlus.UI.WinForms
{
    using UsuarioBLL = PeluqueriaPlus.BLL.UsuarioBLL;

    public class LoginForm : Form
    {
        private UsuarioBLL usuarioBLL;
        public Usuario UsuarioAutenticado { get; private set; }

        private Panel panelPrincipal;
        private Panel panelLateral;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkMostrarPassword;
        private Button btnLogin;
        private Button btnRegistrarse;
        private LinkLabel lnkOlvidoPassword;
        private PictureBox picLogo;
        private Label lblVersion;

        // Botón Cerrar estilo Mac
        private Button btnCerrar;

        public LoginForm()
        {
            var connectionString = ConexionOracle.ObtenerCadenaConexion();
            var repositorio = new OracleUsuarioRepository(connectionString);
            usuarioBLL = new UsuarioBLL(repositorio);

            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "PeluqueriaPlus - Iniciar Sesión";
            this.Size = new Size(720, 900);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.Black;

            panelLateral = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Black
            };

            // PANEL PRINCIPAL (TARJETA MORADA)
            panelPrincipal = new Panel
            {
                Size = new Size(430, 660),
                BackColor = Color.FromArgb(67, 36, 84)
            };
            panelPrincipal.Paint += PanelPrincipal_Paint;
            panelPrincipal.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 430, 660, 35, 35));

            panelPrincipal.Anchor = AnchorStyles.None;
            this.Resize += (s, e) =>
            {
                panelPrincipal.Left = (this.ClientSize.Width - panelPrincipal.Width) / 2;
                panelPrincipal.Top = (this.ClientSize.Height - panelPrincipal.Height) / 2;
            };

            // Cerrar estilo MAC (botón redondo rojo)
            btnCerrar = new Button
            {
                Size = new Size(20, 20),
                Location = new Point(15, 15),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 80, 80),
                ForeColor = Color.Transparent,
                Text = "",
                Cursor = Cursors.Hand
            };
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 20, 20, 20, 20));
            btnCerrar.Click += (s, e) => this.Close();
            panelLateral.Controls.Add(btnCerrar);

            // LOGO
            picLogo = new PictureBox
            {
                Size = new Size(100, 100),
                Location = new Point((panelPrincipal.Width / 2) - 50, 40),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            picLogo.Paint += PicLogo_Paint;

            lblTitulo = new Label
            {
                Text = "Iniciar Sesión",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(65, 160),
                Size = new Size(300, 38),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblSubtitulo = new Label
            {
                Text = "Accede a tu sistema de gestión",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(220, 220, 220),
                Location = new Point(65, 200),
                Size = new Size(300, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblUsuario = new Label
            {
                Text = "Correo Electrónico",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.White,
                Location = new Point(45, 240),
                AutoSize = true
            };

            txtUsuario = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.None
            };
            var panelUsuario = new Panel
            {
                Location = new Point(45, 265),
                Size = new Size(340, 45),
                BackColor = Color.White,
                Padding = new Padding(10, 8, 10, 8)
            };
            panelUsuario.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 340, 45, 10, 10));
            txtUsuario.Dock = DockStyle.Fill;
            panelUsuario.Controls.Add(txtUsuario);

            lblPassword = new Label
            {
                Text = "Contraseña",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.White,
                Location = new Point(45, 325),
                AutoSize = true
            };

            txtPassword = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                PasswordChar = '●',
                BorderStyle = BorderStyle.None
            };
            var panelPassword = new Panel
            {
                Location = new Point(45, 350),
                Size = new Size(340, 45),
                BackColor = Color.White,
                Padding = new Padding(10, 8, 10, 8)
            };
            panelPassword.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 340, 45, 10, 10));
            txtPassword.Dock = DockStyle.Fill;
            panelPassword.Controls.Add(txtPassword);

            btnLogin = new Button
            {
                Text = "Iniciar Sesión",
                Location = new Point(45, 420),
                Size = new Size(340, 50),
                BackColor = Color.FromArgb(67, 36, 84),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 340, 50, 15, 15));
            btnLogin.Paint += BtnLogin_Paint;
            btnLogin.Click += BtnLogin_Click;

            Label lblSeparador = new Label
            {
                Text = "O continúa con",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9),
                Location = new Point(160, 480),
                Size = new Size(120, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnRegistrarse = new Button
            {
                Text = "Iniciar con Google",
                Location = new Point(45, 515),
                Size = new Size(340, 45),
                BackColor = Color.FromArgb(50, 45, 90),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            btnRegistrarse.FlatAppearance.BorderSize = 3;
            btnRegistrarse.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 340, 45, 15, 15));
            btnRegistrarse.Click += BtnRegistrarse_Click;

            lnkOlvidoPassword = new LinkLabel
            {
                Text = "¿No tienes cuenta? Regístrate aquí",
                Location = new Point(115, 570),
                Size = new Size(200, 25),
                LinkColor = Color.FromArgb(127, 96, 144),
                ActiveLinkColor = Color.Magenta
            };
            lnkOlvidoPassword.Click += BtnRegistrarse_Click;

            lblVersion = new Label
            {
                Text = "v1.0.0 - 2025",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.White,
                Location = new Point((this.Width / 2) - 40, this.Height - 40),
                AutoSize = true
            };

            panelPrincipal.Controls.Add(lnkOlvidoPassword);
            panelPrincipal.Controls.Add(btnRegistrarse);
            panelPrincipal.Controls.Add(lblSeparador);
            panelPrincipal.Controls.Add(btnLogin);
            panelPrincipal.Controls.Add(panelPassword);
            panelPrincipal.Controls.Add(lblPassword);
            panelPrincipal.Controls.Add(panelUsuario);
            panelPrincipal.Controls.Add(lblUsuario);
            panelPrincipal.Controls.Add(lblSubtitulo);
            panelPrincipal.Controls.Add(lblTitulo);
            panelPrincipal.Controls.Add(picLogo);

            panelLateral.Controls.Add(panelPrincipal);
            panelLateral.Controls.Add(lblVersion);
            this.Controls.Add(panelLateral);

            this.AcceptButton = btnLogin;
            this.Load += (s, e) => txtUsuario.Focus();

            HacerFormularioArrastrable();
        }

        private void PanelPrincipal_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush brush = new LinearGradientBrush(
                panelPrincipal.ClientRectangle,
                Color.FromArgb(87, 56, 104),
                Color.FromArgb(47, 16, 64),
                LinearGradientMode.Vertical))
            using (GraphicsPath path = GetRoundedRectangle(panelPrincipal.ClientRectangle, 25))
                e.Graphics.FillPath(brush, path);
        }

        private void PicLogo_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush brush = new LinearGradientBrush(
                picLogo.ClientRectangle,
                Color.FromArgb(107, 76, 124),
                Color.FromArgb(67, 36, 84),
                LinearGradientMode.ForwardDiagonal))
                e.Graphics.FillEllipse(brush, 5, 5, 90, 90);

            using (Pen pen = new Pen(Color.White, 3))
            {
                e.Graphics.DrawLine(pen, 50, 25, 50, 75);
                e.Graphics.DrawLine(pen, 25, 50, 75, 50);
                e.Graphics.DrawLine(pen, 32, 32, 68, 68);
                e.Graphics.DrawLine(pen, 68, 32, 32, 68);
            }
        }

        private void BtnLogin_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush brush = new LinearGradientBrush(
                btnLogin.ClientRectangle,
                Color.FromArgb(107, 76, 124),
                Color.FromArgb(67, 36, 84),
                LinearGradientMode.Horizontal))
            using (GraphicsPath path = GetRoundedRectangle(btnLogin.ClientRectangle, 15))
                e.Graphics.FillPath(brush, path);

            TextRenderer.DrawText(e.Graphics, btnLogin.Text, btnLogin.Font,
                btnLogin.ClientRectangle, btnLogin.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            return path;
        }

        private void HacerFormularioArrastrable()
        {
            bool mouseDown = false;
            Point lastLocation = Point.Empty;

            panelPrincipal.MouseDown += (s, e) => { mouseDown = true; lastLocation = e.Location; };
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
            panelPrincipal.MouseUp += (s, e) => mouseDown = false;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                {
                    MessageBox.Show("Por favor ingrese su nombre de usuario", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsuario.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Por favor ingrese su contraseña", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return;
                }

                btnLogin.Enabled = false;
                btnLogin.Text = "Iniciando...";
                Application.DoEvents();

                var resultado = usuarioBLL.ValidarLogin(txtUsuario.Text.Trim(), txtPassword.Text);

                btnLogin.Enabled = true;
                btnLogin.Text = "Iniciar Sesión";

                if (resultado.exito)
                {
                    UsuarioAutenticado = resultado.usuario;
                    MessageBox.Show($"¡Bienvenido {resultado.usuario.NombreCompleto}!",
                        "Login Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(resultado.mensaje, "Error de Autenticación",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Iniciar Sesión";
                MessageBox.Show($"Error al intentar iniciar sesión:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRegistrarse_Click(object sender, EventArgs e)
        {
            using (var registroForm = new RegistroForm())
            {
                if (registroForm.ShowDialog() == DialogResult.OK)
                {
                    if (registroForm.UsuarioCreado != null)
                    {
                        txtUsuario.Text = registroForm.UsuarioCreado.NombreUsuario;
                        txtPassword.Focus();

                        MessageBox.Show("Usuario registrado exitosamente",
                            "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        [System.Runtime.InteropServices.DllImport("Gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);
    }
}
