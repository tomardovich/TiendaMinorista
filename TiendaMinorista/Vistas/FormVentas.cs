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
    public partial class FormVentas : Form
    {
        private List<DetalleFactura> carrito = new List<DetalleFactura>();
        public FormVentas()
        {
            InitializeComponent();
        }

        private void FormVentas_Load(object sender, EventArgs e)
        {
            // Cargar clientes
            cboCliente.DataSource = AppController.Instance.ObtenerClientes();
            cboCliente.DisplayMember = "Nombre";
            cboCliente.ValueMember = "ClienteId";

            // Cargar productos
            cboProducto.DataSource = AppController.Instance.ObtenerProductos();
            cboProducto.DisplayMember = "Nombre";
            cboProducto.ValueMember = "ProductoId";

            dgvCarrito.DataSource = null;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var producto = (Producto)cboProducto.SelectedItem;
            int cantidad = int.Parse(txtCantidad.Text);

            if (cantidad > producto.Stock)
            {
                MessageBox.Show("No hay suficiente stock.");
                return;
            }

            var detalle = new DetalleFactura
            {
                ProductoId = producto.ProductoId,
                Producto = producto,
                Cantidad = cantidad,
                PrecioUnitario = producto.Precio,
                Subtotal = cantidad * producto.Precio
            };

            carrito.Add(detalle);

            dgvCarrito.DataSource = null;
            dgvCarrito.DataSource = carrito;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (carrito.Count == 0)
            {
                MessageBox.Show("El carrito está vacío.");
                return;
            }

            var cliente = (Cliente)cboCliente.SelectedItem;

            var factura = new Factura
            {
                ClienteId = cliente.ClienteId,
                Fecha = DateTime.Now,
                Detalles = carrito,
                Total = carrito.Sum(d => d.Subtotal)
            };

            try
            {
                AppController.Instance.CrearVenta(factura);
                MessageBox.Show("Venta registrada correctamente.");

                // Limpiar formulario
                carrito.Clear();
                dgvCarrito.DataSource = null;
                txtCantidad.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
