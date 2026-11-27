using System;

namespace OpenPOS.Servicios.ServiciosCore
{
    public class ServiceResult
    {
        public bool Exitoso { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public Exception? Exception { get; set; }
        public object? Datos { get; set; }

        public static ServiceResult Ok(string mensaje = "Operación completada", object? datos = null) =>
            new ServiceResult { Exitoso = true, Mensaje = mensaje, Datos = datos };

        public static ServiceResult Error(string mensaje, Exception? exception = null) =>
            new ServiceResult { Exitoso = false, Mensaje = mensaje, Exception = exception };

        public T? GetDatos<T>() where T : class => Datos as T;
    }

    public class ServiceResult<T>
    {
        public bool Exitoso { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public Exception? Exception { get; set; }
        public T? Datos { get; set; }

        public static ServiceResult<T> Ok(T datos, string mensaje = "Operación completada") =>
            new ServiceResult<T> { Exitoso = true, Mensaje = mensaje, Datos = datos };

        public static ServiceResult<T> Error(string mensaje, Exception? exception = null) =>
            new ServiceResult<T> { Exitoso = false, Mensaje = mensaje, Exception = exception };
    }
}