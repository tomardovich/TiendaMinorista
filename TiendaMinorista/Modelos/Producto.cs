using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaMinorista.Modelos
{
    public abstract class Producto // 'abstract' significa que no se puede crear un "Producto" genérico
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string Categoria { get; set; }
        public int ProveedorId { get; set; }
        public virtual Proveedor Proveedor { get; set; } // Relación con Proveedor

        // Método requerido [cite: 6]
        public void AjustarStock(int cantidad)
        {
            Stock += cantidad;
        }
    }
}
