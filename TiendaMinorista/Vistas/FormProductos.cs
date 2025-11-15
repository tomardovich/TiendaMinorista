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
    public partial class FormProductos : Form
    {
        private Producto productoSeleccionado;

        public FormProductos()
        {
            InitializeComponent();
        }

        private void FormProductos_Load(object sender, EventArgs e)
        {
            // Combo tipo
            cboTipo.Items.Clear();
            cboTipo.Items.Add("Alimenticio");
            cboTipo.Items.Add("Electrónico");
            cboTipo.SelectedIndex = 0;

            // Proveedores
            cboProveedor.DataSource = AppController.Instance.ObtenerProveedores();
            cboProveedor.DisplayMember = "Nombre";
            cboProveedor.ValueMember = "ProveedorId";

            lblDatoExtra.Text = "Fecha de Vencimiento";

            // Productos
            dgvProductos.DataSource = AppController.Instance.ObtenerProductos();
        }

        private void cboTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTipo.SelectedItem.ToString() == "Alimenticio")
            {
                lblDatoExtra.Text = "Fecha de Vencimiento (yyyy-mm-dd)";
            }
            else
            {
                lblDatoExtra.Text = "Garantía (meses)";
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Producto nuevoProducto;

            if (cboTipo.SelectedItem.ToString() == "Alimenticio")
            {
                nuevoProducto = new ProductoAlimenticio
                {
                    FechaVencimiento = DateTime.Parse(txtDatoExtra.Text)
                };
            }
            else
            {
                nuevoProducto = new ProductoElectronico
                {
                    GarantiaMeses = int.Parse(txtDatoExtra.Text)
                };
            }

            nuevoProducto.Nombre = txtNombre.Text;
            nuevoProducto.Descripcion = txtDescripcion.Text;
            nuevoProducto.Precio = decimal.Parse(txtPrecio.Text);
            nuevoProducto.Stock = int.Parse(txtStock.Text);
            nuevoProducto.Categoria = txtCat.Text;
            nuevoProducto.ProveedorId = (int)cboProveedor.SelectedValue;

            AppController.Instance.CrearProducto(nuevoProducto);

            MessageBox.Show("Producto guardado con éxito.");
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = AppController.Instance.ObtenerProductos();
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                productoSeleccionado = (Producto)dgvProductos.Rows[e.RowIndex].DataBoundItem;

                txtNombre.Text = productoSeleccionado.Nombre;
                txtDescripcion.Text = productoSeleccionado.Descripcion;
                txtPrecio.Text = productoSeleccionado.Precio.ToString();
                txtStock.Text = productoSeleccionado.Stock.ToString();
                txtCat.Text = productoSeleccionado.Categoria;
                cboProveedor.SelectedValue = productoSeleccionado.ProveedorId;

                if (productoSeleccionado is ProductoAlimenticio alimenticio)
                {
                    cboTipo.SelectedItem = "Alimenticio";
                    txtDatoExtra.Text = alimenticio.FechaVencimiento.ToString("yyyy-MM-dd");
                }
                else if (productoSeleccionado is ProductoElectronico electronico)
                {
                    cboTipo.SelectedItem = "Electrónico";
                    txtDatoExtra.Text = electronico.GarantiaMeses.ToString();
                }
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (productoSeleccionado == null)
            {
                MessageBox.Show("Seleccioná un producto primero.");
                return;
            }

            productoSeleccionado.Nombre = txtNombre.Text;
            productoSeleccionado.Descripcion = txtDescripcion.Text;
            productoSeleccionado.Precio = decimal.Parse(txtPrecio.Text);
            productoSeleccionado.Stock = int.Parse(txtStock.Text);
            productoSeleccionado.Categoria = txtCat.Text;
            productoSeleccionado.ProveedorId = (int)cboProveedor.SelectedValue;

            if (productoSeleccionado is ProductoAlimenticio alimenticio)
            {
                alimenticio.FechaVencimiento = DateTime.Parse(txtDatoExtra.Text);
            }
            else if (productoSeleccionado is ProductoElectronico electronico)
            {
                electronico.GarantiaMeses = int.Parse(txtDatoExtra.Text);
            }

            AppController.Instance.GuardarCambios();
            MessageBox.Show("Producto modificado.");
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = AppController.Instance.ObtenerProductos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (productoSeleccionado == null)
            {
                MessageBox.Show("Seleccioná un producto primero.");
                return;
            }

            var confirm = MessageBox.Show("¿Eliminar este producto?", "Confirmar", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                AppController.Instance.EliminarProducto(productoSeleccionado);
                MessageBox.Show("Producto eliminado.");
                dgvProductos.DataSource = null;
                dgvProductos.DataSource = AppController.Instance.ObtenerProductos();

                // Limpiar campos
                txtNombre.Clear();
                txtDescripcion.Clear();
                txtPrecio.Clear();
                txtStock.Clear();
                txtDatoExtra.Clear();
                productoSeleccionado = null;
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
