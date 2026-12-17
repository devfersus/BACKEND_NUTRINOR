using NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Entidad;
using NutriNor.Compartido.Comun;

namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Interface;

public interface IMovimientoFinancieroRepositorio
{
    // MovimientoFinanciero
    Task<MovimientoFinanciero>                    ObtenerPorIdAsync(int id,                              CancellationToken ct = default);
    Task<RespuestaPaginada<MovimientoFinanciero>> ListarAsync(FiltroPaginado filtro,                     CancellationToken ct = default);
    Task<List<MovimientoFinanciero>>              ListarPorCuentaAsync(int idCuenta,                     CancellationToken ct = default);
    Task                                          AgregarAsync(MovimientoFinanciero movimiento,          CancellationToken ct = default);
    Task                                          ActualizarAsync(MovimientoFinanciero movimiento,       CancellationToken ct = default);

    // Transferencia
    Task<Transferencia>                           ObtenerTransferenciaPorIdAsync(int id,                 CancellationToken ct = default);
    Task<RespuestaPaginada<Transferencia>>        ListarTransferenciasAsync(FiltroPaginado filtro,       CancellationToken ct = default);
    Task                                          AgregarTransferenciaAsync(Transferencia transferencia, CancellationToken ct = default);

    // Conciliacion
    Task<Conciliacion>                            ObtenerConciliacionPorIdAsync(int id,                  CancellationToken ct = default);
    Task<RespuestaPaginada<Conciliacion>>         ListarConciliacionesAsync(FiltroPaginado filtro,       CancellationToken ct = default);
    Task                                          AgregarConciliacionAsync(Conciliacion conciliacion,    CancellationToken ct = default);
    Task                                          ActualizarConciliacionAsync(Conciliacion conciliacion, CancellationToken ct = default);
}
