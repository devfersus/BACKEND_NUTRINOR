using NutriNor.Bancos.MovimientoFinanciero_.Web.Aplicacion.DTOs;
using NutriNor.Compartido.Comun;

namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Aplicacion.Ports;

public interface IMovimientoFinancieroCasoUso
{
    // MovimientoFinanciero
    Task<MovimientoFinancieroDetalleDTO>                    ObtenerPorIdAsync(int id,                                              CancellationToken ct = default);
    Task<RespuestaPaginada<MovimientoFinancieroListadoDTO>> ListarAsync(FiltroPaginado filtro,                                     CancellationToken ct = default);
    Task<List<MovimientoFinancieroListadoDTO>>              ListarPorCuentaAsync(int idCuenta,                                     CancellationToken ct = default);
    Task<int>                                               RegistrarAsync(RegistrarMovimientoFinancieroDTO request,               CancellationToken ct = default);
    Task                                                    EliminarAsync(int id,                                                  CancellationToken ct = default);
    Task                                                    RestaurarAsync(int id,                                                 CancellationToken ct = default);

    // Transferencia
    Task<TransferenciaDetalleDTO>                           ObtenerTransferenciaPorIdAsync(int id,                                 CancellationToken ct = default);
    Task<RespuestaPaginada<TransferenciaListadoDTO>>        ListarTransferenciasAsync(FiltroPaginado filtro,                      CancellationToken ct = default);
    Task<int>                                               RegistrarTransferenciaAsync(RegistrarTransferenciaDTO request,         CancellationToken ct = default);

    // Conciliacion
    Task<ConciliacionDetalleDTO>                            ObtenerConciliacionPorIdAsync(int id,                                  CancellationToken ct = default);
    Task<RespuestaPaginada<ConciliacionListadoDTO>>         ListarConciliacionesAsync(FiltroPaginado filtro,                      CancellationToken ct = default);
    Task<int>                                               RegistrarConciliacionAsync(RegistrarConciliacionDTO request,           CancellationToken ct = default);
    Task                                                    ActualizarConciliacionAsync(int id, ActualizarConciliacionDTO request, CancellationToken ct = default);
    Task                                                    CerrarConciliacionAsync(int id,                                       CancellationToken ct = default);
}
