using NutriNor.Compartido.Comun;
using NutriNor.Compras.OrdenCompra_.Web.Aplicacion.DTOs;
using NutriNor.Compras.OrdenCompra_.Web.Aplicacion.Ports;
using NutriNor.Compras.OrdenCompra_.Web.Dominio.Entidad;
using NutriNor.Compras.OrdenCompra_.Web.Dominio.Interface;

namespace NutriNor.Compras.OrdenCompra_.Web.Aplicacion.CasosUso;

public class OrdenCompraServicioAplicacion(IOrdenCompraRepositorio repositorio) : IOrdenCompraCasoUso
{
    public async Task<OrdenCompraDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var orden = await repositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(orden);
    }

    public async Task<RespuestaPaginada<OrdenCompraListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await repositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<OrdenCompraListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<OrdenCompraListadoDTO>> ListarPendientesAsync(int? idProveedor, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarPendientesAsync(idProveedor, ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<int> RegistrarAsync(RegistrarOrdenCompraDTO request, CancellationToken ct = default)
    {
        var orden = OrdenCompra.Registrar(
            request.IdProveedor,
            request.FechaOrden,
            request.IdMoneda,
            request.TipoCambio,
            request.IdAlmacen,
            request.Observacion,
            request.IdUsuario,
            request.Serie);

        foreach (var d in request.Detalles)
            orden.Detalles.Add(DetalleOrdenCompra.Crear(0, d.NumeroItem, d.IdProducto, d.IdUnidadMedida,
                d.Cantidad, d.Importe, d.TipoIgv, d.ValorCompra, d.Impuesto, d.PrecioUnitario,
                d.FechaVencimiento, d.CodigoLote));

        RecalcularTotales(orden);
        await repositorio.AgregarAsync(orden, ct);
        return orden.Id;
    }

    public async Task ActualizarAsync(int id, ActualizarOrdenCompraDTO request, CancellationToken ct = default)
    {
        var orden = await repositorio.ObtenerPorIdAsync(id, ct);
        orden.Actualizar(request.IdProveedor, request.FechaOrden, request.IdMoneda,
                         request.TipoCambio, request.IdAlmacen, request.Observacion);

        orden.Detalles.Clear();
        foreach (var d in request.Detalles)
            orden.Detalles.Add(DetalleOrdenCompra.Crear(id, d.NumeroItem, d.IdProducto, d.IdUnidadMedida,
                d.Cantidad, d.Importe, d.TipoIgv, d.ValorCompra, d.Impuesto, d.PrecioUnitario,
                d.FechaVencimiento, d.CodigoLote));

        RecalcularTotales(orden);
        await repositorio.ActualizarAsync(orden, ct);
    }

    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var orden = await repositorio.ObtenerPorIdAsync(id, ct);
        orden.Eliminar();
        await repositorio.ActualizarAsync(orden, ct);
    }

    // ── Privados ─────────────────────────────────────────────────────────
    private static void RecalcularTotales(OrdenCompra orden)
    {
        var subtotal = orden.Detalles.Sum(d => d.ValorCompra);
        var igv      = orden.Detalles.Sum(d => d.Impuesto);
        orden.ActualizarTotales(subtotal, igv, subtotal + igv);
    }

    private static OrdenCompraListadoDTO ToListadoDTO(OrdenCompra o) =>
        new(o.Id, o.Serie, o.Correlativo, o.NumeroComprobante, o.IdProveedor,
            o.FechaOrden, o.Total, o.Estado, o.FechaRegistro);

    private static OrdenCompraDetalleDTO ToDetalleDTO(OrdenCompra o) =>
        new(o.Id, o.Serie, o.Correlativo, o.NumeroComprobante, o.IdProveedor,
            o.FechaOrden, o.IdMoneda, o.TipoCambio, o.IdAlmacen, o.Observacion,
            o.Subtotal, o.Igv, o.Total, o.Estado, o.IdCompra, o.IdUsuario,
            o.FechaRegistro, o.FechaEliminacion,
            o.Detalles.Select(d => new DetalleOrdenCompraDTO(
                d.Id, d.NumeroItem, d.IdProducto, d.IdUnidadMedida,
                d.Cantidad, d.Importe, d.TipoIgv, d.ValorCompra,
                d.Impuesto, d.PrecioUnitario, d.FechaVencimiento, d.CodigoLote)).ToList());
}
