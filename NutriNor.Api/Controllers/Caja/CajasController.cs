using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Caja.Caja_.Web.Aplicacion.DTOs;
using NutriNor.Caja.Caja_.Web.Aplicacion.Ports;
using NutriNor.Api.Extensiones;
using NutriNor.Compartido.Comun;

namespace NutriNor.Api.Controllers.Caja;

[ApiController]
[Authorize]
[Route("api/caja")]
public class CajasController(ICajaCasoUso casoUso) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<CajaListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await casoUso.ListarAsync(filtro, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType<CajaDetalleDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await casoUso.ObtenerPorIdAsync(id, ct));

    [HttpGet("abierta/{idUsuario:int}")]
    public async Task<IActionResult> ObtenerCajaAbierta(int idUsuario, CancellationToken ct)
        => Ok(await casoUso.ObtenerCajaAbiertaAsync(idUsuario, ct));

    /// <summary>Efectivo esperado en la caja según sus movimientos (para el cierre).</summary>
    [HttpGet("{id:int}/efectivo")]
    public async Task<IActionResult> ObtenerEfectivo(int id, CancellationToken ct)
        => Ok(new { montoSistema = await casoUso.ObtenerEfectivoAsync(id, ct) });

    [HttpPost("abrir")]
    public async Task<IActionResult> Abrir([FromBody] AbrirCajaDTO request, CancellationToken ct)
    {
        var id = await casoUso.AbrirAsync(request, User.IdUsuario(), ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id });
    }

    [HttpPatch("{id:int}/cerrar")]
    public async Task<IActionResult> Cerrar(int id, [FromBody] CerrarCajaDTO request, CancellationToken ct)
    {
        var diferencia = await casoUso.CerrarAsync(id, request, ct);
        return Ok(new { diferencia });
    }

    [HttpPatch("{id:int}/monto-inicial")]
    public async Task<IActionResult> CambiarMontoInicial(int id, [FromBody] CambiarMontoInicialDTO request, CancellationToken ct)
    {
        await casoUso.CambiarMontoInicialAsync(id, request, ct);
        return NoContent();
    }
}
