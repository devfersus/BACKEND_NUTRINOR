using NutriNor.Almacen.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Almacen.Catalogos_.Web.Dominio.Interface;

public interface ICatalogosAlmacenRepositorio
{
    // ── TipoOperacion ────────────────────────────────────────────────────
    Task<List<TipoOperacion>> ListarTiposOperacionAsync(CancellationToken ct = default);
    Task<TipoOperacion>       ObtenerTipoOperacionAsync(short id, CancellationToken ct = default);

    // ── MotivoMovimiento ─────────────────────────────────────────────────
    Task<List<MotivoMovimiento>> ListarMotivosAsync(bool soloActivos = true, CancellationToken ct = default);
    Task<List<MotivoMovimiento>> ListarMotivosPorTipoAsync(short idTipoOperacion, CancellationToken ct = default);
    Task<MotivoMovimiento>       ObtenerMotivoAsync(int id, CancellationToken ct = default);
    Task                         AgregarMotivoAsync(MotivoMovimiento motivo, CancellationToken ct = default);
    Task                         ActualizarMotivoAsync(MotivoMovimiento motivo, CancellationToken ct = default);
}
