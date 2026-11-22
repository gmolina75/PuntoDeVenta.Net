using OpenPOS.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OpenPOS.Presentacion.Farmacia
{
    public partial class InventarioFarmacia : UserControl
    {
        private List<ProductoFarmaco> productos = new List<ProductoFarmaco>();
        private List<Lote> lotesPendientes = new List<Lote>();

        public InventarioFarmacia()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
            InitializeProductos();
        }

        private void InitializeProductos()
        {
            // Ejemplo de productos
            productos.Add(new ProductoFarmaco
            {
                Id = 1,
                Codigo = "01234567",
                Nombre = "Paracetamol",
                Presentacion = "500mg comprimidos",
                FormaFarmaceutica = "Comprimido",
                Tipo = "Medicamento",
                ActivePrincipal = "Paracetamol",
                Precio = 5.50m,
                StockActual = 100,
                StockMinimo = 20,
                RequierePrescripcion = false
            });

            productos.Add(new ProductoFarmaco
            {
                Id = 2,
                Codigo = "87654321",
                Nombre = "Ibuprofeno",
                Presentacion = "400mg comprimidos",
                FormaFarmaceutica = "Comprimido",
                Tipo = "Medicamento",
                ActivePrincipal = "Ibuprofeno",
                Precio = 8.00m,
                StockActual = 50,
                StockMinimo = 15,
                RequierePrescripcion = false
            });

            // Agregar lotes con fechas de vencimiento
            productos[0].Lotes.Add(new Lote { NumeroLote = "L001", FechaVencimiento = DateTime.Now.AddMonths(6), Cantidad = 50 });
            productos[0].Lotes.Add(new Lote { NumeroLote = "L002", FechaVencimiento = DateTime.Now.AddMonths(12), Cantidad = 50 });

            productos[1].Lotes.Add(new Lote { NumeroLote = "L003", FechaVencimiento = DateTime.Now.AddMonths(3), Cantidad = 30 });
            productos[1].Lotes.Add(new Lote { NumeroLote = "L004", FechaVencimiento = DateTime.Now.AddMonths(9), Cantidad = 20 });

            ActualizarAlertas();
        }

        private void ActualizarAlertas()
        {
            lotesPendientes.Clear();
            foreach (var prod in productos)
            {
                var vencidos = prod.Lotes.Where(l => l.Vencido).ToList();
                var proximos = prod.Lotes.Where(l => l.ProximoAVencer && !l.Vencido).ToList();
                lotesPendientes.AddRange(vencidos.Concat(proximos));
            }
        }

        public List<ProductoFarmaco> ObtenerProductos() => productos;

        public List<Lote> ObtenerLotesProximosAVencer() => lotesPendientes.Where(l => !l.Vencido).ToList();

        public List<Lote> ObtenerLotesVencidos() => lotesPendientes.Where(l => l.Vencido).ToList();

        public void RegistrarEntrada(int productoId, string numeroLote, DateTime fechaVencimiento, int cantidad, decimal precioCompra, decimal precioVenta)
        {
            var producto = productos.FirstOrDefault(p => p.Id == productoId);
            if (producto != null)
            {
                var lote = new Lote
                {
                    NumeroLote = numeroLote,
                    FechaVencimiento = fechaVencimiento,
                    Cantidad = cantidad,
                    PrecioCompra = precioCompra,
                    PrecioVenta = precioVenta
                };
                producto.Lotes.Add(lote);
                producto.StockActual += cantidad;
                ActualizarAlertas();
            }
        }

        public bool VerificarDisponibilidad(int productoId, int cantidad)
        {
            var producto = productos.FirstOrDefault(p => p.Id == productoId);
            if (producto == null) return false;

            // Verificar que no haya lotes vencidos
            var loteVencido = producto.Lotes.Any(l => l.Vencido);
            if (loteVencido)
                return false;

            return producto.StockActual >= cantidad;
        }

        public void RegistrarSalida(int productoId, int cantidad)
        {
            var producto = productos.FirstOrDefault(p => p.Id == productoId);
            if (producto != null)
            {
                // Usar primero los lotes más próximos a vencer (FIFO)
                var lotesOrdenados = producto.Lotes.Where(l => !l.Vencido).OrderBy(l => l.FechaVencimiento).ToList();
                int restante = cantidad;

                foreach (var lote in lotesOrdenados)
                {
                    if (lote.Cantidad >= restante)
                    {
                        lote.Cantidad -= restante;
                        restante = 0;
                        break;
                    }
                    else
                    {
                        restante -= lote.Cantidad;
                        lote.Cantidad = 0;
                    }
                }

                if (restante > 0)
                    throw new Exception("Stock insuficiente");

                producto.StockActual -= cantidad;
            }
        }
    }
}