using NutriNor.Bancos.CuentaFinanciera_.Web.Aplicacion.DTOs;
using NutriNor.Compartido.Comun;

namespace NutriNor.Bancos.CuentaFinanciera_.Web.Aplicacion.Ports;

public interface ICuentaFinancieraCasoUso
{
    Task<CuentaFinancieraDetalleDTO>                    ObtenerPorIdAsync(int id,                                       CancellationToken ct = default);
    Task<RespuestaPaginada<CuentaFinancieraListadoDTO>> ListarAsync(FiltroPaginado filtro,                              CancellationToken ct = default);
    Task<List<CuentaFinancieraListadoDTO>>              ListarActivasAsync(                                             CancellationToken ct = default);
    Task<int>                                           RegistrarAsync(RegistrarCuentaFinancieraDTO request,            CancellationToken ct = default);
    Task                                                ActualizarAsync(int id, ActualizarCuentaFinancieraDTO request, CancellationToken ct = default);
    Task                                                DesactivarAsync(int id,                                        CancellationToken ct = default);

    // BilleteraDigital
    Task<BilleteraDigitalDTO?>                          ObtenerBilleteraPorCuentaAsync(int idCuenta,                   CancellationToken ct = default);
    Task                                                RegistrarBilleteraAsync(RegistrarBilleteraDigitalDTO request,  CancellationToken ct = default);
    Task                                                ActualizarBilleteraAsync(int idCuenta, ActualizarBilleteraDigitalDTO request, CancellationToken ct = default);
}
