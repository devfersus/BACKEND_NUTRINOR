using NutriNor.Bancos.MovimientoFinanciero_.Web.Aplicacion.DTOs;
using NutriNor.Bancos.MovimientoFinanciero_.Web.Aplicacion.Ports;
using NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Entidad;
using NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Interface;
using NutriNor.Compartido.Comun;
using NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Excepciones;

namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Aplicacion.CasosUso;

public class MovimientoFinancieroServicioAplicacion(IMovimientoFinancieroRepositorio repositorio, IFuncionesBd funcionesBd) : IMovimientoFinancieroCasoUso
{
    // ── MovimientoFinanciero ─────────────────────────────────────────────
    public async Task<MovimientoFinancieroDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var m = await repositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(m);
    }

    public async Task<RespuestaPaginada<MovimientoFinancieroListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await repositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<MovimientoFinancieroListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<MovimientoFinancieroListadoDTO>> ListarPorCuentaAsync(int idCuenta, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarPorCuentaAsync(idCuenta, ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<int> RegistrarAsync(RegistrarMovimientoFinancieroDTO request, CancellationToken ct = default)
    {
        if (request.Monto <= 0)
            throw new MovimientoFinancieroExcepcionDominio("El monto debe ser mayor a cero.");

        // El concepto debe corresponder al tipo de movimiento (1 = INGRESO, 2 = EGRESO)
        var tipoConcepto = (await funcionesBd.ListaAsync<short>(
            $"SELECT id_tipo_concepto AS \"Value\" FROM concepto WHERE id_concepto = {request.IdConcepto}", ct)).FirstOrDefault();
        if (tipoConcepto == 0)
            throw new MovimientoFinancieroExcepcionDominio($"El concepto {request.IdConcepto} no existe.");
        if (request.EsIngreso && tipoConcepto == 2)
            throw new MovimientoFinancieroExcepcionDominio("El concepto elegido es de egreso: no se puede usar en un ingreso.");
        if (!request.EsIngreso && tipoConcepto == 1)
            throw new MovimientoFinancieroExcepcionDominio("El concepto elegido es de ingreso: no se puede usar en un egreso.");

        // Un egreso no puede dejar la cuenta en negativo
        if (!request.EsIngreso && request.IdCuenta is not null)
        {
            var saldo = (await funcionesBd.ListaAsync<decimal>(
                $"SELECT saldo_actual AS \"Value\" FROM cuenta_financiera WHERE id_cuenta = {request.IdCuenta}", ct)).FirstOrDefault();
            if (request.Monto > saldo)
                throw new MovimientoFinancieroExcepcionDominio(
                    $"Saldo insuficiente en la cuenta: hay {saldo:0.00} y el egreso es de {request.Monto:0.00}.");
        }

        var movimiento = MovimientoFinanciero.Registrar(
            request.EsIngreso,
            request.IdCuenta,
            request.IdConcepto,
            request.IdMetodoPago,
            request.IdMoneda,
            request.TipoCambio,
            request.Monto,
            request.Fecha,
            request.IdCliente,
            request.IdProveedor,
            request.Glosa,
            request.Descripcion,
            request.TipoRecibo,
            request.NumeroRecibo,
            request.IdVenta,
            request.IdCompra,
            request.IdCaja,
            request.IdTransferencia,
            request.IdLetraCredito,
            request.IdUsuario);

        await repositorio.AgregarAsync(movimiento, ct);
        return movimiento.Id;
    }

    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var movimiento = await repositorio.ObtenerPorIdAsync(id, ct);
        movimiento.EliminarLogico();
        await repositorio.ActualizarAsync(movimiento, ct);
    }

    public async Task RestaurarAsync(int id, CancellationToken ct = default)
    {
        var movimiento = await repositorio.ObtenerPorIdAsync(id, ct);
        movimiento.Restaurar();
        await repositorio.ActualizarAsync(movimiento, ct);
    }

    // ── Transferencia ────────────────────────────────────────────────────
    public async Task<TransferenciaDetalleDTO> ObtenerTransferenciaPorIdAsync(int id, CancellationToken ct = default)
    {
        var t = await repositorio.ObtenerTransferenciaPorIdAsync(id, ct);
        return new TransferenciaDetalleDTO(t.Id, t.IdCuentaOrigen, t.IdCuentaDestino, t.MontoSalida, t.MontoLlegada, t.Fecha, t.Glosa, t.IdCaja, t.IdUsuario);
    }

    public async Task<RespuestaPaginada<TransferenciaListadoDTO>> ListarTransferenciasAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await repositorio.ListarTransferenciasAsync(filtro, ct);
        return RespuestaPaginada<TransferenciaListadoDTO>.Crear(
            pagina.Items.Select(t => new TransferenciaListadoDTO(t.Id, t.IdCuentaOrigen, t.IdCuentaDestino, t.MontoSalida, t.MontoLlegada, t.Fecha, t.Glosa)).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<int> RegistrarTransferenciaAsync(RegistrarTransferenciaDTO request, CancellationToken ct = default)
    {
        var transferencia = Transferencia.Registrar(
            request.IdCuentaOrigen,
            request.IdCuentaDestino,
            request.MontoSalida,
            request.MontoLlegada,
            request.Fecha,
            request.Glosa,
            request.IdCaja,
            request.IdUsuario);

        await repositorio.AgregarTransferenciaAsync(transferencia, ct);
        return transferencia.Id;
    }

    // ── Conciliacion ─────────────────────────────────────────────────────
    public async Task<ConciliacionDetalleDTO> ObtenerConciliacionPorIdAsync(int id, CancellationToken ct = default)
    {
        var c = await repositorio.ObtenerConciliacionPorIdAsync(id, ct);
        return ToDetalleDTO(c);
    }

    public async Task<RespuestaPaginada<ConciliacionListadoDTO>> ListarConciliacionesAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await repositorio.ListarConciliacionesAsync(filtro, ct);
        return RespuestaPaginada<ConciliacionListadoDTO>.Crear(
            pagina.Items.Select(ToListadoConciliacionDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<int> RegistrarConciliacionAsync(RegistrarConciliacionDTO request, CancellationToken ct = default)
    {
        var conciliacion = Conciliacion.Registrar(
            request.IdCuenta,
            request.FechaInicio,
            request.FechaFin,
            request.SaldoBanco,
            request.SaldoSistema,
            request.IdUsuario);

        await repositorio.AgregarConciliacionAsync(conciliacion, ct);
        return conciliacion.Id;
    }

    public async Task ActualizarConciliacionAsync(int id, ActualizarConciliacionDTO request, CancellationToken ct = default)
    {
        var conciliacion = await repositorio.ObtenerConciliacionPorIdAsync(id, ct);
        conciliacion.ActualizarSaldos(request.SaldoBanco, request.SaldoSistema);
        await repositorio.ActualizarConciliacionAsync(conciliacion, ct);
    }

    public async Task CerrarConciliacionAsync(int id, CancellationToken ct = default)
    {
        var conciliacion = await repositorio.ObtenerConciliacionPorIdAsync(id, ct);
        conciliacion.Cerrar();
        await repositorio.ActualizarConciliacionAsync(conciliacion, ct);
    }

    // ── Mapeos privados ──────────────────────────────────────────────────
    private static MovimientoFinancieroListadoDTO ToListadoDTO(MovimientoFinanciero m) =>
        new(m.Id, m.EsIngreso, m.IdCuenta, m.IdConcepto, m.IdMetodoPago, m.IdMoneda, m.Monto, m.Fecha, m.Glosa, m.Eliminado);

    private static MovimientoFinancieroDetalleDTO ToDetalleDTO(MovimientoFinanciero m) =>
        new(m.Id,
            m.EsIngreso,
            m.IdCuenta,
            m.IdConcepto,
            m.IdMetodoPago,
            m.IdMoneda,
            m.TipoCambio,
            m.Monto,
            m.Fecha,
            m.IdCliente,
            m.IdProveedor,
            m.Glosa,
            m.Descripcion,
            m.TipoRecibo,
            m.NumeroRecibo,
            m.IdVenta,
            m.IdCompra,
            m.IdCaja,
            m.IdTransferencia,
            m.IdLetraCredito,
            m.Eliminado,
            m.FechaEliminacion,
            m.FechaRegistro,
            m.IdUsuario);

    private static ConciliacionListadoDTO ToListadoConciliacionDTO(Conciliacion c) =>
        new(c.Id, c.IdCuenta, c.FechaInicio, c.FechaFin, c.SaldoBanco, c.SaldoSistema, c.Diferencia, c.Estado);

    private static ConciliacionDetalleDTO ToDetalleDTO(Conciliacion c) =>
        new(c.Id, c.IdCuenta, c.FechaInicio, c.FechaFin, c.SaldoBanco, c.SaldoSistema, c.Diferencia, c.Estado, c.FechaRegistro, c.IdUsuario);
}
