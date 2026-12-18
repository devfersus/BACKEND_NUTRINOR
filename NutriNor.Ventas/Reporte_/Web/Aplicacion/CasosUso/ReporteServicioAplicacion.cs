using NutriNor.Ventas.Reporte_.Web.Aplicacion.DTOs;
using NutriNor.Ventas.Reporte_.Web.Aplicacion.Ports;
using NutriNor.Ventas.Reporte_.Web.Dominio.Interface;

namespace NutriNor.Ventas.Reporte_.Web.Aplicacion.CasosUso;

public class ReporteServicioAplicacion(IReporteRepositorio repositorio) : IReporteCasoUso
{
    public async Task<ReporteVentasDTO> ObtenerAsync(string? periodo, DateOnly? fecha, CancellationToken ct = default)
    {
        var tipo = string.IsNullOrWhiteSpace(periodo) ? "diario" : periodo.Trim().ToLowerInvariant();
        var (desde, hasta) = Rango(tipo, fecha ?? DateOnly.FromDateTime(DateTime.Now));

        var vendedores = await repositorio.VentasPorVendedorAsync(desde, hasta, ct);
        var productos  = await repositorio.VentasPorProductoAsync(desde, hasta, ct);
        var perdidas   = await repositorio.PerdidasAsync(desde, hasta, ct);
        var eliminadas = await repositorio.VentasEliminadasAsync(desde, hasta, ct);

        var resumen = new ResumenReporteDTO(
            vendedores.Sum(v => v.CantidadVentas),
            vendedores.Sum(v => v.Total),
            vendedores.Sum(v => v.VentaNeta),
            vendedores.Sum(v => v.Costo),
            vendedores.Sum(v => v.Ganancia),
            perdidas.Sum(p => p.Costo),
            eliminadas.Count,
            eliminadas.Sum(e => e.Total));

        return new ReporteVentasDTO(tipo, desde, hasta, resumen, vendedores, productos, perdidas, eliminadas);
    }

    private static (DateOnly Desde, DateOnly Hasta) Rango(string periodo, DateOnly fecha)
    {
        if (fecha.Year is < 2000 or > 2100)
            throw new ArgumentException("La fecha del reporte no es válida.");

        switch (periodo)
        {
            case "diario":
                return (fecha, fecha);
            case "semanal":
                var lunes = fecha.AddDays(-(((int)fecha.DayOfWeek + 6) % 7));
                return (lunes, lunes.AddDays(6));
            case "mensual":
                var primero = new DateOnly(fecha.Year, fecha.Month, 1);
                return (primero, primero.AddMonths(1).AddDays(-1));
            default:
                throw new ArgumentException("El periodo debe ser diario, semanal o mensual.");
        }
    }
}
