using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Api.Middleware;
using NutriNor.Almacen.Importacion_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.Importacion_.Web.Aplicacion.Ports;
using NutriNor.Almacen.SolicitudTraslado_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.SolicitudTraslado_.Web.Aplicacion.Ports;
using NutriNor.Api.Extensiones;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Importacion;

namespace NutriNor.Api.Controllers.Almacen;

[ApiController]
[Authorize]
[PermiteVendedor]
[Route("api/almacen/solicitudes-traslado")]
public class SolicitudesTrasladoController(ISolicitudTrasladoCasoUso casoUso, IImportarAlmacenCasoUso importador) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<SolicitudTrasladoListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
        => Ok(await casoUso.ListarAsync(filtro, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await casoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RegistrarSolicitudTrasladoDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id });
    }

    /// <summary>Crea registros desde las filas de un Excel. Con soloValidar devuelve la vista previa sin guardar.</summary>
    [HttpPost("importar")]
    [ProducesResponseType<ResultadoImportacionDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Importar([FromBody] ImportarDTO<FilaSolicitudTrasladoDTO> request, CancellationToken ct)
        => Ok(await importador.ImportarSolicitudesAsync(request, User.IdUsuario(), ct));

    [HttpPatch("{id:int}/aprobar")]
    public async Task<IActionResult> Aprobar(int id, [FromBody] AprobarSolicitudTrasladoDTO request, CancellationToken ct)
    {
        await casoUso.AprobarAsync(id, request, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/rechazar")]
    public async Task<IActionResult> Rechazar(int id, [FromBody] RechazarSolicitudTrasladoDTO request, CancellationToken ct)
    {
        await casoUso.RechazarAsync(id, request, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/completar")]
    public async Task<IActionResult> Completar(int id, [FromBody] CompletarSolicitudTrasladoDTO request, CancellationToken ct)
    {
        await casoUso.CompletarAsync(id, request, ct);
        return NoContent();
    }
}
