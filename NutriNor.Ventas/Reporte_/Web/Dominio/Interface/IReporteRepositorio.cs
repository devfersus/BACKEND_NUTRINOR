using NutriNor.Ventas.Reporte_.Web.Aplicacion.DTOs;

namespace NutriNor.Ventas.Reporte_.Web.Dominio.Interface;

/// <summary>Consultas de solo lectura; "desde" y "hasta" son inclusivos.</summary>
public interface IReporteRepositorio
{
    Task<List<VentaVendedorDTO>>  VentasPorVendedorAsync(DateOnly desde, DateOnly hasta, CancellationToken ct = default);
    Task<List<VentaProductoDTO>>  VentasPorProductoAsync(DateOnly desde, DateOnly hasta, CancellationToken ct = default);
    Task<List<PerdidaDTO>>        PerdidasAsync(DateOnly desde, DateOnly hasta, CancellationToken ct = default);
    Task<List<VentaEliminadaDTO>> VentasEliminadasAsync(DateOnly desde, DateOnly hasta, CancellationToken ct = default);
}
