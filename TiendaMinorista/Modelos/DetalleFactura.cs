using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaMinorista.Modelos
{
    public class DetalleFactura
    {
        public int DetalleFacturaId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public int ProductoId { get; set; }
        public virtual Producto Producto { get; set; } // Se vincula a un producto [cite: 9]
        public int FacturaId { get; set; }
        public virtual Factura Factura { get; set; } // Pertenece a una factura [cite: 9]
    }
}
