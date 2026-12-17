using Microsoft.EntityFrameworkCore;
using NutriNor.Bancos.Catalogos_.Web.Dominio.Entidad;
using NutriNor.Bancos.Catalogos_.Web.Dominio.Interface;
using NutriNor.Compartido.Infraestructura;

namespace NutriNor.Bancos.Catalogos_.Web.Infraestructura.Adaptador;

public class CatalogoBancosRepositorioEfCore(NutriNorDbContext ctx) : ICatalogoBancosRepositorio
{
    // ── Moneda ───────────────────────────────────────────────────────────
    public async Task<List<Moneda>> ListarMonedasAsync(bool soloActivas = true, CancellationToken ct = default)
    {
        var query = ctx.Set<Moneda>().AsNoTracking();
        if (soloActivas) query = query.Where(m => m.Activo);
        return await query.OrderBy(m => m.Id).ToListAsync(ct);
    }

    // ── TipoCuenta ───────────────────────────────────────────────────────
    public async Task<List<TipoCuenta>> ListarTiposCuentaAsync(CancellationToken ct = default) =>
        await ctx.Set<TipoCuenta>().AsNoTracking()
                 .OrderBy(t => t.Id).ToListAsync(ct);

    // ── MetodoPago ───────────────────────────────────────────────────────
    public async Task<List<MetodoPago>> ListarMetodosPagoAsync(bool soloActivos = true, CancellationToken ct = default)
    {
        var query = ctx.Set<MetodoPago>().AsNoTracking();
        if (soloActivos) query = query.Where(m => m.Activo);
        return await query.OrderBy(m => m.Id).ToListAsync(ct);
    }

    // ── TipoConcepto ─────────────────────────────────────────────────────
    public async Task<List<TipoConcepto>> ListarTiposConceptoAsync(CancellationToken ct = default) =>
        await ctx.Set<TipoConcepto>().AsNoTracking()
                 .OrderBy(t => t.Id).ToListAsync(ct);

    // ── Concepto ─────────────────────────────────────────────────────────
    public async Task<List<Concepto>> ListarConceptosAsync(bool soloActivos = true, CancellationToken ct = default)
    {
        var query = ctx.Set<Concepto>().AsNoTracking();
        if (soloActivos) query = query.Where(c => c.Activo);
        return await query.OrderBy(c => c.Nombre).ToListAsync(ct);
    }

    public async Task<Concepto> ObtenerConceptoAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Concepto>().FirstOrDefaultAsync(c => c.Id == id, ct)
        ?? throw new KeyNotFoundException($"Concepto {id} no encontrado.");

    public async Task AgregarConceptoAsync(Concepto concepto, CancellationToken ct = default)
    {
        await ctx.Set<Concepto>().AddAsync(concepto, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarConceptoAsync(Concepto concepto, CancellationToken ct = default)
    {
        ctx.Set<Concepto>().Update(concepto);
        await ctx.SaveChangesAsync(ct);
    }
}
