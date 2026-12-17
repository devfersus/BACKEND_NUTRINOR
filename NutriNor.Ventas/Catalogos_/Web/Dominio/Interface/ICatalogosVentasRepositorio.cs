using NutriNor.Ventas.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Ventas.Catalogos_.Web.Dominio.Interface;

public interface ICatalogosVentasRepositorio
{
    // ── TipoComprobante ──────────────────────────────────────────────────
    Task<List<TipoComprobante>> ListarTiposComprobanteAsync(bool soloActivos = true, CancellationToken ct = default);
    Task<TipoComprobante>       ObtenerTipoComprobanteAsync(short id, CancellationToken ct = default);

    // ── Serie ────────────────────────────────────────────────────────────
    Task<List<Serie>> ListarSeriesAsync(bool soloActivas = true, CancellationToken ct = default);
    Task<Serie>       ObtenerSerieAsync(int id, CancellationToken ct = default);
    Task              AgregarSerieAsync(Serie serie, CancellationToken ct = default);
    Task              ActualizarSerieAsync(Serie serie, CancellationToken ct = default);

    // ── AfectacionIgv ────────────────────────────────────────────────────
    Task<List<AfectacionIgv>> ListarAfectacionesIgvAsync(CancellationToken ct = default);
    Task<AfectacionIgv>       ObtenerAfectacionIgvAsync(short id, CancellationToken ct = default);

    // ── MotivoNotaCredito ────────────────────────────────────────────────
    Task<List<MotivoNotaCredito>> ListarMotivosNotaCreditoAsync(bool soloActivos = true, CancellationToken ct = default);
    Task<MotivoNotaCredito>       ObtenerMotivoNotaCreditoAsync(short id, CancellationToken ct = default);
    Task                          AgregarMotivoNotaCreditoAsync(MotivoNotaCredito motivo, CancellationToken ct = default);
    Task                          ActualizarMotivoNotaCreditoAsync(MotivoNotaCredito motivo, CancellationToken ct = default);

    // ── TasaIcbper ───────────────────────────────────────────────────────
    Task<List<TasaIcbper>> ListarTasasIcbperAsync(CancellationToken ct = default);
    Task<TasaIcbper?>      ObtenerTasaIcbperPorAnioAsync(short anio, CancellationToken ct = default);
    Task                   AgregarTasaIcbperAsync(TasaIcbper tasa, CancellationToken ct = default);
    Task                   ActualizarTasaIcbperAsync(TasaIcbper tasa, CancellationToken ct = default);
}
