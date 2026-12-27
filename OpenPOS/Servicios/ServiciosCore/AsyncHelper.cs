using System;
using System.Threading.Tasks;

namespace OpenPOS.Servicios.ServiciosCore
{
    /// <summary>
    /// Helper methods for async service operations with retry logic (Polly-style)
    /// </summary>
    public static class AsyncHelper
    {
        /// <summary>
        /// Executes an async operation with retry logic using exponential backoff
        /// </summary>
        /// <typeparam name="T">Result type</typeparam>
        /// <param name="operation">The async operation to execute</param>
        /// <param name="retryCount">Number of retry attempts (default: 3)</param>
        /// <returns>ServiceResult with success/error information</returns>
        public static async Task<ServiceResult<T>> WithRetry<T>(
            Func<Task<T>> operation, 
            int retryCount = 3)
        {
            var retry = 0;
            while (retry < retryCount)
            {
                try
                {
                    var result = await operation();
                    return ServiceResult<T>.Ok(result);
                }
                catch (Exception ex)
                {
                    retry++;
                    if (retry >= retryCount)
                        return ServiceResult<T>.Error(
                            $"Error after {retryCount} attempts: {ex.Message}", ex);
                    await Task.Delay(100 * retry); // Exponential backoff
                }
            }
            return ServiceResult<T>.Error("Operation failed");
        }

        /// <summary>
        /// Executes an async fire-and-forget operation with logging
        /// </summary>
        public static void FireAndForget(Func<Task> operation)
        {
            _ = RunAsync(operation);
        }

        private static async Task RunAsync(Func<Task> operation)
        {
            try
            {
                await operation();
            }
            catch (Exception ex)
            {
                // Log the exception but don't crash
                System.Diagnostics.Debug.WriteLine($"Fire-and-forget error: {ex}");
            }
        }

        /// <summary>
        /// Runs an async operation synchronously (use with caution)
        /// </summary>
        public static void RunSync(Func<Task> operation)
        {
            RunSync(operation, throwOnFailure: false);
        }

        public static void RunSync(Func<Task> operation, bool throwOnFailure)
        {
            try
            {
                var task = operation();
                task.Wait();
                if (task.IsFaulted && throwOnFailure && task.Exception != null)
                    throw task.Exception.InnerException ?? task.Exception;
            }
            catch (AggregateException ex)
            {
                throw ex.InnerException ?? ex;
            }
        }
    }

    /// <summary>
    /// Async version of ServiceResult for fluent API style
    /// </summary>
    public static class ServiceResultExtensions
    {
        public static Task<ServiceResult> OkAsync(this ServiceResult _, string mensaje = "Operación completada", object? datos = null) =>
            Task.FromResult(ServiceResult.Ok(mensaje, datos));

        public static Task<ServiceResult> ErrorAsync(this ServiceResult _, string mensaje, Exception? exception = null) =>
            Task.FromResult(ServiceResult.Error(mensaje, exception));
    }
}
