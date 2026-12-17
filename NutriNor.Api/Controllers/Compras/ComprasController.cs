using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Api.Extensiones;
using NutriNor.Compartido.Comun;
using NutriNor.Compras.Compra_.Web.Aplicacion.DTOs;
using NutriNor.Compras.Compra_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Compras;

[ApiController]
[Authorize]
[Route("api/compras")]
public class ComprasController(ICompraCasoUso casoUso) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<CompraListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await casoUso.ListarAsync(filtro, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType<CompraDetalleDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await casoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RegistrarCompraDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id });
    }

    [HttpPatch("{id:int}/verificar")]
    public async Task<IActionResult> Verificar(int id, CancellationToken ct)
    {
        await casoUso.VerificarAsync(id, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        await casoUso.EliminarAsync(id, ct);
        return NoContent();
    }

    /// <summary>Registra la compra en borrador: ingresa el stock y, si es al contado, el pago.</summary>
    [HttpPost("{id:int}/registrar")]
    public async Task<IActionResult> Confirmar(int id, [FromBody] ConfirmarCompraDTO request, CancellationToken ct)
    {
        await casoUso.ConfirmarAsync(id, request, User.IdUsuario(), ct);
        return NoContent();
    }

    /// <summary>Registra un pago a la compra.</summary>
    [HttpPost("{id:int}/pagos")]
    public async Task<IActionResult> Pagar(int id, [FromBody] PagarCompraDTO request, CancellationToken ct)
    {
        var idMovimiento = await casoUso.PagarAsync(id, request, User.IdUsuario(), ct);
        return Ok(new { idMovimiento });
    }
}
