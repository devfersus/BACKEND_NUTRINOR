using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Api.Middleware;
using NutriNor.Inventario.Catalogos_.Web.Aplicacion.DTOs;
using NutriNor.Inventario.Catalogos_.Web.Aplicacion.Ports;
using NutriNor.Compartido.Importacion;
using NutriNor.Inventario.Importacion_.Web.Aplicacion.DTOs;
using NutriNor.Inventario.Importacion_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Inventario;

[ApiController]
[Authorize]
[Route("api/inventario/catalogos")]
public class CatalogoInventarioController(ICatalogoInventarioCasoUso casoUso, IImportarInventarioCasoUso importador) : ControllerBase
{
    [HttpGet("categorias")]
    public async Task<IActionResult> ObtenerCategorias([FromQuery] bool todos, CancellationToken ct)
        => Ok(await casoUso.ListarCategoriasAsync(soloActivas: !todos, ct: ct));   // todos=true incluye inactivos

    [HttpGet("almacenes")]
    [PermiteVendedor]
    public async Task<IActionResult> ObtenerAlmacenes([FromQuery] bool todos, CancellationToken ct)
        => Ok(await casoUso.ListarAlmacenesAsync(soloActivos: !todos, ct: ct));   // todos=true incluye inactivos

    [HttpGet("unidades-medida")]
    [PermiteVendedor]
    public async Task<IActionResult> ObtenerUnidadesMedida([FromQuery] bool todos, CancellationToken ct)
        => Ok(await casoUso.ListarUnidadesMedidaAsync(soloActivas: !todos, ct: ct));   // todos=true incluye inactivos

    [HttpGet("tipos-impuesto")]
    public async Task<IActionResult> ObtenerTiposImpuesto(CancellationToken ct)
        => Ok(await casoUso.ListarTiposImpuestoAsync(ct));

    /// <summary>Códigos SUNAT que se pueden asignar a una unidad de medida.</summary>
    [HttpGet("unidades-sunat")]
    public async Task<IActionResult> ObtenerUnidadesSunat(CancellationToken ct)
        => Ok(await casoUso.ListarUnidadesSunatAsync(ct));

    /// <summary>Crea registros desde las filas de un Excel. Con soloValidar devuelve la vista previa sin guardar.</summary>
    [HttpPost("categorias/importar")]
    [ProducesResponseType<ResultadoImportacionDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ImportarCategorias([FromBody] ImportarDTO<FilaCategoriaDTO> request, CancellationToken ct)
        => Ok(await importador.ImportarCategoriasAsync(request, ct));

    /// <summary>Crea registros desde las filas de un Excel. Con soloValidar devuelve la vista previa sin guardar.</summary>
    [HttpPost("almacenes/importar")]
    [ProducesResponseType<ResultadoImportacionDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ImportarAlmacenes([FromBody] ImportarDTO<FilaAlmacenDTO> request, CancellationToken ct)
        => Ok(await importador.ImportarAlmacenesAsync(request, ct));

    /// <summary>Crea registros desde las filas de un Excel. Con soloValidar devuelve la vista previa sin guardar.</summary>
    [HttpPost("unidades-medida/importar")]
    [ProducesResponseType<ResultadoImportacionDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ImportarUnidadesMedida([FromBody] ImportarDTO<FilaUnidadMedidaDTO> request, CancellationToken ct)
        => Ok(await importador.ImportarUnidadesMedidaAsync(request, ct));

    [HttpPost("categorias")]
    public async Task<IActionResult> RegistrarCategoria([FromBody] RegistrarCategoriaDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarCategoriaAsync(request, ct);
        return Created($"api/inventario/catalogos/categorias/{id}", new { id });
    }

    [HttpPut("categorias/{id:int}")]
    public async Task<IActionResult> ActualizarCategoria(int id, [FromBody] ActualizarCategoriaDTO request, CancellationToken ct)
    {
        await casoUso.ActualizarCategoriaAsync(id, request, ct);
        return NoContent();
    }

    [HttpPost("almacenes")]
    public async Task<IActionResult> RegistrarAlmacen([FromBody] RegistrarAlmacenDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarAlmacenAsync(request, ct);
        return Created($"api/inventario/catalogos/almacenes/{id}", new { id });
    }

    [HttpPut("almacenes/{id:int}")]
    public async Task<IActionResult> ActualizarAlmacen(int id, [FromBody] ActualizarAlmacenDTO request, CancellationToken ct)
    {
        await casoUso.ActualizarAlmacenAsync(id, request, ct);
        return NoContent();
    }

    [HttpPost("unidades-medida")]
    public async Task<IActionResult> RegistrarUnidadMedida([FromBody] RegistrarUnidadMedidaDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarUnidadMedidaAsync(request, ct);
        return Created($"api/inventario/catalogos/unidades-medida/{id}", new { id });
    }

    [HttpPut("unidades-medida/{id:int}")]
    public async Task<IActionResult> ActualizarUnidadMedida(int id, [FromBody] ActualizarUnidadMedidaDTO request, CancellationToken ct)
    {
        await casoUso.ActualizarUnidadMedidaAsync(id, request, ct);
        return NoContent();
    }
}
