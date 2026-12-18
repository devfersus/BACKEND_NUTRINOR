using NutriNor.Caja.Caja_.Web.Aplicacion.DTOs;
using NutriNor.Caja.Caja_.Web.Aplicacion.Ports;
using NutriNor.Caja.Caja_.Web.Dominio.Entidad;
using NutriNor.Caja.Caja_.Web.Dominio.Excepciones;
using NutriNor.Caja.Caja_.Web.Dominio.Interface;
using NutriNor.Compartido.Comun;

namespace NutriNor.Caja.Caja_.Web.Aplicacion.CasosUso;

public class CajaServicioAplicacion(ICajaRepositorio cajaRepositorio, IFuncionesBd funcionesBd) : ICajaCasoUso
{
    public async Task<CajaDetalleDTO> ObtenerPorIdAsync(int id, int? soloDelUsuario, CancellationToken ct = default)
        => ToDetalleDTO(await ObtenerCajaPermitidaAsync(id, soloDelUsuario, ct));

    /// <summary>404 si no existe o si es de otro usuario y solo se permiten las propias.</summary>
    private async Task<Dominio.Entidad.Caja> ObtenerCajaPermitidaAsync(int id, int? soloDelUsuario, CancellationToken ct)
    {
        var caja = await cajaRepositorio.ObtenerPorIdAsync(id, ct);
        return soloDelUsuario is null || caja.IdUsuario == soloDelUsuario
            ? caja
            : throw new CajaNoEncontradaException(id);
    }

    public async Task<CajaDetalleDTO?> ObtenerCajaAbiertaAsync(int idUsuario, CancellationToken ct = default)
    {
        var caja = await cajaRepositorio.ObtenerCajaAbiertaAsync(idUsuario, ct);
        return caja is null ? null : ToDetalleDTO(caja);
    }

    public async Task<RespuestaPaginada<CajaListadoDTO>> ListarAsync(FiltroPaginado filtro, int? soloDelUsuario, CancellationToken ct = default)
    {
        var pagina = await cajaRepositorio.ListarAsync(filtro, soloDelUsuario, ct);
        return RespuestaPaginada<CajaListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<int> AbrirAsync(AbrirCajaDTO request, int? idUsuarioSesion, CancellationToken ct = default)
    {
        var idUsuario = request.IdUsuario is > 0 ? request.IdUsuario.Value
                      : idUsuarioSesion ?? throw new CajaExcepcionDominio("No se pudo identificar al usuario que abre la caja.");
        if (request.MontoInicial is < 0)
            throw new CajaExcepcionDominio("El monto inicial no puede ser negativo.");

        var cajaExistente = await cajaRepositorio.ObtenerCajaAbiertaAsync(idUsuario, ct);
        if (cajaExistente is not null)
            throw new CajaExcepcionDominio(
                $"El usuario ya tiene una caja abierta (caja {cajaExistente.IdCaja}): ciérrela primero.");

        var idCuenta = request.IdCuenta is > 0 ? request.IdCuenta.Value : 1;
        // fn_caja_abrir enlaza la caja anterior y registra el recibo "Caja chica inicial"
        var id = await funcionesBd.EscalarAsync<int>(
            $"SELECT fn_caja_abrir({idUsuario}, {request.MontoInicial}, {idCuenta}, {request.IdEmpleado}) AS \"Value\"", ct);
        if (!string.IsNullOrWhiteSpace(request.Observacion))
            await funcionesBd.EjecutarAsync($"UPDATE caja SET observacion = {request.Observacion.Trim()} WHERE id_caja = {id}", ct);
        return id;
    }

    public async Task<decimal> ObtenerEfectivoAsync(int id, int? soloDelUsuario, CancellationToken ct = default)
    {
        await ObtenerCajaPermitidaAsync(id, soloDelUsuario, ct);   // 404 si no existe
        return await funcionesBd.EscalarAsync<decimal>($"SELECT fn_caja_efectivo({id}) AS \"Value\"", ct);
    }

    public async Task<decimal> CerrarAsync(int id, CerrarCajaDTO request, int? soloDelUsuario, CancellationToken ct = default)
    {
        var caja = await ObtenerCajaPermitidaAsync(id, soloDelUsuario, ct);
        if (caja.Estado != "ABIERTA")
            throw new CajaExcepcionDominio($"La caja {id} ya está cerrada.");
        if (request.MontoContado < 0)
            throw new CajaExcepcionDominio("El monto contado no puede ser negativo.");
        // fn_caja_cerrar calcula el monto del sistema, registra sobrante/faltante y pasa el efectivo a la cuenta
        return await funcionesBd.EscalarAsync<decimal>(
            $"SELECT fn_caja_cerrar({id}, {request.MontoContado}, {request.Observacion}) AS \"Value\"", ct);
    }

    public async Task CambiarMontoInicialAsync(int id, CambiarMontoInicialDTO request, CancellationToken ct = default)
    {
        await cajaRepositorio.ObtenerPorIdAsync(id, ct);
        if (request.NuevoMonto < 0)
            throw new CajaExcepcionDominio("El monto inicial no puede ser negativo.");
        await funcionesBd.EjecutarAsync(
            $"SELECT fn_caja_cambiar_monto_inicial({id}, {request.NuevoMonto}, {request.IdUsuario})", ct);
    }

    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var caja = await cajaRepositorio.ObtenerPorIdAsync(id, ct);
        caja.EliminarLogico();
        await cajaRepositorio.ActualizarAsync(caja, ct);
    }

    // ── Mapeos privados ──────────────────────────────────────────────────
    private static CajaListadoDTO ToListadoDTO(Dominio.Entidad.Caja c) =>
        new(c.IdCaja,
            c.IdUsuario,
            c.IdEmpleado,
            c.IdCuenta,
            c.FechaApertura,
            c.FechaCierre,
            c.MontoInicial,
            c.MontoSistema,
            c.MontoContado,
            c.Diferencia,
            c.Estado);

    private static CajaDetalleDTO ToDetalleDTO(Dominio.Entidad.Caja c) =>
        new(c.IdCaja,
            c.IdUsuario,
            c.IdEmpleado,
            c.IdCuenta,
            c.IdCajaAnterior,
            c.FechaApertura,
            c.FechaCierre,
            c.MontoAnterior,
            c.MontoInicial,
            c.MontoSistema,
            c.MontoContado,
            c.Diferencia,
            c.IdMovimientoApertura,
            c.IdMovimientoAjuste,
            c.Estado,
            c.Observacion,
            c.CambiosMonto.Select(ToCambioMontoDTO).ToList());

    private static CajaCambioMontoDTO ToCambioMontoDTO(CajaCambioMonto cm) =>
        new(cm.IdCajaCambioMonto,
            cm.IdCaja,
            cm.MontoOriginal,
            cm.NuevoMonto,
            cm.IdUsuario,
            cm.Fecha);
}
