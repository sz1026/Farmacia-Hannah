using FarmaciaHanna.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FarmaciaHanna.Core.Interfaces.Repositories
{
    public interface ICompraRepository : IRepository<Compra>
    {
        // Basic operations with related data
        Task<Compra> GetByIdWithDetailsAsync(Guid id);
        IEnumerable<Compra> GetWithDetails();
        Task<IEnumerable<Compra>> GetWithDetailsAsync();

        // Filtering by various criteria
        IEnumerable<Compra> GetByFecha(DateTime fecha);
        IEnumerable<Compra> GetByRangoFechas(DateTime fechaInicio, DateTime fechaFin);
        IEnumerable<Compra> GetByProveedor(Guid proveedorId);
        IEnumerable<Compra> GetByEmpleado(Guid empleadoId);
        IEnumerable<Compra> GetByEstado(string estado);
        Task<IEnumerable<Compra>> GetByEstadoAsync(string estado);

        // Purchase reports and analytics
        decimal GetTotalComprasPorFecha(DateTime fecha);
        decimal GetTotalComprasPorRangoFechas(DateTime fechaInicio, DateTime fechaFin);
        int GetCantidadComprasPorProveedor(Guid proveedorId, DateTime? fechaInicio = null, DateTime? fechaFin = null);

        // Supplier analysis
        IEnumerable<(Proveedor Proveedor, decimal TotalComprado)> GetTopProveedores(int top = 10, DateTime? fechaInicio = null, DateTime? fechaFin = null);
        decimal GetPromedioCompraPorProveedor(Guid proveedorId);

        // Purchase operations
        Task<Compra> CreateCompraAsync(Compra compra, IEnumerable<DetalleCompra> detalles);
        bool CancelarCompra(Guid compraId, string motivo);
        bool CompletarCompra(Guid compraId);

        // Inventory impact analysis
        IEnumerable<(Medicamento Medicamento, int CantidadComprada)> GetMedicamentosMasComprados(int top = 10, DateTime? fechaInicio = null, DateTime? fechaFin = null);
        decimal GetValorInventarioComprasPendientes();

        // Purchase orders
        string GenerarNumeroOrdenCompra();
        bool ExisteOrdenCompra(string numeroOrden);

        // Financial analysis
        IEnumerable<(string Mes, decimal Total)> GetComprasMensuales(int año);
        decimal GetGastoPromedioMensual(int año);
    }
}