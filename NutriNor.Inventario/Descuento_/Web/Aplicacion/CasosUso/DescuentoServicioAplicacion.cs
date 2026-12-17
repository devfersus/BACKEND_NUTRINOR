using NutriNor.Compartido.Comun;
using NutriNor.Inventario.Descuento_.Web.Aplicacion.DTOs;
using NutriNor.Inventario.Descuento_.Web.Aplicacion.Ports;
using NutriNor.Inventario.Descuento_.Web.Dominio.Entidad;
using NutriNor.Inventario.Descuento_.Web.Dominio.Interface;

namespace NutriNor.Inventario.Descuento_.Web.Aplicacion.CasosUso;

public class DescuentoServicioAplicacion(IDescuentoRepositorio repositorio) : IDescuentoCasoUso
{
    public async Task<RespuestaPaginada<DescuentoListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await repositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<DescuentoListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<DescuentoListadoDTO>> ListarVigentesAsync(CancellationToken ct = default)
    {
        var lista = await repositorio.ListarVigentesAsync(ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<DescuentoDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var d = await repositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(d);
    }

    public async Task<int> RegistrarAsync(RegistrarDescuentoDTO request, CancellationToken ct = default)
    {
        var descuento = Descuento.Registrar(
            request.TipoValor,
            request.Valor,
            request.FechaDesde,
            request.FechaHasta,
            request.LimiteUso,
            request.AplicarA);

        foreach (var idProd in request.IdProductos)
            descuento.Productos.Add(DescuentoProducto.Crear(0, idProd));

        foreach (var idCat in request.IdCategorias)
            descuento.Categorias.Add(DescuentoCategoria.Crear(0, idCat));

        await repositorio.AgregarAsync(descuento, ct);
        return descuento.Id;
    }

    public async Task ActualizarAsync(int id, ActualizarDescuentoDTO request, CancellationToken ct = default)
    {
        var descuento = await repositorio.ObtenerPorIdAsync(id, ct);
        descuento.Actualizar(request.TipoValor, request.Valor, request.FechaDesde, request.FechaHasta, request.LimiteUso);
        await repositorio.ActualizarAsync(descuento, ct);
    }

    public async Task DesactivarAsync(int id, CancellationToken ct = default)
    {
        var descuento = await repositorio.ObtenerPorIdAsync(id, ct);
        descuento.Desactivar();
        await repositorio.ActualizarAsync(descuento, ct);
    }

    public async Task ActivarAsync(int id, CancellationToken ct = default)
    {
        var descuento = await repositorio.ObtenerPorIdAsync(id, ct);
        descuento.Activar();
        await repositorio.ActualizarAsync(descuento, ct);
    }

    // ── Mapeos privados ──────────────────────────────────────────────────
    private static DescuentoListadoDTO ToListadoDTO(Descuento d) =>
        new(d.Id, d.TipoValor, d.Valor, d.FechaDesde, d.FechaHasta,
            d.LimiteUso, d.VecesUsado, d.AplicarA, d.Activo, d.FechaCreacion);

    private static DescuentoDetalleDTO ToDetalleDTO(Descuento d) =>
        new(d.Id, d.TipoValor, d.Valor, d.FechaDesde, d.FechaHasta,
            d.LimiteUso, d.VecesUsado, d.AplicarA, d.Activo, d.FechaCreacion,
            d.Productos.Select(p => p.IdProducto).ToList(),
            d.Categorias.Select(c => c.IdCategoria).ToList());
}
