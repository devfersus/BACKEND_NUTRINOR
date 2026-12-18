using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Api.Middleware;
using NutriNor.Bancos.Catalogos_.Web.Aplicacion.DTOs;
using NutriNor.Bancos.Catalogos_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Bancos;

[ApiController]
[Authorize]
[Route("api/bancos/catalogos")]
public class CatalogoBancosController(ICatalogoBancosCasoUso casoUso) : ControllerBase
{
    [HttpGet("monedas")]
    public async Task<IActionResult> ObtenerMonedas(CancellationToken ct)
        => Ok(await casoUso.ListarMonedasAsync(ct: ct));

    [HttpGet("tipos-cuenta")]
    public async Task<IActionResult> ObtenerTiposCuenta(CancellationToken ct)
        => Ok(await casoUso.ListarTiposCuentaAsync(ct));

    [HttpGet("metodos-pago")]
    [PermiteVendedor]
    public async Task<IActionResult> ObtenerMetodosPago(CancellationToken ct)
        => Ok(await casoUso.ListarMetodosPagoAsync(ct: ct));

    [HttpGet("conceptos")]
    public async Task<IActionResult> ObtenerConceptos(CancellationToken ct)
        => Ok(await casoUso.ListarConceptosAsync(ct: ct));

    [HttpPost("conceptos")]
    public async Task<IActionResult> RegistrarConcepto([FromBody] RegistrarConceptoDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarConceptoAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerConceptos), new { }, new { id });
    }

    [HttpPut("conceptos/{id:int}")]
    public async Task<IActionResult> ActualizarConcepto(int id, [FromBody] ActualizarConceptoDTO request, CancellationToken ct)
    {
        await casoUso.ActualizarConceptoAsync(id, request, ct);
        return NoContent();
    }
}
