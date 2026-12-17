using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Compras.Catalogos_.Web.Dominio.Entidad;
using NutriNor.Compras.Catalogos_.Web.Dominio.Interface;

namespace NutriNor.Compras.Catalogos_.Web.Infraestructura.Adaptador;

public class CatalogoComprasRepositorioEfCore(NutriNorDbContext ctx) : ICatalogoComprasRepositorio
{
    // ── TipoDocumentoCompra ──────────────────────────────────────────────
    public async Task<List<TipoDocumentoCompra>> ListarTiposDocumentoCompraAsync(bool soloActivos = true, CancellationToken ct = default)
    {
        var query = ctx.Set<TipoDocumentoCompra>().AsNoTracking();
        if (soloActivos) query = query.Where(t => t.Activo);
        return await query.OrderBy(t => t.Id).ToListAsync(ct);
    }

    public async Task<TipoDocumentoCompra> ObtenerTipoDocumentoCompraAsync(short id, CancellationToken ct = default) =>
        await ctx.Set<TipoDocumentoCompra>()
                 .AsNoTracking()
                 .FirstOrDefaultAsync(t => t.Id == id, ct)
        ?? throw new KeyNotFoundException($"TipoDocumentoCompra {id} no encontrado.");

    // ── EntidadFinanciera ────────────────────────────────────────────────
    public async Task<List<EntidadFinanciera>> ListarEntidadesFinancierasAsync(bool soloActivas = true, CancellationToken ct = default)
    {
        var query = ctx.Set<EntidadFinanciera>().AsNoTracking();
        if (soloActivas) query = query.Where(e => e.Activo);
        return await query.OrderBy(e => e.Nombre).ToListAsync(ct);
    }

    public async Task<EntidadFinanciera> ObtenerEntidadFinancieraAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<EntidadFinanciera>()
                 .FirstOrDefaultAsync(e => e.Id == id, ct)
        ?? throw new KeyNotFoundException($"EntidadFinanciera {id} no encontrada.");

    public async Task AgregarEntidadFinancieraAsync(EntidadFinanciera entidad, CancellationToken ct = default)
    {
        await ctx.Set<EntidadFinanciera>().AddAsync(entidad, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarEntidadFinancieraAsync(EntidadFinanciera entidad, CancellationToken ct = default)
    {
        ctx.Set<EntidadFinanciera>().Update(entidad);
        await ctx.SaveChangesAsync(ct);
    }

    // ── ConfiguracionAbastecimiento ──────────────────────────────────────
    public async Task<ConfiguracionAbastecimiento> ObtenerConfiguracionAbastecimientoAsync(CancellationToken ct = default) =>
        await ctx.Set<ConfiguracionAbastecimiento>()
                 .FirstOrDefaultAsync(c => c.Id == 1, ct)
        ?? throw new KeyNotFoundException("Configuración de abastecimiento no encontrada.");

    public async Task ActualizarConfiguracionAbastecimientoAsync(ConfiguracionAbastecimiento config, CancellationToken ct = default)
    {
        ctx.Set<ConfiguracionAbastecimiento>().Update(config);
        await ctx.SaveChangesAsync(ct);
    }

    // ── ProductoAbastecimiento ───────────────────────────────────────────
    public async Task<List<ProductoAbastecimiento>> ListarProductosAbastecimientoAsync(CancellationToken ct = default) =>
        await ctx.Set<ProductoAbastecimiento>()
                 .AsNoTracking()
                 .OrderBy(p => p.IdProducto)
                 .ToListAsync(ct);

    public async Task<ProductoAbastecimiento?> ObtenerProductoAbastecimientoPorProductoAsync(int idProducto, CancellationToken ct = default) =>
        await ctx.Set<ProductoAbastecimiento>()
                 .AsNoTracking()
                 .FirstOrDefaultAsync(p => p.IdProducto == idProducto, ct);

    public async Task AgregarProductoAbastecimientoAsync(ProductoAbastecimiento producto, CancellationToken ct = default)
    {
        await ctx.Set<ProductoAbastecimiento>().AddAsync(producto, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarProductoAbastecimientoAsync(ProductoAbastecimiento producto, CancellationToken ct = default)
    {
        ctx.Set<ProductoAbastecimiento>().Update(producto);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task EliminarProductoAbastecimientoAsync(int id, CancellationToken ct = default)
    {
        var producto = await ctx.Set<ProductoAbastecimiento>()
                                .FirstOrDefaultAsync(p => p.Id == id, ct)
                       ?? throw new KeyNotFoundException($"ProductoAbastecimiento {id} no encontrado.");
        ctx.Set<ProductoAbastecimiento>().Remove(producto);
        await ctx.SaveChangesAsync(ct);
    }
}
