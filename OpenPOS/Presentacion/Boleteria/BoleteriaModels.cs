using System;
using System.Collections.Generic;

namespace OpenPOS.Presentacion.Boleteria
{
    public class Evento
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaEvento { get; set; }
        public DateTime HoraInicio { get; set; }
        public DateTime HoraFin { get; set; }
        public string Ubicacion { get; set; }
        public int CapacidadTotal { get; set; }
        public EstadoEvento Estado { get; set; } = EstadoEvento.Activo;
        public List<Seccion> Secciones { get; set; } = new List<Seccion>();
        public List<string> Imagenes { get; set; } = new List<string>();
        public bool RequiereAsiento { get; set; } = true;
        public bool RequierePagoAnticipado { get; set; } = false;
        public string CodigoEvento { get; set; } // Código único para QR
    }

    public class Seccion
    {
        public int Id { get; set; }
        public string Nombre { get; set; } // "Palco", "Platea", "FILA A"
        public string Descripcion { get; set; }
        public decimal PrecioBase { get; set; }
        public int Capacidad { get; set; }
        public TipoSeccion Tipo { get; set; }
        public List<Asiento> Asientos { get; set; } = new List<Asiento>();
    }

    public class Asiento
    {
        public int Id { get; set; }
        public string SeccionId { get; set; }
        public int Numero { get; set; } // "A-1", "B-15", "1A", "15B"
        public string Fila { get; set; }
        public string Columna { get; set; }
        public EstadoAsiento Estado { get; set; } = EstadoAsiento.Disponible;
        public decimal? PrecioEspecial { get; set; }
        public string Notas { get; set; } // "Acceso discapacitados", "Ventana", etc.
    }

    public class Boleta
    {
        public string NumeroBoleta { get; set; } // Generado automáticamente
        public int EventoId { get; set; }
        public Evento Evento { get; set; }
        public DateTime FechaVenta { get; set; }
        public string ClienteNombre { get; set; }
        public string ClienteDocumento { get; set; }
        public string ClienteTelefono { get; set; }
        public string ClienteEmail { get; set; }
        public List<ItemBoleta> Asientos { get; set; } = new List<ItemBoleta>();
        public decimal Subtotal { get; set; }
        public decimal IVA { get; set; } = 0;
        public decimal Servicio { get; set; } = 0; // 10% convenio
        public decimal Total => Subtotal + IVA + Servicio;
        public FormaPago FormaPago { get; set; }
        public EstadoBoleta Estado { get; set; } = EstadoBoleta.Vendida;
        public string CodigoQR { get; set; } // Para acceso
        public DateTime FechaEvento => Evento?.FechaEvento ?? DateTime.MinValue;
    }

    public class ItemBoleta
    {
        public int AsientoId { get; set; }
        public string Seccion { get; set; }
        public string Asiento { get; set; }
        public string Descripcion => $"{Seccion} - Asiento {Asiento}";
        public decimal PrecioBase { get; set; }
        public decimal PrecioFinal { get; set; }
        public decimal Descuento { get; set; } = 0;
        public decimal Subtotal => PrecioFinal - Descuento;
    }

    public class VentaBoleteria
    {
        public int Id { get; set; }
        public string Usuario { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public List<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
        public EstadoVentaBoleteria Estado { get; set; } = EstadoVentaBoleteria.Completada;
    }

    public class DetalleVenta
    {
        public int EventoId { get; set; }
        public int AsientoId { get; set; }
        public decimal Precio { get; set; }
        public decimal Descuento { get; set; }
    }

    public enum EstadoEvento
    {
        Pendiente,
        Activo,
        Cancelado,
        Finalizado
    }

    public enum EstadoAsiento
    {
        Disponible,
        Reservado,
        Vendido,
        Bloqueado, // VIP reservar, accesibilidad, etc.
        Limpieza
    }

    public enum TipoSeccion
    {
        Palco,
        Platea,
        Barrera,
        General,
        Accesibilidad,
        VIP
    }

    public enum FormaPago
    {
        Efectivo,
        Tarjeta,
        QR,
        Transferencia,
        Mixta
    }

    public enum EstadoBoleta
    {
        Vendida,
        Anulada,
        Reimresa,
        Canjeada
    }

    public enum EstadoVentaBoleteria
    {
        Completada,
        Pendiente,
        Anulada
    }

    // Modelo para reporting y analytics
    public class ReporteAsistencia
    {
        public int EventoId { get; set; }
        public string EventoNombre { get; set; }
        public DateTime Fecha { get; set; }
        public int TotalBoletas { get; set; }
        public int Asistentes { get; set; }
        public decimal IngresosTotales { get; set; }
        public decimal Ocupacion => TotalBoletas > 0 ? (decimal)Asistentes / TotalBoletas * 100 : 0;
        public Dictionary<string, int> VentasPorSeccion { get; set; } = new Dictionary<string, int>();
    }
}