using NutriNor.Compartido.Comun;
using NutriNor.Inventario.Kardex_.Web.Aplicacion.DTOs;
using NutriNor.Inventario.Kardex_.Web.Aplicacion.Ports;
using NutriNor.Inventario.Kardex_.Web.Dominio.Entidad;
using NutriNor.Inventario.Kardex_.Web.Dominio.Interface;

namespace NutriNor.Inventario.Kardex_.Web.Aplicacion.CasosUso;

public class KardexServicioAplicacion(IKardexRepositorio repositorio) : IKardexCasoUso
{
    public async Task<RespuestaPaginada<KardexListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await repositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<KardexListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<KardexListadoDTO>> ListarPorProductoAsync(int idProducto, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarPorProductoAsync(idProducto, ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<KardexDetalleDTO> ObtenerPorIdAsync(long id, CancellationToken ct = default)
    {
        var kardex = await repositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(kardex);
    }

    public async Task<long> RegistrarAsync(RegistrarKardexDTO request, CancellationToken ct = default)
    {
        var kardex = Kardex.Registrar(
            request.IdProducto,
            request.IdAlmacen,
            request.IdProductoLote,
            request.TipoMovimiento,
            request.Origen,
            request.IdOrigen,
            request.Descripcion,
            request.Cantidad,
            request.PrecioCompra,
            request.Saldo);

        await repositorio.AgregarAsync(kardex, ct);
        return kardex.Id;
    }

    // ── Mapeos privados ──────────────────────────────────────────────────
    private static KardexListadoDTO ToListadoDTO(Kardex k) =>
        new(k.Id, k.IdProducto, k.IdAlmacen, k.IdProductoLote,
            k.FechaHora, k.TipoMovimiento, k.Origen, k.IdOrigen,
            k.Descripcion, k.Cantidad, k.PrecioCompra, k.Saldo);

    private static KardexDetalleDTO ToDetalleDTO(Kardex k) =>
        new(k.Id, k.IdProducto, k.IdAlmacen, k.IdProductoLote,
            k.FechaHora, k.TipoMovimiento, k.Origen, k.IdOrigen,
            k.Descripcion, k.Cantidad, k.PrecioCompra, k.Saldo);
}
