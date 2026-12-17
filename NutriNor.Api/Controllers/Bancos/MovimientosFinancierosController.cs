using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Bancos.MovimientoFinanciero_.Web.Aplicacion.DTOs;
using NutriNor.Bancos.MovimientoFinanciero_.Web.Aplicacion.Ports;
using NutriNor.Compartido.Comun;

namespace NutriNor.Api.Controllers.Bancos;

[ApiController]
[Authorize]
[Route("api/bancos/movimientos")]
public class MovimientosFinancierosController(IMovimientoFinancieroCasoUso casoUso) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<MovimientoFinancieroListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await casoUso.ListarAsync(filtro, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType<MovimientoFinancieroDetalleDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await casoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RegistrarMovimientoFinancieroDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        await casoUso.EliminarAsync(id, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/restaurar")]
    public async Task<IActionResult> Restaurar(int id, CancellationToken ct)
    {
        await casoUso.RestaurarAsync(id, ct);
        return NoContent();
    }
}
