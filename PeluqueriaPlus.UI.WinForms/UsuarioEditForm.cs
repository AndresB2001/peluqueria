using System;
using System.Drawing;
using System.Windows.Forms;
using PeluqueriaPlus.Entities;  
using PeluqueriaPlus.BLL;
using PeluqueriaPlus.DAL;

namespace PeluqueriaPlus.UI.WinForms
{
    public class UsuarioEditForm : Form
    {
        public Usuario Usuario { get; private set; }
        private UsuarioBLL usuarioBLL;
        
        private TextBox txtNombreUsuario, txtPassword, txtConfirmarPassword;
        private TextBox txtNombre, txtApellido, txtCorreo, txtTelefono;
        private ComboBox cmbRol;
        private CheckBox chkActivo;
        private Button btnGuardar, btnCancelar;
        private Label lblTitulo;
        private bool esNuevo;

        public UsuarioEditForm(Usuario existing = null)
        {
            Usuario = existing ?? new Usuario();
            esNuevo = existing == null;
            
            // Inicializar BLL
            var connectionString = ConexionOracle.ObtenerCadenaConexion();
            var repositorio = new OracleUsuarioRepository(connectionString);
            usuarioBLL = new UsuarioBLL(repositorio);
            
            InicializarComponentes();
            CargarDatos();
        }

        private void InicializarComponentes()
        {
            // Configuración del formulario
            this.Text = esNuevo ? "Nuevo Usuario" : "Editar Usuario";
            this.Width = 550;
            this.Height = 650;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            int yPos = 20;
            int labelWidth = 150;
            int textBoxWidth = 320;
            int leftMargin = 30;

            // Título
            lblTitulo = new Label
            {
                Text = esNuevo ? "REGISTRAR NUEVO USUARIO" : "EDITAR USUARIO",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(75, 0, 130),
                Location = new Point(leftMargin, yPos),
                Size = new Size(450, 30)
            };
            this.Controls.Add(lblTitulo);
            yPos += 50;

            // Rol
            var lblRol = new Label
            {
                Text = "Rol:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(leftMargin, yPos),
                Size = new Size(labelWidth, 20)
            };
            cmbRol = new ComboBox
            {
                Location = new Point(leftMargin + 170, yPos),
                Size = new Size(textBoxWidth, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };
            cmbRol.Items.AddRange(new object[] { "Usuario", "Empleado", "Administrador" });
            cmbRol.SelectedIndex = 0;
            this.Controls.Add(lblRol);
            this.Controls.Add(cmbRol);
            yPos += 35;

            // Nombre de Usuario
            var lblNombreUsuario = new Label
            {
                Text = "Nombre de Usuario:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(leftMargin, yPos),
                Size = new Size(labelWidth, 20)
            };
            txtNombreUsuario = new TextBox
            {
                Location = new Point(leftMargin + 170, yPos),
                Size = new Size(textBoxWidth, 25),
                Font = new Font("Segoe UI", 9)
            };
            this.Controls.Add(lblNombreUsuario);
            this.Controls.Add(txtNombreUsuario);
            yPos += 35;

            // Contraseña
            var lblPassword = new Label
            {
                Text = "Contraseña:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(leftMargin, yPos),
                Size = new Size(labelWidth, 20)
            };
            txtPassword = new TextBox
            {
                Location = new Point(leftMargin + 170, yPos),
                Size = new Size(textBoxWidth, 25),
                PasswordChar = '●',
                Font = new Font("Segoe UI", 9)
            };
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            yPos += 35;

            // Confirmar Contraseña
            var lblConfirmarPassword = new Label
            {
                Text = "Confirmar Contraseña:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(leftMargin, yPos),
                Size = new Size(labelWidth, 20)
            };
            txtConfirmarPassword = new TextBox
            {
                Location = new Point(leftMargin + 170, yPos),
                Size = new Size(textBoxWidth, 25),
                PasswordChar = '●',
                Font = new Font("Segoe UI", 9)
            };
            this.Controls.Add(lblConfirmarPassword);
            this.Controls.Add(txtConfirmarPassword);
            yPos += 35;

            // Nombre
            var lblNombre = new Label
            {
                Text = "Nombre:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(leftMargin, yPos),
                Size = new Size(labelWidth, 20)
            };
            txtNombre = new TextBox
            {
                Location = new Point(leftMargin + 170, yPos),
                Size = new Size(textBoxWidth, 25),
                Font = new Font("Segoe UI", 9)
            };
            this.Controls.Add(lblNombre);
            this.Controls.Add(txtNombre);
            yPos += 35;

            // Apellido
            var lblApellido = new Label
            {
                Text = "Apellido:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(leftMargin, yPos),
                Size = new Size(labelWidth, 20)
            };
            txtApellido = new TextBox
            {
                Location = new Point(leftMargin + 170, yPos),
                Size = new Size(textBoxWidth, 25),
                Font = new Font("Segoe UI", 9)
            };
            this.Controls.Add(lblApellido);
            this.Controls.Add(txtApellido);
            yPos += 35;

            // Correo
            var lblCorreo = new Label
            {
                Text = "Correo Electrónico:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(leftMargin, yPos),
                Size = new Size(labelWidth, 20)
            };
            txtCorreo = new TextBox
            {
                Location = new Point(leftMargin + 170, yPos),
                Size = new Size(textBoxWidth, 25),
                Font = new Font("Segoe UI", 9)
            };
            this.Controls.Add(lblCorreo);
            this.Controls.Add(txtCorreo);
            yPos += 35;

            // Teléfono
            var lblTelefono = new Label
            {
                Text = "Teléfono:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(leftMargin, yPos),
                Size = new Size(labelWidth, 20)
            };
            txtTelefono = new TextBox
            {
                Location = new Point(leftMargin + 170, yPos),
                Size = new Size(textBoxWidth, 25),
                Font = new Font("Segoe UI", 9)
            };
            this.Controls.Add(lblTelefono);
            this.Controls.Add(txtTelefono);
            yPos += 35;

            // Activo
            chkActivo = new CheckBox
            {
                Text = "Usuario Activo",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(leftMargin + 170, yPos),
                Size = new Size(150, 25),
                Checked = true
            };
            this.Controls.Add(chkActivo);
            yPos += 45;

            // Botones
            btnGuardar = new Button
            {
                Text = "Guardar",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(leftMargin + 170, yPos),
                Size = new Size(130, 40),
                BackColor = Color.FromArgb(100, 40, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(leftMargin + 310, yPos),
                Size = new Size(130, 40),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.Add(btnGuardar);
            this.Controls.Add(btnCancelar);
        }

        private void CargarDatos()
        {
            if (!esNuevo)
            {
                cmbRol.SelectedItem = Usuario.Rol;
                txtNombreUsuario.Text = Usuario.NombreUsuario;
                txtPassword.Text = Usuario.Password;
                txtConfirmarPassword.Text = Usuario.Password;
                txtNombre.Text = Usuario.Nombre;
                txtApellido.Text = Usuario.Apellido;
                txtCorreo.Text = Usuario.Correo;
                txtTelefono.Text = Usuario.Telefono;
                chkActivo.Checked = Usuario.Estado;
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text))
            {
                MessageBox.Show("Debe ingresar un nombre de usuario", "Campo requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreUsuario.Focus();
                return;
            }

            if (esNuevo && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Debe ingresar una contraseña", "Campo requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtPassword.Text) && txtPassword.Text != txtConfirmarPassword.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtConfirmarPassword.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar el nombre", "Campo requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("Debe ingresar el apellido", "Campo requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtApellido.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCorreo.Text) || !txtCorreo.Text.Contains("@"))
            {
                MessageBox.Show("Debe ingresar un correo electrónico válido", "Campo requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCorreo.Focus();
                return;
            }

            try
            {
                // Asignar valores
                Usuario.Rol = cmbRol.SelectedItem.ToString();
                Usuario.NombreUsuario = txtNombreUsuario.Text.Trim();
                Usuario.Nombre = txtNombre.Text.Trim();
                Usuario.Apellido = txtApellido.Text.Trim();
                Usuario.Correo = txtCorreo.Text.Trim();
                Usuario.Telefono = txtTelefono.Text.Trim();
                Usuario.Estado = chkActivo.Checked;

                if (esNuevo)
                {
                    // Nuevo usuario
                    Usuario.Password = txtPassword.Text;
                    var resultado = usuarioBLL.RegistrarUsuario(Usuario);
                    
                    if (resultado.exito)
                    {
                        Usuario.IdUsuario = resultado.idUsuario;
                        MessageBox.Show("Usuario registrado exitosamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(resultado.mensaje, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // Actualizar usuario existente
                    var resultado = usuarioBLL.ActualizarUsuario(Usuario);
                    
                    if (resultado.exito)
                    {
                        // Si cambió la contraseña
                        if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                        {
                            var resultadoPassword = usuarioBLL.CambiarPassword(
                                Usuario.IdUsuario, 
                                Usuario.Password, 
                                txtPassword.Text, 
                                txtConfirmarPassword.Text
                            );
                            
                            if (!resultadoPassword.exito)
                            {
                                MessageBox.Show("Usuario actualizado pero no se pudo cambiar la contraseña: " + 
                                    resultadoPassword.mensaje, "Advertencia",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                        
                        MessageBox.Show("Usuario actualizado exitosamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(resultado.mensaje, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar usuario: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
