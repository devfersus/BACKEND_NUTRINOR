using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Api.Middleware;
using NutriNor.Ventas.Catalogos_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Ventas;

[ApiController]
[Authorize]
[PermiteVendedor]
[Route("api/ventas/catalogos")]
public class CatalogosVentasController(ICatalogosVentasCasoUso casoUso) : ControllerBase
{
    [HttpGet("tipos-comprobante")]
    public async Task<IActionResult> ObtenerTiposComprobante(CancellationToken ct)
        => Ok(await casoUso.ListarTiposComprobanteAsync(ct: ct));

    [HttpGet("series")]
    public async Task<IActionResult> ObtenerSeries(CancellationToken ct)
        => Ok(await casoUso.ListarSeriesAsync(ct: ct));

    [HttpGet("afectaciones-igv")]
    public async Task<IActionResult> ObtenerAfectacionesIgv(CancellationToken ct)
        => Ok(await casoUso.ListarAfectacionesIgvAsync(ct));

    [HttpGet("motivos-nota-credito")]
    public async Task<IActionResult> ObtenerMotivosNotaCredito(CancellationToken ct)
        => Ok(await casoUso.ListarMotivosNotaCreditoAsync(ct: ct));
}
