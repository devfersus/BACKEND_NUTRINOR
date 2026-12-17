using NutriNor.Almacen.Catalogos_.Web.Aplicacion.DTOs;

namespace NutriNor.Almacen.Catalogos_.Web.Aplicacion.Ports;

public interface ICatalogosAlmacenCasoUso
{
    // ── TipoOperacion ────────────────────────────────────────────────────
    Task<List<TipoOperacionDTO>> ListarTiposOperacionAsync(CancellationToken ct = default);
    Task<TipoOperacionDTO>       ObtenerTipoOperacionAsync(short id, CancellationToken ct = default);

    // ── MotivoMovimiento ─────────────────────────────────────────────────
    Task<List<MotivoMovimientoDTO>> ListarMotivosAsync(bool soloActivos = true, CancellationToken ct = default);
    Task<List<MotivoMovimientoDTO>> ListarMotivosPorTipoAsync(short idTipoOperacion, CancellationToken ct = default);
    Task<int>                       RegistrarMotivoAsync(RegistrarMotivoMovimientoDTO request, CancellationToken ct = default);
    Task                            ActualizarMotivoAsync(int id, ActualizarMotivoMovimientoDTO request, CancellationToken ct = default);
}
