using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Almacen.SolicitudTraslado_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.SolicitudTraslado_.Web.Aplicacion.Ports;
using NutriNor.Compartido.Comun;

namespace NutriNor.Api.Controllers.Almacen;

[ApiController]
[Authorize]
[Route("api/almacen/solicitudes-traslado")]
public class SolicitudesTrasladoController(ISolicitudTrasladoCasoUso casoUso) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<SolicitudTrasladoListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await casoUso.ListarAsync(filtro, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await casoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RegistrarSolicitudTrasladoDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id });
    }

    [HttpPatch("{id:int}/aprobar")]
    public async Task<IActionResult> Aprobar(int id, [FromBody] AprobarSolicitudTrasladoDTO request, CancellationToken ct)
    {
        await casoUso.AprobarAsync(id, request, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/rechazar")]
    public async Task<IActionResult> Rechazar(int id, [FromBody] RechazarSolicitudTrasladoDTO request, CancellationToken ct)
    {
        await casoUso.RechazarAsync(id, request, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/completar")]
    public async Task<IActionResult> Completar(int id, [FromBody] CompletarSolicitudTrasladoDTO request, CancellationToken ct)
    {
        await casoUso.CompletarAsync(id, request, ct);
        return NoContent();
    }
}
