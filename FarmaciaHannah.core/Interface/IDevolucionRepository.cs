using FarmaciaHanna.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FarmaciaHanna.Core.Interfaces.Repositories
{
    public interface IDevolucionRepository
    {
        // Client returns
        Task<DevolucionCliente> GetDevolucionClienteByIdAsync(Guid id);
        IEnumerable<DevolucionCliente> GetDevolucionesClientes();
        IEnumerable<DevolucionCliente> GetDevolucionesClientesConDetalles();
        Task<IEnumerable<DevolucionCliente>> GetDevolucionesClientesConDetallesAsync();

        // Supplier returns
        Task<DevolucionProveedor> GetDevolucionProveedorByIdAsync(Guid id);
        IEnumerable<DevolucionProveedor> GetDevolucionesProveedores();
        IEnumerable<DevolucionProveedor> GetDevolucionesProveedoresConDetalles();
        Task<IEnumerable<DevolucionProveedor>> GetDevolucionesProveedoresConDetallesAsync();

        // Filtering returns
        IEnumerable<DevolucionCliente> GetDevolucionesClientesPorEstado(string estado);
        IEnumerable<DevolucionCliente> GetDevolucionesClientesPorRangoFechas(DateTime fechaInicio, DateTime fechaFin);
        IEnumerable<DevolucionProveedor> GetDevolucionesProveedoresPorEstado(string estado);
        IEnumerable<DevolucionProveedor> GetDevolucionesProveedoresPorRangoFechas(DateTime fechaInicio, DateTime fechaFin);

        // Return operations
        Task<DevolucionCliente> CreateDevolucionClienteAsync(DevolucionCliente devolucion, IEnumerable<DetalleDevolucionCliente> detalles);
        Task<DevolucionProveedor> CreateDevolucionProveedorAsync(DevolucionProveedor devolucion, IEnumerable<DetalleDevolucionProveedor> detalles);

        // Return processing
        bool ProcesarDevolucionCliente(Guid devolucionId);
        bool ProcesarDevolucionProveedor(Guid devolucionId);
        bool RechazarDevolucionCliente(Guid devolucionId, string motivo);
        bool RechazarDevolucionProveedor(Guid devolucionId, string motivo);
        bool AprobarDevolucionCliente(Guid devolucionId);
        bool AprobarDevolucionProveedor(Guid devolucionId);

        // Return analytics
        decimal GetTotalDevolucionesClientesPorFecha(DateTime fecha);
        decimal GetTotalDevolucionesProveedoresPorFecha(DateTime fecha);
        int GetCantidadDevolucionesClientesPorMes(int mes, int año);
        int GetCantidadDevolucionesProveedoresPorMes(int mes, int año);

        // Product return analysis
        IEnumerable<(Medicamento Medicamento, int CantidadDevuelta)> GetMedicamentosMasDevueltosClientes(int top = 10, DateTime? fechaInicio = null, DateTime? fechaFin = null);
        IEnumerable<(Medicamento Medicamento, int CantidadDevuelta)> GetMedicamentosMasDevueltosProveedores(int top = 10, DateTime? fechaInicio = null, DateTime? fechaFin = null);

        // Financial impact
        decimal GetPerdidasPorDevolucionesClientes(DateTime? fechaInicio = null, DateTime? fechaFin = null);
        decimal GetAhorrosPorDevolucionesProveedores(DateTime? fechaInicio = null, DateTime? fechaFin = null);

        // Return reasons analysis
        IEnumerable<(string Motivo, int Cantidad)> GetMotivosDevolucionesClientes();
        IEnumerable<(string Motivo, int Cantidad)> GetMotivosDevolucionesProveedores();

        // Validation
        bool PuedeDevolverVenta(Guid ventaId);
        bool PuedeDevolverCompra(Guid compraId);
        decimal GetMontoMaximoDevolucionVenta(Guid ventaId);
    }
}