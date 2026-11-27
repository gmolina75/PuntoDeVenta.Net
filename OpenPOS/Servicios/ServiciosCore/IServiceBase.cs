using System;

namespace OpenPOS.Servicios.ServiciosCore
{
    public interface IServiceBase : IDisposable
    {
        bool IsDisposed { get; }
        event EventHandler Disposed;
        void Initialize();
    }
}