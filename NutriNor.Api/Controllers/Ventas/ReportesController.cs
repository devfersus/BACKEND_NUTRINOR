using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Ventas.Reporte_.Web.Aplicacion.DTOs;
using NutriNor.Ventas.Reporte_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Ventas;

/// <summary>Reportes con costos y ganancias: sin [PermiteVendedor], solo para ADMINISTRADOR.</summary>
[ApiController]
[Authorize]
[Route("api/reportes")]
public class ReportesController(IReporteCasoUso casoUso) : ControllerBase
{
    /// <summary>Ventas y ganancia por vendedor, ventas por producto, pérdidas y ventas eliminadas del periodo.</summary>
    /// <param name="periodo">diario, semanal (lunes a domingo) o mensual.</param>
    /// <param name="fecha">Cualquier día del periodo (yyyy-mm-dd). Por defecto, hoy.</param>
    [HttpGet("ventas")]
    [ProducesResponseType<ReporteVentasDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Ventas([FromQuery] string? periodo, [FromQuery] DateOnly? fecha, CancellationToken ct)
        => Ok(await casoUso.ObtenerAsync(periodo, fecha, ct));
}
