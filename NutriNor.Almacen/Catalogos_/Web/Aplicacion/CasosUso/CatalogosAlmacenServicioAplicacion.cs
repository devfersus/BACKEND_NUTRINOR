using NutriNor.Almacen.Catalogos_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.Catalogos_.Web.Aplicacion.Ports;
using NutriNor.Almacen.Catalogos_.Web.Dominio.Entidad;
using NutriNor.Almacen.Catalogos_.Web.Dominio.Interface;

namespace NutriNor.Almacen.Catalogos_.Web.Aplicacion.CasosUso;

public class CatalogosAlmacenServicioAplicacion(ICatalogosAlmacenRepositorio repositorio) : ICatalogosAlmacenCasoUso
{
    // ── TipoOperacion ────────────────────────────────────────────────────
    public async Task<List<TipoOperacionDTO>> ListarTiposOperacionAsync(CancellationToken ct = default)
    {
        var lista = await repositorio.ListarTiposOperacionAsync(ct);
        return lista.Select(x => new TipoOperacionDTO(x.Id, x.Nombre, x.TipoMovimiento)).ToList();
    }

    public async Task<TipoOperacionDTO> ObtenerTipoOperacionAsync(short id, CancellationToken ct = default)
    {
        var t = await repositorio.ObtenerTipoOperacionAsync(id, ct);
        return new TipoOperacionDTO(t.Id, t.Nombre, t.TipoMovimiento);
    }

    // ── MotivoMovimiento ─────────────────────────────────────────────────
    public async Task<List<MotivoMovimientoDTO>> ListarMotivosAsync(bool soloActivos = true, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarMotivosAsync(soloActivos, ct);
        return lista.Select(ToMotivoDTO).ToList();
    }

    public async Task<List<MotivoMovimientoDTO>> ListarMotivosPorTipoAsync(short idTipoOperacion, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarMotivosPorTipoAsync(idTipoOperacion, ct);
        return lista.Select(ToMotivoDTO).ToList();
    }

    public async Task<int> RegistrarMotivoAsync(RegistrarMotivoMovimientoDTO request, CancellationToken ct = default)
    {
        var motivo = MotivoMovimiento.Registrar(request.Nombre, request.IdTipoOperacion);
        await repositorio.AgregarMotivoAsync(motivo, ct);
        return motivo.Id;
    }

    public async Task ActualizarMotivoAsync(int id, ActualizarMotivoMovimientoDTO request, CancellationToken ct = default)
    {
        var motivo = await repositorio.ObtenerMotivoAsync(id, ct);
        motivo.Actualizar(request.Nombre, request.IdTipoOperacion);
        if (request.Activo) motivo.Activar(); else motivo.Desactivar();
        await repositorio.ActualizarMotivoAsync(motivo, ct);
    }

    // ── Mapeo privado ────────────────────────────────────────────────────
    private static MotivoMovimientoDTO ToMotivoDTO(MotivoMovimiento m) =>
        new(m.Id, m.Nombre, m.IdTipoOperacion, m.Activo);
}
