using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace OpenPOS.Presentacion.Minimarket
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Codigo { get; set; }
        public int Orden { get; set; }
        public bool Activa { get; set; } = true;
    }

    public class ProductoMini
    {
        public int Id { get; set; }
        public string CodigoDeBarras { get; set; }
        public string CodigoInterno { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; }
        public decimal PrecioVenta { get; set; }
        public decimal PrecioVenta2x1 { get; set; }
        public decimal PrecioEspecial { get; set; }
        public DateTime FechaEspecial { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public int PuntoReorden { get; set; }
        public string UnidadMedida { get; set; } = "Unidad";
        public string Precipiteo { get; set; }
        public bool EsPerecedero { get; set; }
        public bool Controlado { get; set; }
        public string ProveedorPrincipal { get; set; }
        public decimal CostoPromedio { get; set; }
        public string Marca { get; set; }
        public string Presentacion { get; set; }
        public bool ConDescuento => PrecioEspecial > 0 && FechaEspecial > DateTime.Now;
        public bool BajoStock => StockActual <= StockMinimo;
        public bool Reorden => StockActual <= PuntoReorden;
        public string PrecioMostrar => ConDescuento ? $"{((decimal)(PrecioVenta * 0.75m)):C} -> {PrecioEspecial:C}" : PrecioVenta.ToString("C");
    }

    public class Proveedor
    {
        public int Id { get; set; }
        public string RUC { get; set; }
        public string Nombre { get; set; }
        public string Contacto { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
        public string PaginaWeb { get; set; }
        public List<ProductoMini> Productos { get; set; } = new List<ProductoMini>();
        public bool Activo { get; set; } = true;
    }

    public class Compra
    {
        public int Id { get; set; }
        public int ProveedorId { get; set; }
        public Proveedor Proveedor { get; set; }
        public DateTime Fecha { get; set; }
        public string NumeroFactura { get; set; }
        public decimal Total { get; set; }
        public decimal IVA { get; set; }
        public decimal Subtotal => Total - IVA;
        public EstadoCompra Estado { get; set; } = EstadoCompra.Pendiente;
        public List<DetalleCompra> Detalles { get; set; } = new List<DetalleCompra>();
    }

    public class DetalleCompra
    {
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Descuento { get; set; }
        public decimal Subtotal => (PrecioUnitario * Cantidad) - Descuento;
    }

    public class VentaMiniModel
    {
        public int Id { get; set; }
        public string Estacion { get; set; }
        public DateTime Fecha { get; set; }
        public string Usuario { get; set; }
        public decimal Total { get; set; }
        public decimal IVA { get; set; }
        public decimal Subtotal => Total - IVA;
        public List<ItemVentaMiniModel> Items { get; set; } = new List<ItemVentaMiniModel>();
        public FormaPago FormaPago { get; set; }
        public EstadoVenta Estado { get; set; } = EstadoVenta.Completada;
    }

    public class ItemVentaMiniModel
    {
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; }
        public string Categoria { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Descuento { get; set; }
        public decimal Total => (PrecioUnitario * Cantidad) - Descuento;
        public DateTime HoraAgregado { get; set; } = DateTime.Now;
    }

    public class Zona
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public List<ProductoMini> Productos { get; set; } = new List<ProductoMini>();
    }

    public class PrecioPromocional
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public decimal PrecioOferta { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Tipo { get; set; }
        public bool Activo => DateTime.Now >= FechaInicio && DateTime.Now <= FechaFin;
    }

    public class ReporteRotacion
    {
        public DateTime Fecha { get; set; }
        public int ProductoId { get; set; }
        public string Nombre { get; set; }
        public int CantidadVendida { get; set; }
        public decimal Ingresos { get; set; }
        public decimal Margen { get; set; }
        public string Zona { get; set; }
        public TipoRotacion TipoRotacion { get; set; }
    }

    public enum EstadoCompra
    {
        Pendiente,
        Recibida,
        Parcial,
        Cancelada
    }

    public enum EstadoVenta
    {
        Completada,
        Pendiente,
        Anulada
    }

    public enum FormaPago
    {
        Efectivo,
        Tarjeta,
        QR,
        Transferencia,
        Mixta
    }

    public enum TipoRotacion
    {
        [Description("Alta Rotación")]
        Alta,
        [Description("Media Rotación")]
        Media,
        [Description("Baja Rotación")]
        Baja
    }
}