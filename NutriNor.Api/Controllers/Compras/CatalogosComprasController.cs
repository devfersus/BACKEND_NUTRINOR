using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Compras.Catalogos_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Compras;

[ApiController]
[Authorize]
[Route("api/compras/catalogos")]
public class CatalogosComprasController(ICatalogoCasoUsoCompras casoUso) : ControllerBase
{
    [HttpGet("tipos-documento")]
    public async Task<IActionResult> ObtenerTiposDocumento(CancellationToken ct)
        => Ok(await casoUso.ListarTiposDocumentoCompraAsync(ct: ct));

    [HttpGet("entidades-financieras")]
    public async Task<IActionResult> ObtenerEntidadesFinancieras(CancellationToken ct)
        => Ok(await casoUso.ListarEntidadesFinancierasAsync(ct: ct));

    [HttpGet("configuracion-abastecimiento")]
    public async Task<IActionResult> ObtenerConfiguracionAbastecimiento(CancellationToken ct)
        => Ok(await casoUso.ObtenerConfiguracionAbastecimientoAsync(ct));
}
