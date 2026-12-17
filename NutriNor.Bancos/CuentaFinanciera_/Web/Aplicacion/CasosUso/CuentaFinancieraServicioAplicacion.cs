using NutriNor.Bancos.CuentaFinanciera_.Web.Aplicacion.DTOs;
using NutriNor.Bancos.CuentaFinanciera_.Web.Aplicacion.Ports;
using NutriNor.Bancos.CuentaFinanciera_.Web.Dominio.Entidad;
using NutriNor.Bancos.CuentaFinanciera_.Web.Dominio.Interface;
using NutriNor.Compartido.Comun;

namespace NutriNor.Bancos.CuentaFinanciera_.Web.Aplicacion.CasosUso;

public class CuentaFinancieraServicioAplicacion(ICuentaFinancieraRepositorio repositorio) : ICuentaFinancieraCasoUso
{
    public async Task<CuentaFinancieraDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var c = await repositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(c);
    }

    public async Task<RespuestaPaginada<CuentaFinancieraListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await repositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<CuentaFinancieraListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<CuentaFinancieraListadoDTO>> ListarActivasAsync(CancellationToken ct = default)
    {
        var lista = await repositorio.ListarActivasAsync(ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<int> RegistrarAsync(RegistrarCuentaFinancieraDTO request, CancellationToken ct = default)
    {
        var cuenta = CuentaFinanciera.Registrar(
            request.Nombre,
            request.IdTipoCuenta,
            request.IdMoneda,
            request.NumeroCuenta,
            request.SaldoInicial);

        await repositorio.AgregarAsync(cuenta, ct);
        return cuenta.Id;
    }

    public async Task ActualizarAsync(int id, ActualizarCuentaFinancieraDTO request, CancellationToken ct = default)
    {
        var cuenta = await repositorio.ObtenerPorIdAsync(id, ct);
        cuenta.Actualizar(request.Nombre, request.IdTipoCuenta, request.IdMoneda, request.NumeroCuenta);
        if (request.Activo) cuenta.Activar(); else cuenta.Desactivar();
        await repositorio.ActualizarAsync(cuenta, ct);
    }

    public async Task DesactivarAsync(int id, CancellationToken ct = default)
    {
        var cuenta = await repositorio.ObtenerPorIdAsync(id, ct);
        cuenta.Desactivar();
        await repositorio.ActualizarAsync(cuenta, ct);
    }

    // ── BilleteraDigital ─────────────────────────────────────────────────
    public async Task<BilleteraDigitalDTO?> ObtenerBilleteraPorCuentaAsync(int idCuenta, CancellationToken ct = default)
    {
        var b = await repositorio.ObtenerBilleteraPorCuentaAsync(idCuenta, ct);
        return b is null ? null : new BilleteraDigitalDTO(b.Id, b.IdCuenta, b.NumeroCelular, b.Titular);
    }

    public async Task RegistrarBilleteraAsync(RegistrarBilleteraDigitalDTO request, CancellationToken ct = default)
    {
        var billetera = BilleteraDigital.Registrar(request.IdCuenta, request.NumeroCelular, request.Titular);
        await repositorio.AgregarBilleteraAsync(billetera, ct);
    }

    public async Task ActualizarBilleteraAsync(int idCuenta, ActualizarBilleteraDigitalDTO request, CancellationToken ct = default)
    {
        var billetera = await repositorio.ObtenerBilleteraPorCuentaAsync(idCuenta, ct)
            ?? throw new KeyNotFoundException($"Billetera digital para cuenta {idCuenta} no encontrada.");
        billetera.Actualizar(request.NumeroCelular, request.Titular);
        await repositorio.ActualizarBilleteraAsync(billetera, ct);
    }

    // ── Mapeos privados ──────────────────────────────────────────────────
    private static CuentaFinancieraListadoDTO ToListadoDTO(CuentaFinanciera c) =>
        new(c.Id, c.Nombre, c.IdTipoCuenta, c.IdMoneda, c.NumeroCuenta, c.SaldoActual, c.Activo);

    private static CuentaFinancieraDetalleDTO ToDetalleDTO(CuentaFinanciera c) =>
        new(c.Id,
            c.Nombre,
            c.IdTipoCuenta,
            c.IdMoneda,
            c.NumeroCuenta,
            c.SaldoInicial,
            c.SaldoActual,
            c.Activo,
            c.BilleteraDigitalNav is null
                ? null
                : new BilleteraDigitalDTO(
                    c.BilleteraDigitalNav.Id,
                    c.BilleteraDigitalNav.IdCuenta,
                    c.BilleteraDigitalNav.NumeroCelular,
                    c.BilleteraDigitalNav.Titular));
}
