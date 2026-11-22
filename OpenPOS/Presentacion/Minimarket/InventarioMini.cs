using OpenPOS.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace OpenPOS.Presentacion.Minimarket
{
    public partial class InventarioMini : UserControl
    {
        private List<ProductoMini> productos = new List<ProductoMini>();
        private List<Zona> zonas = new List<Zona>();
        private List<Proveedor> proveedores = new List<Proveedor>();

        public InventarioMini()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
        }

        public void CargarProductos(List<ProductoMini> productos)
        {
            this.productos = productos;
            AgruparPorZonas();
        }

        public void CargarProveedores(List<Proveedor> proveedores)
        {
            this.proveedores = proveedores;
        }

        private void AgruparPorZonas()
        {
            zonas.Clear();
            var zonaGeneral = new Zona { Nombre = "General", Id = 0 };
            zonaGeneral.Productos = productos.ToList();
            zonas.Add(zonaGeneral);
        }

        public List<ProductoMini> ObtenerProductosPorCodigo(string codigo)
        {
            return productos.Where(p => p.CodigoDeBarras.StartsWith(codigo) || p.CodigoInterno.StartsWith(codigo)).ToList();
        }

        public List<ProductoMini> ObtenerProductosPorCategoria(int categoriaId)
        {
            return productos.Where(p => p.CategoriaId == categoriaId).ToList();
        }

        public List<ProductoMini> ObtenerProductosBajoStock()
        {
            return productos.Where(p => p.BajoStock).ToList();
        }

        public List<ProductoMini> ObtenerProductosParaReorden()
        {
            return productos.Where(p => p.Reorden).ToList();
        }

        public bool Vender(string codigo, int cantidad, decimal precio, out ProductoMini productoVendido, out string error)
        {
            productoVendido = null;
            error = null;

            var producto = productos.FirstOrDefault(p => p.CodigoDeBarras.Equals(codigo) || p.CodigoInterno.Equals(codigo));
            if (producto == null)
            {
                error = $"Producto con código {codigo} no encontrado";
                return false;
            }

            if (producto.StockActual < cantidad)
            {
                error = $"Stock insuficiente. Disponible: {producto.StockActual}";
                return false;
            }

            producto.StockActual -= cantidad;
            productoVendido = producto;
            return true;
        }

        public void RecibirMercancia(int productoId, int cantidad, decimal costoPromedio)
        {
            var producto = productos.FirstOrDefault(p => p.Id == productoId);
            if (producto != null)
            {
                producto.StockActual += cantidad;
                producto.CostoPromedio = ((producto.CostoPromedio * (producto.StockActual - cantidad)) + (costoPromedio * cantidad)) / producto.StockActual;
            }
        }

        public List<ReporteRotacion> ObtenerReporteRotacion(DateTime desde, DateTime hasta)
        {
            var reporte = new List<ReporteRotacion>();
            foreach (var prod in productos.Take(10))
            {
                reporte.Add(new ReporteRotacion
                {
                    Fecha = DateTime.Now,
                    ProductoId = prod.Id,
                    Nombre = prod.Nombre,
                    CantidadVendida = new Random().Next(10, 100),
                    Ingresos = new decimal(new Random().Next(100, 1000)),
                    Margen = new decimal(new Random().NextDouble()),
                    Zona = "General",
                    TipoRotacion = (TipoRotacion)Enum.GetValues(typeof(TipoRotacion)).GetValue(new Random().Next(3))
                });
            }
            return reporte;
        }

        public List<ProductoMini> ObtenerProductosPorNombre(string nombre)
        {
            return productos.Where(p => p.Nombre.IndexOf(nombre, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        }

        public List<ProductoMini> ObtenerProductosPorMarca(string marca)
        {
            return productos.Where(p => p.Marca?.Equals(marca, StringComparison.OrdinalIgnoreCase) == true).ToList();
        }
    }
}