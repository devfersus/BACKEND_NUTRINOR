using NutriNor.Compartido.Comun;
using NutriNor.Inventario.Bonificacion_.Web.Aplicacion.DTOs;
using NutriNor.Inventario.Bonificacion_.Web.Aplicacion.Ports;
using NutriNor.Inventario.Bonificacion_.Web.Dominio.Entidad;
using NutriNor.Inventario.Bonificacion_.Web.Dominio.Interface;

namespace NutriNor.Inventario.Bonificacion_.Web.Aplicacion.CasosUso;

public class BonificacionServicioAplicacion(IBonificacionRepositorio repositorio) : IBonificacionCasoUso
{
    public async Task<RespuestaPaginada<BonificacionListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await repositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<BonificacionListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<BonificacionListadoDTO>> ListarVigentesAsync(CancellationToken ct = default)
    {
        var lista = await repositorio.ListarVigentesAsync(ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<List<BonificacionDetalleDTO>> ListarVigentesPorProductoAsync(int idProducto, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarVigentesPorProductoAsync(idProducto, ct);
        return lista.Select(ToDetalleDTO).ToList();
    }

    public async Task<BonificacionDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var b = await repositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(b);
    }

    public async Task<int> RegistrarAsync(RegistrarBonificacionDTO request, CancellationToken ct = default)
    {
        var bonificacion = Bonificacion.Registrar(
            request.Nombre,
            request.TipoBonificacion,
            request.IdProductoBonificacion,
            request.CantidadBonificacion,
            request.ValorBonificacion,
            request.EsPorcentaje,
            request.CantidadMinima,
            request.IdUnidadMedida,
            request.FechaDesde,
            request.FechaHasta,
            request.LimiteUso,
            request.AplicarA);

        foreach (var idProd in request.IdProductos)
            bonificacion.Productos.Add(BonificacionProducto.Crear(0, idProd));

        foreach (var idCat in request.IdCategorias)
            bonificacion.Categorias.Add(BonificacionCategoria.Crear(0, idCat));

        await repositorio.AgregarAsync(bonificacion, ct);
        return bonificacion.Id;
    }

    public async Task ActualizarAsync(int id, ActualizarBonificacionDTO request, CancellationToken ct = default)
    {
        var bonificacion = await repositorio.ObtenerPorIdAsync(id, ct);
        bonificacion.Actualizar(
            request.Nombre,
            request.ValorBonificacion,
            request.CantidadBonificacion,
            request.CantidadMinima,
            request.FechaDesde,
            request.FechaHasta,
            request.LimiteUso);

        bonificacion.Productos.Clear();
        foreach (var idProd in request.IdProductos)
            bonificacion.Productos.Add(BonificacionProducto.Crear(id, idProd));

        bonificacion.Categorias.Clear();
        foreach (var idCat in request.IdCategorias)
            bonificacion.Categorias.Add(BonificacionCategoria.Crear(id, idCat));

        await repositorio.ActualizarAsync(bonificacion, ct);
    }

    public async Task DesactivarAsync(int id, CancellationToken ct = default)
    {
        var bonificacion = await repositorio.ObtenerPorIdAsync(id, ct);
        bonificacion.Desactivar();
        await repositorio.ActualizarAsync(bonificacion, ct);
    }

    public async Task ActivarAsync(int id, CancellationToken ct = default)
    {
        var bonificacion = await repositorio.ObtenerPorIdAsync(id, ct);
        bonificacion.Activar();
        await repositorio.ActualizarAsync(bonificacion, ct);
    }

    // ── Mapeos ────────────────────────────────────────────────────────────
    private static BonificacionListadoDTO ToListadoDTO(Bonificacion b) =>
        new(b.Id, b.Nombre, b.TipoBonificacion, b.CantidadMinima, b.IdUnidadMedida,
            b.FechaDesde, b.FechaHasta, b.LimiteUso, b.VecesUsado, b.AplicarA,
            b.Activo, b.FechaCreacion);

    private static BonificacionDetalleDTO ToDetalleDTO(Bonificacion b) =>
        new(b.Id, b.Nombre, b.TipoBonificacion,
            b.IdProductoBonificacion, b.CantidadBonificacion,
            b.ValorBonificacion, b.EsPorcentaje,
            b.CantidadMinima, b.IdUnidadMedida,
            b.FechaDesde, b.FechaHasta, b.LimiteUso, b.VecesUsado,
            b.AplicarA, b.Activo, b.FechaCreacion,
            b.Productos.Select(p => p.IdProducto).ToList(),
            b.Categorias.Select(c => c.IdCategoria).ToList());
}
