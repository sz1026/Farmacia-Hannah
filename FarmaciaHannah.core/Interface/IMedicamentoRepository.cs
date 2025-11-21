using FarmaciaHanna.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FarmaciaHanna.Core.Interfaces.Repositories
{
    public interface IMedicamentoRepository : IRepository<Medicamento>
    {
        // Your existing interface methods as provided...
        IEnumerable<Medicamento> GetStockBajo();
        IEnumerable<Medicamento> GetPorVencer(int dias = 30);
        IEnumerable<Medicamento> GetVencidos();
        IEnumerable<Medicamento> BuscarPorNombre(string nombre);
        IEnumerable<Medicamento> GetPorCategoria(Guid categoriaId);
        IEnumerable<Medicamento> GetPorLaboratorio(Guid laboratorioId);
        IEnumerable<Medicamento> GetPorProveedor(Guid proveedorId);
        IEnumerable<Medicamento> GetActivos();
        int GetStockActual(Guid medicamentoId);

        bool ActualizarStock(Guid medicamentoId, int cantidad);
        bool VerificarStockSuficiente(Guid medicamentoId, int cantidadRequerida);
        int IncrementarStock(Guid medicamentoId, int cantidad);
        int DecrementarStock(Guid medicamentoId, int cantidad);
        bool ActualizarPrecioVenta(Guid medicamentoId, decimal nuevoPrecio);
        bool ActualizarPrecioCompra(Guid medicamentoId, decimal nuevoPrecio);
        bool ActualizarStockMinimo(Guid medicamentoId, int nuevoStockMinimo);

        IEnumerable<Medicamento> BusquedaAvanzada(string nombre = null, Guid? categoriaId = null,
                                                Guid? laboratorioId = null, Guid? proveedorId = null,
                                                bool soloActivos = true);
        IEnumerable<Medicamento> GetWithRelatedData();
        Medicamento GetByIdWithRelatedData(Guid id);
        IEnumerable<Medicamento> GetPorRangoPrecios(decimal precioMin, decimal precioMax);
        IEnumerable<Medicamento> GetPorLote(string lote);

        IEnumerable<(Medicamento Medicamento, int CantidadVendida)> GetTopMasVendidos(int top = 10,
                                                                                    DateTime? fechaInicio = null,
                                                                                    DateTime? fechaFin = null);
        IEnumerable<Medicamento> GetSinMovimiento(int dias = 90);
        (int TotalMedicamentos, int StockBajo, int PorVencer, int Vencidos, decimal ValorTotalInventario) GetEstadisticasInventario();
        decimal GetValorTotalInventario();
        IEnumerable<Medicamento> GetParaReordenar(double porcentajeAlerta = 1.2);

        Task<IEnumerable<Medicamento>> GetStockBajoAsync();
        Task<IEnumerable<Medicamento>> GetPorVencerAsync(int dias = 30);
        Task<IEnumerable<Medicamento>> GetVencidosAsync();
        Task<IEnumerable<Medicamento>> BuscarPorNombreAsync(string nombre);
        Task<IEnumerable<Medicamento>> GetActivosAsync();
        Task<int> GetStockActualAsync(Guid medicamentoId);
        Task<bool> VerificarStockSuficienteAsync(Guid medicamentoId, int cantidadRequerida);
        Task<bool> ActualizarStockAsync(Guid medicamentoId, int cantidad);
        Task<Medicamento> GetByIdWithRelatedDataAsync(Guid id);
        Task<(int TotalMedicamentos, int StockBajo, int PorVencer, int Vencidos, decimal ValorTotalInventario)> GetEstadisticasInventarioAsync();

        bool ExisteMedicamento(string nombre, string lote);
        bool EstaVencido(Guid medicamentoId);
        bool EstaActivo(Guid medicamentoId);
        DateTime GetFechaVencimiento(Guid medicamentoId);

        bool Desactivar(Guid medicamentoId);
        bool Reactivar(Guid medicamentoId);
        bool ActualizarStocksMasivamente(Dictionary<Guid, int> ajustesStock);
        IEnumerable<CambioStock> GetHistorialStock(Guid medicamentoId, int dias = 30);
    }
}