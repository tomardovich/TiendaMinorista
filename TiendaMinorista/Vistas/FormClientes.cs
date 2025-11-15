using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TiendaMinorista.Controladores;
using TiendaMinorista.Modelos;

namespace TiendaMinorista.Vistas
{
    public partial class FormClientes : Form
    {
        private Cliente clienteSeleccionado;

        public FormClientes()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Cliente nuevoCliente;

            if (cboTipoCliente.SelectedItem.ToString() == "Minorista")
            {
                nuevoCliente = new ClienteMinorista
                {
                    Nombre = txtNombre.Text,
                    Direccion = txtDireccion.Text,
                    Contacto = txtContacto.Text,
                    DNI = txtDniCuit.Text
                };
            }
            else
            {
                nuevoCliente = new ClienteMayorista
                {
                    Nombre = txtNombre.Text,
                    Direccion = txtDireccion.Text,
                    Contacto = txtContacto.Text,
                    CUIT = txtDniCuit.Text,
                    Descuento = decimal.Parse(txtDescuento.Text)
                };
            }

            AppController.Instance.CrearCliente(nuevoCliente);

            MessageBox.Show("Cliente agregado correctamente.");

            // Actualizar grilla
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = AppController.Instance.ObtenerClientes();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (clienteSeleccionado == null)
            {
                MessageBox.Show("Seleccioná un cliente primero.");
                return;
            }

            clienteSeleccionado.Nombre = txtNombre.Text;
            clienteSeleccionado.Direccion = txtDireccion.Text;
            clienteSeleccionado.Contacto = txtContacto.Text;

            if (clienteSeleccionado is ClienteMinorista minorista)
            {
                minorista.DNI = txtDniCuit.Text;
            }
            else if (clienteSeleccionado is ClienteMayorista mayorista)
            {
                mayorista.CUIT = txtDniCuit.Text;
                mayorista.Descuento = decimal.Parse(txtDescuento.Text);
            }

            AppController.Instance.GuardarCambios(); // Este método debe hacer context.SaveChanges()
            MessageBox.Show("Cliente modificado correctamente.");

            dgvClientes.DataSource = null;
            dgvClientes.DataSource = AppController.Instance.ObtenerClientes();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (clienteSeleccionado == null)
            {
                MessageBox.Show("Seleccioná un cliente primero.");
                return;
            }

            var confirm = MessageBox.Show("¿Estás seguro que querés eliminar este cliente?", "Confirmar eliminación", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                AppController.Instance.EliminarCliente(clienteSeleccionado);
                MessageBox.Show("Cliente eliminado.");

                dgvClientes.DataSource = null;
                dgvClientes.DataSource = AppController.Instance.ObtenerClientes();

                // Limpiar los campos
                txtNombre.Clear();
                txtDireccion.Clear();
                txtContacto.Clear();
                txtDniCuit.Clear();
                txtDescuento.Clear();
                clienteSeleccionado = null;
            }
        }

        private void cboTipoCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool esMayorista = cboTipoCliente.SelectedItem.ToString() == "Mayorista";
            lblDescuento.Visible = esMayorista;
            txtDescuento.Visible = esMayorista;
        }

        private void FormClientes_Load(object sender, EventArgs e)
        {
            cboTipoCliente.Items.Clear();
            cboTipoCliente.Items.Add("Minorista");
            cboTipoCliente.Items.Add("Mayorista");
            cboTipoCliente.SelectedIndex = 0;

            lblDescuento.Visible = false;
            txtDescuento.Visible = false;

            dgvClientes.DataSource = AppController.Instance.ObtenerClientes();
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                clienteSeleccionado = (Cliente)dgvClientes.Rows[e.RowIndex].DataBoundItem;

                txtNombre.Text = clienteSeleccionado.Nombre;
                txtDireccion.Text = clienteSeleccionado.Direccion;
                txtContacto.Text = clienteSeleccionado.Contacto;

                if (clienteSeleccionado is ClienteMinorista minorista)
                {
                    cboTipoCliente.SelectedItem = "Minorista";
                    txtDniCuit.Text = minorista.DNI;
                    txtDescuento.Text = "";
                }
                else if (clienteSeleccionado is ClienteMayorista mayorista)
                {
                    cboTipoCliente.SelectedItem = "Mayorista";
                    txtDniCuit.Text = mayorista.CUIT;
                    txtDescuento.Text = mayorista.Descuento.ToString();
                }
            }
        }
    }
}
