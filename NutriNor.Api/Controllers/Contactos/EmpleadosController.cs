using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Compartido.Comun;
using NutriNor.Contactos.Empleado_.Web.Aplicacion.DTOs;
using NutriNor.Contactos.Empleado_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Contactos;

[ApiController]
[Authorize]
[Route("api/contactos/empleados")]
public class EmpleadosController(IEmpleadoCasoUso empleadoCasoUso) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<EmpleadoListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await empleadoCasoUso.ListarAsync(filtro, ct));

    [HttpGet("activos")]
    [ProducesResponseType<List<EmpleadoListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarActivos(CancellationToken ct)
        => Ok(await empleadoCasoUso.ListarActivosAsync(ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType<EmpleadoDetalleDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await empleadoCasoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Registrar([FromBody] RegistrarEmpleadoDTO request, CancellationToken ct)
    {
        var id = await empleadoCasoUso.RegistrarAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarEmpleadoDTO request, CancellationToken ct)
    {
        await empleadoCasoUso.ActualizarAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        await empleadoCasoUso.EliminarAsync(id, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/restaurar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Restaurar(int id, CancellationToken ct)
    {
        await empleadoCasoUso.RestaurarAsync(id, ct);
        return NoContent();
    }
}
