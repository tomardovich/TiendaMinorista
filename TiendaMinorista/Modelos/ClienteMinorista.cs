using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaMinorista.Modelos
{
    // ClienteMinorista.cs (dentro de la carpeta Modelos)
    public class ClienteMinorista : Cliente
    {
        public string DNI { get; set; }
    }

    // ClienteMayorista.cs (dentro de la carpeta Modelos)
    public class ClienteMayorista : Cliente
    {
        public string CUIT { get; set; }
        public decimal Descuento { get; set; } // Un beneficio por ser mayorista
    }
}
