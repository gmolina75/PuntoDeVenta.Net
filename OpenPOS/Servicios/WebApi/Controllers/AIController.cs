using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OpenPOS.Servicios.ServiciosCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace OpenPOS.Servicios.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AIController : ControllerBase
    {
        private readonly ILogger<AIController> _logger;
        private readonly PrediccionService _prediccionService;

        public AIController(ILogger<AIController> logger)
        {
            _logger = logger;
            _prediccionService = new PrediccionService();
            _prediccionService.Initialize();
        }

        /// <summary>
        /// Predice ventas futuras basado en datos históricos y factores externos.
        /// </summary>
        /// <remarks>
        /// Utiliza algoritmos ML multi-factor ensemble con detección festiva y ajuste climático.
        /// </remarks>
        [HttpPost("prediccion/ventas")]
        [ProducesResponseType(typeof(PrediccionVentas), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<ActionResult<PrediccionVentas>> PredecirVentas([FromBody] PeticionPrediccion request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _logger.LogInformation("[AI] Solicitud de predicción de ventas recibida");
            
            var parametros = new ParametrosPrediccion
            {
                FechaBase = request.FechaBase,
                VentasHistoricas = request.VentasHistoricas,
                Producto = request.Producto,
                Canal = request.Canal,
                PromocionesActivas = request.PromocionesActivas,
                TemperaturaPromedio = request.TemperaturaPromedio
            };

            var prediccion = await _prediccionService.PredecirVentasAsync(parametros);
            return Ok(prediccion);
        }

        /// <summary>
        /// Obtiene recomendaciones de productos basadas en el análisis de compras previas.
        /// </summary>
        /// <remarks>
        /// Utiliza algoritmos de filtrado colaborativo y análisis de categorías.
        /// </remarks>
        [HttpPost("recomendaciones")]
        [ProducesResponseType(typeof(List<ProductoRecomendado>), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<ActionResult<List<ProductoRecomendado>>> ObtenerRecomendaciones([FromBody] PeticionRecomendacion request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _logger.LogInformation("[AI] Solicitud de recomendaciones recibida");
            var recomendados = await _prediccionService.RecomendarProductosAsync(request);
            return Ok(recomendados);
        }

        [HttpPost("optimizacion/precio")]
        public async Task<ActionResult<OptimizacionPrecio>> OptimizarPrecio([FromBody] PrecioOptimizationRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _logger.LogInformation("[AI] Solicitud de optimización de precio recibida");
            var resultado = await _prediccionService.OptimizarPrecioAsync(request);
            return Ok(resultado);
        }

        [HttpPost("analisis/inventario")]
        public async Task<ActionResult<AnalisisInventario>> AnalizarInventario([FromBody] List<ProductoInventario> productos)
        {
            if (productos == null || productos.Count == 0)
                return BadRequest("Se requiere al menos un producto");

            _logger.LogInformation("[AI] Análisis de inventario recibido");
            var analisis = await _prediccionService.AnalizarInventarioAsync(productos);
            return Ok(analisis);
        }

        [HttpPost("detectar/anomalias")]
        public async Task<ActionResult<List<Anomalia>>> DetectarAnomalias([FromBody] DatosVentasHistoricas datos)
        {
            if (datos == null || datos.VentasDiarias == null || datos.VentasDiarias.Count == 0)
                return BadRequest("Se requieren datos de ventas válidos");

            var anomalias = await DeteccionAnomaliasAI(datos);
            return Ok(anomalias);
        }

        [HttpPost("clasificacion/productos")]
        public async Task<ActionResult<List<ProductoClasificado>>> ClasificarProductos([FromBody] List<ProductoBasico> productos)
        {
            if (productos == null || productos.Count == 0)
                return BadRequest("Se requiere al menos un producto");

            var clasificados = await ClasificacionProductosAI(productos);
            return Ok(clasificados);
        }

        [HttpPost("prevision/stock")]
        public async Task<ActionResult<List<PrevisionStock>>> PreverStock([FromBody] List<ProductoInventario> productos)
        {
            if (productos == null || productos.Count == 0)
                return BadRequest("Se requiere al menos un producto");

            var previsiones = await PrevisionStockAI(productos);
            return Ok(previsiones);
        }

        private async Task<List<Anomalia>> DeteccionAnomaliasAI(DatosVentasHistoricas datos)
        {
            await Task.Delay(30);
            var anomalias = new List<Anomalia>();
            var promedio = datos.VentasDiarias.Count > 0 ? datos.VentasDiarias.Average() : 0;
            var desviacion = datos.VentasDiarias.Count > 1 
                ? Math.Sqrt(datos.VentasDiarias.Average(v => Math.Pow((double)(v - promedio), 2))) : 0;
            
            for (int i = 0; i < datos.VentasDiarias.Count; i++)
            {
                var venta = datos.VentasDiarias[i];
                var zScore = Math.Abs((double)venta - promedio) / (desviacion > 0 ? desviacion : 1);
                
                if (zScore > 2.0)
                {
                    anomalias.Add(new Anomalia
                    {
                        Fecha = datos.Fechas[i],
                        Valor = venta,
                        Tipo = venta > promedio ? "outlier_alto" : "outlier_bajo",
                        Gravedad = zScore > 3.0 ? "alta" : "media",
                        Mensaje = venta > promedio 
                            ? $"Venta anormalmente alta ({venta:C}) - posible fraude o error"
                            : $"Venta anormalmente baja ({venta:C}) - posible problema de sistema"
                    });
                }
            }
            return anomalias;
        }

        private async Task<List<ProductoClasificado>> ClasificacionProductosAI(List<ProductoBasico> productos)
        {
            await Task.Delay(25);
            return productos.Select(p => new ProductoClasificado
            {
                Codigo = p.Codigo,
                Nombre = p.Nombre,
                Precio = p.Precio,
                CategoriaIA = DeterminarCategoriaAI(p),
                Segmento = DeterminarSegmentoAI(p.Precio),
                NivelPopularidad = CalcularPopularidadAI(p),
                PrecioRecomendado = CalcularPrecioRecomendadoAI(p)
            }).ToList();
        }

        private async Task<List<PrevisionStock>> PrevisionStockAI(List<ProductoInventario> productos)
        {
            await Task.Delay(30);
            return productos.Select(p => new PrevisionStock
            {
                Codigo = p.Codigo,
                Nombre = p.Nombre,
                StockActual = p.Stock,
                StockPrevisto = CalcularPrevisionStockAI(p),
                FechaPrevisualizacion = DateTime.Today.AddDays(7),
                AccionRecomendada = DeterminarAccionStockAI(p),
                Razon = DeterminarRazonStockAI(p)
            }).ToList();
        }

        private string DeterminarCategoriaAI(ProductoBasico p) => p.Nombre.ToLower().Contains("aceite") ? "Alimentos" : "Otros";
        private string DeterminarSegmentoAI(decimal precio) => precio > 50 ? "Premium" : precio > 20 ? "Media" : "Económica";
        private int CalcularPopularidadAI(ProductoBasico p) => 85;
        private decimal CalcularPrecioRecomendadoAI(ProductoBasico p) => Math.Round(p.Precio * (decimal)0.95m, 2);
        private int CalcularPrevisionStockAI(ProductoInventario p) => p.Stock - (p.VentasMensuales / 30) * 7;
        private string DeterminarAccionStockAI(ProductoInventario p) => p.Stock < p.StockMinimo ? "Reordenar" : "Mantener";
        private string DeterminarRazonStockAI(ProductoInventario p) => p.Stock < p.StockMinimo ? "Bajo stock - necesario reabastecer" : "Stock adecuado";

        // DTOs
        public class PeticionPrediccion
        {
            [Required]
            public DateTime FechaBase { get; set; }
            
            [Required]
            public List<decimal> VentasHistoricas { get; set; } = new List<decimal>();
            
            [StringLength(100)]
            public string Producto { get; set; } = "";
            
            [StringLength(50)]
            public string Canal { get; set; } = "";
            
            [Range(0, 100)]
            public int PromocionesActivas { get; set; }
            
            [Range(-50, 50)]
            public decimal TemperaturaPromedio { get; set; }
        }

        public class PeticionRecomendacion
        {
            [Required]
            public List<ProductoBasico> ProductosSComprados { get; set; } = new List<ProductoBasico>();
            
            [StringLength(50)]
            public string Categoria { get; set; } = "";
            
            [Range(1, 20)]
            public int Limite { get; set; } = 5;
        }

        public class PrecioOptimizationRequest
        {
            [Required]
            public decimal PrecioActual { get; set; }
            
            [Required]
            public decimal DemandaHistorica { get; set; }
            
            [Range(-5, 5)]
            public double Elasticidad { get; set; }
        }

        public class DatosVentasHistoricas
        {
            [Required]
            public List<DateTime> Fechas { get; set; } = new List<DateTime>();
            
            [Required]
            public List<decimal> VentasDiarias { get; set; } = new List<decimal>();
        }

        public class ProductoBasico
        {
            [Required]
            [StringLength(50)]
            public string Codigo { get; set; } = "";
            
            [Required]
            [StringLength(200)]
            public string Nombre { get; set; } = "";
            
            [Required]
            public decimal Precio { get; set; }
        }

        public class Anomalia
        {
            public DateTime Fecha { get; set; }
            public decimal Valor { get; set; }
            public string Tipo { get; set; } = "";
            public string Gravedad { get; set; } = "";
            public string Mensaje { get; set; } = "";
        }

        public class ProductoClasificado
        {
            public string Codigo { get; set; } = "";
            public string Nombre { get; set; } = "";
            public decimal Precio { get; set; }
            public string CategoriaIA { get; set; } = "";
            public string Segmento { get; set; } = "";
            public int NivelPopularidad { get; set; }
            public decimal PrecioRecomendado { get; set; }
        }

        public class PrevisionStock
        {
            public string Codigo { get; set; } = "";
            public string Nombre { get; set; } = "";
            public int StockActual { get; set; }
            public int StockPrevisto { get; set; }
            public DateTime FechaPrevisualizacion { get; set; }
            public string AccionRecomendada { get; set; } = "";
            public string Razon { get; set; } = "";
        }
    }
}
