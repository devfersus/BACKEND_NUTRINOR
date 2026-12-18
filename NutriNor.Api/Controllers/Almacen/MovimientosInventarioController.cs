using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Almacen.Importacion_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.Importacion_.Web.Aplicacion.Ports;
using NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.Ports;
using NutriNor.Api.Extensiones;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Importacion;

namespace NutriNor.Api.Controllers.Almacen;

[ApiController]
[Authorize]
[Route("api/almacen/movimientos")]
public class MovimientosInventarioController(IMovimientoInventarioCasoUso casoUso, IImportarAlmacenCasoUso importador) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<MovimientoInventarioListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await casoUso.ListarAsync(filtro, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType<MovimientoInventarioDetalleDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await casoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Registrar([FromBody] RegistrarMovimientoInventarioDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id });
    }

    /// <summary>Crea registros desde las filas de un Excel. Con soloValidar devuelve la vista previa sin guardar.</summary>
    [HttpPost("importar")]
    [ProducesResponseType<ResultadoImportacionDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Importar([FromBody] ImportarDTO<FilaMovimientoDTO> request, CancellationToken ct)
        => Ok(await importador.ImportarMovimientosAsync(request, User.IdUsuario(), ct));

    [HttpPatch("{id:int}/aplicar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Aplicar(int id, CancellationToken ct)
    {
        await casoUso.AplicarAsync(id, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Anular(int id, CancellationToken ct)
    {
        await casoUso.AnularAsync(id, ct);
        return NoContent();
    }
}
