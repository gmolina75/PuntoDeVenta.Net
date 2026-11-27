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
    }

    public class ParametrosPrediccion
    {
        public DateTime FechaBase { get; set; }
        public List<decimal> VentasHistoricas { get; set; } = new List<decimal>();
        public string Producto { get; set; } = "";
        public string Canal { get; set; } = "";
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
}