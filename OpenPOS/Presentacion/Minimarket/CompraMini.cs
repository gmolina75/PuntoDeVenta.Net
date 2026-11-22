using OpenPOS.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OpenPOS.Presentacion.Minimarket
{
    public partial class CompraMini : UserControl
    {
        private List<DetalleCompra> detalles = new List<DetalleCompra>();
        private Proveedor proveedorActual;

        public CompraMini()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
        }

        public void SeleccionarProveedor(Proveedor proveedor)
        {
            proveedorActual = proveedor;
        }

        public void AgregarDetalle(int productoId, string nombre, int cantidad, decimal precioUnitario, decimal descuento = 0)
        {
            detalles.Add(new DetalleCompra
            {
                ProductoId = productoId,
                ProductoNombre = nombre,
                Cantidad = cantidad,
                PrecioUnitario = precioUnitario,
                Descuento = descuento
            });
        }

        public decimal ObtenerSubtotal() => detalles.Sum(d => d.Subtotal);
        public decimal CalcularIVA(decimal subtotal) => subtotal * 0.12m;
        public decimal CalcularTotal(decimal subtotal) => subtotal + CalcularIVA(subtotal);

        public Compra GenerarCompra(int compraId, string numeroFactura)
        {
            return new Compra
            {
                Id = compraId,
                ProveedorId = proveedorActual?.Id ?? 0,
                Proveedor = proveedorActual,
                Fecha = DateTime.Now,
                NumeroFactura = numeroFactura,
                Total = CalcularTotal(ObtenerSubtotal()),
                IVA = CalcularIVA(ObtenerSubtotal()),
                Estado = EstadoCompra.Pendiente,
                Detalles = detalles.Select(d => new DetalleCompra
                {
                    ProductoId = d.ProductoId,
                    ProductoNombre = d.ProductoNombre,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    Descuento = d.Descuento
                }).ToList()
            };
        }

        public void Limpiar()
        {
            detalles.Clear();
            proveedorActual = null;
        }

        public List<DetalleCompra> ObtenerDetalles() => detalles;
    }
}