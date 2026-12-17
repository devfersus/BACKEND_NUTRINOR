using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Compartido.Comun;
using NutriNor.Compras.OrdenCompra_.Web.Aplicacion.DTOs;
using NutriNor.Compras.OrdenCompra_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Compras;

[ApiController]
[Authorize]
[Route("api/compras/ordenes")]
public class OrdenesCompraController(IOrdenCompraCasoUso casoUso) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<OrdenCompraListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await casoUso.ListarAsync(filtro, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await casoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RegistrarOrdenCompraDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarOrdenCompraDTO request, CancellationToken ct)
    {
        await casoUso.ActualizarAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        await casoUso.EliminarAsync(id, ct);
        return NoContent();
    }
}
