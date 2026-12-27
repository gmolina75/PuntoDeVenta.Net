using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OpenPOS.Logging;

namespace OpenPOS.Servicios.ServiciosCore
{
    /// <summary>
    /// Service for multi-tenant franchise management
    /// Supports centralized POS for franchise chains
    /// </summary>
    public class FranquiciaService : IServiceBase
    {
        private bool _disposed = false;
        public bool IsDisposed => _disposed;
        public event EventHandler Disposed;

        public string FranquiciaId { get; set; } = string.Empty;
        public string NombreFranquicia { get; set; } = string.Empty;
        public string Ruc { get; set; } = string.Empty;
        public List<Tienda> Tiendas { get; set; } = new List<Tienda>();

        public void Initialize()
        {
            SerilogHelper.Logger?.Information("Inicializando FranquiciaService para: {Franquicia}", NombreFranquicia);
        }

        public async Task<Franquicia> ObtenerFranquiciaAsync(string franquiciaId)
        {
            return await AsyncHelper.WithRetry(async () =>
            {
                // Simular consulta a base de datos
                await Task.Delay(50);
                return new Franquicia
                {
                    Id = franquiciaId,
                    Nombre = NombreFranquicia,
                    Ruc = Ruc,
                    Tiendas = Tiendas
                };
            });
        }

        public async Task<List<Tienda>> ObtenerTiendasAsync(string franquiciaId)
        {
            return await AsyncHelper.WithRetry(async () =>
            {
                await Task.Delay(30);
                return Tiendas;
            });
        }

        public async Task<Tienda> CrearTiendaAsync(Tienda tienda)
        {
            return await AsyncHelper.WithRetry(async () =>
            {
                tienda.Id = Guid.NewGuid().ToString();
                Tiendas.Add(tienda);
                await Task.Delay(20);
                return tienda;
            });
        }

        public async Task<ServiceResult> SincronizarDatosAsync(string franquiciaId)
        {
            return await AsyncHelper.WithRetry(async () =>
            {
                await Task.Delay(100);
                SerilogHelper.Logger?.Information("Datos sincronizados para franquicia: {FranquiciaId}", franquiciaId);
                return ServiceResult.Ok($"Sincronización completada para {NombreFranquicia}");
            });
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
                Disposed?.Invoke(this, EventArgs.Empty);
                SerilogHelper.Logger?.Information("FranquiciaService disposed");
            }
        }
    }

    public class Franquicia
    {
        public string Id { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Ruc { get; set; } = string.Empty;
        public List<Tienda> Tiendas { get; set; } = new List<Tienda>();
        public int TotalProductos { get; set; }
        public decimal VentasMensuales { get; set; }
    }

    public class Tienda
    {
        public string Id { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Usuario { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Productos { get; set; }
        public decimal Ventas { get; set; }
    }
}
