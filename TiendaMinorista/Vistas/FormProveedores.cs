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
    public partial class FormProveedores : Form
    {
        private Proveedor proveedorSeleccionado;
        public FormProveedores()
        {
            InitializeComponent();
            this.Load += FormProveedores_Load;
        }

        private void FormProveedores_Load(object sender, EventArgs e)
        {
            dgvProveedores.DataSource = AppController.Instance.ObtenerProveedores();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Proveedor nuevoProveedor = new Proveedor
            {
                Nombre = txtNombre.Text,
                Direccion = txtDireccion.Text,
                Contacto = txtContacto.Text
            };

            AppController.Instance.CrearProveedor(nuevoProveedor);
            MessageBox.Show("Proveedor guardado correctamente.");

            dgvProveedores.DataSource = null;
            dgvProveedores.DataSource = AppController.Instance.ObtenerProveedores();
        }

        private void dgvProveedores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                proveedorSeleccionado = (Proveedor)dgvProveedores.Rows[e.RowIndex].DataBoundItem;

                txtNombre.Text = proveedorSeleccionado.Nombre;
                txtDireccion.Text = proveedorSeleccionado.Direccion;
                txtContacto.Text = proveedorSeleccionado.Contacto;
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (proveedorSeleccionado == null)
            {
                MessageBox.Show("Seleccioná un proveedor primero.");
                return;
            }

            proveedorSeleccionado.Nombre = txtNombre.Text;
            proveedorSeleccionado.Direccion = txtDireccion.Text;
            proveedorSeleccionado.Contacto = txtContacto.Text;

            AppController.Instance.GuardarCambios();
            MessageBox.Show("Proveedor modificado correctamente.");

            dgvProveedores.DataSource = null;
            dgvProveedores.DataSource = AppController.Instance.ObtenerProveedores();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (proveedorSeleccionado == null)
            {
                MessageBox.Show("Seleccioná un proveedor primero.");
                return;
            }

            var confirm = MessageBox.Show("¿Eliminar este proveedor?", "Confirmar", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                AppController.Instance.EliminarProveedor(proveedorSeleccionado);
                MessageBox.Show("Proveedor eliminado.");

                dgvProveedores.DataSource = null;
                dgvProveedores.DataSource = AppController.Instance.ObtenerProveedores();

                txtNombre.Clear();
                txtDireccion.Clear();
                txtContacto.Clear();
                proveedorSeleccionado = null;
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
