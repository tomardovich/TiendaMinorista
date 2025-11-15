using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TiendaMinorista.Modelos;

namespace TiendaMinorista.Controladores
{
    public class AppController
    {
        // --- Implementación del Patrón Singleton ---
        private static AppController _instance;
        private TiendaContext _context;

        private AppController()
        {
            _context = new TiendaContext();
        }

        public static AppController Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new AppController();
                }
                return _instance;
            }
        }
        // --- Fin del Singleton ---

        // --- Métodos para el Módulo 1: ABM ---
        public void CrearCliente(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            _context.SaveChanges();
        }

        public List<Cliente> ObtenerClientes()
        {
            return _context.Clientes.ToList();
        }

        // (Aquí agregarías métodos para CrearProducto, ObtenerProductos, etc.)

        // --- Métodos para el Módulo 2: Gestión de Ventas ---
        public void CrearVenta(Factura factura)
        {
            // 1. Validar Stock
            foreach (var detalle in factura.Detalles)
            {
                var producto = _context.Productos.Find(detalle.ProductoId);
                if (producto.Stock < detalle.Cantidad)
                {
                    throw new Exception("Stock insuficiente para el producto: " + producto.Nombre);
                }
            }

            // 2. Actualizar stock y guardar factura
            foreach (var detalle in factura.Detalles)
            {
                var producto = _context.Productos.Find(detalle.ProductoId);
                producto.AjustarStock(-detalle.Cantidad); // Resta el stock vendido [cite: 13]
            }

            _context.Facturas.Add(factura);
            _context.SaveChanges();
        }

        // --- Métodos para el Módulo 3: Reportes ---
        public List<Factura> ObtenerFacturasPorFecha(DateTime inicio, DateTime fin)
        {
            return _context.Facturas.Where(f => f.Fecha >= inicio && f.Fecha <= fin).ToList();
        }

        public void GuardarCambios()
        {
            _context.SaveChanges();
        }

        public void EliminarCliente(Cliente cliente)
        {
            _context.Clientes.Remove(cliente);
            _context.SaveChanges();
        }

        public void CrearProducto(Producto producto)
        {
            _context.Productos.Add(producto);
            _context.SaveChanges();
        }

        public List<Producto> ObtenerProductos()
        {
            return _context.Productos
                .Include("Proveedor")
                .ToList();
        }

        public List<Proveedor> ObtenerProveedores()
        {
            return _context.Proveedores.ToList();
        }

        public void EliminarProducto(Producto producto)
        {
            _context.Productos.Remove(producto);
            _context.SaveChanges();
        }

        public void CrearProveedor(Proveedor proveedor)
        {
            _context.Proveedores.Add(proveedor);
            _context.SaveChanges();
        }

        public void EliminarProveedor(Proveedor proveedor)
        {
            _context.Proveedores.Remove(proveedor);
            _context.SaveChanges();
        }

        public List<object> ObtenerProductosMasVendidos()
        {
            var query = _context.DetallesFactura
                .GroupBy(d => d.Producto.Nombre)
                .Select(g => new
                {
                    Producto = g.Key,
                    CantidadTotal = g.Sum(x => x.Cantidad)
                })
                .OrderByDescending(x => x.CantidadTotal)
                .ToList<object>();

            return query;
        }

        public decimal ObtenerTotalVendidoACliente(int clienteId, DateTime desde, DateTime hasta)
        {
            return _context.Facturas
                .Where(f => f.ClienteId == clienteId && f.Fecha >= desde && f.Fecha <= hasta)
                .Sum(f => f.Total);
        }
        // (Aquí agregarías métodos para los otros reportes)
    }
}
