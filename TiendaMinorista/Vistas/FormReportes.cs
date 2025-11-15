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
    public partial class FormReportes : Form
    {
        public FormReportes()
        {
            InitializeComponent();
            this.Load += FormReportes_Load;
        }

        private void FormReportes_Load(object sender, EventArgs e)
        {
            cboCliente.DataSource = AppController.Instance.ObtenerClientes();
            cboCliente.DisplayMember = "Nombre";
            cboCliente.ValueMember = "ClienteId";
        }

        private void btnFacturasFecha_Click(object sender, EventArgs e)
        {
            DateTime desde = dtpDesde.Value;
            DateTime hasta = dtpHasta.Value;

            var facturas = AppController.Instance.ObtenerFacturasPorFecha(desde, hasta);
            dgvResultados.DataSource = null;
            dgvResultados.DataSource = facturas;
        }

        private void btnVentasCliente_Click(object sender, EventArgs e)
        {
            var cliente = (Cliente)cboCliente.SelectedItem;
            DateTime desde = dtpDesde.Value;
            DateTime hasta = dtpHasta.Value;

            decimal total = AppController.Instance.ObtenerTotalVendidoACliente(cliente.ClienteId, desde, hasta);
            MessageBox.Show($"Total vendido a {cliente.Nombre}: ${total:F2}");
        }

        private void btnMasVendidos_Click(object sender, EventArgs e)
        {
            var productos = AppController.Instance.ObtenerProductosMasVendidos();
            dgvResultados.DataSource = null;
            dgvResultados.DataSource = productos;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
