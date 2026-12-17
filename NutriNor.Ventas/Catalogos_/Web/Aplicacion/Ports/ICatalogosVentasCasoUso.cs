using NutriNor.Ventas.Catalogos_.Web.Aplicacion.DTOs;

namespace NutriNor.Ventas.Catalogos_.Web.Aplicacion.Ports;

public interface ICatalogosVentasCasoUso
{
    // ── TipoComprobante ──────────────────────────────────────────────────
    Task<List<TipoComprobanteDTO>> ListarTiposComprobanteAsync(bool soloActivos = true, CancellationToken ct = default);

    // ── Serie ────────────────────────────────────────────────────────────
    Task<List<SerieDTO>> ListarSeriesAsync(bool soloActivas = true, CancellationToken ct = default);
    Task<int>            RegistrarSerieAsync(RegistrarSerieDTO request, CancellationToken ct = default);
    Task                 ActualizarSerieAsync(int id, ActualizarSerieDTO request, CancellationToken ct = default);

    // ── AfectacionIgv ────────────────────────────────────────────────────
    Task<List<AfectacionIgvDTO>> ListarAfectacionesIgvAsync(CancellationToken ct = default);

    // ── MotivoNotaCredito ────────────────────────────────────────────────
    Task<List<MotivoNotaCreditoDTO>> ListarMotivosNotaCreditoAsync(bool soloActivos = true, CancellationToken ct = default);
    Task<short>                      RegistrarMotivoNotaCreditoAsync(RegistrarMotivoNotaCreditoDTO request, CancellationToken ct = default);
    Task                             ActualizarMotivoNotaCreditoAsync(short id, ActualizarMotivoNotaCreditoDTO request, CancellationToken ct = default);

    // ── TasaIcbper ───────────────────────────────────────────────────────
    Task<List<TasaIcbperDTO>> ListarTasasIcbperAsync(CancellationToken ct = default);
    Task                      RegistrarTasaIcbperAsync(RegistrarTasaIcbperDTO request, CancellationToken ct = default);
    Task                      ActualizarTasaIcbperAsync(short anio, ActualizarTasaIcbperDTO request, CancellationToken ct = default);
}
