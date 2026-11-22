using OpenPOS.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OpenPOS.Presentacion.Minimarket
{
    public partial class VentaMini : UserControl
    {
        private InventarioMini inventario;
        private List<ItemVentaMiniModel> items = new List<ItemVentaMiniModel>();
        private decimal descuentoGlobal = 0;

        public VentaMini(InventarioMini inventario)
        {
            this.inventario = inventario;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
        }

        public void AgregarItem(string codigo, int cantidad)
        {
            if (inventario.Vender(codigo, cantidad, 0, out var producto, out var error))
            {
                var item = items.FirstOrDefault(i => i.ProductoId == producto.Id);
                if (item != null)
                {
                    item.Cantidad += cantidad;
                }
                else
                {
                    items.Add(new ItemVentaMiniModel
                    {
                        ProductoId = producto.Id,
                        ProductoNombre = producto.Nombre,
                        Categoria = producto.Categoria?.Nombre ?? "",
                        Cantidad = cantidad,
                        PrecioUnitario = producto.ConDescuento ? producto.PrecioEspecial : producto.PrecioVenta,
                        HoraAgregado = DateTime.Now
                    });
                }
            }
        }

        public void EliminarItem(int productId)
        {
            var item = items.FirstOrDefault(i => i.ProductoId == productId);
            if (item != null)
            {
                items.Remove(item);
            }
        }

        public void ModificarCantidad(int productId, int nuevaCantidad)
        {
            var item = items.FirstOrDefault(i => i.ProductoId == productId);
            if (item != null)
            {
                item.Cantidad = nuevaCantidad;
            }
        }

        public decimal ObtenerSubtotal() => items.Sum(i => i.PrecioUnitario * i.Cantidad - i.Descuento);
        public decimal ObtenerIVA() => ObtenerSubtotal() * 0.12m;
        public decimal ObtenerTotal() => ObtenerSubtotal() + ObtenerIVA() - descuentoGlobal;

        public void AplicarDescuento(decimal porcentaje)
        {
            descuentoGlobal = ObtenerSubtotal() * (porcentaje / 100);
        }

        public VentaMiniModel ObtenerVenta(string usuario, string estacion, FormaPago formaPago)
        {
            return new VentaMiniModel
            {
                Estacion = estacion,
                Fecha = DateTime.Now,
                Usuario = usuario,
                Total = ObtenerTotal(),
                IVA = ObtenerIVA(),
                Items = items.Select(i => new ItemVentaMiniModel
                {
                    ProductoId = i.ProductoId,
                    ProductoNombre = i.ProductoNombre,
                    Categoria = i.Categoria,
                    Cantidad = i.Cantidad,
                    PrecioUnitario = i.PrecioUnitario,
                    Descuento = i.Descuento,
                    HoraAgregado = i.HoraAgregado
                }).ToList(),
                FormaPago = formaPago,
                Estado = EstadoVenta.Completada
            };
        }

        public void Limpiar()
        {
            items.Clear();
            descuentoGlobal = 0;
        }

        public List<ItemVentaMiniModel> ObtenerItems() => items;
    }
}