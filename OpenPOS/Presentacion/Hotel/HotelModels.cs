using System;
using System.Collections.Generic;

namespace OpenPOS.Presentacion.Hotel
{
    public class TipoHabitacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int Capacidad { get; set; }
        public decimal PrecioBase { get; set; }
        public List<ServicioHabitacion> Servicios { get; set; } = new List<ServicioHabitacion>();
    }

    public class Habitacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int TipoHabitacionId { get; set; }
        public TipoHabitacion Tipo { get; set; }
        public EstadoHabitacion Estado { get; set; } = EstadoHabitacion.Disponible;
        public int Piso { get; set; }
        public int Numero { get; set; }
    }

    public class ServicioHabitacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public bool Incluido { get; set; } // Ej: WiFi gratis, toallas pagas
    }

    public class Reserva
    {
        public int Id { get; set; }
        public string ClienteNombre { get; set; }
        public string ClienteDocumento { get; set; }
        public string ClienteTelefono { get; set; }
        public int HabitacionId { get; set; }
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }
        public decimal PrecioTotal { get; set; }
        public EstadoReserva Estado { get; set; } = EstadoReserva.Confirmada;
        public List<ItemReserva> Items { get; set; } = new List<ItemReserva>();
    }

    public class ItemReserva
    {
        public int ServicioId { get; set; }
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Descuento { get; set; }
        public decimal Subtotal => (PrecioUnitario * Cantidad) - Descuento;
    }

    public class CheckIn
    {
        public int Id { get; set; }
        public int HabitacionId { get; set; }
        public DateTime FechaEntrada { get; set; }
        public DateTime? FechaSalida { get; set; }
        public int ClienteId { get; set; }
        public decimal PrecioNoches { get; set; }
        public List<ItemCheckIn> Servicios { get; set; } = new List<ItemCheckIn>();
        public decimal PrecioTotal => PrecioNoches + ObtenerPrecioServicios();
        private decimal ObtenerPrecioServicios()
        {
            decimal total = 0;
            if (Servicios != null)
                foreach (var s in Servicios) total += (s.Precio * s.Cantidad) - s.Descuento;
            return total;
        }
    }

    public class ItemCheckIn
    {
        public int ServicioId { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; } = 1;
        public decimal Descuento { get; set; }
    }

    public class FacturaServicio
    {
        public int Id { get; set; }
        public int CheckInId { get; set; }
        public DateTime Fecha { get; set; }
        public List<ItemFacturaServicio> Items { get; set; } = new List<ItemFacturaServicio>();
        public decimal Total => ObtenerTotal();
        private decimal ObtenerTotal()
        {
            decimal total = 0;
            if (Items != null)
                foreach (var i in Items) total += i.PrecioTotal;
            return total;
        }
    }

    public class ItemFacturaServicio
    {
        public string Descripcion { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal PrecioTotal => PrecioUnitario * Cantidad;
    }

    public enum EstadoHabitacion
    {
        Disponible,
        Ocupada,
        Reservada,
        Limpieza,
        Mantenimiento,
        Cerrada
    }

    public enum EstadoReserva
    {
        Pendiente,
        Confirmada,
        Cancelada,
        Checkin,
        Checkout
    }
}