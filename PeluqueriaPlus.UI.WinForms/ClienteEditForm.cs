using System;
using System.Windows.Forms;
using PeluqueriaPlus.Entities;

namespace PeluqueriaPlus.UI.WinForms
{
    public class ClienteEditForm : Form
    {
        public Cliente Cliente { get; private set; }
        private TextBox txtNombre, txtApellido, txtCorreo, txtTelefono, txtSaldo;
        private Button btnOK, btnCancel;
        public ClienteEditForm(Cliente existing = null)
        {
            Cliente = existing ?? new Cliente();
            Text = existing==null? "Nuevo Cliente":"Editar Cliente";
            Width = 400; Height = 300;
            var lblNombre = new Label{Text="Nombre", Left=10, Top=10}; txtNombre = new TextBox{Left=100, Top=10, Width=250, Text=Cliente.Nombre};
            var lblApellido = new Label{Text="Apellido", Left=10, Top=40}; txtApellido = new TextBox{Left=100, Top=40, Width=250, Text=Cliente.Apellido};
            var lblCorreo = new Label{Text="Correo", Left=10, Top=70}; txtCorreo = new TextBox{Left=100, Top=70, Width=250, Text=Cliente.Correo};
            var lblTelefono = new Label{Text="Telefono", Left=10, Top=100}; txtTelefono = new TextBox{Left=100, Top=100, Width=250, Text=Cliente.Telefono};
            var lblSaldo = new Label{Text="Saldo", Left=10, Top=130}; txtSaldo = new TextBox{Left=100, Top=130, Width=250, Text=Cliente.SaldoPendiente.ToString()};
            btnOK = new Button{Text="OK", Left=100, Top=180, Width=80}; btnCancel = new Button{Text="Cancelar", Left=200, Top=180, Width=80};
            btnOK.Click += BtnOK_Click; btnCancel.Click += (s,e)=>{ DialogResult=DialogResult.Cancel; Close(); };
            Controls.AddRange(new Control[]{ lblNombre, txtNombre, lblApellido, txtApellido, lblCorreo, txtCorreo, lblTelefono, txtTelefono, lblSaldo, txtSaldo, btnOK, btnCancel });
        }
        private void BtnOK_Click(object s, EventArgs e)
        {
            Cliente.Nombre = txtNombre.Text; Cliente.Apellido = txtApellido.Text; Cliente.Correo = txtCorreo.Text; Cliente.Telefono = txtTelefono.Text;
            Cliente.SaldoPendiente = decimal.TryParse(txtSaldo.Text, out decimal sVal) ? sVal : 0;
            DialogResult = DialogResult.OK; Close();
        }
    }
}
