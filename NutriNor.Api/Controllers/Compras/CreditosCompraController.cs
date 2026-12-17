using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Api.Extensiones;
using NutriNor.Compartido.Comun;
using NutriNor.Compras.CreditoCompra_.Web.Aplicacion.DTOs;
using NutriNor.Compras.CreditoCompra_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Compras;

[ApiController]
[Authorize]
[Route("api/compras/creditos")]
public class CreditosCompraController(ICreditoCompraCasoUso casoUso) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<CreditoCompraListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await casoUso.ListarAsync(filtro, ct));

    [HttpGet("pendientes")]
    public async Task<IActionResult> ListarPendientes(CancellationToken ct)
        => Ok(await casoUso.ListarPendientesAsync(ct));

    [HttpGet("pagados")]
    public async Task<IActionResult> ListarPagados(CancellationToken ct)
        => Ok(await casoUso.ListarPagadosAsync(ct));

    [HttpGet("proveedor/{idProveedor:int}")]
    public async Task<IActionResult> ListarPorProveedor(int idProveedor, CancellationToken ct)
        => Ok(await casoUso.ListarPorProveedorAsync(idProveedor, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType<CreditoCompraDetalleDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await casoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RegistrarCreditoCompraDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarCreditoCompraDTO request, CancellationToken ct)
    {
        await casoUso.ActualizarAsync(id, request, ct);
        return NoContent();
    }

    [HttpPatch("letras/pagar")]
    public async Task<IActionResult> PagarLetra([FromBody] PagarLetraCreditoDTO request, CancellationToken ct)
    {
        await casoUso.PagarLetraAsync(request, User.IdUsuario(), ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        await casoUso.EliminarAsync(id, ct);
        return NoContent();
    }
}
