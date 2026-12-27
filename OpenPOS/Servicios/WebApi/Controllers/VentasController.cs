using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OpenPOS.Servicios.ServiciosCore;
using OpenPOS.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OpenPOS.Servicios.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class VentasController : ControllerBase
    {
        private readonly ILogger<VentasController> _logger;
        private readonly SqlVentasRepository _ventasRepository;

        public VentasController(ILogger<VentasController> logger)
        {
            _logger = logger;
            _ventasRepository = new SqlVentasRepository();
        }

        /// <summary>
        /// Obtiene lista de ventas con filtros
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VentaDto>>> Get([FromQuery] DateTime? fechaDesde, [FromQuery] DateTime? fechaHasta)
        {
            try
            {
                _logger.LogInformation("Obteniendo ventas - Fecha desde: {FechaDesde}, hasta: {FechaHasta}", fechaDesde, fechaHasta);

                var ventas = await _ventasRepository.ObtenerVentasAsync(fechaDesde, fechaHasta);
                
                var dto = ventas.Select(v => new VentaDto
                {
                    Id = v.Id,
                    Fecha = v.Fecha,
                    Usuario = v.Usuario,
                    Total = v.Total,
                    ItemCount = v.ItemCount
                });

                _logger.LogInformation("Se obtuvieron {Count} ventas", dto.Count());
                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener ventas");
                return StatusCode(500, new { Error = "Error interno del servidor", Detalle = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene una venta por ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<VentaDto>> Get(int id)
        {
            try
            {
                _logger.LogInformation("Obteniendo venta {Id}", id);

                var venta = await _ventasRepository.ObtenerPorIdAsync(id);
                if (venta == null)
                    return NotFound(new { Error = "Venta no encontrada" });

                var dto = new VentaDto
                {
                    Id = venta.Id,
                    Fecha = venta.Fecha,
                    Usuario = venta.Usuario,
                    Total = venta.Total,
                    ItemCount = venta.ItemCount
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener venta {Id}", id);
                return StatusCode(500, new { Error = "Error interno del servidor", Detalle = ex.Message });
            }
        }

        /// <summary>
        /// Crea una nueva venta
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ServiceResult>> Create([FromBody] CrearVentaRequest request)
        {
            try
            {
                _logger.LogInformation("Creando venta para usuario {Usuario}", request.Usuario);

                if (string.IsNullOrWhiteSpace(request.Usuario))
                    return BadRequest(new { Error = "El usuario es requerido" });

                var result = await AsyncHelper.WithRetry(async () =>
                {
                    // Simular creación de venta
                    await Task.Delay(10); // Simular operación async
                    return ServiceResult.Ok("Venta creada correctamente");
                });

                _logger.LogInformation("Venta creada exitosamente");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear venta");
                return StatusCode(500, ServiceResult.Error("Error al crear venta", ex));
            }
        }

        /// <summary>
        /// Actualiza una venta existente
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ServiceResult>> Update(int id, [FromBody] ActualizarVentaRequest request)
        {
            try
            {
                _logger.LogInformation("Actualizando venta {Id}", id);

                var result = await AsyncHelper.WithRetry(async () =>
                {
                    // Simular actualización
                    await Task.Delay(10); // Simular operación async
                    return ServiceResult.Ok("Venta actualizada correctamente");
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar venta {Id}", id);
                return StatusCode(500, ServiceResult.Error("Error al actualizar venta", ex));
            }
        }

        /// <summary>
        /// Elimina una venta
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ServiceResult>> Delete(int id)
        {
            try
            {
                _logger.LogInformation("Eliminando venta {Id}", id);

                var result = await AsyncHelper.WithRetry(async () =>
                {
                    await Task.Delay(10); // Simular operación async
                    return ServiceResult.Ok("Venta eliminada correctamente");
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar venta {Id}", id);
                return StatusCode(500, ServiceResult.Error("Error al eliminar venta", ex));
            }
        }

        /// <summary>
        /// Busca ventas por producto
        /// </summary>
        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<VentaDto>>> SearchByProduct([FromQuery] string producto, [FromQuery] DateTime? fechaDesde, [FromQuery] DateTime? fechaHasta)
        {
            try
            {
                _logger.LogInformation("Buscando ventas por producto '{Producto}'", producto);

                var ventas = await _ventasRepository.BuscarPorProductoAsync(producto, fechaDesde, fechaHasta);
                
                var dto = ventas.Select(v => new VentaDto
                {
                    Id = v.Id,
                    Fecha = v.Fecha,
                    Usuario = v.Usuario,
                    Total = v.Total,
                    ItemCount = v.ItemCount
                });

                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al buscar ventas por producto '{Producto}'", producto);
                return StatusCode(500, new { Error = "Error interno del servidor" });
            }
        }
    }

    public class VentaDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Usuario { get; set; } = "";
        public decimal Total { get; set; }
        public int ItemCount { get; set; }
    }

    public class CrearVentaRequest
    {
        public string Usuario { get; set; } = "";
        public string ItemsJson { get; set; } = "";
        public string FormaPago { get; set; } = "Efectivo";
    }

    public class ActualizarVentaRequest
    {
        public int VentaId { get; set; }
        public string Observaciones { get; set; } = "";
    }
}
