using System;
using System.Collections.Generic;

namespace OpenPOS.Presentacion.Bolera
{
    public class CanchaBolos
    {
        public int Id { get; set; }
        public string Nombre { get; set; } // Ej: "Cancha 1", "VIP 2"
        public int Numero { get; set; }
        public EstadoCancha Estado { get; set; } = EstadoCancha.Disponible;
        public decimal PrecioPorHora { get; set; } = 25.00m;
        public string JugadorActual { get; set; }
        public DateTime? HoraInicio { get; set; }
        public int MinutosContratados { get; set; }
        public int PuntajeActual { get; set; }
    }

    public class ReservaBolera
    {
        public int Id { get; set; }
        public string ClienteNombre { get; set; }
        public string Telefono { get; set; }
        public int CanchaId { get; set; }
        public DateTime FechaHora { get; set; }
        public int DuracionMinutos { get; set; } = 60;
        public decimal Anticipo { get; set; }
        public EstadoReservaBolera Estado { get; set; } = EstadoReservaBolera.Confirmada;
    }

    public class JugadorRanking
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int PuntajeMaximo { get; set; }
        public int PartidasJugadas { get; set; }
        public DateTime FechaRecord { get; set; } = DateTime.Now;
    }

    public enum EstadoCancha
    {
        Disponible,
        EnJuego,
        Reservada,
        Limpieza,
        Mantenimiento
    }

    public enum EstadoReservaBolera
    {
        Pendiente,
        Confirmada,
        Finalizada,
        Cancelada
    }
}