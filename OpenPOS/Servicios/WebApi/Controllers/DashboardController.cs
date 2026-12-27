using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OpenPOS.Servicios.ServiciosCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OpenPOS.Servicios.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class DashboardController : ControllerBase
    {
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(ILogger<DashboardController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Obtiene estadísticas del dashboard con datos de ventas, stock y finanzas
        /// </summary>
        [HttpGet("estadisticas")]
        public async Task<ActionResult<DashboardEstadisticas>> GetEstadisticas([FromQuery] DateTime? fechaDesde, [FromQuery] DateTime? fechaHasta)
        {
            try
            {
                _logger.LogInformation("Obteniendo estadísticas del dashboard");

                var desde = fechaDesde ?? DateTime.Today.AddDays(-30);
                var hasta = fechaHasta ?? DateTime.Today;

                var stats = await ObtenerEstadisticasAsync(desde, hasta);

                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estadísticas del dashboard");
                return StatusCode(500, new { Error = "Error interno del servidor" });
            }
        }

        /// <summary>
        /// Obtiene alertas de productos bajo mínimo
        /// </summary>
        [HttpGet("alertas/bajo-minimo")]
        public async Task<ActionResult<List<ProductoAlerta>>> GetAlertasBajoMinimo()
        {
            return await AsyncHelper.WithRetry(async () =>
            {
                await Task.Delay(20);
                return new List<ProductoAlerta>
                {
                    new ProductoAlerta { Codigo = "PROD001", Nombre = "Producto ejemplo", StockActual = 5, StockMinimo = 10, PorcentajeStock = 50 },
                    new ProductoAlerta { Codigo = "PROD002", Nombre = "Otro producto", StockActual = 2, StockMinimo = 15, PorcentajeStock = 13.3m }
                };
            });
        }

        /// <summary>
        /// Obtiene top productos vendidos
        /// </summary>
        [HttpGet("top-productos")]
        public async Task<ActionResult<List<ProductoTop>>> GetTopProductos([FromQuery] int limit = 10)
        {
            return await AsyncHelper.WithRetry(async () =>
            {
                await Task.Delay(30);
                return new List<ProductoTop>
                {
                    new ProductoTop { Posicion = 1, Codigo = "PROD001", Nombre = "Producto A", Ventas = 150, Ingresos = 1500m },
                    new ProductoTop { Posicion = 2, Codigo = "PROD002", Nombre = "Producto B", Ventas = 120, Ingresos = 1200m }
                };
            });
        }

        /// <summary>
        /// Obtiene resumen financiero
        /// </summary>
        [HttpGet("financiero")]
        public async Task<ActionResult<ResumenFinanciero>> GetResumenFinanciero([FromQuery] DateTime? fechaDesde, [FromQuery] DateTime? fechaHasta)
        {
            return await AsyncHelper.WithRetry(async () =>
            {
                var desde = fechaDesde ?? DateTime.Today.AddDays(-30);
                var hasta = fechaHasta ?? DateTime.Today;

                await Task.Delay(40);
                return new ResumenFinanciero
                {
                    VentasNetas = 15000m,
                    Ingresos = 14500m,
                    Egresos = 3200m,
                    Utilidad = 11300m,
                    MargenUtilidad = 76.0
                };
            });
        }

        private async Task<DashboardEstadisticas> ObtenerEstadisticasAsync(DateTime desde, DateTime hasta)
        {
            return await Task.Run(() =>
            {
                return new DashboardEstadisticas
                {
                    VentasTotales = 150000m,
                    VentasMensuales = 15000m,
                    ProductosTotales = 1250,
                    ClientesTotales = 350,
                    CajaAbierta = "Caja 1",
                    TurnoActivo = "09:30 - 14:00",
                    FechaActualizacion = DateTime.UtcNow,
                    ProductosBajoMinimo = 25,
                    VentasPorTipo = new Dictionary<string, decimal>
                    {
                        ["Factura"] = 8000m,
                        ["Boleta"] = 7000m,
                        ["Ticket"] = 5000m
                    }
                };
            });
        }
    }

    public class DashboardEstadisticas
    {
        public decimal VentasTotales { get; set; }
        public decimal VentasMensuales { get; set; }
        public int ProductosTotales { get; set; }
        public int ClientesTotales { get; set; }
        public string CajaAbierta { get; set; } = "";
        public string TurnoActivo { get; set; } = "";
        public DateTime FechaActualizacion { get; set; }
        public int ProductosBajoMinimo { get; set; }
        public Dictionary<string, decimal> VentasPorTipo { get; set; } = new Dictionary<string, decimal>();
    }

    public class ProductoAlerta
    {
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public decimal PorcentajeStock { get; set; }
    }

    public class ProductoTop
    {
        public int Posicion { get; set; }
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public int Ventas { get; set; }
        public decimal Ingresos { get; set; }
    }

    public class ResumenFinanciero
    {
        public decimal VentasNetas { get; set; }
        public decimal Ingresos { get; set; }
        public decimal Egresos { get; set; }
        public decimal Utilidad { get; set; }
        public decimal MargenUtilidad { get; set; }
    }
}
