using OpenPOS.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OpenPOS.Presentacion.Bolera
{
    public partial class PanelCanchas : UserControl
    {
        private List<CanchaBolos> canchas = new List<CanchaBolos>();

        public PanelCanchas()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
            InitializeCanchas();
        }

        private void InitializeCanchas()
        {
            // 12 canchas de bolos típicas
            for (int i = 1; i <= 12; i++)
            {
                canchas.Add(new CanchaBolos
                {
                    Id = i,
                    Nombre = $"Cancha {i}",
                    Numero = i,
                    PrecioPorHora = i <= 4 ? 25.00m : 35.00m, // Canchas VIP más caras
                    Estado = EstadoCancha.Disponible
                });
            }
        }

        public List<CanchaBolos> ObtenerCanchas() => canchas;

        public bool ReservarCancha(int canchaId, string clienteNombre, int minutos, decimal anticipo)
        {
            var cancha = canchas.FirstOrDefault(c => c.Id == canchaId);
            if (cancha == null) return false;
            if (cancha.Estado != EstadoCancha.Disponible) return false;

            cancha.Estado = EstadoCancha.Reservada;
            cancha.JugadorActual = clienteNombre;
            cancha.HoraInicio = DateTime.Now;
            cancha.MinutosContratados = minutos;
            return true;
        }

        public bool IniciarJuego(int canchaId)
        {
            var cancha = canchas.FirstOrDefault(c => c.Id == canchaId);
            if (cancha == null) return false;
            if (cancha.Estado != EstadoCancha.Reservada) return false;

            cancha.Estado = EstadoCancha.EnJuego;
            return true;
        }

        public bool FinalizarJuego(int canchaId, int puntaje)
        {
            var cancha = canchas.FirstOrDefault(c => c.Id == canchaId);
            if (cancha == null) return false;

            cancha.Estado = EstadoCancha.Limpieza;
            cancha.PuntajeActual = puntaje;
            return true;
        }

        public bool LiberarCancha(int canchaId)
        {
            var cancha = canchas.FirstOrDefault(c => c.Id == canchaId);
            if (cancha == null) return false;

            cancha.Estado = EstadoCancha.Disponible;
            cancha.JugadorActual = null;
            cancha.HoraInicio = null;
            cancha.MinutosContratados = 0;
            cancha.PuntajeActual = 0;
            return true;
        }

        public List<JugadorRanking> ObtenerRanking()
        {
            var random = new Random();
            var ranking = new List<JugadorRanking>();
            
            // Simulación del ranking
            for (int i = 1; i <= 10; i++)
            {
                ranking.Add(new JugadorRanking
                {
                    Id = i,
                    Nombre = $"Jugador {i}",
                    PuntajeMaximo = new[] { 300, 285, 270, 258, 245, 232, 220, 210, 200, 190 }[i - 1],
                    PartidasJugadas = random.Next(50, 200),
                    FechaRecord = DateTime.Now.AddDays(-random.Next(1, 365))
                });
            }

            return ranking.OrderByDescending(j => j.PuntajeMaximo).ToList();
        }
    }
}