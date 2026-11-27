using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Sunat.Logica;

namespace OpenPOS.Repositorios
{
    public interface IVentasRepository
    {
        void MostrarVentasXidcaja(ref DataTable dt);
        void MostrarVentasPend(ref DataTable dt, string codigo);
        void MostrarResumendiarioPendiente(ref DataTable dt, string fecha);
        void MostrarBoletasPendientes(ref DataTable dt);
        void MostrarVentasXidventa(ref DataTable dt, int idVenta);
        void BuscarVentas(ref DataTable dt, string buscador);
        void BuscarFacturas(ref DataTable dt, string buscador, string codigoCompro);
        bool InsertarVenta(ref int idVentaGenerada);
        bool ConfirmarVenta(Lventas parametros);
        bool EliminarVentasIncomp();
        bool EliminarVenta(Lventas parametros);
        bool EditarEstadoSunatVenta(Lventas parametros);
        void ContarFBAprobadas(ref int contador, string codigoComp);
        void ContarFBPendientes(ref int contador, string codigoComp);
        bool EditarVentaAnulada(Lventas parametros);
        void BuscarVentasPorFechas(ref DataTable dt, DateTime fi, DateTime ff);

        // Async methods for REST API
        Task<List<VentaResumen>> ObtenerVentasAsync(DateTime? fechaDesde, DateTime? fechaHasta);
        Task<VentaResumen?> ObtenerPorIdAsync(int idVenta);
        Task<List<VentaResumen>> BuscarPorProductoAsync(string producto, DateTime? fechaDesde, DateTime? fechaHasta);
    }

    public class VentaResumen
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Usuario { get; set; } = "";
        public decimal Total { get; set; }
        public int ItemCount { get; set; }
    }
}