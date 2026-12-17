using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Compartido.Comun;
using NutriNor.Contactos.Proveedor_.Web.Aplicacion.DTOs;
using NutriNor.Contactos.Proveedor_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Contactos;

[ApiController]
[Authorize]
[Route("api/contactos/proveedores")]
public class ProveedoresController(IProveedorCasoUso proveedorCasoUso) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<ProveedorListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await proveedorCasoUso.ListarAsync(filtro, ct));

    [HttpGet("activos")]
    [ProducesResponseType<List<ProveedorListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarActivos(CancellationToken ct)
        => Ok(await proveedorCasoUso.ListarActivosAsync(ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType<ProveedorDetalleDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await proveedorCasoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Registrar([FromBody] RegistrarProveedorDTO request, CancellationToken ct)
    {
        var id = await proveedorCasoUso.RegistrarAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarProveedorDTO request, CancellationToken ct)
    {
        await proveedorCasoUso.ActualizarAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        await proveedorCasoUso.EliminarAsync(id, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/restaurar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Restaurar(int id, CancellationToken ct)
    {
        await proveedorCasoUso.RestaurarAsync(id, ct);
        return NoContent();
    }
}
