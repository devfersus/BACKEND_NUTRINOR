using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Almacen.Importacion_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.Importacion_.Web.Aplicacion.Ports;
using NutriNor.Almacen.TomaInventario_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.TomaInventario_.Web.Aplicacion.Ports;
using NutriNor.Api.Extensiones;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Importacion;

namespace NutriNor.Api.Controllers.Almacen;

[ApiController]
[Authorize]
[Route("api/almacen/tomas-inventario")]
public class TomasInventarioController(ITomaInventarioCasoUso casoUso, IImportarAlmacenCasoUso importador) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<TomaInventarioListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await casoUso.ListarAsync(filtro, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await casoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost("abrir")]
    public async Task<IActionResult> Abrir([FromBody] AbrirTomaInventarioDTO request, CancellationToken ct)
    {
        var id = await casoUso.AbrirAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id });
    }

    /// <summary>Crea registros desde las filas de un Excel. Con soloValidar devuelve la vista previa sin guardar.</summary>
    [HttpPost("importar")]
    [ProducesResponseType<ResultadoImportacionDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Importar([FromBody] ImportarDTO<FilaConteoDTO> request, CancellationToken ct)
        => Ok(await importador.ImportarConteosAsync(request, User.IdUsuario(), ct));

    [HttpPatch("{id:int}/cerrar")]
    public async Task<IActionResult> Cerrar(int id, CancellationToken ct)
    {
        await casoUso.CerrarAsync(id, ct);
        return NoContent();
    }

    /// <summary>Registra lo contado de un producto de la toma.</summary>
    [HttpPatch("{id:int}/conteo")]
    public async Task<IActionResult> RegistrarConteo(int id, [FromBody] RegistrarConteoDTO request, CancellationToken ct)
    {
        await casoUso.RegistrarConteoAsync(id, request, ct);
        return NoContent();
    }

    /// <summary>Ajusta el stock de un producto a lo contado (entrada o salida por ajuste en el kardex).</summary>
    [HttpPost("{id:int}/detalles/{idDetalle:int}/ajustar")]
    public async Task<IActionResult> Ajustar(int id, int idDetalle, CancellationToken ct)
    {
        await casoUso.AjustarDetalleAsync(id, idDetalle, ct);
        return NoContent();
    }
}
