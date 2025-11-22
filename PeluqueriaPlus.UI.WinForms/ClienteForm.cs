using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using PeluqueriaPlus.DAL;
using PeluqueriaPlus.BLL;
using PeluqueriaPlus.Entities;

namespace PeluqueriaPlus.UI.WinForms
{
    public class ClienteForm : Form
    {
        private ListBox lstClientes; private Button btnAdd, btnEdit, btnDelete;
        private ClienteBLL _bll;
        public ClienteForm()
        {
            Text = "Clientes - Peluquería Plus";
            Width = 700; Height = 500;
            var repo = RepositoryConfig.ObtenerClienteRepository();
            _bll = new ClienteBLL(repo);

            lstClientes = new ListBox { Left = 20, Top = 20, Width = 640, Height = 360 };
            btnAdd = new Button { Text = "Agregar", Left = 20, Top = 390, Width = 100 };
            btnEdit = new Button { Text = "Editar", Left = 140, Top = 390, Width = 100 };
            btnDelete = new Button { Text = "Eliminar", Left = 260, Top = 390, Width = 100 };

            btnAdd.Click += (s,e) => { var dlg = new ClienteEditForm(); if(dlg.ShowDialog()==DialogResult.OK){ _bll.Registrar(dlg.Cliente); LoadAll(); } };
            btnEdit.Click += (s,e) => { if(lstClientes.SelectedItem==null) return; var c=(Cliente)lstClientes.SelectedItem; var dlg = new ClienteEditForm(c); if(dlg.ShowDialog()==DialogResult.OK){ _bll.Actualizar(dlg.Cliente); LoadAll(); } };
            btnDelete.Click += (s,e) => { if(lstClientes.SelectedItem==null) return; var c=(Cliente)lstClientes.SelectedItem; if(MessageBox.Show($"Eliminar {c.Nombre}?","Confirmar",MessageBoxButtons.YesNo)==DialogResult.Yes){ _bll.Eliminar(c.IdUsuario); LoadAll(); } };

            Controls.AddRange(new Control[]{ lstClientes, btnAdd, btnEdit, btnDelete });
            LoadAll();
        }

        private void LoadAll() { lstClientes.Items.Clear(); foreach(var c in _bll.ObtenerTodos()) lstClientes.Items.Add(c); }
    }
}
