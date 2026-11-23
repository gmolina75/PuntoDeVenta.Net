using OpenPOS.UI;
using OpenPOS.Presentacion.Bolera;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OpenPOS.Presentacion.Boleteria
{
    public partial class PanelBoleteria : UserControl
    {
        private List<EventoBoleteria> eventos = new List<EventoBoleteria>();
        private List<CanchaBolos> canchasBolera = new List<CanchaBolos>();

        public PanelBoleteria()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
            InitializeEventos();
        }

        private void InitializeEventos()
        {
            eventos.Add(new EventoBoleteria
            {
                Id = 1,
                Nombre = "Concierto Rock",
                FechaEvento = DateTime.Now.AddDays(7),
                CapacidadTotal = 500,
                Ubicacion = "Teatro Municipal",
                Estado = EstadoEventoBoleteria.Activo,
                CodigoEvento = "CR-2026-001"
            });

            eventos.Add(new EventoBoleteria
            {
                Id = 2,
                Nombre = "Obra de Teatro",
                FechaEvento = DateTime.Now.AddDays(3),
                CapacidadTotal = 300,
                Ubicacion = "Teatro Nacional",
                Estado = EstadoEventoBoleteria.Activo,
                CodigoEvento = "OT-2026-002"
            });

            // Agregar secciones con asientos
            eventos[0].Secciones.Add(new SeccionBoleteria
            {
                Id = 1,
                Nombre = "Palco",
                PrecioBase = 100.00m,
                Asientos = new List<AsientoBoleteria>
                {
                    new AsientoBoleteria { Id = 101, Fila = "A", Columna = "1-5" },
                    new AsientoBoleteria { Id = 102, Fila = "A", Columna = "6-10" }
                }
            });

            eventos[0].Secciones.Add(new SeccionBoleteria
            {
                Id = 2,
                Nombre = "Platea",
                PrecioBase = 50.00m,
                Asientos = new List<AsientoBoleteria>
                {
                    new AsientoBoleteria { Id = 201, Fila = "B", Columna = "1-50" }
                }
            });
        }

        public List<EventoBoleteria> ObtenerEventos() => eventos;

        public List<SeccionBoleteria> ObtenerSecciones(int eventoId)
        {
            var evento = eventos.FirstOrDefault(e => e.Id == eventoId);
            return evento?.Secciones ?? new List<SeccionBoleteria>();
        }

        public bool VenderBoleta(int eventoId, List<int> asientosIds, string clienteNombre,
            string clienteDocumento, string telefono, FormaPagoBoleteria formaPago,
            out BoletaBoleteria boleta, out string error)
        {
            boleta = null;
            error = null;

            var evento = eventos.FirstOrDefault(e => e.Id == eventoId);
            if (evento == null)
            {
                error = "Evento no encontrado";
                return false;
            }

            var itemBoletas = new List<ItemBoletaBoleteria>();
            decimal subtotal = 0;

            foreach (var asientoId in asientosIds)
            {
                var asiento = ObtenerAsiento(eventoId, asientoId);
                if (asiento == null || asiento.Estado != EstadoAsientoBoleteria.Disponible)
                {
                    error = "Asiento no disponible";
                    return false;
                }

                asiento.Estado = EstadoAsientoBoleteria.Vendido;

                decimal precio = asiento.PrecioFinal > 0 ? asiento.PrecioFinal : asiento.PrecioBase;

                itemBoletas.Add(new ItemBoletaBoleteria
                {
                    AsientoId = asientoId,
                    Seccion = asiento.SeccionNombre,
                    Asiento = asiento.Fila + asiento.Columna,
                    PrecioBase = precio,
                    PrecioFinal = precio
                });

                subtotal += precio;
            }

            boleta = new BoletaBoleteria
            {
                NumeroBoleta = GenerarNumeroBoleta(),
                EventoId = eventoId,
                Evento = evento,
                FechaVenta = DateTime.Now,
                ClienteNombre = clienteNombre,
                ClienteDocumento = clienteDocumento,
                ClienteTelefono = telefono,
                Asientos = itemBoletas,
                Subtotal = subtotal,
                FormaPago = formaPago,
                Estado = EstadoBoletaBoleteria.Vendida,
                CodigoQR = GenerarCodigoQR()
            };

            return true;
        }

        private AsientoBoleteria ObtenerAsiento(int eventoId, int asientoId)
        {
            var evento = eventos.FirstOrDefault(e => e.Id == eventoId);
            return evento?.Secciones
                .SelectMany(s => s.Asientos)
                .FirstOrDefault(a => a.Id == asientoId);
        }

        private string GenerarNumeroBoleta()
        {
            string prefijo = "B-" + DateTime.Now.ToString("yyyyMMdd");
            int numero = new Random().Next(1000, 9999);
            return prefijo + "-" + numero;
        }

        private string GenerarCodigoQR()
        {
            string guid = Guid.NewGuid().ToString("N");
            return guid.Substring(0, 12).ToUpper();
        }

        public List<ReporteAsistenciaBoleteria> GenerarReporteAsistencia(int eventoId)
        {
            var evento = eventos.FirstOrDefault(e => e.Id == eventoId);
            if (evento == null) return new List<ReporteAsistenciaBoleteria>();

            var secciones = new Dictionary<string, int>();
            foreach (var seccion in evento.Secciones)
            {
                int vendidos = seccion.Asientos.Count(a => a.Estado == EstadoAsientoBoleteria.Vendido);
                secciones[seccion.Nombre] = vendidos;
            }

            return new List<ReporteAsistenciaBoleteria>
            {
                new ReporteAsistenciaBoleteria
                {
                    EventoId = eventoId,
                    EventoNombre = evento.Nombre,
                    Fecha = evento.FechaEvento,
                    TotalBoletas = 100,
                    Asistentes = 85,
                    IngresosTotales = 2500.00m,
                    VentasPorSeccion = secciones
                }
            };
        }
    }

    // Modelos específicos para Boleteria que no usan range operator
    public class EventoBoleteria
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaEvento { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public string Ubicacion { get; set; }
        public int CapacidadTotal { get; set; }
        public EstadoEventoBoleteria Estado { get; set; } = EstadoEventoBoleteria.Activo;
        public List<SeccionBoleteria> Secciones { get; set; } = new List<SeccionBoleteria>();
        public string CodigoEvento { get; set; }
    }

    public class SeccionBoleteria
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal PrecioBase { get; set; }
        public List<AsientoBoleteria> Asientos { get; set; } = new List<AsientoBoleteria>();
    }

    public class AsientoBoleteria
    {
        public int Id { get; set; }
        public int SeccionId { get; set; }
        public string Fila { get; set; }
        public string Columna { get; set; }
        public string SeccionNombre { get; set; }
        public EstadoAsientoBoleteria Estado { get; set; } = EstadoAsientoBoleteria.Disponible;
        public decimal PrecioBase { get; set; }
        public decimal PrecioFinal { get; set; }
    }

    public class BoletaBoleteria
    {
        public string NumeroBoleta { get; set; }
        public int EventoId { get; set; }
        public EventoBoleteria Evento { get; set; }
        public DateTime FechaVenta { get; set; }
        public string ClienteNombre { get; set; }
        public string ClienteDocumento { get; set; }
        public string ClienteTelefono { get; set; }
        public List<ItemBoletaBoleteria> Asientos { get; set; } = new List<ItemBoletaBoleteria>();
        public decimal Subtotal { get; set; }
        public decimal IVA { get; set; } = 0;
        public decimal Servicio { get; set; } = 0;
        public decimal Total => Subtotal + IVA + Servicio;
        public FormaPagoBoleteria FormaPago { get; set; }
        public EstadoBoletaBoleteria Estado { get; set; } = EstadoBoletaBoleteria.Vendida;
        public string CodigoQR { get; set; }
        public DateTime FechaEvento => Evento?.FechaEvento ?? DateTime.MinValue;
    }

    public class ItemBoletaBoleteria
    {
        public int AsientoId { get; set; }
        public string Seccion { get; set; }
        public string Asiento { get; set; }
        public string Descripcion => Seccion + " - Asiento " + Asiento;
        public decimal PrecioBase { get; set; }
        public decimal PrecioFinal { get; set; }
        public decimal Descuento { get; set; } = 0;
        public decimal Subtotal => PrecioFinal - Descuento;
    }

    public class ReporteAsistenciaBoleteria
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

    public enum EstadoEventoBoleteria
    {
        Pendiente,
        Activo,
        Cancelado,
        Finalizado
    }

    public enum EstadoAsientoBoleteria
    {
        Disponible,
        Reservado,
        Vendido,
        Bloqueado
    }

    public enum EstadoBoletaBoleteria
    {
        Vendida,
        Anulada,
        Reimprimida,
        Canjeada
    }

    public enum FormaPagoBoleteria
    {
        Efectivo,
        Tarjeta,
        QR,
        Transferencia,
        Mixta
    }
}