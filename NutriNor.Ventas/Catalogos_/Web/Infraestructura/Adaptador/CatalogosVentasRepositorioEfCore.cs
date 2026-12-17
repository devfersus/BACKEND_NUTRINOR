using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Ventas.Catalogos_.Web.Dominio.Entidad;
using NutriNor.Ventas.Catalogos_.Web.Dominio.Interface;

namespace NutriNor.Ventas.Catalogos_.Web.Infraestructura.Adaptador;

public class CatalogosVentasRepositorioEfCore(NutriNorDbContext ctx) : ICatalogosVentasRepositorio
{
    // ── TipoComprobante ──────────────────────────────────────────────────
    public async Task<List<TipoComprobante>> ListarTiposComprobanteAsync(bool soloActivos = true, CancellationToken ct = default)
    {
        var query = ctx.Set<TipoComprobante>().AsNoTracking();
        if (soloActivos) query = query.Where(t => t.Activo);
        return await query.OrderBy(t => t.Id).ToListAsync(ct);
    }

    public async Task<TipoComprobante> ObtenerTipoComprobanteAsync(short id, CancellationToken ct = default) =>
        await ctx.Set<TipoComprobante>().FirstOrDefaultAsync(t => t.Id == id, ct)
        ?? throw new KeyNotFoundException($"Tipo de comprobante {id} no encontrado.");

    // ── Serie ────────────────────────────────────────────────────────────
    public async Task<List<Serie>> ListarSeriesAsync(bool soloActivas = true, CancellationToken ct = default)
    {
        var query = ctx.Set<Serie>().AsNoTracking()
                       .Include(s => s.TipoComprobanteNav);
        if (soloActivas) return await query.Where(s => s.Activo).OrderBy(s => s.SerieNombre).ToListAsync(ct);
        return await query.OrderBy(s => s.SerieNombre).ToListAsync(ct);
    }

    public async Task<Serie> ObtenerSerieAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Serie>()
                 .Include(s => s.TipoComprobanteNav)
                 .FirstOrDefaultAsync(s => s.Id == id, ct)
        ?? throw new KeyNotFoundException($"Serie {id} no encontrada.");

    public async Task AgregarSerieAsync(Serie serie, CancellationToken ct = default)
    {
        await ctx.Set<Serie>().AddAsync(serie, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarSerieAsync(Serie serie, CancellationToken ct = default)
    {
        ctx.Set<Serie>().Update(serie);
        await ctx.SaveChangesAsync(ct);
    }

    // ── AfectacionIgv ────────────────────────────────────────────────────
    public async Task<List<AfectacionIgv>> ListarAfectacionesIgvAsync(CancellationToken ct = default) =>
        await ctx.Set<AfectacionIgv>().AsNoTracking()
                 .OrderBy(a => a.Id).ToListAsync(ct);

    public async Task<AfectacionIgv> ObtenerAfectacionIgvAsync(short id, CancellationToken ct = default) =>
        await ctx.Set<AfectacionIgv>().FirstOrDefaultAsync(a => a.Id == id, ct)
        ?? throw new KeyNotFoundException($"Afectación IGV {id} no encontrada.");

    // ── MotivoNotaCredito ────────────────────────────────────────────────
    public async Task<List<MotivoNotaCredito>> ListarMotivosNotaCreditoAsync(bool soloActivos = true, CancellationToken ct = default)
    {
        var query = ctx.Set<MotivoNotaCredito>().AsNoTracking();
        if (soloActivos) query = query.Where(m => m.Activo);
        return await query.OrderBy(m => m.Nombre).ToListAsync(ct);
    }

    public async Task<MotivoNotaCredito> ObtenerMotivoNotaCreditoAsync(short id, CancellationToken ct = default) =>
        await ctx.Set<MotivoNotaCredito>().FirstOrDefaultAsync(m => m.Id == id, ct)
        ?? throw new KeyNotFoundException($"Motivo nota de crédito {id} no encontrado.");

    public async Task AgregarMotivoNotaCreditoAsync(MotivoNotaCredito motivo, CancellationToken ct = default)
    {
        await ctx.Set<MotivoNotaCredito>().AddAsync(motivo, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarMotivoNotaCreditoAsync(MotivoNotaCredito motivo, CancellationToken ct = default)
    {
        ctx.Set<MotivoNotaCredito>().Update(motivo);
        await ctx.SaveChangesAsync(ct);
    }

    // ── TasaIcbper ───────────────────────────────────────────────────────
    public async Task<List<TasaIcbper>> ListarTasasIcbperAsync(CancellationToken ct = default) =>
        await ctx.Set<TasaIcbper>().AsNoTracking()
                 .OrderByDescending(t => t.Anio).ToListAsync(ct);

    public async Task<TasaIcbper?> ObtenerTasaIcbperPorAnioAsync(short anio, CancellationToken ct = default) =>
        await ctx.Set<TasaIcbper>().FirstOrDefaultAsync(t => t.Anio == anio, ct);

    public async Task AgregarTasaIcbperAsync(TasaIcbper tasa, CancellationToken ct = default)
    {
        await ctx.Set<TasaIcbper>().AddAsync(tasa, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarTasaIcbperAsync(TasaIcbper tasa, CancellationToken ct = default)
    {
        ctx.Set<TasaIcbper>().Update(tasa);
        await ctx.SaveChangesAsync(ct);
    }
}
