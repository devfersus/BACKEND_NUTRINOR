using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Api.Actividad_;
using NutriNor.Compartido.Comun;

namespace NutriNor.Api.Controllers.Auth;

/// <summary>Actividad de usuarios: sin [PermiteVendedor], solo para ADMINISTRADOR.</summary>
[ApiController]
[Authorize]
[Route("api/actividad")]
public class ActividadController(ActividadConsulta consulta) : ControllerBase
{
    /// <summary>Acciones de los usuarios, de la más reciente a la más antigua, con los datos antes y después.</summary>
    [HttpGet]
    [ProducesResponseType<RespuestaPaginada<ActividadDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroActividad filtro, CancellationToken ct)
        => Ok(await consulta.ListarAsync(filtro, ct));
}
