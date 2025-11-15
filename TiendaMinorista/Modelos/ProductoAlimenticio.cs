using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaMinorista.Modelos
{
    // ProductoAlimenticio.cs (dentro de la carpeta Modelos)
    public class ProductoAlimenticio : Producto
    {
        public DateTime FechaVencimiento { get; set; }
    }

    // ProductoElectronico.cs (dentro de la carpeta Modelos)
    public class ProductoElectronico : Producto
    {
        public int GarantiaMeses { get; set; }
    }
}
