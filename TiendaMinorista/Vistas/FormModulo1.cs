using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TiendaMinorista.Vistas
{
    public partial class FormModulo1 : Form
    {
        public FormModulo1()
        {
            InitializeComponent();

            InitializeComponent();
            btnProductos.Click += btnProductos_Click;
            btnClientes.Click += btnClientes_Click;
            btnProveedores.Click += btnProveedores_Click;
            btnVolver.Click += btnVolver_Click;
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            FormProductos form = new FormProductos();
            form.ShowDialog();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            FormClientes form = new FormClientes();
            form.ShowDialog();
        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {
            FormProveedores form = new FormProveedores();
            form.ShowDialog();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
