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
    public class BIController : ControllerBase
    {
        private readonly ILogger<BIController> _logger;

        public BIController(ILogger<BIController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Obtiene datos para Business Intelligence
        /// </summary>
        [HttpGet("datos-ventas")]
        public async Task<ActionResult<List<DatosVentas>>> GetDatosVentas([FromQuery] DateTime desde, [FromQuery] DateTime hasta)
        {
            return await AsyncHelper.WithRetry(async () =>
            {
                await Task.Delay(30);
                
                return new List<DatosVentas>
                {
                    new DatosVentas 
                    { 
                        Fecha = DateTime.Today, 
                        Ventas = 1500m, 
                        Transacciones = 45,
                        Promedio = 33.33m,
                        Tipo = "Factura" 
                    },
                    new DatosVentas 
                    { 
                        Fecha = DateTime.Today.AddDays(-1), 
                        Ventas = 1420m, 
                        Transacciones = 42,
                        Promedio = 33.81m,
                        Tipo = "Boleta" 
                    }
                };
            });
        }

        /// <summary>
        /// Obtiene datos de inventario para BI
        /// </summary>
        [HttpGet("datos-inventario")]
        public async Task<ActionResult<List<DatosInventario>>> GetDatosInventario()
        {
            return await AsyncHelper.WithRetry(async () =>
            {
                await Task.Delay(25);
                
                return new List<DatosInventario>
                {
                    new DatosInventario 
                    { 
                        Categoria = "Alimentos", 
                        Productos = 150,
                        StockActual = 450,
                        ValorInventario = 4500m,
                        Rotacion = 4.2
                    },
                    new DatosInventario 
                    { 
                        Categoria = "Bebidas", 
                        Productos = 85,
                        StockActual = 170,
                        ValorInventario = 3400m,
                        Rotacion = 3.8
                    }
                };
            });
        }

        /// <summary>
        /// Exporta datos para análisis externo (CSV, Excel)
        /// </summary>
        [HttpGet("exportar")]
        public async Task<IActionResult> ExportarDatos([FromQuery] string tipo, [FromQuery] DateTime desde, [FromQuery] DateTime hasta, [FromQuery] string formato = "json")
        {
            return await AsyncHelper.WithRetry(async () =>
            {
                await Task.Delay(20);
                
                var datos = tipo switch
                {
                    "ventas" => (object)await GetDatosVentas(desde, hasta),
                    "inventario" => (object)await GetDatosInventario(),
                    "clientes" => new List<DatosCliente>(),
                    "proveedores" => new List<DatosProveedor>(),
                    _ => new { Error = "Tipo de dato no soportado" }
                };

                if (formato.ToLower() == "csv")
                {
                    // Return as CSV (simplified)
                    return Ok(new { Formato = "csv", Datos = datos });
                }

                return Ok(datos);
            });
        }

        /// <summary>
        /// KPIs clave del negocio
        /// </summary>
        [HttpGet("kpis")]
        public async Task<ActionResult<KPIs>> GetKPIs()
        {
            return await AsyncHelper.WithRetry(async () =>
            {
                await Task.Delay(15);
                return new KPIs
                {
                    VentasDiarias = 15000m,
                    VentasSemanales = 105000m,
                    VentasMensuales = 450000m,
                    MargenBruto = 45.5,
                    IngresosClientes = 450,
                    TicketPromedio = 33.33m,
                    productosVendidos = 1200,
                    ClientesNuevos = 45,
                    ClientesRetornados = 312,
                    FulfillmentRate = 98.5
                };
            });
        }
    }

    public class DatosVentas
    {
        public DateTime Fecha { get; set; }
        public decimal Ventas { get; set; }
        public int Transacciones { get; set; }
        public decimal Promedio { get; set; }
        public string Tipo { get; set; } = "";
    }

    public class DatosInventario
    {
        public string Categoria { get; set; } = "";
        public int Productos { get; set; }
        public int StockActual { get; set; }
        public decimal ValorInventario { get; set; }
        public double Rotacion { get; set; }
    }

    public class DatosCliente
    {
        public string Id { get; set; } = "";
        public string Nombre { get; set; } = "";
        public int Ventas { get; set; }
        public decimal Total { get; set; }
        public DateTime UltimaVenta { get; set; }
    }

    public class DatosProveedor
    {
        public string Id { get; set; } = "";
        public string Nombre { get; set; } = "";
        public int Compras { get; set; }
        public decimal Total { get; set; }
        public DateTime UltimaCompra { get; set; }
    }

    public class KPIs
    {
        public decimal VentasDiarias { get; set; }
        public decimal VentasSemanales { get; set; }
        public decimal VentasMensuales { get; set; }
        public decimal MargenBruto { get; set; }
        public int IngresosClientes { get; set; }
        public decimal TicketPromedio { get; set; }
        public int productosVendidos { get; set; }
        public int ClientesNuevos { get; set; }
        public int ClientesRetornados { get; set; }
        public double FulfillmentRate { get; set; }
    }
}
