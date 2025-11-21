using FarmaciaHanna.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FarmaciaHanna.Core.Interfaces.Repositories
{
    public interface IProveedorRepository : IRepository<Proveedor>
    {
        // Basic operations with related data
        Task<Proveedor> GetByIdWithDetailsAsync(Guid id);
        IEnumerable<Proveedor> GetWithDetails();

        // Search and filtering
        IEnumerable<Proveedor> BuscarPorNombre(string nombre);
        IEnumerable<Proveedor> BuscarPorContacto(string nombreContacto);
        IEnumerable<Proveedor> GetProveedoresActivos();
        Task<IEnumerable<Proveedor>> BuscarPorNombreAsync(string nombre);

        // Supplier analytics
        int GetTotalProveedores();
        int GetProveedoresNuevosPorMes(int mes, int año);
        (int Activos, int Inactivos) GetEstadisticasEstadoProveedores();

        // Purchase relationship
        int GetTotalComprasProveedor(Guid proveedorId);
        decimal GetTotalCompradoProveedor(Guid proveedorId, DateTime? fechaInicio = null, DateTime? fechaFin = null);
        DateTime GetUltimaCompraProveedor(Guid proveedorId);

        // Product relationship
        IEnumerable<Medicamento> GetMedicamentosPorProveedor(Guid proveedorId);
        int GetTotalMedicamentosProveedor(Guid proveedorId);

        // Performance metrics
        decimal GetPromedioTiempoEntrega(Guid proveedorId);
        int GetCalificacionProveedor(Guid proveedorId); // Based on delivery time, quality, etc.
        bool ActualizarCalificacion(Guid proveedorId, int calificacion);

        // Supplier management
        bool ActivarProveedor(Guid proveedorId);
        bool DesactivarProveedor(Guid proveedorId, string motivo);
        bool ActualizarInformacionContacto(Guid proveedorId, string telefono, string email, string direccion, string contacto);

        // Reports
        IEnumerable<(Proveedor Proveedor, decimal TotalComprado, int TotalCompras)> GetTopProveedoresPorVolumen(int top = 10);
        IEnumerable<(Proveedor Proveedor, int TotalMedicamentos)> GetTopProveedoresPorProductos(int top = 10);

        // Reliability analysis
        IEnumerable<Proveedor> GetProveedoresConfiable(int minCompras = 10, decimal minCalificacion = 4.0m);
        bool TieneComprasPendientes(Guid proveedorId);
    }
}