using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Api.Extensiones;
using NutriNor.Compartido.Comun;
using NutriNor.Ventas.Proforma_.Web.Aplicacion.DTOs;
using NutriNor.Ventas.Proforma_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Ventas;

[ApiController]
[Authorize]
[Route("api/ventas/proformas")]
public class ProformasController(IProformaCasoUso casoUso) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<ProformaListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await casoUso.ListarAsync(filtro, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await casoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RegistrarProformaDTO request, CancellationToken ct)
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

    /// <summary>Crea una venta a partir de la proforma (luego se emite desde la venta).</summary>
    [HttpPost("{id:int}/convertir-venta")]
    public async Task<IActionResult> ConvertirEnVenta(int id, [FromQuery] int idSerie, [FromQuery] int? idAlmacen, CancellationToken ct)
    {
        var idVenta = await casoUso.ConvertirEnVentaAsync(id, idSerie, idAlmacen, User.IdUsuario(), ct);
        return Ok(new { idVenta });
    }
}
