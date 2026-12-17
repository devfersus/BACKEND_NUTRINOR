using NutriNor.Bancos.CuentaFinanciera_.Web.Dominio.Entidad;
using NutriNor.Compartido.Comun;

namespace NutriNor.Bancos.CuentaFinanciera_.Web.Dominio.Interface;

public interface ICuentaFinancieraRepositorio
{
    Task<CuentaFinanciera>                    ObtenerPorIdAsync(int id,                                   CancellationToken ct = default);
    Task<RespuestaPaginada<CuentaFinanciera>> ListarAsync(FiltroPaginado filtro,                          CancellationToken ct = default);
    Task<List<CuentaFinanciera>>              ListarActivasAsync(                                         CancellationToken ct = default);
    Task                                      AgregarAsync(CuentaFinanciera cuenta,                      CancellationToken ct = default);
    Task                                      ActualizarAsync(CuentaFinanciera cuenta,                   CancellationToken ct = default);

    // BilleteraDigital
    Task<BilleteraDigital?>                   ObtenerBilleteraPorCuentaAsync(int idCuenta,               CancellationToken ct = default);
    Task                                      AgregarBilleteraAsync(BilleteraDigital billetera,          CancellationToken ct = default);
    Task                                      ActualizarBilleteraAsync(BilleteraDigital billetera,       CancellationToken ct = default);
}
