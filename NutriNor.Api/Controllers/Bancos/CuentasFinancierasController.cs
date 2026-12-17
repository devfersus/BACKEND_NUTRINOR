using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Bancos.CuentaFinanciera_.Web.Aplicacion.DTOs;
using NutriNor.Bancos.CuentaFinanciera_.Web.Aplicacion.Ports;
using NutriNor.Compartido.Comun;

namespace NutriNor.Api.Controllers.Bancos;

[ApiController]
[Authorize]
[Route("api/bancos/cuentas")]
public class CuentasFinancierasController(ICuentaFinancieraCasoUso casoUso) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<CuentaFinancieraListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await casoUso.ListarAsync(filtro, ct));

    [HttpGet("activas")]
    [ProducesResponseType<List<CuentaFinancieraListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarActivas(CancellationToken ct)
        => Ok(await casoUso.ListarActivasAsync(ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType<CuentaFinancieraDetalleDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await casoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Registrar([FromBody] RegistrarCuentaFinancieraDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarCuentaFinancieraDTO request, CancellationToken ct)
    {
        await casoUso.ActualizarAsync(id, request, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/desactivar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Desactivar(int id, CancellationToken ct)
    {
        await casoUso.DesactivarAsync(id, ct);
        return NoContent();
    }
}
