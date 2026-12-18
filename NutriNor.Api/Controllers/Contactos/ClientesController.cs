using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Api.Middleware;
using NutriNor.Compartido.Comun;
using NutriNor.Contactos.Cliente_.Web.Aplicacion.DTOs;
using NutriNor.Contactos.Cliente_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Contactos;

[ApiController]
[Authorize]
[Route("api/contactos/clientes")]
public class ClientesController(IClienteCasoUso clienteCasoUso) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<ClienteListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await clienteCasoUso.ListarAsync(filtro, ct));

    [HttpGet("activos")]
    [PermiteVendedor]
    [ProducesResponseType<List<ClienteListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarActivos(CancellationToken ct)
        => Ok(await clienteCasoUso.ListarActivosAsync(ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType<ClienteDetalleDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await clienteCasoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Registrar([FromBody] RegistrarClienteDTO request, CancellationToken ct)
    {
        var id = await clienteCasoUso.RegistrarAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarClienteDTO request, CancellationToken ct)
    {
        await clienteCasoUso.ActualizarAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        await clienteCasoUso.EliminarAsync(id, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/restaurar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Restaurar(int id, CancellationToken ct)
    {
        await clienteCasoUso.RestaurarAsync(id, ct);
        return NoContent();
    }
}
