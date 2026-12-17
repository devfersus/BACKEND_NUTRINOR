using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Compartido.Comun;
using NutriNor.Inventario.Kardex_.Web.Aplicacion.DTOs;
using NutriNor.Inventario.Kardex_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Inventario;

[ApiController]
[Authorize]
[Route("api/inventario/kardex")]
public class KardexController(IKardexCasoUso casoUso) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<KardexListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await casoUso.ListarAsync(filtro, ct));

    [HttpGet("producto/{idProducto:int}")]
    public async Task<IActionResult> ListarPorProducto(int idProducto, CancellationToken ct)
        => Ok(await casoUso.ListarPorProductoAsync(idProducto, ct));

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Registrar([FromBody] RegistrarKardexDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarAsync(request, ct);
        return Created($"api/inventario/kardex/{id}", new { id });
    }
}
