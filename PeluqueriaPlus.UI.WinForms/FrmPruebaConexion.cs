using System;
using System.Windows.Forms;
using PeluqueriaPlus.DAL;

namespace PeluqueriaPlus.UI.WinForms
{
    public partial class FrmPruebaConexion : Form
    {
        public FrmPruebaConexion()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btnProbarConexion = new System.Windows.Forms.Button();
            this.txtResultado = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.pictureBoxEstado = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxEstado)).BeginInit();
            this.SuspendLayout();
            
            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(100, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(350, 30);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Prueba de Conexión a Oracle";
            
            // btnProbarConexion
            this.btnProbarConexion.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnProbarConexion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProbarConexion.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnProbarConexion.ForeColor = System.Drawing.Color.White;
            this.btnProbarConexion.Location = new System.Drawing.Point(180, 70);
            this.btnProbarConexion.Name = "btnProbarConexion";
            this.btnProbarConexion.Size = new System.Drawing.Size(200, 45);
            this.btnProbarConexion.TabIndex = 1;
            this.btnProbarConexion.Text = "🔌 Probar Conexión";
            this.btnProbarConexion.UseVisualStyleBackColor = false;
            this.btnProbarConexion.Click += new System.EventHandler(this.btnProbarConexion_Click);
            
            // txtResultado
            this.txtResultado.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.txtResultado.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtResultado.ForeColor = System.Drawing.Color.LimeGreen;
            this.txtResultado.Location = new System.Drawing.Point(30, 180);
            this.txtResultado.Multiline = true;
            this.txtResultado.Name = "txtResultado";
            this.txtResultado.ReadOnly = true;
            this.txtResultado.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResultado.Size = new System.Drawing.Size(500, 200);
            this.txtResultado.TabIndex = 2;
            
            // lblEstado
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblEstado.Location = new System.Drawing.Point(80, 130);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(400, 30);
            this.lblEstado.TabIndex = 3;
            this.lblEstado.Text = "Estado: Esperando prueba...";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            // pictureBoxEstado
            this.pictureBoxEstado.Location = new System.Drawing.Point(250, 130);
            this.pictureBoxEstado.Name = "pictureBoxEstado";
            this.pictureBoxEstado.Size = new System.Drawing.Size(30, 30);
            this.pictureBoxEstado.TabIndex = 4;
            this.pictureBoxEstado.TabStop = false;
            
            // FrmPruebaConexion
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 400);
            this.Controls.Add(this.pictureBoxEstado);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.txtResultado);
            this.Controls.Add(this.btnProbarConexion);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmPruebaConexion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Prueba de Conexión - PeluqueriaPlus";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxEstado)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnProbarConexion;
        private System.Windows.Forms.TextBox txtResultado;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.PictureBox pictureBoxEstado;

        private void btnProbarConexion_Click(object sender, EventArgs e)
        {
            txtResultado.Clear();
            txtResultado.AppendText("===================================\n");
            txtResultado.AppendText("  PRUEBA DE CONEXIÓN A ORACLE\n");
            txtResultado.AppendText("===================================\n\n");

            try
            {
                txtResultado.AppendText("▶ Intentando conectar a Oracle...\n");
                txtResultado.AppendText($"▶ Fecha: {DateTime.Now:dd/MM/yyyy HH:mm:ss}\n\n");

                bool conectado = ConexionOracle.Instancia.ProbarConexion();

                if (conectado)
                {
                    lblEstado.Text = "✅ Estado: CONEXIÓN EXITOSA";
                    lblEstado.ForeColor = System.Drawing.Color.Green;
                    
                    txtResultado.AppendText("✅ ¡Conexión establecida con éxito!\n\n");
                    txtResultado.AppendText("📊 Detalles de la conexión:\n");
                    txtResultado.AppendText("   • Host: localhost\n");
                    txtResultado.AppendText("   • Puerto: 1521\n");
                    txtResultado.AppendText("   • Servicio: XEPDB1\n");
                    txtResultado.AppendText("   • Usuario: admin\n\n");

                    // Probar obtener clientes
                    var repoClientes = new OracleClienteRepository();
                    var clientes = repoClientes.GetAll();
                    txtResultado.AppendText($"📋 Clientes en la base de datos: {clientes.Count}\n");

                    // Probar obtener servicios
                    var repoServicios = new OracleServicioRepository();
                    var servicios = repoServicios.GetAll();
                    txtResultado.AppendText($"💇 Servicios en la base de datos: {servicios.Count}\n");

                    // Probar obtener citas
                    var repoCitas = new OracleCitaRepository();
                    var citas = repoCitas.GetAll();
                    txtResultado.AppendText($"📅 Citas en la base de datos: {citas.Count}\n\n");

                    txtResultado.AppendText("===================================\n");
                    txtResultado.AppendText("✅ TODAS LAS PRUEBAS EXITOSAS\n");
                    txtResultado.AppendText("===================================\n");
                }
                else
                {
                    MostrarError("No se pudo establecer la conexión");
                }
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void MostrarError(string mensaje)
        {
            lblEstado.Text = "❌ Estado: ERROR DE CONEXIÓN";
            lblEstado.ForeColor = System.Drawing.Color.Red;
            
            txtResultado.ForeColor = System.Drawing.Color.Red;
            txtResultado.AppendText("❌ ERROR:\n");
            txtResultado.AppendText($"   {mensaje}\n\n");
            txtResultado.AppendText("📝 Posibles soluciones:\n");
            txtResultado.AppendText("   1. Verificar que Oracle esté ejecutándose\n");
            txtResultado.AppendText("   2. Verificar el usuario y contraseña en ConexionOracle.cs\n");
            txtResultado.AppendText("   3. Verificar que el servicio XEPDB1 exista\n");
            txtResultado.AppendText("   4. Verificar que las tablas estén creadas\n");
            txtResultado.AppendText("   5. Ejecutar el script crear_tablas_oracle.sql\n");
            txtResultado.ForeColor = System.Drawing.Color.LimeGreen;
        }
    }
}
