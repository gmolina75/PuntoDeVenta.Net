using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;

namespace OpenPOS.Servicios.Helpers
{
    /// <summary>
    /// Servicio de caché en memoria para datos que tienen baja frecuencia de cambio.
    /// Usa MemoryCache de .NET Framework 4.8.
    /// </summary>
    public static class CacheService
    {
        private static readonly MemoryCache _cache = MemoryCache.Default;
        private static readonly TimeSpan _defaultExpiration = TimeSpan.FromMinutes(30);

        /// <summary>
        /// Obtiene o establece un valor en caché.
        /// </summary>
        public static T GetOrSet<T>(string key, Func<T> factory, TimeSpan? expiration = null) where T : class
        {
            var cached = _cache.Get(key) as T;
            if (cached != null)
                return cached;

            var value = factory();
            var policy = new CacheItemPolicy
            {
                AbsoluteExpiration = DateTimeOffset.Now.Add(expiration ?? _defaultExpiration)
            };
            _cache.Set(key, value, policy);
            return value;
        }

        /// <summary>
        /// Obtiene un valor de caché o ejecuta la fábrica si no existe.
        /// </summary>
        public static object Get(string key, Func<object> factory, TimeSpan? expiration = null)
        {
            var cached = _cache.Get(key);
            if (cached != null)
                return cached;

            var value = factory();
            var policy = new CacheItemPolicy
            {
                AbsoluteExpiration = DateTimeOffset.Now.Add(expiration ?? _defaultExpiration)
            };
            _cache.Set(key, value, policy);
            return value;
        }

        /// <summary>
        /// Limpia un valor específico de la caché.
        /// </summary>
        public static void Remove(string key)
        {
            _cache.Remove(key);
        }

        /// <summary>
        /// Limpia toda la caché.
        /// </summary>
        public static void Clear()
        {
            foreach (var key in _cache.Where(kvp => true).Select(kvp => kvp.Key).ToList())
            {
                _cache.Remove(key);
            }
        }

        /// <summary>
        /// Verifica si una clave existe en caché.
        /// </summary>
        public static bool Exists(string key) => _cache.Contains(key);

        /// <summary>
        /// Claves predefinidas para datos comunes.
        /// </summary>
        public static class Keys
        {
            public const string ConfiguracionEmpresa = "cache:empresa:configuracion";
            public const string TiposComprobantes = "cache:empresa:tipos_comprobantes";
            public const string Monedas = "cache:empresa:monedas";
            public const string Ubigeo = "cache:empresa:ubigeo";
        }
    }
}
