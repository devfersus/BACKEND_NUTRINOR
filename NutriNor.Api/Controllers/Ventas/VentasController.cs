using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Api.Middleware;
using NutriNor.Api.Extensiones;
using NutriNor.Compartido.Comun;
using NutriNor.Ventas.Venta_.Web.Aplicacion.DTOs;
using NutriNor.Ventas.Venta_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Ventas;

[ApiController]
[Authorize]
[PermiteVendedor]
[Route("api/ventas")]
public class VentasController(IVentaCasoUso casoUso) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<VentaListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroVentaDTO filtro, CancellationToken ct)
        => Ok(await casoUso.ListarAsync(filtro, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType<VentaDetalleDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await casoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RegistrarVentaDTO request, CancellationToken ct)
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

    /// <summary>Emite la venta: descuenta stock y genera el comprobante.</summary>
    [HttpPost("{id:int}/emitir")]
    public async Task<IActionResult> Emitir(int id, CancellationToken ct)
    {
        await casoUso.EmitirAsync(id, User.IdUsuario(), ct);
        return NoContent();
    }

    /// <summary>Registra un cobro de la venta emitida.</summary>
    [HttpPost("{id:int}/cobros")]
    public async Task<IActionResult> RegistrarCobro(int id, [FromBody] RegistrarCobroVentaDTO request, CancellationToken ct)
    {
        var idMovimiento = await casoUso.RegistrarCobroAsync(id, request, User.IdUsuario(), ct);
        return Ok(new { idMovimiento });
    }
}
