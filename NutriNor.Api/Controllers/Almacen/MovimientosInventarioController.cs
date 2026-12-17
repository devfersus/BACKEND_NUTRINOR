using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.Ports;
using NutriNor.Compartido.Comun;

namespace NutriNor.Api.Controllers.Almacen;

[ApiController]
[Authorize]
[Route("api/almacen/movimientos")]
public class MovimientosInventarioController(IMovimientoInventarioCasoUso casoUso) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<MovimientoInventarioListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await casoUso.ListarAsync(filtro, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType<MovimientoInventarioDetalleDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await casoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Registrar([FromBody] RegistrarMovimientoInventarioDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id });
    }

    [HttpPatch("{id:int}/aplicar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Aplicar(int id, CancellationToken ct)
    {
        await casoUso.AplicarAsync(id, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Anular(int id, CancellationToken ct)
    {
        await casoUso.AnularAsync(id, ct);
        return NoContent();
    }
}
