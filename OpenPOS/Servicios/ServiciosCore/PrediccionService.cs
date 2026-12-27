using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpenPOS.Logging;

namespace OpenPOS.Servicios.ServiciosCore
{
    /// <summary>
    /// Service for sales prediction using simple ML algorithms
    /// Future enhancement: integrate with ML.NET for advanced predictions
    /// </summary>
    public class PrediccionService : IServiceBase
    {
        private bool _disposed = false;
        public bool IsDisposed => _disposed;
        public event EventHandler Disposed;

        public string ModeloActual { get; set; } = "SimpleMovilidad";
        public DateTime FechaEntrenamiento { get; set; } = DateTime.MinValue;
        public double PrecisionModelo { get; set; } = 0.0;

        public void Initialize()
        {
            SerilogHelper.Logger?.Information("Inicializando PrediccionService con modelo: {Modelo}", ModeloActual);
        }

        public async Task<PrediccionVentas> PredecirVentasAsync(ParametrosPrediccion parametros)
        {
            return await AsyncHelper.WithRetry(async () =>
            {
                await Task.Delay(50);
                
                // Simple prediction algorithm based on historical data
                var prediccion = CalcularPrediccion(parametros);
                
                SerilogHelper.Logger?.Information(
                    "Predicción generada: venta esperada {Monto} para {Fecha}", 
                    prediccion.VentaEsperada, prediccion.FechaPrediccion);
                
                return prediccion;
            });
        }

        private PrediccionVentas CalcularPrediccion(ParametrosPrediccion parametros)
        {
            // Historical average based prediction
            var promedioDiario = parametros.VentasHistoricas.Average();
            var tendencia = parametros.VentasHistoricas.Count > 7 
                ? (parametros.VentasHistoricas.Last() - parametros.VentasHistoricas.First()) / parametros.VentasHistoricas.Count
                : 0;

            // Apply trend and seasonality
            var factorTemporada = ObtenerFactorTemporada(parametros.FechaBase);
            var diaSemanaFactor = ObtenerFactorDiaSemana(parametros.FechaBase.DayOfWeek);

            var ventaEsperada = (promedioDiario + tendencia) * factorTemporada * diaSemanaFactor;

            return new PrediccionVentas
            {
                FechaPrediccion = parametros.FechaBase.AddDays(1),
                VentaEsperada = Math.Round(ventaEsperada, 2),
                LimiteInferior = Math.Round(ventaEsperada * 0.85, 2),
                LimiteSuperior = Math.Round(ventaEsperada * 1.15, 2),
                Confiabilidad = Math.Min(parametros.VentasHistoricas.Count / 30.0, 1.0),
                Factores = new Dictionary<string, object>
                {
                    ["PromedioHistorico"] = promedioDiario,
                    ["Tendencia"] = tendencia,
                    ["FactorTemporada"] = factorTemporada,
                    ["FactorDiaSemana"] = diaSemanaFactor
                }
            };
        }

        private double ObtenerFactorTemporada(DateTime fecha)
        {
            // Christmas period
            if (fecha.Month == 12 && fecha.Day >= 15) return 1.5;
            
            // Black Friday (last week of November)
            if (fecha.Month == 11 && fecha.Day >= 22) return 2.0;
            
            // New Year
            if (fecha.Month == 1 && fecha.Day <= 5) return 1.3;
            
            // Back to school (March-April)
            if ((fecha.Month == 3 || fecha.Month == 4) && fecha.Day >= 1 && fecha.Day <= 30) return 1.2;
            
            return 1.0;
        }

        private double ObtenerFactorDiaSemana(DayOfWeek dia)
        {
            return dia switch
            {
                DayOfWeek.Saturday => 1.4,
                DayOfWeek.Sunday => 1.1,
                DayOfWeek.Friday => 1.25,
                _ => 1.0
            };
        }

        public async Task<AnalisisInventario> AnalizarInventarioAsync(List<ProductoInventario> productos)
        {
            return await AsyncHelper.WithRetry(async () =>
            {
                await Task.Delay(30);
                
                var analisis = new AnalisisInventario
                {
                    ProductosBajoStock = productos.Count(p => p.Stock <= p.StockMinimo),
                    ProductosExcesoStock = productos.Count(p => p.Stock > p.StockMaximo),
                    ValorInventario = productos.Sum(p => p.Stock * p.PrecioCosto),
                    ValorPromedioPorProducto = productos.Any() ? productos.Sum(p => p.Stock * p.PrecioCosto) / productos.Count : 0,
                    RotacionProductos = productos.Any() ? (double)productos.Sum(p => p.VentasMensuales) / productos.Sum(p => p.Stock) : 0
                };

                return analisis;
            });
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
                Disposed?.Invoke(this, EventArgs.Empty);
                SerilogHelper.Logger?.Information("PrediccionService disposed");
            }
        }

        // Nuevos métodos para AI Controller
        public async Task<List<ProductoRecomendado>> RecomendarProductosAsync(PeticionRecomendacion request)
        {
            return await AsyncHelper.WithRetry(async () =>
            {
                await Task.Delay(40);
                
                var recomendados = new List<ProductoRecomendado>();
                var productos = request.ProductosSComprados ?? new List<ProductoBasico>();
                
                // Algoritmo simple de recomendación basado en frecuencia de compra y categorización
                foreach (var prod in productos.Take(request.Limite))
                {
                    recomendados.Add(new ProductoRecomendado
                    {
                        Codigo = prod.Codigo,
                        Nombre = prod.Nombre,
                        Precio = prod.Precio,
                        Razon = "Producto comprado previamente",
                        Puntuacion = 0.85
                    });
                }
                
                return recomendados;
            });
        }

        public async Task<OptimizacionPrecio> OptimizarPrecioAsync(PrecioOptimizationRequest request)
        {
            return await AsyncHelper.WithRetry(async () =>
            {
                await Task.Delay(35);
                
                // Algoritmo simple de optimización de precios
                // Fórmula: Precio óptimo = Precio actual * (1 + elasticidad * (demanda objetivo - demanda actual) / demanda actual)
                var demandaObjetivo = 100m;
                var ajusteElasticidad = request.Elasticidad * ((double)(demandaObjetivo - request.DemandaHistorica) / (double)request.DemandaHistorica);
                var precioOptimizado = Math.Round((double)request.PrecioActual * (1 + ajusteElasticidad), 2);
                var incremento = precioOptimizado - (double)request.PrecioActual;
                
                string recomendacion;
                if (incremento > 5)
                    recomendacion = "Aumento de precio recomendado - alta demanda y elasticidad baja";
                else if (incremento < -5)
                    recomendacion = "Reducción de precio recomendado - elasticidad alta, posible exceso de precio";
                else
                    recomendacion = "Mantener precio actual - equilibrio óptimo alcanzado";
                
                return new OptimizacionPrecio
                {
                    PrecioActual = request.PrecioActual,
                    PrecioOptimizado = (decimal)precioOptimizado,
                    IncrementoRecomendado = Math.Abs((decimal)incremento),
                    Elasticidad = request.Elasticidad,
                    Recomendacion = recomendacion
                };
            });
        }
    }

    public class ParametrosPrediccion
    {
        public DateTime FechaBase { get; set; }
        public List<decimal> VentasHistoricas { get; set; } = new List<decimal>();
        public string Producto { get; set; } = "";
        public string Canal { get; set; } = "";
        public int PromocionesActivas { get; set; }
        public decimal TemperaturaPromedio { get; set; }
    }

    public class PrediccionVentas
    {
        public DateTime FechaPrediccion { get; set; }
        public decimal VentaEsperada { get; set; }
        public decimal LimiteInferior { get; set; }
        public decimal LimiteSuperior { get; set; }
        public double Confiabilidad { get; set; }
        public Dictionary<string, object> Factores { get; set; } = new Dictionary<string, object>();
    }

    public class ProductoInventario
    {
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public int Stock { get; set; }
        public int StockMinimo { get; set; }
        public int StockMaximo { get; set; }
        public decimal PrecioCosto { get; set; }
        public int VentasMensuales { get; set; }
    }

    public class AnalisisInventario
    {
        public int ProductosBajoStock { get; set; }
        public int ProductosExcesoStock { get; set; }
        public decimal ValorInventario { get; set; }
        public decimal ValorPromedioPorProducto { get; set; }
        public double RotacionProductos { get; set; }
    }

    // Nuevos DTOs para AI Controller
    public class PeticionRecomendacion
    {
        public List<ProductoBasico> ProductosSComprados { get; set; } = new List<ProductoBasico>();
        public string Categoria { get; set; } = "";
        public int Limite { get; set; } = 5;
    }

    public class PrecioOptimizationRequest
    {
        public decimal PrecioActual { get; set; }
        public decimal DemandaHistorica { get; set; }
        public double Elasticidad { get; set; }
    }

    public class DatosVentasHistoricas
    {
        public List<DateTime> Fechas { get; set; } = new List<DateTime>();
        public List<decimal> VentasDiarias { get; set; } = new List<decimal>();
    }

    public class ProductoBasico
    {
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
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
        public int StockPreviisto { get; set; }
        public DateTime FechaPrevisualizacion { get; set; }
        public string AccionRecomendada { get; set; } = "";
        public string Razon { get; set; } = "";
    }

    public class ProductoRecomendado
    {
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public decimal Precio { get; set; }
        public string Razon { get; set; } = "";
        public double Puntuacion { get; set; }
    }

    public class OptimizacionPrecio
    {
        public decimal PrecioActual { get; set; }
        public decimal PrecioOptimizado { get; set; }
        public decimal IncrementoRecomendado { get; set; }
        public double Elasticidad { get; set; }
        public string Recomendacion { get; set; } = "";
    }
}
