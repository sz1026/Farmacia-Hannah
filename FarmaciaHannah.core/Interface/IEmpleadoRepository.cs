using FarmaciaHanna.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FarmaciaHanna.Core.Interfaces.Repositories
{
    public interface IEmpleadoRepository : IRepository<Empleado>
    {
        // Basic operations with related data
        Task<Empleado> GetByIdWithDetailsAsync(Guid id);
        Empleado GetByIndividuoId(Guid individuoId);
        Empleado GetByUsuarioId(Guid usuarioId);
        Task<Empleado> GetByUsuarioIdAsync(Guid usuarioId);
        IEnumerable<Empleado> GetWithDetails();

        // Search and filtering
        IEnumerable<Empleado> BuscarPorNombre(string nombre);
        IEnumerable<Empleado> GetPorCargo(Guid cargoId);
        IEnumerable<Empleado> GetPorRol(Guid rolId);
        IEnumerable<Empleado> GetEmpleadosActivos();
        Task<IEnumerable<Empleado>> BuscarPorNombreAsync(string nombre);

        // Employee management
        bool AsignarCargo(Guid empleadoId, Guid cargoId);
        bool AsignarRol(Guid empleadoId, Guid rolId);
        bool AsignarUsuario(Guid empleadoId, Guid usuarioId);
        bool DesvincularUsuario(Guid empleadoId);

        // Performance analytics
        int GetTotalVentasEmpleado(Guid empleadoId, DateTime? fechaInicio = null, DateTime? fechaFin = null);
        decimal GetTotalVendidoEmpleado(Guid empleadoId, DateTime? fechaInicio = null, DateTime? fechaFin = null);
        decimal GetPromedioVentaEmpleado(Guid empleadoId);

        // Attendance and schedule (basic)
        bool RegistrarIngreso(Guid empleadoId);
        bool RegistrarSalida(Guid empleadoId);
        TimeSpan GetHorasTrabajadas(Guid empleadoId, DateTime fecha);

        // Employee reports
        IEnumerable<(Empleado Empleado, int Ventas, decimal Total)> GetTopVendedores(int top = 10, DateTime? fechaInicio = null, DateTime? fechaFin = null);
        IEnumerable<Empleado> GetEmpleadosPorAntiguedad(bool ascendente = true);

        // Salary and payroll
        decimal GetSalarioEmpleado(Guid empleadoId);
        bool ActualizarSalario(Guid empleadoId, decimal nuevoSalario);

        // Status management
        bool ActivarEmpleado(Guid empleadoId);
        bool DesactivarEmpleado(Guid empleadoId, string motivo);
        bool RenovarContrato(Guid empleadoId, DateTime nuevaFechaContratacion);

        // Department statistics
        IEnumerable<(CargoEmpleado Cargo, int CantidadEmpleados)> GetDistribucionPorCargo();
        int GetCantidadEmpleadosActivos();
    }
}