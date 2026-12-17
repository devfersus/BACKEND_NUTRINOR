using NutriNor.Compartido.Comun;
using NutriNor.Ventas.Venta_.Web.Aplicacion.DTOs;
using NutriNor.Ventas.Venta_.Web.Aplicacion.Ports;
using NutriNor.Ventas.Venta_.Web.Dominio.Entidad;
using NutriNor.Ventas.Venta_.Web.Dominio.Interface;
using NutriNor.Ventas.Venta_.Web.Dominio.Excepciones;

namespace NutriNor.Ventas.Venta_.Web.Aplicacion.CasosUso;

public class VentaServicioAplicacion(IVentaRepositorio ventaRepositorio, IFuncionesBd funcionesBd) : IVentaCasoUso
{
    public async Task<VentaDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var v = await ventaRepositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(v);
    }

    public async Task<RespuestaPaginada<VentaListadoDTO>> ListarAsync(FiltroVentaDTO filtro, CancellationToken ct = default)
    {
        var pagina = await ventaRepositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<VentaListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<VentaListadoDTO>> ListarPorClienteAsync(int idCliente, CancellationToken ct = default)
    {
        var lista = await ventaRepositorio.ListarPorClienteAsync(idCliente, ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<int> RegistrarAsync(RegistrarVentaDTO request, CancellationToken ct = default)
    {
        if (request.Detalles is null || request.Detalles.Count == 0)
            throw new VentaExcepcionDominio("Agregue al menos un producto a la venta.");
        if (request.Detalles.Any(d => d.Cantidad <= 0))
            throw new VentaExcepcionDominio("Las cantidades deben ser mayores a cero.");
        if (request.EsCredito && request.Cuotas.Count == 0 && request.FechaVencimiento is null && (request.DiasCredito ?? 0) <= 0)
            throw new VentaExcepcionDominio("Una venta al crédito necesita cuotas, días de crédito o fecha de vencimiento.");
        if (request.Cuotas.Count > 0 && Math.Abs(request.Cuotas.Sum(c => c.Monto) - request.Total) > 0.05m)
            throw new VentaExcepcionDominio($"La suma de las cuotas ({request.Cuotas.Sum(c => c.Monto):0.00}) no coincide con el total ({request.Total:0.00}).");

        var venta = Venta.Registrar(
            request.IdTipoComprobante,
            request.IdSerie,
            request.Serie,
            request.IdCliente,
            request.IdMoneda,
            request.TipoCambio,
            request.IdAlmacen,
            request.IdEmpleado,
            request.FechaEmision,
            request.FechaVencimiento,
            request.DiasCredito,
            request.EsCredito,
            request.Observacion,
            request.NombreCliente,
            request.DocumentoCliente,
            request.DireccionCliente,
            request.OrigenVenta,
            request.IgvIncluido,
            request.TipoImpresion,
            request.Subtotal,
            request.Igv,
            request.Isc,
            request.Icbper,
            request.DescuentoGlobal,
            request.DescuentoTotal,
            request.Total,
            request.IdMotivoNotaCredito,
            request.IdCaja,
            request.IdUsuario);

        short item = 1;
        foreach (var d in request.Detalles)
        {
            var detalle = DetalleVenta.Crear(
                0,
                item++,
                d.IdProducto,
                d.IdAlmacen,
                d.IdUnidadMedida,
                d.IdAfectacionIgv,
                d.Cantidad,
                d.CantidadBase,
                d.PrecioUnitario,
                d.TipoDescuento,
                d.ValorDescuento,
                d.Descuento,
                d.CostoUnitario,
                d.IdProductoLote);
            venta.Detalles.Add(detalle);
        }

        foreach (var c in request.Cuotas)
        {
            var cuota = CuotaVenta.Crear(0, c.Numero, c.Monto, c.FechaLimite);
            venta.Cuotas.Add(cuota);
        }

        await ventaRepositorio.AgregarAsync(venta, ct);
        return venta.Id;
    }

    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var venta = await ventaRepositorio.ObtenerPorIdAsync(id, ct);   // 404 si no existe
        if (venta.Estado == "ELIMINADA")
            throw new VentaExcepcionDominio($"La venta {venta.NumeroComprobante} ya está eliminada.");
        // fn_venta_eliminar devuelve el stock si la venta estaba emitida y anula sus cobros
        await funcionesBd.EjecutarAsync($"SELECT fn_venta_eliminar({id})", ct);
    }

    public async Task EmitirAsync(int id, int? idUsuario, CancellationToken ct = default)
    {
        var venta = await ventaRepositorio.ObtenerPorIdAsync(id, ct);
        if (venta.Estado != "GUARDADA")
            throw new VentaExcepcionDominio($"La venta {venta.NumeroComprobante} ya fue emitida o está eliminada (estado {venta.Estado}).");
        if (venta.EsCredito && venta.Cuotas.Count > 0 && Math.Abs(venta.Cuotas.Sum(c => c.Monto) - venta.Total) > 0.05m)
            throw new VentaExcepcionDominio($"La suma de las cuotas ({venta.Cuotas.Sum(c => c.Monto):0.00}) no coincide con el total ({venta.Total:0.00}).");
        await funcionesBd.EjecutarAsync($"SELECT fn_venta_emitir({id}, {idUsuario})", ct);
    }

    public async Task<int> RegistrarCobroAsync(int id, RegistrarCobroVentaDTO request, int? idUsuario, CancellationToken ct = default)
    {
        var venta = await ventaRepositorio.ObtenerPorIdAsync(id, ct);
        if (request.Monto <= 0)
            throw new VentaExcepcionDominio("El monto del cobro debe ser mayor a cero.");
        if (venta.Estado is not ("PENDIENTE" or "PAGADO"))
            throw new VentaExcepcionDominio($"Solo se cobran ventas emitidas (la venta está {venta.Estado}).");
        if (request.Monto > venta.SaldoPendiente + 0.009m)
            throw new VentaExcepcionDominio($"El cobro ({request.Monto:0.00}) supera el saldo pendiente ({venta.SaldoPendiente:0.00}).");
        return await funcionesBd.EscalarAsync<int>(
            $"SELECT fn_venta_registrar_pago({id}, {request.Monto}, {request.IdMetodoPago}, {request.IdCuenta}, now(), {request.Glosa}, NULL, NULL, {idUsuario}) AS \"Value\"", ct);
    }

    public async Task AplicarPagoAsync(int id, decimal monto, CancellationToken ct = default)
    {
        var venta = await ventaRepositorio.ObtenerPorIdAsync(id, ct);
        venta.AplicarPago(monto);
        await ventaRepositorio.ActualizarAsync(venta, ct);
    }

    // ── Orden de Despacho ────────────────────────────────────────────────
    public async Task<int> RegistrarOrdenDespachoAsync(RegistrarOrdenDespachoDTO request, CancellationToken ct = default)
    {
        var orden = OrdenDespacho.Registrar(
            request.IdVenta,
            request.IdAlmacen,
            request.FechaDespacho,
            request.Observacion,
            request.IdUsuario);

        short item = 1;
        foreach (var d in request.Detalles)
        {
            var det = DetalleOrdenDespacho.Crear(0, d.IdProducto, d.IdUnidadMedida, d.Cantidad, item++);
            orden.Detalles.Add(det);
        }

        await ventaRepositorio.AgregarOrdenDespachoAsync(orden, ct);
        return orden.Id;
    }

    public async Task<OrdenDespachoDTO> ObtenerOrdenDespachoAsync(int id, CancellationToken ct = default)
    {
        var o = await ventaRepositorio.ObtenerOrdenDespachoAsync(id, ct);
        return ToOrdenDTO(o);
    }

    public async Task<List<OrdenDespachoDTO>> ListarOrdenesDespachoAsync(int? idVenta, string? estado, CancellationToken ct = default)
    {
        var lista = await ventaRepositorio.ListarOrdenesDespachoAsync(idVenta, estado, ct);
        return lista.Select(ToOrdenDTO).ToList();
    }

    public async Task DespacharOrdenAsync(int id, CancellationToken ct = default)
    {
        var orden = await ventaRepositorio.ObtenerOrdenDespachoAsync(id, ct);
        orden.Despachar();
        await ventaRepositorio.ActualizarOrdenDespachoAsync(orden, ct);
    }

    public async Task AnularOrdenDespachoAsync(int id, CancellationToken ct = default)
    {
        var orden = await ventaRepositorio.ObtenerOrdenDespachoAsync(id, ct);
        orden.Anular();
        await ventaRepositorio.ActualizarOrdenDespachoAsync(orden, ct);
    }

    // ── Pago Nota de Crédito ─────────────────────────────────────────────
    public async Task<int> RegistrarPagoNotaCreditoAsync(RegistrarPagoNotaCreditoDTO request, CancellationToken ct = default)
    {
        var pago = PagoNotaCredito.Registrar(request.IdVenta, request.IdNotaCredito, request.Monto, request.Fecha);
        await ventaRepositorio.AgregarPagoNotaCreditoAsync(pago, ct);
        return pago.Id;
    }

    public async Task<List<PagoNotaCreditoDTO>> ListarPagosNotaCreditoAsync(int idVenta, CancellationToken ct = default)
    {
        var lista = await ventaRepositorio.ListarPagosNotaCreditoPorVentaAsync(idVenta, ct);
        return lista.Select(p => new PagoNotaCreditoDTO(p.Id, p.IdVenta, p.IdNotaCredito, p.Monto, p.Fecha)).ToList();
    }

    // ── Mapeos privados ──────────────────────────────────────────────────
    private static string NombreTipoComprobante(short id) => id switch
    {
        1 => "TICKET INTERNO",
        2 => "BOLETA",
        3 => "FACTURA",
        4 => "NOTA DE CRÉDITO",
        5 => "NOTA DE DÉBITO",
        6 => "PROFORMA",
        _ => $"TIPO {id}",
    };

    private static VentaListadoDTO ToListadoDTO(Venta v) =>
        new(v.Id, v.NumeroComprobante, NombreTipoComprobante(v.IdTipoComprobante), v.FechaEmision, v.IdCliente,
            v.NombreCliente, v.DocumentoCliente, v.Total, v.SaldoPendiente, v.Estado, v.EsCredito);

    private static VentaDetalleDTO ToDetalleDTO(Venta v) =>
        new(v.Id, v.IdTipoComprobante, v.IdSerie, v.Serie, v.Numero, v.NumeroComprobante,
            v.IdCliente, v.IdMoneda, v.TipoCambio, v.IdAlmacen, v.IdEmpleado,
            v.FechaHora, v.FechaEmision, v.FechaVencimiento, v.DiasCredito, v.EsCredito,
            v.Observacion, v.NombreCliente, v.DocumentoCliente, v.DireccionCliente,
            v.OrigenVenta, v.IgvIncluido, v.TipoImpresion,
            v.Subtotal, v.Igv, v.Isc, v.Icbper, v.DescuentoGlobal, v.DescuentoTotal,
            v.Total, v.MontoPagado, v.SaldoPendiente,
            v.IdMotivoNotaCredito, v.Estado, v.IdCaja, v.IdUsuario,
            v.Detalles.Select(d => new DetalleVentaDTO(
                d.Id, d.NumeroItem, d.IdProducto, d.IdAlmacen, d.IdUnidadMedida,
                d.IdAfectacionIgv, d.Cantidad, d.CantidadBase, d.PrecioUnitario,
                d.TipoDescuento, d.ValorDescuento, d.Descuento, d.Importe,
                d.CostoUnitario, d.IdProductoLote)).ToList(),
            v.Cuotas.Select(c => new CuotaVentaDTO(c.Id, c.Numero, c.Monto, c.FechaLimite, c.Pagado)).ToList());

    private static OrdenDespachoDTO ToOrdenDTO(OrdenDespacho o) =>
        new(o.Id, o.IdVenta, o.IdAlmacen, o.FechaDespacho, o.Observacion, o.Estado,
            o.IdUsuario, o.FechaRegistro,
            o.Detalles.Select(d => new DetalleOrdenDespachoDTO(
                d.Id, d.IdProducto, d.IdUnidadMedida, d.Cantidad, d.NumeroItem)).ToList());
}
