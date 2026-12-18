using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Api.Extensiones;
using NutriNor.Api.Middleware;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Importacion;
using NutriNor.Inventario.Importacion_.Web.Aplicacion.DTOs;
using NutriNor.Inventario.Importacion_.Web.Aplicacion.Ports;
using NutriNor.Inventario.Producto_.Web.Aplicacion.DTOs;
using NutriNor.Inventario.Producto_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Inventario;

[ApiController]
[Authorize]
[Route("api/inventario/productos")]
public class ProductosController(IProductoCasoUso casoUso, IImportarInventarioCasoUso importador) : ControllerBase
{
    [HttpGet]
    [PermiteVendedor]
    [ProducesResponseType<RespuestaPaginada<ProductoListadoDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] FiltroPaginado filtro, CancellationToken ct)
    {
        var pagina = await casoUso.ListarAsync(filtro, ct);
        return Ok(User.EsAdministrador() ? pagina : RespuestaPaginada<ProductoListadoDTO>.Crear(
            pagina.Items.Select(SinCostos).ToList(), pagina.Total, pagina.Pagina, pagina.TamanoPagina));
    }

    /// <summary>El vendedor ve el precio de venta, no el de compra ni el costo.</summary>
    private static ProductoListadoDTO SinCostos(ProductoListadoDTO p) =>
        p with { PrecioCompra = 0, CostoPromedio = 0 };

    [HttpGet("activos")]
    [PermiteVendedor]
    public async Task<IActionResult> ListarActivos([FromQuery] string? busqueda, CancellationToken ct)
    {
        var lista = await casoUso.ListarActivosAsync(ct);
        if (!User.EsAdministrador()) lista = lista.Select(SinCostos).ToList();
        if (string.IsNullOrWhiteSpace(busqueda)) return Ok(lista);
        var b = busqueda.Trim();
        return Ok(lista.Where(p =>
            (p.Descripcion?.Contains(b, StringComparison.OrdinalIgnoreCase) ?? false) ||
            (p.CodigoInterno?.Contains(b, StringComparison.OrdinalIgnoreCase) ?? false)).ToList());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<ProductoDetalleDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
        => Ok(await casoUso.ObtenerPorIdAsync(id, ct));

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Registrar([FromBody] RegistrarProductoDTO request, CancellationToken ct)
    {
        var id = await casoUso.RegistrarAsync(request, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id });
    }

    /// <summary>Crea productos desde las filas de un Excel. Con soloValidar devuelve la vista previa sin guardar.</summary>
    [HttpPost("importar")]
    [ProducesResponseType<ResultadoImportacionDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Importar([FromBody] ImportarDTO<FilaProductoDTO> request, CancellationToken ct)
        => Ok(await importador.ImportarProductosAsync(request, ct));

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarProductoDTO request, CancellationToken ct)
    {
        await casoUso.ActualizarAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        await casoUso.EliminarAsync(id, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/restaurar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Restaurar(int id, CancellationToken ct)
    {
        await casoUso.RestaurarAsync(id, ct);
        return NoContent();
    }
}
