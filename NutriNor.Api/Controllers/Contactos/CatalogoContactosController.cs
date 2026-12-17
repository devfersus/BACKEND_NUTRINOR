using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Contactos.Catalogos_.Web.Aplicacion.DTOs;
using NutriNor.Contactos.Catalogos_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Contactos;

[ApiController]
[Authorize]
[Route("api/contactos/catalogos")]
public class CatalogoContactosController(ICatalogoCasoUso catalogoCasoUso) : ControllerBase
{
    // ── Tipos de documento ───────────────────────────────────────────────
    [HttpGet("tipos-documento")]
    [ProducesResponseType<List<TipoDocumentoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> TiposDocumento([FromQuery] bool soloActivos = true, CancellationToken ct = default)
        => Ok(await catalogoCasoUso.ListarTiposDocumentoAsync(soloActivos, ct));

    // ── Ubigeo ───────────────────────────────────────────────────────────
    [HttpGet("ubigeo")]
    [ProducesResponseType<List<UbigeoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> BuscarUbigeo([FromQuery] string termino, CancellationToken ct = default)
        => Ok(await catalogoCasoUso.BuscarUbigeoAsync(termino, ct));

    // ── Categorías de cliente ────────────────────────────────────────────
    [HttpGet("categorias-cliente")]
    [ProducesResponseType<List<CategoriaClienteDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> CategoriasCliente(CancellationToken ct = default)
        => Ok(await catalogoCasoUso.ListarCategoriasClienteAsync(ct));

    [HttpPost("categorias-cliente")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> RegistrarCategoriaCliente([FromBody] RegistrarCategoriaClienteDTO request, CancellationToken ct)
    {
        var id = await catalogoCasoUso.RegistrarCategoriaClienteAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, new { id });
    }

    [HttpPut("categorias-cliente/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ActualizarCategoriaCliente(int id, [FromBody] ActualizarCategoriaClienteDTO request, CancellationToken ct)
    {
        await catalogoCasoUso.ActualizarCategoriaClienteAsync(id, request, ct);
        return NoContent();
    }

    // ── Categorías de proveedor ──────────────────────────────────────────
    [HttpGet("categorias-proveedor")]
    [ProducesResponseType<List<CategoriaProveedorDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> CategoriasProveedor(CancellationToken ct = default)
        => Ok(await catalogoCasoUso.ListarCategoriasProveedorAsync(ct));

    [HttpPost("categorias-proveedor")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> RegistrarCategoriaProveedor([FromBody] RegistrarCategoriaProveedorDTO request, CancellationToken ct)
    {
        var id = await catalogoCasoUso.RegistrarCategoriaProveedorAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, new { id });
    }

    [HttpPut("categorias-proveedor/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ActualizarCategoriaProveedor(int id, [FromBody] ActualizarCategoriaProveedorDTO request, CancellationToken ct)
    {
        await catalogoCasoUso.ActualizarCategoriaProveedorAsync(id, request, ct);
        return NoContent();
    }

    // ── Roles ────────────────────────────────────────────────────────────
    [HttpGet("roles")]
    [ProducesResponseType<List<RolDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Roles(CancellationToken ct = default)
        => Ok(await catalogoCasoUso.ListarRolesAsync(ct));

    [HttpPost("roles")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> RegistrarRol([FromBody] RegistrarRolDTO request, CancellationToken ct)
    {
        var id = await catalogoCasoUso.RegistrarRolAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, new { id });
    }

    [HttpPut("roles/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ActualizarRol(int id, [FromBody] ActualizarRolDTO request, CancellationToken ct)
    {
        await catalogoCasoUso.ActualizarRolAsync(id, request, ct);
        return NoContent();
    }
}
