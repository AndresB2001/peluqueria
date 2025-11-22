using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PeluqueriaPlus.Entities;  // ✅ Usuario de Entities
using PeluqueriaPlus.BLL;
using PeluqueriaPlus.DAL;

namespace PeluqueriaPlus.UI.WinForms
{
    public class UsuarioListForm : Form
    {
        private UsuarioBLL usuarioBLL;
        private ListView listView;
        private Button btnNuevo, btnEditar, btnEliminar, btnActivarDesactivar, btnActualizar;
        private Button btnFiltrarTodos, btnFiltrarUsuarios, btnFiltrarEmpleados, btnFiltrarAdmins;
        private Label lblTitulo, lblFiltro;
        private string filtroActual = "Todos";

        public UsuarioListForm()
        {
            // Inicializar BLL
            var connectionString = ConexionOracle.ObtenerCadenaConexion();
            var repositorio = new OracleUsuarioRepository(connectionString);
            usuarioBLL = new UsuarioBLL(repositorio);

            InicializarComponentes();
            CargarUsuarios();
        }

        private void InicializarComponentes()
        {
            this.Text = "Gestión de Usuarios";
            this.BackColor = Color.FromArgb(240, 240, 250);
            this.Width = 1050;
            this.Height = 650;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Título
            lblTitulo = new Label
            {
                Text = "GESTIÓN DE USUARIOS",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(75, 0, 130),
                Location = new Point(20, 20),
                AutoSize = true
            };

            // Filtros
            lblFiltro = new Label
            {
                Text = "Filtrar por Rol:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, 60),
                Size = new Size(110, 25)
            };

            btnFiltrarTodos = new Button
            {
                Text = "Todos",
                Left = 140,
                Top = 58,
                Width = 100,
                Height = 30,
                BackColor = Color.FromArgb(100, 40, 180),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnFiltrarTodos.FlatAppearance.BorderSize = 0;
            btnFiltrarTodos.Click += (s, e) => { filtroActual = "Todos"; CargarUsuarios(); };

            btnFiltrarUsuarios = new Button
            {
                Text = "Usuarios",
                Left = 250,
                Top = 58,
                Width = 100,
                Height = 30,
                BackColor = Color.FromArgb(100, 40, 180),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnFiltrarUsuarios.FlatAppearance.BorderSize = 0;
            btnFiltrarUsuarios.Click += (s, e) => { filtroActual = "Usuario"; CargarUsuarios(); };

            btnFiltrarEmpleados = new Button
            {
                Text = "Empleados",
                Left = 360,
                Top = 58,
                Width = 100,
                Height = 30,
                BackColor = Color.FromArgb(100, 40, 180),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnFiltrarEmpleados.FlatAppearance.BorderSize = 0;
            btnFiltrarEmpleados.Click += (s, e) => { filtroActual = "Empleado"; CargarUsuarios(); };

            btnFiltrarAdmins = new Button
            {
                Text = "Administradores",
                Left = 470,
                Top = 58,
                Width = 140,
                Height = 30,
                BackColor = Color.FromArgb(100, 40, 180),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnFiltrarAdmins.FlatAppearance.BorderSize = 0;
            btnFiltrarAdmins.Click += (s, e) => { filtroActual = "Administrador"; CargarUsuarios(); };

            // Botón Actualizar
            btnActualizar = new Button
            {
                Text = "🔄 Actualizar",
                Left = 880,
                Top = 58,
                Width = 120,
                Height = 30,
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.Click += (s, e) => CargarUsuarios();

            // ListView
            listView = new ListView
            {
                Left = 20,
                Top = 100,
                Width = 1000,
                Height = 420,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9)
            };

            listView.Columns.Add("ID", 50);
            listView.Columns.Add("Usuario", 120);
            listView.Columns.Add("Nombre Completo", 180);
            listView.Columns.Add("Correo", 200);
            listView.Columns.Add("Teléfono", 110);
            listView.Columns.Add("Rol", 110);
            listView.Columns.Add("Estado", 80);
            listView.Columns.Add("Fecha Registro", 120);

            // Botones de acción
            btnNuevo = new Button
            {
                Text = "➕ Nuevo Usuario",
                Left = 20,
                Top = 540,
                Width = 150,
                Height = 40,
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click += BtnNuevo_Click;

            btnEditar = new Button
            {
                Text = "✏️ Editar",
                Left = 180,
                Top = 540,
                Width = 120,
                Height = 40,
                BackColor = Color.FromArgb(255, 193, 7),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Click += BtnEditar_Click;

            btnActivarDesactivar = new Button
            {
                Text = "🔄 Activar/Desactivar",
                Left = 310,
                Top = 540,
                Width = 180,
                Height = 40,
                BackColor = Color.FromArgb(100, 40, 180),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnActivarDesactivar.FlatAppearance.BorderSize = 0;
            btnActivarDesactivar.Click += BtnActivarDesactivar_Click;

            btnEliminar = new Button
            {
                Text = "🗑️ Eliminar",
                Left = 500,
                Top = 540,
                Width = 130,
                Height = 40,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click += BtnEliminar_Click;

            // Doble clic para editar
            listView.DoubleClick += (s, e) => BtnEditar_Click(s, e);

            // Agregar controles
            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblFiltro);
            this.Controls.Add(btnFiltrarTodos);
            this.Controls.Add(btnFiltrarUsuarios);
            this.Controls.Add(btnFiltrarEmpleados);
            this.Controls.Add(btnFiltrarAdmins);
            this.Controls.Add(btnActualizar);
            this.Controls.Add(listView);
            this.Controls.Add(btnNuevo);
            this.Controls.Add(btnEditar);
            this.Controls.Add(btnActivarDesactivar);
            this.Controls.Add(btnEliminar);
        }

        private void CargarUsuarios()
        {
            try
            {
                listView.Items.Clear();
                var usuarios = usuarioBLL.ObtenerTodosLosUsuarios();

                // Aplicar filtro por rol
                if (filtroActual != "Todos")
                {
                    usuarios = usuarios.Where(u => u.Rol == filtroActual).ToList();
                }

                foreach (var usuario in usuarios)
                {
                    var item = new ListViewItem(usuario.IdUsuario.ToString());
                    item.SubItems.Add(usuario.NombreUsuario);
                    item.SubItems.Add(usuario.NombreCompleto);
                    item.SubItems.Add(usuario.Correo);
                    item.SubItems.Add(usuario.Telefono ?? "N/A");
                    item.SubItems.Add(usuario.Rol);
                    item.SubItems.Add(usuario.Estado ? "Activo" : "Inactivo");
                    item.SubItems.Add(usuario.FechaRegistro.ToString("dd/MM/yyyy"));

                    // Color según rol
                    if (usuario.Rol == "Administrador")
                    {
                        item.BackColor = Color.FromArgb(255, 240, 240); // Rojo claro
                    }
                    else if (usuario.Rol == "Empleado")
                    {
                        item.BackColor = Color.FromArgb(240, 230, 255); // Morado claro
                    }
                    else
                    {
                        item.BackColor = Color.FromArgb(230, 240, 255); // Azul claro
                    }

                    // Si está inactivo, gris
                    if (!usuario.Estado)
                    {
                        item.ForeColor = Color.Gray;
                    }

                    // Si está bloqueado, rojo
                    if (usuario.Bloqueado)
                    {
                        item.ForeColor = Color.Red;
                        item.Font = new Font(item.Font, FontStyle.Strikeout);
                    }

                    item.Tag = usuario;
                    listView.Items.Add(item);
                }

                // Actualizar título con conteo
                int totalUsuarios = usuarios.Count;
                int totalActivos = usuarios.Count(u => u.Estado);
                int totalInactivos = totalUsuarios - totalActivos;

                lblTitulo.Text = $"GESTIÓN DE USUARIOS - Total: {totalUsuarios} | Activos: {totalActivos} | Inactivos: {totalInactivos}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar usuarios: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            var form = new UsuarioEditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                CargarUsuarios();
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (listView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Seleccione un usuario para editar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var usuario = (Usuario)listView.SelectedItems[0].Tag;
            var form = new UsuarioEditForm(usuario);
            if (form.ShowDialog() == DialogResult.OK)
            {
                CargarUsuarios();
            }
        }

        private void BtnActivarDesactivar_Click(object sender, EventArgs e)
        {
            if (listView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Seleccione un usuario", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var usuario = (Usuario)listView.SelectedItems[0].Tag;

            try
            {
                bool nuevoEstado = !usuario.Estado;
                var resultado = usuarioBLL.CambiarEstadoUsuario(usuario.IdUsuario, nuevoEstado);

                if (resultado.exito)
                {
                    CargarUsuarios();
                    string mensaje = nuevoEstado ? "Usuario activado correctamente" : "Usuario desactivado correctamente";
                    MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(resultado.mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (listView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Seleccione un usuario para eliminar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var usuario = (Usuario)listView.SelectedItems[0].Tag;

            var result = MessageBox.Show(
                $"¿Está seguro de eliminar al usuario '{usuario.NombreCompleto}'?\n\n" +
                $"Usuario: {usuario.NombreUsuario}\n" +
                $"Rol: {usuario.Rol}\n\n" +
                $"Esta acción desactivará el usuario (no se eliminará de la base de datos).",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    var resultado = usuarioBLL.EliminarUsuario(usuario.IdUsuario);

                    if (resultado.exito)
                    {
                        CargarUsuarios();
                        MessageBox.Show("Usuario eliminado (desactivado) correctamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(resultado.mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar usuario: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}