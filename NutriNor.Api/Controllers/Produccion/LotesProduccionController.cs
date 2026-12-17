using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Compartido.Comun;
using NutriNor.Produccion.LoteProduccion_.Web.Aplicacion.DTOs;
using NutriNor.Produccion.LoteProduccion_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Produccion;

[ApiController]
[Authorize]
[Route("api/produccion/lotes")]
public class LotesProduccionController(ILoteProduccionCasoUso casoUso) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<LoteProduccionListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await casoUso.ListarAsync(filtro, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType<LoteProduccionDetalleDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await casoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RegistrarLoteProduccionDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarLoteProduccionDTO request, CancellationToken ct)
    {
        await casoUso.ActualizarAsync(id, request, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/iniciar")]
    public async Task<IActionResult> Iniciar(int id, CancellationToken ct)
    {
        await casoUso.IniciarProcesoAsync(id, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/completar")]
    public async Task<IActionResult> Completar(int id, [FromBody] CompletarLoteProduccionDTO request, CancellationToken ct)
    {
        await casoUso.CompletarAsync(id, request.CantidadProducida, request.CostoTotal, request.FechaFin, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Anular(int id, CancellationToken ct)
    {
        await casoUso.AnularAsync(id, ct);
        return NoContent();
    }

    // ── Pasos ──────────────────────────────────────────────────────────────

    [HttpPost("{idLote:int}/pasos")]
    public async Task<IActionResult> AgregarPaso(int idLote, [FromBody] AgregarPasoProduccionDTO request, CancellationToken ct)
    {
        var id = await casoUso.AgregarPasoAsync(idLote, request, ct);
        return Created(string.Empty, new { id });
    }

    [HttpPut("pasos/{idPaso:int}")]
    public async Task<IActionResult> ActualizarPaso(int idPaso, [FromBody] AgregarPasoProduccionDTO request, CancellationToken ct)
    {
        await casoUso.ActualizarPasoAsync(idPaso, request, ct);
        return NoContent();
    }

    [HttpPatch("pasos/{idPaso:int}/iniciar")]
    public async Task<IActionResult> IniciarPaso(int idPaso, CancellationToken ct)
    {
        await casoUso.IniciarPasoAsync(idPaso, ct);
        return NoContent();
    }

    [HttpPatch("pasos/{idPaso:int}/completar")]
    public async Task<IActionResult> CompletarPaso(int idPaso, CancellationToken ct)
    {
        await casoUso.CompletarPasoAsync(idPaso, ct);
        return NoContent();
    }

    [HttpDelete("pasos/{idPaso:int}")]
    public async Task<IActionResult> EliminarPaso(int idPaso, CancellationToken ct)
    {
        await casoUso.EliminarPasoAsync(idPaso, ct);
        return NoContent();
    }
}
