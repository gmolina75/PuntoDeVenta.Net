using System;
using System.Collections.Generic;

namespace OpenPOS.Presentacion.Farmacia
{
    public class ProductoFarmaco
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Presentacion { get; set; }
        public string FormaFarmaceutica { get; set; }
        public string Tipo { get; set; } // "Medicamento", "CPC", "Higiene"
        public string ActivePrincipal { get; set; }
        public string Fabricante { get; set; }
        public decimal Precio { get; set; }
        public decimal PrecioMayor { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public bool RequierePrescripcion { get; set; }
        public List<Lote> Lotes { get; set; } = new List<Lote>();
    }

    public class Lote
    {
        public int Id { get; set; }
        public string NumeroLote { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public DateTime FechaIngreso { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public bool Muestra { get; set; } = false;
        public bool Vencido => DateTime.Now > FechaVencimiento;
        public bool ProximoAVencer => !Vencido && FechaVencimiento <= DateTime.Now.AddDays(30);
        public int CantidadDisponible => Cantidad;
    }

    public class Paciente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Documento { get; set; } // CI
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string TipoSangre { get; set; }
        public List<HistorialMedico> Historial { get; set; } = new List<HistorialMedico>();
        public string NombreCompleto => $"{Nombre} {Apellido}";
    }

    public class HistorialMedico
    {
        public int Id { get; set; }
        public int PacienteId { get; set; }
        public DateTime Fecha { get; set; }
        public string Diagnoso { get; set; }
        public string Tratamiento { get; set; }
        public string Observaciones { get; set; }
    }

    public class Receta
    {
        public int Id { get; set; }
        public int PacienteId { get; set; }
        public DateTime Fecha { get; set; }
        public string Médico { get; set; }
        public List<DetalleReceta> Medicamentos { get; set; } = new List<DetalleReceta>();
        public string Observaciones { get; set; }
        public EstadoReceta Estado { get; set; } = EstadoReceta.Pendiente;
    }

    public class DetalleReceta
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public string Dosis { get; set; }
        public string ViaAdministracion { get; set; }
        public string Tiempo { get; set; } // "1 día", "7 días", etc.
    }

    public class FacturaFarmacia
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int PacienteId { get; set; }
        public string NumeroFactura { get; set; }
        public List<ItemFacturaFarmacia> Items { get; set; } = new List<ItemFacturaFarmacia>();
        public decimal Subtotal { get; set; }
        public decimal IVA { get; set; }
        public decimal Total => Subtotal + IVA;
        public string FormaPago { get; set; }
        public decimal Descuento { get; set; }
        public bool EsControlado { get; set; } // Medicamentos controlados
        public string Copago { get; set; } // "50% paciente, 50% seguro"
    }

    public class ItemFacturaFarmacia
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; }
        public string Lote { get; set; }
        public string Vencimiento { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal PrecioTotal { get; set; }
        public decimal Descuento { get; set; }
        public string Tipo { get; set; } // "Medicamento", "CPC"
    }

    public enum EstadoReceta
    {
        Pendiente,
        Aprobada,
        Rechazada,
        Cumplida,
        Anulada
    }

    public class AlertaFarmacia
    {
        public int ProductoId { get; set; }
        public string Tipo { get; set; } // "Vencimiento", "StockBajo", "Muestra"
        public string Mensaje { get; set; }
        public DateTime Fecha { get; set; }
        public bool Leida { get; set; }
    }

    public class ProveedorFarmacia
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string RUC { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
    }
}