using NutriNor.Ventas.Reporte_.Web.Aplicacion.DTOs;

namespace NutriNor.Ventas.Reporte_.Web.Aplicacion.Ports;

public interface IReporteCasoUso
{
    /// <param name="periodo">diario, semanal (lunes a domingo) o mensual.</param>
    /// <param name="fecha">Cualquier día del periodo; si es null, hoy.</param>
    Task<ReporteVentasDTO> ObtenerAsync(string? periodo, DateOnly? fecha, CancellationToken ct = default);
}
