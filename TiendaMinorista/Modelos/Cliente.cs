using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaMinorista.Modelos
{
    public abstract class Cliente
    {
        public int ClienteId { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Contacto { get; set; }

        public virtual ICollection<Factura> Facturas { get; set; } // Un cliente tiene muchas facturas
    }
}
