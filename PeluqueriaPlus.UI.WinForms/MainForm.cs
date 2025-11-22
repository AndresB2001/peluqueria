using System;
using System.Drawing;
using System.Windows.Forms;
using PeluqueriaPlus.Entities;
using PeluqueriaPlus.BLL;
using PeluqueriaPlus.DAL;
using System.IO;

namespace PeluqueriaPlus.UI.WinForms
{
    public class MainForm : Form
    {
        // Usuario autenticado
        private Usuario usuarioActual;

        // Controles principales
        private Panel sidebarPanel;
        private Panel mainContentPanel;
        private PictureBox logoPictureBox;
        private Button btnGestionServicios;
        private Button btnGestionCitas;
        private Button btnUsuarios;
        private Button btnSalir;
        private Label lblUsuarioActual;

        // BLL para manejar datos
        private ServicioBLL servicioBLL;
        private string dataPath;

        // Colores modernos
        private readonly Color colorFondo = Color.FromArgb(17, 17, 27);
        private readonly Color colorSidebar = Color.FromArgb(20, 20, 32);
        private readonly Color colorPanel = Color.FromArgb(25, 25, 38);
        private readonly Color colorAccent = Color.FromArgb(124, 104, 238);
        private readonly Color colorTexto = Color.FromArgb(230, 230, 230);
        private readonly Color colorTextoSecundario = Color.FromArgb(150, 150, 160);

        public MainForm(Usuario usuario)
        {
            usuarioActual = usuario ?? throw new ArgumentNullException(nameof(usuario));

            // Inicializar BLL
            dataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Servicios.txt");
            servicioBLL = new ServicioBLL(new TxtServicioRepository(dataPath));

            InitializeComponent();
            ConfigurarPermisos();
        }

        private void InitializeComponent()
        {
            // Configuración del formulario principal
            this.Text = "AND Beauty Salon - Sistema de Gestión";
            this.Size = new Size(1400, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = colorFondo;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MinimumSize = new Size(1200, 700);

            // Panel lateral (Sidebar)
            sidebarPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 280,
                BackColor = colorSidebar,
                Padding = new Padding(0)
            };

            // Logo en la parte superior
            logoPictureBox = new PictureBox
            {
                Width = 280,
                Height = 120,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = colorSidebar,
                Dock = DockStyle.Top
            };

            // Crear logo moderno
            try
            {
                Bitmap logo = new Bitmap(280, 120);
                using (Graphics g = Graphics.FromImage(logo))
                {
                    g.Clear(colorSidebar);
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                    // Logo circular
                    using (SolidBrush brush = new SolidBrush(colorAccent))
                    {
                        g.FillEllipse(brush, 30, 30, 60, 60);
                    }

                    // Iniciales en el círculo
                    Font logoFont = new Font("Segoe UI", 22, FontStyle.Bold);
                    g.DrawString("SG", logoFont, Brushes.White, 42, 42);

                    // Texto del sistema
                    Font sisterFont = new Font("Segoe UI", 18, FontStyle.Bold);
                    g.DrawString("Sistema", sisterFont, new SolidBrush(colorTexto), 105, 35);

                    Font gestionFont = new Font("Segoe UI", 11, FontStyle.Regular);
                    g.DrawString("Gestión", gestionFont, new SolidBrush(colorTextoSecundario), 105, 65);
                }
                logoPictureBox.Image = logo;
            }
            catch { }

            // Botones del menú con diseño moderno
            btnGestionServicios = CreateMenuButton("📋 Gestión de Servicios", 130);
            btnGestionServicios.BackColor = colorAccent;
            btnGestionServicios.Click += BtnGestionServicios_Click;

            btnGestionCitas = CreateMenuButton("📅 Gestión de Citas", 190);
            btnGestionCitas.Click += BtnGestionCitas_Click;

            btnUsuarios = CreateMenuButton("🔐 Gestión de Usuarios", 250);
            btnUsuarios.Click += BtnUsuarios_Click;

            // Label de usuario actual (estilo moderno)
            lblUsuarioActual = new Label
            {
                Text = $"👤 {usuarioActual.NombreCompleto}\n🎭 {usuarioActual.Rol}",
                ForeColor = colorTexto,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Location = new Point(15, 320),
                Size = new Size(250, 45),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = colorPanel,
                Padding = new Padding(10, 5, 5, 5)
            };

            // Botón Salir (estilo moderno)
            btnSalir = new Button
            {
                Text = "⬅️ Cerrar Sesión",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(220, 53, 69),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(280, 55),
                Location = new Point(0, 0),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0),
                Dock = DockStyle.Bottom
            };
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.Click += BtnSalir_Click;

            // Panel de contenido principal
            mainContentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = colorFondo,
                Padding = new Padding(0)
            };

            // Agregar controles al sidebar
            sidebarPanel.Controls.Add(lblUsuarioActual);
            sidebarPanel.Controls.Add(btnUsuarios);
            sidebarPanel.Controls.Add(btnGestionCitas);
            sidebarPanel.Controls.Add(btnGestionServicios);
            sidebarPanel.Controls.Add(logoPictureBox);
            sidebarPanel.Controls.Add(btnSalir);

            // Agregar paneles al formulario
            this.Controls.Add(mainContentPanel);
            this.Controls.Add(sidebarPanel);

            // Cargar la pantalla de Gestión de Servicios por defecto
            BtnGestionServicios_Click(null, null);
        }

        private Button CreateMenuButton(string text, int topPosition)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = colorTexto,
                BackColor = colorPanel,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(250, 50),
                Location = new Point(15, topPosition),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 55);
            btn.FlatAppearance.MouseDownBackColor = colorAccent;

            return btn;
        }

        private void ConfigurarPermisos()
        {
            // Solo administradores pueden gestionar usuarios
            if (usuarioActual.Rol != "Administrador")
            {
                btnUsuarios.Enabled = false;
                btnUsuarios.BackColor = Color.FromArgb(60, 60, 75);
                btnUsuarios.Text = "🔐 Usuarios 🔒";
            }
        }

        private void ResetMenuButtons()
        {
            btnGestionServicios.BackColor = colorPanel;
            btnGestionCitas.BackColor = colorPanel;
            if (usuarioActual.Rol == "Administrador")
            {
                btnUsuarios.BackColor = colorPanel;
            }
        }

        private void BtnGestionServicios_Click(object sender, EventArgs e)
        {
            ResetMenuButtons();
            btnGestionServicios.BackColor = colorAccent;
            LoadServiciosForm();
        }

        private void BtnGestionCitas_Click(object sender, EventArgs e)
        {
            ResetMenuButtons();
            btnGestionCitas.BackColor = colorAccent;

            mainContentPanel.Controls.Clear();

            // Crear botón para abrir el formulario de citas
            Button btnAbrirCitas = new Button
            {
                Text = "Abrir Gestión de Citas",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = colorAccent,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(300, 50),
                Location = new Point((mainContentPanel.Width - 300) / 2, (mainContentPanel.Height - 50) / 2),
                Cursor = Cursors.Hand
            };
            btnAbrirCitas.FlatAppearance.BorderSize = 0;
            btnAbrirCitas.Click += (s, ev) =>
            {
                var form = new CitaEditForm();
                form.ShowDialog();
            };

            mainContentPanel.Controls.Add(btnAbrirCitas);
        }

        private void BtnUsuarios_Click(object sender, EventArgs e)
        {
            if (usuarioActual.Rol != "Administrador")
            {
                MessageBox.Show("No tiene permisos para acceder a esta sección.\n" +
                    "Solo administradores pueden gestionar usuarios.",
                    "Acceso Denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            ResetMenuButtons();
            btnUsuarios.BackColor = colorAccent;

            var form = new UsuarioListForm();
            form.ShowDialog();
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                $"¿Está seguro que desea cerrar sesión?\n\n" +
                $"Usuario: {usuarioActual.NombreCompleto}\n" +
                $"Rol: {usuarioActual.Rol}",
                "Confirmar Cierre de Sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        // ===== INTERFAZ COMPLETA DE GESTIÓN DE SERVICIOS =====
        private void LoadServiciosForm()
        {
            mainContentPanel.Controls.Clear();

            // Título principal (diseño moderno)
            Label titulo = new Label
            {
                Text = "Gestión de Servicios",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = colorTexto,
                AutoSize = true,
                Location = new Point(30, 20)
            };

            // Panel contenedor principal
            Panel containerPanel = new Panel
            {
                Location = new Point(20, 70),
                Size = new Size(mainContentPanel.Width - 40, mainContentPanel.Height - 90),
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            // ===== PANEL IZQUIERDO: LISTA DE SERVICIOS =====
            Panel listadoPanel = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(550, containerPanel.Height - 40),
                BackColor = colorPanel,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };

            Label tituloListado = new Label
            {
                Text = "Listado de Servicios",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = colorTexto,
                Location = new Point(15, 15),
                AutoSize = true
            };

            Button btnAgregarServicio = new Button
            {
                Text = "+ Agregar Nuevo",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = colorAccent,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(180, 38),
                Location = new Point(350, 10),
                Cursor = Cursors.Hand
            };
            btnAgregarServicio.FlatAppearance.BorderSize = 0;
            btnAgregarServicio.FlatAppearance.MouseOverBackColor = Color.FromArgb(140, 120, 250);

            // DataGridView con diseño moderno
            DataGridView dgvServicios = new DataGridView
            {
                Location = new Point(15, 60),
                Size = new Size(520, listadoPanel.Height - 80),
                BackgroundColor = Color.FromArgb(30, 30, 45),
                ForeColor = colorTexto,
                GridColor = Color.FromArgb(45, 45, 60),
                BorderStyle = BorderStyle.None,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(35, 35, 50),
                    ForeColor = colorTexto,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    SelectionBackColor = Color.FromArgb(35, 35, 50),
                    Padding = new Padding(8)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(30, 30, 45),
                    ForeColor = colorTexto,
                    SelectionBackColor = colorAccent,
                    SelectionForeColor = Color.White,
                    Font = new Font("Segoe UI", 10),
                    Padding = new Padding(8, 6, 8, 6)
                },
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                ColumnHeadersHeight = 45,
                RowTemplate = { Height = 40 },
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            // Configurar columnas
            dgvServicios.Columns.Add("IdServicio", "ID");
            dgvServicios.Columns.Add("Nombre", "Servicio");
            dgvServicios.Columns.Add("Descripcion", "Descripción");
            dgvServicios.Columns.Add("Precio", "Precio");

            dgvServicios.Columns["IdServicio"].Width = 50;
            dgvServicios.Columns["Precio"].Width = 80;

            // Cargar datos reales desde BLL
            CargarServicios(dgvServicios);

            listadoPanel.Controls.Add(dgvServicios);
            listadoPanel.Controls.Add(btnAgregarServicio);
            listadoPanel.Controls.Add(tituloListado);

            // ===== PANEL DERECHO: DETALLES DEL SERVICIO =====
            Panel detallesPanel = new Panel
            {
                Location = new Point(590, 20),
                Size = new Size(480, containerPanel.Height - 40),
                BackColor = colorPanel,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right
            };

            Label tituloDetalles = new Label
            {
                Text = "Detalles del Servicio",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = colorTexto,
                Location = new Point(20, 20),
                AutoSize = true
            };

            // Campos del formulario con diseño moderno
            int yPos = 65;
            int spacing = 70;

            Label lblIdServicio = new Label
            {
                Text = "ID del Servicio",
                ForeColor = colorTextoSecundario,
                Font = new Font("Segoe UI", 9),
                Location = new Point(20, yPos),
                AutoSize = true
            };
            TextBox txtIdServicio = new TextBox
            {
                Location = new Point(20, yPos + 22),
                Size = new Size(440, 35),
                BackColor = Color.FromArgb(35, 35, 50),
                ForeColor = colorTexto,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 11),
                ReadOnly = true
            };

            yPos += spacing;
            Label lblNombre = new Label
            {
                Text = "Nombre del Servicio",
                ForeColor = colorTextoSecundario,
                Font = new Font("Segoe UI", 9),
                Location = new Point(20, yPos),
                AutoSize = true
            };
            TextBox txtNombre = new TextBox
            {
                Location = new Point(20, yPos + 22),
                Size = new Size(440, 35),
                BackColor = Color.FromArgb(35, 35, 50),
                ForeColor = colorTexto,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 11)
            };

            yPos += spacing;
            Label lblDescripcion = new Label
            {
                Text = "Descripción",
                ForeColor = colorTextoSecundario,
                Font = new Font("Segoe UI", 9),
                Location = new Point(20, yPos),
                AutoSize = true
            };
            TextBox txtDescripcion = new TextBox
            {
                Location = new Point(20, yPos + 22),
                Size = new Size(440, 75),
                BackColor = Color.FromArgb(35, 35, 50),
                ForeColor = colorTexto,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 11),
                Multiline = true
            };

            yPos += 105;
            Label lblPrecio = new Label
            {
                Text = "Precio (€)",
                ForeColor = colorTextoSecundario,
                Font = new Font("Segoe UI", 9),
                Location = new Point(20, yPos),
                AutoSize = true
            };
            TextBox txtPrecio = new TextBox
            {
                Location = new Point(20, yPos + 22),
                Size = new Size(440, 35),
                BackColor = Color.FromArgb(35, 35, 50),
                ForeColor = colorTexto,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 11)
            };

            // Botones de acción con diseño moderno
            Panel botonesPanel = new Panel
            {
                Location = new Point(20, detallesPanel.Height - 110),
                Size = new Size(440, 90),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            Button btnGuardar = new Button
            {
                Text = "💾 Guardar",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(34, 197, 94),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(140, 40),
                Location = new Point(0, 0),
                Cursor = Cursors.Hand
            };
            btnGuardar.FlatAppearance.BorderSize = 0;

            Button btnActualizar = new Button
            {
                Text = "✏️ Actualizar",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = colorAccent,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(140, 40),
                Location = new Point(150, 0),
                Cursor = Cursors.Hand
            };
            btnActualizar.FlatAppearance.BorderSize = 0;

            Button btnEliminar = new Button
            {
                Text = "🗑️ Eliminar",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(220, 53, 69),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(140, 40),
                Location = new Point(300, 0),
                Cursor = Cursors.Hand
            };
            btnEliminar.FlatAppearance.BorderSize = 0;

            Button btnLimpiar = new Button
            {
                Text = "🔄 Limpiar",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(108, 117, 125),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(440, 35),
                Location = new Point(0, 50),
                Cursor = Cursors.Hand
            };
            btnLimpiar.FlatAppearance.BorderSize = 0;

            botonesPanel.Controls.Add(btnGuardar);
            botonesPanel.Controls.Add(btnActualizar);
            botonesPanel.Controls.Add(btnEliminar);
            botonesPanel.Controls.Add(btnLimpiar);

            detallesPanel.Controls.Add(botonesPanel);
            detallesPanel.Controls.Add(txtPrecio);
            detallesPanel.Controls.Add(lblPrecio);
            detallesPanel.Controls.Add(txtDescripcion);
            detallesPanel.Controls.Add(lblDescripcion);
            detallesPanel.Controls.Add(txtNombre);
            detallesPanel.Controls.Add(lblNombre);
            detallesPanel.Controls.Add(txtIdServicio);
            detallesPanel.Controls.Add(lblIdServicio);
            detallesPanel.Controls.Add(tituloDetalles);

            // Agregar paneles al contenedor
            containerPanel.Controls.Add(detallesPanel);
            containerPanel.Controls.Add(listadoPanel);

            mainContentPanel.Controls.Add(containerPanel);
            mainContentPanel.Controls.Add(titulo);

            // ===== EVENTOS (sin cambios en la funcionalidad) =====

            // Cargar datos al seleccionar una fila
            dgvServicios.SelectionChanged += (s, ev) =>
            {
                if (dgvServicios.SelectedRows.Count > 0)
                {
                    var row = dgvServicios.SelectedRows[0];
                    txtIdServicio.Text = row.Cells["IdServicio"].Value.ToString();
                    txtNombre.Text = row.Cells["Nombre"].Value.ToString();
                    txtDescripcion.Text = row.Cells["Descripcion"].Value.ToString();

                    // Limpiar el formato de moneda antes de mostrar
                    string precioStr = row.Cells["Precio"].Value.ToString();
                    precioStr = precioStr.Replace("€", "").Replace("$", "").Trim();
                    txtPrecio.Text = precioStr;
                }
            };

            // Botón Agregar Nuevo Servicio (limpia los campos para crear uno nuevo)
            btnAgregarServicio.Click += (s, ev) =>
            {
                LimpiarCampos();
                txtNombre.Focus();
                MessageBox.Show("Complete los campos y presione 'Guardar' para agregar un nuevo servicio",
                    "Nuevo Servicio", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            // Botón Guardar (nuevo servicio desde el panel)
            btnGuardar.Click += (s, ev) =>
            {
                try
                {
                    // Validaciones
                    if (string.IsNullOrWhiteSpace(txtNombre.Text))
                    {
                        MessageBox.Show("El nombre del servicio es obligatorio", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(txtPrecio.Text))
                    {
                        MessageBox.Show("El precio es obligatorio", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtPrecio.Focus();
                        return;
                    }

                    if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
                    {
                        MessageBox.Show("El precio debe ser un número válido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtPrecio.Focus();
                        return;
                    }

                    if (precio <= 0)
                    {
                        MessageBox.Show("El precio debe ser mayor a 0", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtPrecio.Focus();
                        return;
                    }

                    var servicio = new Servicio
                    {
                        Nombre = txtNombre.Text.Trim(),
                        Descripcion = txtDescripcion.Text.Trim(),
                        Precio = precio
                    };

                    servicioBLL.Registrar(servicio);
                    CargarServicios(dgvServicios);
                    LimpiarCampos();
                    MessageBox.Show("✅ Servicio guardado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            // Botón Actualizar
            btnActualizar.Click += (s, ev) =>
            {
                try
                {
                    if (string.IsNullOrEmpty(txtIdServicio.Text))
                    {
                        MessageBox.Show("⚠️ Seleccione un servicio de la lista para actualizar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Validaciones
                    if (string.IsNullOrWhiteSpace(txtNombre.Text))
                    {
                        MessageBox.Show("El nombre del servicio es obligatorio", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(txtPrecio.Text))
                    {
                        MessageBox.Show("El precio es obligatorio", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtPrecio.Focus();
                        return;
                    }

                    if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
                    {
                        MessageBox.Show("El precio debe ser un número válido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtPrecio.Focus();
                        return;
                    }

                    var servicio = new Servicio
                    {
                        IdServicio = int.Parse(txtIdServicio.Text),
                        Nombre = txtNombre.Text.Trim(),
                        Descripcion = txtDescripcion.Text.Trim(),
                        Precio = precio
                    };

                    servicioBLL.Actualizar(servicio);
                    CargarServicios(dgvServicios);
                    MessageBox.Show("✅ Servicio actualizado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Error al actualizar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            // Botón Eliminar
            btnEliminar.Click += (s, ev) =>
            {
                try
                {
                    if (string.IsNullOrEmpty(txtIdServicio.Text))
                    {
                        MessageBox.Show("Seleccione un servicio para eliminar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var result = MessageBox.Show($"¿Está seguro que desea eliminar el servicio '{txtNombre.Text}'?",
                        "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        servicioBLL.Eliminar(int.Parse(txtIdServicio.Text));
                        CargarServicios(dgvServicios);
                        LimpiarCampos();
                        MessageBox.Show("Servicio eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            // Botón Limpiar
            btnLimpiar.Click += (s, ev) => LimpiarCampos();

            void LimpiarCampos()
            {
                txtIdServicio.Clear();
                txtNombre.Clear();
                txtDescripcion.Clear();
                txtPrecio.Clear();
                dgvServicios.ClearSelection();
            }
        }

        private void CargarServicios(DataGridView dgv)
        {
            dgv.Rows.Clear();
            var servicios = servicioBLL.ObtenerTodos();
            foreach (var servicio in servicios)
            {
                dgv.Rows.Add(
                    servicio.IdServicio,
                    servicio.Nombre,
                    servicio.Descripcion,
                    servicio.Precio.ToString("C")
                );
            }
        }
    }
}