using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Compartido.Comun;
using NutriNor.Produccion.FormulaBalanceado_.Web.Aplicacion.DTOs;
using NutriNor.Produccion.FormulaBalanceado_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Produccion;

[ApiController]
[Authorize]
[Route("api/produccion/formulas")]
public class FormulasBalanceadoController(IFormulaBalanceadoCasoUso casoUso) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<FormulaBalanceadoListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await casoUso.ListarAsync(filtro, ct));

    [HttpGet("activas")]
    public async Task<IActionResult> ListarActivas(CancellationToken ct)
        => Ok(await casoUso.ListarActivasAsync(ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType<FormulaBalanceadoDetalleDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await casoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RegistrarFormulaBalanceadoDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarAsync(request, ct);
        return Created($"api/produccion/formulas/{id}", new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarFormulaBalanceadoDTO request, CancellationToken ct)
    {
        await casoUso.ActualizarAsync(id, request, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/desactivar")]
    public async Task<IActionResult> Desactivar(int id, CancellationToken ct)
    {
        await casoUso.DesactivarAsync(id, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/activar")]
    public async Task<IActionResult> Activar(int id, CancellationToken ct)
    {
        await casoUso.ActivarAsync(id, ct);
        return NoContent();
    }
}
