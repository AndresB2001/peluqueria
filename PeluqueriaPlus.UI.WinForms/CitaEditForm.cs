using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using PeluqueriaPlus.Entities;
using PeluqueriaPlus.BLL;
using PeluqueriaPlus.DAL;
using PeluqueriaPlus.Entities.PeluqueriaPlus.Entities;

namespace PeluqueriaPlus.UI.WinForms
{
    public class CitaEditForm : Form
    {
        public Cita Cita { get; private set; }

        // Controles del formulario
        private Panel mainPanel;
        private Label lblTitulo;
        private DateTimePicker dtpFecha;
        private ComboBox cboHora;
        private ComboBox cboServicio;
        private ComboBox cboCliente;
        private TextBox txtObservaciones;
        private Button btnOK;
        private Button btnCancel;

        // BLL para cargar servicios y clientes
        private ServicioBLL servicioBLL;
        private ClienteBLL clienteBLL;

        public CitaEditForm(Cita existing = null)
        {
            Cita = existing ?? new Cita();

            // Inicializar BLL
            string basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            servicioBLL = new ServicioBLL(new TxtServicioRepository(Path.Combine(basePath, "Servicios.txt")));
            clienteBLL = new ClienteBLL(new TxtClienteRepository(Path.Combine(basePath, "Clientes.txt")));

            InitializeComponent();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            // Configuración del formulario
            this.Text = Cita.IdCita == 0 ? "Nueva Cita" : "Editar Cita";
            this.Size = new Size(600, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 25);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Panel principal
            mainPanel = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(540, 580),
                BackColor = Color.FromArgb(25, 25, 35),
                Padding = new Padding(20)
            };

            // Título
            lblTitulo = new Label
            {
                Text = Cita.IdCita == 0 ? "📅 Nueva Cita" : "✏ Editar Cita",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 20),
                AutoSize = true
            };

            // Fecha
            int yPos = 80;
            Label lblFecha = CreateLabel("Fecha de la Cita", 20, yPos);
            dtpFecha = new DateTimePicker
            {
                Location = new Point(20, yPos + 28),
                Size = new Size(500, 30),
                Font = new Font("Segoe UI", 11),
                Format = DateTimePickerFormat.Long,
                MinDate = DateTime.Today,
                Value = Cita.Fecha == default ? DateTime.Today : Cita.Fecha
            };

            // Hora
            yPos += 85;
            Label lblHora = CreateLabel("Hora", 20, yPos);
            cboHora = new ComboBox
            {
                Location = new Point(20, yPos + 28),
                Size = new Size(500, 30),
                BackColor = Color.FromArgb(40, 40, 55),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };

            // Agregar horarios
            for (int hora = 9; hora <= 20; hora++)
            {
                cboHora.Items.Add($"{hora:00}:00");
                if (hora < 20)
                    cboHora.Items.Add($"{hora:00}:30");
            }

            // Seleccionar hora actual si existe
            if (Cita.Hora != default(TimeSpan))
            {
                string horaStr = $"{Cita.Hora.Hours:00}:{Cita.Hora.Minutes:00}";
                int index = cboHora.FindString(horaStr);
                if (index >= 0)
                    cboHora.SelectedIndex = index;
            }

            // Servicio
            yPos += 85;
            Label lblServicio = CreateLabel("Servicio", 20, yPos);
            cboServicio = new ComboBox
            {
                Location = new Point(20, yPos + 28),
                Size = new Size(500, 30),
                BackColor = Color.FromArgb(40, 40, 55),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };

            // Cliente
            yPos += 85;
            Label lblCliente = CreateLabel("Cliente", 20, yPos);
            cboCliente = new ComboBox
            {
                Location = new Point(20, yPos + 28),
                Size = new Size(500, 30),
                BackColor = Color.FromArgb(40, 40, 55),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };

            // Observaciones
            yPos += 85;
            Label lblObservaciones = CreateLabel("Observaciones (Opcional)", 20, yPos);
            txtObservaciones = new TextBox
            {
                Location = new Point(20, yPos + 28),
                Size = new Size(500, 80),
                BackColor = Color.FromArgb(40, 40, 55),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Text = Cita.Observaciones ?? ""
            };

            // Botones
            yPos += 125;
            btnOK = new Button
            {
                Text = "💾 Guardar",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(40, 167, 69),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(240, 45),
                Location = new Point(20, yPos),
                Cursor = Cursors.Hand
            };
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.Click += BtnOK_Click;

            btnCancel = new Button
            {
                Text = "❌ Cancelar",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(220, 53, 69),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(240, 45),
                Location = new Point(280, yPos),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            // Agregar controles al panel
            mainPanel.Controls.AddRange(new Control[] {
                lblTitulo,
                lblFecha, dtpFecha,
                lblHora, cboHora,
                lblServicio, cboServicio,
                lblCliente, cboCliente,
                lblObservaciones, txtObservaciones,
                btnOK, btnCancel
            });

            this.Controls.Add(mainPanel);
        }

        private Label CreateLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(x, y),
                AutoSize = true
            };
        }

        private void CargarDatos()
        {
            try
            {
                // Cargar servicios
                cboServicio.Items.Clear();
                var servicios = servicioBLL.ObtenerTodos();
                foreach (var servicio in servicios)
                {
                    cboServicio.Items.Add(new ComboItem
                    {
                        Id = servicio.IdServicio,
                        Text = $"{servicio.Nombre} - {servicio.Precio:C}"
                    });
                }

                // Seleccionar servicio actual si existe
                if (Cita.Servicio != null)
                {
                    for (int i = 0; i < cboServicio.Items.Count; i++)
                    {
                        if (((ComboItem)cboServicio.Items[i]).Id == Cita.Servicio.IdServicio)
                        {
                            cboServicio.SelectedIndex = i;
                            break;
                        }
                    }
                }

                // SOLUCIÓN: Cargar TODOS los usuarios disponibles
                cboCliente.Items.Clear();
                var todosUsuarios = clienteBLL.ObtenerTodos();
                
                MessageBox.Show(
                     $"cantidad de item de los usaurios {todosUsuarios.Count}"   
                  );

                foreach (var cliente in todosUsuarios)
                {
                    cboCliente.Items.Add(new ComboItem
                    {
                        Id = cliente.IdUsuario,
                        Text = $"{cliente.NombreUsuario}"
                    });
                }

                // Si aún no hay clientes, mostrar mensaje
                if (cboCliente.Items.Count == 0)
                {
                    MessageBox.Show(
                        "No hay usuarios disponibles para asignar como clientes.\n\n" +
                        "Por favor, registre usuarios primero desde el módulo de Gestión de Usuarios.",
                        "Sin clientes disponibles",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }

                // Seleccionar cliente actual si existe
                if (Cita.Cliente != null)
                {
                    for (int i = 0; i < cboCliente.Items.Count; i++)
                    {
                        if (((ComboItem)cboCliente.Items[i]).Id == Cita.Cliente.IdUsuario)
                        {
                            cboCliente.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}\n\n{ex.StackTrace}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnOK_Click(object s, EventArgs e)
        {
            try
            {
                // Validaciones
                if (cboServicio.SelectedIndex == -1)
                {
                    MessageBox.Show("Por favor seleccione un servicio", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboServicio.Focus();
                    return;
                }

                if (cboCliente.SelectedIndex == -1)
                {
                    MessageBox.Show("Por favor seleccione un cliente", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboCliente.Focus();
                    return;
                }

                if (cboHora.SelectedIndex == -1)
                {
                    MessageBox.Show("Por favor seleccione una hora", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboHora.Focus();
                    return;
                }

                // Construir fecha y hora
                DateTime fecha = dtpFecha.Value.Date;
                string[] horaMinuto = cboHora.Text.Split(':');
                int hora = int.Parse(horaMinuto[0]);
                int minuto = int.Parse(horaMinuto[1]);

                DateTime fechaHoraCompleta = fecha.AddHours(hora).AddMinutes(minuto);

                // Validar que no sea en el pasado
                if (fechaHoraCompleta < DateTime.Now)
                {
                    MessageBox.Show("No puede agendar una cita en el pasado", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Asignar valores a la cita
                Cita.Fecha = fecha;
                Cita.Hora = new TimeSpan(hora, minuto, 0);

                var servicioItem = (ComboItem)cboServicio.SelectedItem;
                var servicioCompleto = servicioBLL.ObtenerPorId(servicioItem.Id);
                Cita.Servicio = servicioCompleto;

                var clienteItem = (ComboItem)cboCliente.SelectedItem;
                var clienteCompleto = clienteBLL.ObtenerPorId(clienteItem.Id);
                Cita.Cliente = clienteCompleto;

                Cita.Observaciones = txtObservaciones.Text.Trim();

                // Si es nueva cita, establecer estado
                if (Cita.IdCita == 0)
                {
                    Cita.Estado = "Pendiente";
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Clase auxiliar para ComboBox
        private class ComboItem
        {
            public int Id { get; set; }
            public string Text { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }
    }
}