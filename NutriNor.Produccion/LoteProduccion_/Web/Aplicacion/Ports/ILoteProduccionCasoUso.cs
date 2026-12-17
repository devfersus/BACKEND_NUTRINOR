using NutriNor.Compartido.Comun;
using NutriNor.Produccion.LoteProduccion_.Web.Aplicacion.DTOs;

namespace NutriNor.Produccion.LoteProduccion_.Web.Aplicacion.Ports;

public interface ILoteProduccionCasoUso
{
    // ── Lote ────────────────────────────────────────────────────────────
    Task<LoteProduccionDetalleDTO>                      ObtenerPorIdAsync(int id,                                            CancellationToken ct = default);
    Task<RespuestaPaginada<LoteProduccionListadoDTO>>   ListarAsync(FiltroPaginado filtro,                                   CancellationToken ct = default);
    Task<List<LoteProduccionListadoDTO>>                ListarPorEstadoAsync(string estado,                                  CancellationToken ct = default);
    Task<int>                                           RegistrarAsync(RegistrarLoteProduccionDTO request,                   CancellationToken ct = default);
    Task                                                ActualizarAsync(int id, ActualizarLoteProduccionDTO request,         CancellationToken ct = default);
    Task                                                IniciarProcesoAsync(int id,                                          CancellationToken ct = default);
    Task                                                CompletarAsync(int id, decimal cantidadProducida, decimal costoTotal, DateOnly fechaFin, CancellationToken ct = default);
    Task                                                AnularAsync(int id,                                                  CancellationToken ct = default);

    // ── Pasos ────────────────────────────────────────────────────────────
    Task<int>                                           AgregarPasoAsync(int idLote, AgregarPasoProduccionDTO request,       CancellationToken ct = default);
    Task                                                ActualizarPasoAsync(int idPaso, AgregarPasoProduccionDTO request,    CancellationToken ct = default);
    Task                                                IniciarPasoAsync(int idPaso,                                         CancellationToken ct = default);
    Task                                                CompletarPasoAsync(int idPaso,                                       CancellationToken ct = default);
    Task                                                EliminarPasoAsync(int idPaso,                                        CancellationToken ct = default);
}
