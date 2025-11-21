using FarmaciaHanna.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FarmaciaHanna.Core.Interfaces.Repositories
{
    public interface IVentaRepository : IRepository<Venta>
    {
        // Basic operations with related data
        Task<Venta> GetByIdWithDetailsAsync(Guid id);
        IEnumerable<Venta> GetWithDetails();
        Task<IEnumerable<Venta>> GetWithDetailsAsync();

        // Filtering by various criteria
        IEnumerable<Venta> GetByFecha(DateTime fecha);
        IEnumerable<Venta> GetByRangoFechas(DateTime fechaInicio, DateTime fechaFin);
        IEnumerable<Venta> GetByEmpleado(Guid empleadoId);
        IEnumerable<Venta> GetByCliente(Guid clienteId);
        IEnumerable<Venta> GetByEstado(string estado);
        Task<IEnumerable<Venta>> GetByEstadoAsync(string estado);

        // Sales reports and analytics
        decimal GetTotalVentasPorFecha(DateTime fecha);
        decimal GetTotalVentasPorRangoFechas(DateTime fechaInicio, DateTime fechaFin);
        int GetCantidadVentasPorFecha(DateTime fecha);
        (decimal Total, int Cantidad) GetEstadisticasVentasPorRango(DateTime fechaInicio, DateTime fechaFin);

        // Top clients and products
        IEnumerable<(Cliente Cliente, decimal TotalComprado)> GetTopClientes(int top = 10, DateTime? fechaInicio = null, DateTime? fechaFin = null);
        IEnumerable<(Empleado Empleado, int VentasRealizadas)> GetTopEmpleados(int top = 10, DateTime? fechaInicio = null, DateTime? fechaFin = null);

        // Daily operations
        Task<Venta> CreateVentaAsync(Venta venta, IEnumerable<DetalleVenta> detalles);
        bool CancelarVenta(Guid ventaId, string motivo);
        bool CompletarVenta(Guid ventaId);

        // Payment and invoice operations
        bool RegistrarPago(Guid ventaId, decimal montoPagado, string metodoPago);
        string GenerarNumeroFactura();

        // Sales trends
        IEnumerable<(DateTime Fecha, decimal Total)> GetVentasDiarias(DateTime fechaInicio, DateTime fechaFin);
        IEnumerable<(string Mes, decimal Total)> GetVentasMensuales(int año);

        // Client-specific operations
        IEnumerable<Venta> GetVentasConDevoluciones();
        decimal GetPromedioTicketPorCliente(Guid clienteId);
        int GetFrecuenciaCompraCliente(Guid clienteId);
    }
}