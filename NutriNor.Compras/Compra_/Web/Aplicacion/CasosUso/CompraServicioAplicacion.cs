using NutriNor.Compartido.Comun;
using NutriNor.Compras.Compra_.Web.Aplicacion.DTOs;
using NutriNor.Compras.Compra_.Web.Aplicacion.Ports;
using NutriNor.Compras.Compra_.Web.Dominio.Entidad;
using NutriNor.Compras.Compra_.Web.Dominio.Interface;
using NutriNor.Compras.Compra_.Web.Dominio.Excepciones;

namespace NutriNor.Compras.Compra_.Web.Aplicacion.CasosUso;

public class CompraServicioAplicacion(ICompraRepositorio repositorio, IFuncionesBd funcionesBd) : ICompraCasoUso
{
    public async Task<CompraDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var compra = await repositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(compra);
    }

    public async Task<RespuestaPaginada<CompraListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await repositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<CompraListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<CompraListadoDTO>> ListarPorProveedorAsync(int idProveedor, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarPorProveedorAsync(idProveedor, ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<int> RegistrarAsync(RegistrarCompraDTO request, CancellationToken ct = default)
    {
        if (request.Detalles is null || request.Detalles.Count == 0)
            throw new CompraExcepcionDominio("Agregue al menos un producto a la compra.");
        if (request.Detalles.Any(d => d.Cantidad <= 0))
            throw new CompraExcepcionDominio("Las cantidades deben ser mayores a cero.");
        await ValidarDocumentoUnicoAsync(0, request.IdProveedor, request.IdTipoDocumentoCompra, request.NumeroDocumento, ct);
        var compra = Compra.Registrar(
            request.IdProveedor, request.TipoCompra, request.FechaCompra,
            request.IdTipoDocumentoCompra, request.NumeroDocumento, request.IdMoneda,
            request.TipoCambio, request.IdAlmacen, request.GuiasRemision,
            request.FechaVencimiento, request.Observacion,
            request.IdOrdenCompra, request.IdCompraOrigen, request.IdUsuario);

        AgregarDetallesYGastos(compra, 0, request.Detalles, request.Gastos);
        RecalcularTotales(compra);
        await repositorio.AgregarAsync(compra, ct);
        return compra.Id;
    }

    public async Task ActualizarAsync(int id, ActualizarCompraDTO request, CancellationToken ct = default)
    {
        var compra = await repositorio.ObtenerPorIdAsync(id, ct);
        compra.Actualizar(
            request.IdProveedor, request.TipoCompra, request.FechaCompra,
            request.IdTipoDocumentoCompra, request.NumeroDocumento, request.IdMoneda,
            request.TipoCambio, request.IdAlmacen, request.GuiasRemision,
            request.FechaVencimiento, request.Observacion, request.SubtotalManual);

        compra.Detalles.Clear();
        compra.Gastos.Clear();
        AgregarDetallesYGastos(compra, id, request.Detalles, request.Gastos);
        RecalcularTotales(compra);
        await repositorio.ActualizarAsync(compra, ct);
    }

    public async Task CambiarEstadoAsync(int id, string nuevoEstado, CancellationToken ct = default)
    {
        var compra = await repositorio.ObtenerPorIdAsync(id, ct);
        compra.CambiarEstado(nuevoEstado);
        await repositorio.ActualizarAsync(compra, ct);
    }

    public async Task VerificarAsync(int id, CancellationToken ct = default)
    {
        var compra = await repositorio.ObtenerPorIdAsync(id, ct);
        compra.Verificar();
        await repositorio.ActualizarAsync(compra, ct);
    }

    public async Task AplicarStockAsync(int id, CancellationToken ct = default)
    {
        var compra = await repositorio.ObtenerPorIdAsync(id, ct);
        compra.AplicarStock();
        await repositorio.ActualizarAsync(compra, ct);
    }

    public async Task RegistrarPagoAsync(RegistrarPagoCompraDTO request, CancellationToken ct = default)
    {
        var compra = await repositorio.ObtenerPorIdAsync(request.IdCompra, ct);
        var pago   = PagoCompra.Crear(request.IdMovimientoFinanciero, request.IdCompra, request.Monto);
        compra.Pagos.Add(pago);
        compra.AplicarPago(compra.MontoPagado + request.Monto);
        await repositorio.ActualizarAsync(compra, ct);
    }

    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var compra = await repositorio.ObtenerPorIdAsync(id, ct);   // 404 si no existe
        if (compra.Estado == "ELIMINADO")
            throw new CompraExcepcionDominio($"La compra {id} ya está eliminada.");
        // fn_compra_eliminar revierte el stock ingresado, anula los pagos y libera la orden de compra
        await funcionesBd.EjecutarAsync($"SELECT fn_compra_eliminar({id})", ct);
    }

    public async Task ConfirmarAsync(int id, ConfirmarCompraDTO request, int? idUsuario, CancellationToken ct = default)
    {
        var compra = await repositorio.ObtenerPorIdAsync(id, ct);
        if (compra.Estado != "BORRADOR")
            throw new CompraExcepcionDominio($"La compra {id} ya está registrada (estado {compra.Estado}).");
        await funcionesBd.EnTransaccionAsync(async () =>
        {
            await funcionesBd.EjecutarAsync(
                $"SELECT fn_compra_registrar({id}, {request.IdMetodoPago}, {request.IdCuenta}, {idUsuario})", ct);
            if (compra.IdOrdenCompra is not null)
                await funcionesBd.EjecutarAsync(
                    $"UPDATE orden_compra SET estado = 'CONCRETADO', id_compra = {id} WHERE id_orden_compra = {compra.IdOrdenCompra} AND estado = 'PENDIENTE'", ct);
        }, ct);
    }

    public async Task<int> PagarAsync(int id, PagarCompraDTO request, int? idUsuario, CancellationToken ct = default)
    {
        var compra = await repositorio.ObtenerPorIdAsync(id, ct);
        if (request.Monto <= 0)
            throw new CompraExcepcionDominio("El monto del pago debe ser mayor a cero.");
        if (compra.Estado is "BORRADOR" or "ELIMINADO")
            throw new CompraExcepcionDominio($"Solo se pagan compras registradas (la compra está {compra.Estado}).");
        if (request.Monto > compra.SaldoPendiente + 0.009m)
            throw new CompraExcepcionDominio($"El pago ({request.Monto:0.00}) supera el saldo pendiente ({compra.SaldoPendiente:0.00}).");
        var montos = new[] { request.Monto };
        var compras = new[] { id };
        return await funcionesBd.EscalarAsync<int>(
            $"SELECT fn_compra_registrar_pago({compras}, {montos}, {request.IdMetodoPago}, {request.IdCuenta}, now(), 23, {request.Glosa}, NULL, NULL, {idUsuario}) AS \"Value\"", ct);
    }

    private async Task ValidarDocumentoUnicoAsync(int idCompra, int idProveedor, int idTipoDocumento, string? numero, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(numero)) return;
        var n = numero.Trim();
        var existe = await funcionesBd.EscalarAsync<int>(
            $"SELECT count(*)::int AS \"Value\" FROM compra WHERE id_proveedor = {idProveedor} AND id_tipo_documento_compra = {idTipoDocumento} AND upper(trim(numero_documento)) = upper({n}) AND estado <> 'ELIMINADO' AND id_compra <> {idCompra}", ct);
        if (existe > 0)
            throw new CompraExcepcionDominio($"Ya existe una compra de este proveedor con el documento {n}.");
    }

    // ── Privados ─────────────────────────────────────────────────────────
    private static void AgregarDetallesYGastos(
        Compra compra,
        int    idCompra,
        List<RegistrarDetalleCompraDTO> detalles,
        List<RegistrarGastoCompraDTO>   gastos)
    {
        foreach (var d in detalles)
        {
            var detalle = DetalleCompra.Crear(idCompra, d.NumeroItem, d.IdProducto, d.IdUnidadMedida,
                d.Cantidad, d.CantidadBase, d.Importe, d.TipoIgv, d.ValorCompra, d.Impuesto,
                d.PrecioUnitario, d.Gasto, d.CostoUnitario, d.EsRegalo, d.CodigoLote,
                d.FechaVencimiento, d.IdProductoLote, d.PrecioVenta, d.PorcentajeIncremento);
            foreach (var pu in d.PreciosUnidad)
                detalle.PreciosUnidad.Add(DetalleCompraPrecioUnidad.Crear(0, pu.IdUnidadMedida, pu.PrecioVenta));
            compra.Detalles.Add(detalle);
        }
        foreach (var g in gastos)
            compra.Gastos.Add(GastoCompra.Crear(idCompra, g.IdConcepto, g.Monto, g.Nota));
    }

    private static void RecalcularTotales(Compra compra)
    {
        var subtotal    = compra.Detalles.Sum(d => d.ValorCompra);
        var igv         = compra.Detalles.Sum(d => d.Impuesto);
        var totalGastos = compra.Gastos.Sum(g => g.Monto);
        compra.ActualizarTotales(subtotal, igv, totalGastos, subtotal + igv + totalGastos);
    }

    private static CompraListadoDTO ToListadoDTO(Compra c) =>
        new(c.Id, c.IdProveedor, c.TipoCompra, c.FechaCompra, c.IdTipoDocumentoCompra,
            c.NumeroDocumento, c.Total, c.MontoPagado, c.SaldoPendiente,
            c.Estado, c.StockAplicado, c.Verificado, c.FechaRegistro);

    private static CompraDetalleDTO ToDetalleDTO(Compra c) =>
        new(c.Id, c.IdProveedor, c.TipoCompra, c.FechaCompra, c.IdTipoDocumentoCompra,
            c.NumeroDocumento, c.IdMoneda, c.TipoCambio, c.IdAlmacen,
            c.GuiasRemision, c.FechaVencimiento, c.Observacion, c.ArchivoAdjunto,
            c.Subtotal, c.SubtotalManual, c.Igv, c.TotalGastos, c.Total,
            c.MontoPagado, c.SaldoPendiente, c.Estado, c.StockAplicado, c.Verificado,
            c.FechaVerificacion, c.IdOrdenCompra, c.IdCompraOrigen, c.IdUsuario,
            c.FechaRegistro, c.FechaEliminacion,
            c.Detalles.Select(d => new DetalleCompraDTO(
                d.Id, d.NumeroItem, d.IdProducto, d.IdUnidadMedida, d.Cantidad, d.CantidadBase,
                d.Importe, d.TipoIgv, d.ValorCompra, d.Impuesto, d.PrecioUnitario,
                d.Gasto, d.CostoUnitario, d.EsRegalo, d.CodigoLote, d.FechaVencimiento,
                d.IdProductoLote, d.PrecioVenta, d.PorcentajeIncremento,
                d.PreciosUnidad.Select(pu => new DetalleCompraPrecioUnidadDTO(pu.Id, pu.IdUnidadMedida, pu.PrecioVenta)).ToList()
            )).ToList(),
            c.Gastos.Select(g => new GastoCompraDTO(g.Id, g.IdConcepto, g.Monto, g.Nota)).ToList(),
            c.Pagos.Select(p => new PagoCompraDTO(p.Id, p.IdMovimientoFinanciero, p.Monto)).ToList());
}
