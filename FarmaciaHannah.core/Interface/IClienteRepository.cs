using FarmaciaHanna.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FarmaciaHanna.Core.Interfaces.Repositories
{
    public interface IClienteRepository : IRepository<Cliente>
    {
        // Basic operations with related data
        Task<Cliente> GetByIdWithDetailsAsync(Guid id);
        Cliente GetByIndividuoId(Guid individuoId);
        Task<Cliente> GetByIndividuoIdAsync(Guid individuoId);
        IEnumerable<Cliente> GetWithDetails();

        // Search and filtering
        IEnumerable<Cliente> BuscarPorNombre(string nombre);
        IEnumerable<Cliente> BuscarPorEmail(string email);
        IEnumerable<Cliente> BuscarPorTelefono(string telefono);
        IEnumerable<Cliente> GetClientesActivos();
        IEnumerable<Cliente> GetClientesConPuntos();
        Task<IEnumerable<Cliente>> BuscarPorNombreAsync(string nombre);

        // Client analytics
        int GetTotalClientesRegistrados();
        int GetClientesNuevosPorMes(int mes, int año);
        (int Activos, int Inactivos) GetEstadisticasEstadoClientes();

        // Loyalty program operations
        bool AcumularPuntos(Guid clienteId, int puntos);
        bool RedimirPuntos(Guid clienteId, int puntos);
        int GetPuntosDisponibles(Guid clienteId);
        bool CanjearPuntos(Guid clienteId, int puntosRequeridos);

        // Purchase history
        IEnumerable<Venta> GetHistorialCompras(Guid clienteId);
        int GetTotalComprasCliente(Guid clienteId);
        decimal GetTotalGastadoCliente(Guid clienteId);
        DateTime GetUltimaCompraCliente(Guid clienteId);

        // Client segmentation
        IEnumerable<Cliente> GetClientesFrecuentes(int minCompras = 5);
        IEnumerable<Cliente> GetClientesPremium(decimal minGasto = 1000);
        IEnumerable<Cliente> GetClientesInactivos(int diasInactividad = 90);

        // Client management
        bool DesactivarCliente(Guid clienteId, string motivo);
        bool ReactivarCliente(Guid clienteId);
        bool ActualizarDatosContacto(Guid clienteId, string telefono, string email, string direccion);

        // Reports
        IEnumerable<(Cliente Cliente, decimal TotalGastado, int TotalCompras)> GetClientesPorGasto(int top = 10);
        IEnumerable<(string RangoEdad, int Cantidad)> GetDistribucionPorEdad();
    }
}