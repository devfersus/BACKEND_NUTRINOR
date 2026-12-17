using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Almacen.Catalogos_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.Catalogos_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Almacen;

[ApiController]
[Authorize]
[Route("api/almacen/catalogos")]
public class CatalogosAlmacenController(ICatalogosAlmacenCasoUso casoUso) : ControllerBase
{
    [HttpGet("tipos-operacion")]
    [ProducesResponseType<List<TipoOperacionDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarTiposOperacion(CancellationToken ct)
        => Ok(await casoUso.ListarTiposOperacionAsync(ct));

    [HttpGet("motivos")]
    [ProducesResponseType<List<MotivoMovimientoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarMotivos([FromQuery] short? idTipoOperacion, CancellationToken ct)
    {
        var lista = idTipoOperacion.HasValue
            ? await casoUso.ListarMotivosPorTipoAsync(idTipoOperacion.Value, ct)
            : await casoUso.ListarMotivosAsync(true, ct);
        return Ok(lista);
    }
}
