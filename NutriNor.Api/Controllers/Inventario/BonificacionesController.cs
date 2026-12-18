using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Compartido.Comun;
using NutriNor.Inventario.Bonificacion_.Web.Aplicacion.DTOs;
using NutriNor.Inventario.Bonificacion_.Web.Aplicacion.Ports;
using NutriNor.Compartido.Importacion;
using NutriNor.Inventario.Importacion_.Web.Aplicacion.DTOs;
using NutriNor.Inventario.Importacion_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Inventario;

[ApiController]
[Authorize]
[Route("api/inventario/bonificaciones")]
public class BonificacionesController(IBonificacionCasoUso casoUso, IImportarInventarioCasoUso importador) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<BonificacionListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await casoUso.ListarAsync(filtro, ct));

    [HttpGet("vigentes")]
    public async Task<IActionResult> ListarVigentes(CancellationToken ct)
        => Ok(await casoUso.ListarVigentesAsync(ct));

    [HttpGet("producto/{idProducto:int}")]
    public async Task<IActionResult> ListarVigentesPorProducto(int idProducto, CancellationToken ct)
        => Ok(await casoUso.ListarVigentesPorProductoAsync(idProducto, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType<BonificacionDetalleDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await casoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RegistrarBonificacionDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarAsync(request, ct);
        return Created($"api/inventario/bonificaciones/{id}", new { id });
    }

    /// <summary>Crea registros desde las filas de un Excel. Con soloValidar devuelve la vista previa sin guardar.</summary>
    [HttpPost("importar")]
    [ProducesResponseType<ResultadoImportacionDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Importar([FromBody] ImportarDTO<FilaBonificacionDTO> request, CancellationToken ct)
        => Ok(await importador.ImportarBonificacionesAsync(request, ct));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarBonificacionDTO request, CancellationToken ct)
    {
        await casoUso.ActualizarAsync(id, request, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/desactivar")]
    public async Task<IActionResult> Desactivar(int id, CancellationToken ct)
    {
        await casoUso.DesactivarAsync(id, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/activar")]
    public async Task<IActionResult> Activar(int id, CancellationToken ct)
    {
        await casoUso.ActivarAsync(id, ct);
        return NoContent();
    }
}
