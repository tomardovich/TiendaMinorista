using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaMinorista.Modelos
{
    public class Factura
    {
        public int FacturaId { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public int ClienteId { get; set; }
        public virtual Cliente Cliente { get; set; } // Una factura pertenece a un cliente [cite: 8]
        public virtual ICollection<DetalleFactura> Detalles { get; set; } // Una factura tiene muchos detalles [cite: 8]
    }
}
