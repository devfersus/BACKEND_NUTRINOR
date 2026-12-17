using Microsoft.EntityFrameworkCore;
using NutriNor.Almacen.Catalogos_.Web.Dominio.Entidad;
using NutriNor.Almacen.Catalogos_.Web.Dominio.Interface;
using NutriNor.Compartido.Infraestructura;

namespace NutriNor.Almacen.Catalogos_.Web.Infraestructura.Adaptador;

public class CatalogosAlmacenRepositorioEfCore(NutriNorDbContext ctx) : ICatalogosAlmacenRepositorio
{
    // ── TipoOperacion ────────────────────────────────────────────────────
    public async Task<List<TipoOperacion>> ListarTiposOperacionAsync(CancellationToken ct = default) =>
        await ctx.Set<TipoOperacion>()
                 .AsNoTracking()
                 .OrderBy(t => t.Id)
                 .ToListAsync(ct);

    public async Task<TipoOperacion> ObtenerTipoOperacionAsync(short id, CancellationToken ct = default) =>
        await ctx.Set<TipoOperacion>()
                 .AsNoTracking()
                 .FirstOrDefaultAsync(t => t.Id == id, ct)
        ?? throw new KeyNotFoundException($"Tipo de operación {id} no encontrado.");

    // ── MotivoMovimiento ─────────────────────────────────────────────────
    public async Task<List<MotivoMovimiento>> ListarMotivosAsync(bool soloActivos = true, CancellationToken ct = default)
    {
        var query = ctx.Set<MotivoMovimiento>().AsNoTracking();
        if (soloActivos) query = query.Where(m => m.Activo);
        return await query.OrderBy(m => m.Nombre).ToListAsync(ct);
    }

    public async Task<List<MotivoMovimiento>> ListarMotivosPorTipoAsync(short idTipoOperacion, CancellationToken ct = default) =>
        await ctx.Set<MotivoMovimiento>()
                 .AsNoTracking()
                 .Where(m => m.IdTipoOperacion == idTipoOperacion && m.Activo)
                 .OrderBy(m => m.Nombre)
                 .ToListAsync(ct);

    public async Task<MotivoMovimiento> ObtenerMotivoAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<MotivoMovimiento>()
                 .FirstOrDefaultAsync(m => m.Id == id, ct)
        ?? throw new KeyNotFoundException($"Motivo de movimiento {id} no encontrado.");

    public async Task AgregarMotivoAsync(MotivoMovimiento motivo, CancellationToken ct = default)
    {
        await ctx.Set<MotivoMovimiento>().AddAsync(motivo, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarMotivoAsync(MotivoMovimiento motivo, CancellationToken ct = default)
    {
        ctx.Set<MotivoMovimiento>().Update(motivo);
        await ctx.SaveChangesAsync(ct);
    }
}
