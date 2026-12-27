using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace OpenPOS.Servicios.WebApi.Hubs
{
    /// <summary>
    /// SignalR Hub for real-time dashboard updates
    /// Provides real-time notifications for sales, inventory, and system events
    /// </summary>
    public class DashboardHub : Hub
    {
        private readonly ILogger<DashboardHub> _logger;

        public DashboardHub(ILogger<DashboardHub> logger)
        {
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            _logger.LogInformation("Cliente conectado: {ConnectionId}", Context.ConnectionId);
            await Groups.AddToGroupAsync(Context.ConnectionId, "Dashboard");
            await Clients.Caller.SendAsync("connected", new { ConnectionId = Context.ConnectionId, Timestamp = DateTime.UtcNow });
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _logger.LogInformation("Cliente desconectado: {ConnectionId}", Context.ConnectionId);
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "Dashboard");
        }

        /// <summary>
        /// Notifica una nueva venta en tiempo real
        /// </summary>
        public async Task NotifyNuevaVenta(VentaRealtime venta)
        {
            await Clients.Group("Dashboard").SendAsync("nuevaVenta", venta);
            _logger.LogInformation("Notificación de nueva venta: {VentaId}", venta.VentaId);
        }

        /// <summary>
        /// Actualiza inventario en tiempo real
        /// </summary>
        public async Task NotifyInventarioActualizado(string productoId, int stockActual)
        {
            await Clients.Group("Dashboard").SendAsync("inventarioActualizado", new
            {
                ProductoId = productoId,
                StockActual = stockActual,
                Timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Notifica alerta de bajo stock
        /// </summary>
        public async Task NotifyAlertaBajoStock(string productoId, string nombre, int stockActual, int stockMinimo)
        {
            await Clients.Group("Dashboard").SendAsync("alertaBajoStock", new
            {
                ProductoId = productoId,
                Nombre = nombre,
                StockActual = stockActual,
                StockMinimo = stockMinimo,
                Timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Notifica apertura/cierre de caja
        /// </summary>
        public async Task NotifyEstadoCaja(CajaRealtime estado)
        {
            await Clients.Group("Dashboard").SendAsync("estadoCaja", estado);
        }

        /// <summary>
        /// Envía actualización de dashboard a todos los clientes
        /// </summary>
        public async Task BroadcastActualizacion(DashboardUpdate update)
        {
            await Clients.Group("Dashboard").SendAsync("actualizacionDashboard", update);
        }

        /// <summary>
        /// Suscribe a actualizaciones del sistema
        /// </summary>
        public async Task Suscribirse(string usuarioId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Usuario-{usuarioId}");
            await Clients.Caller.SendAsync("suscripcionConfirmada", new { UsuarioId = usuarioId });
        }
    }

    public class VentaRealtime
    {
        public int VentaId { get; set; }
        public decimal Total { get; set; }
        public string Usuario { get; set; } = "";
        public DateTime Fecha { get; set; }
        public int ItemCount { get; set; }
    }

    public class CajaRealtime
    {
        public int CajaId { get; set; }
        public string Estado { get; set; } = ""; // "Abierta", "Cerrada", "Cerada"
        public string Usuario { get; set; } = "";
        public DateTime FechaApertura { get; set; }
        public DateTime? FechaCierre { get; set; }
        public decimal TotalVentas { get; set; }
    }

    public class DashboardUpdate
    {
        public DateTime Timestamp { get; set; }
        public string Tipo { get; set; } = "";
        public string Mensaje { get; set; } = "";
        public object? Datos { get; set; }
    }
}
