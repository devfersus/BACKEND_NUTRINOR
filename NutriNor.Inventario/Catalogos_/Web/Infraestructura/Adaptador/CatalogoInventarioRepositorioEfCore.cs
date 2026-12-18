using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;
using NutriNor.Inventario.Catalogos_.Web.Dominio.Interface;

namespace NutriNor.Inventario.Catalogos_.Web.Infraestructura.Adaptador;

public class CatalogoInventarioRepositorioEfCore(NutriNorDbContext ctx) : ICatalogoInventarioRepositorio
{
    // ── UnidadSunat ──────────────────────────────────────────────────────
    public async Task<List<UnidadSunat>> ListarUnidadesSunatAsync(CancellationToken ct = default) =>
        await ctx.Set<UnidadSunat>()
                 .AsNoTracking()
                 .OrderBy(x => x.Descripcion)
                 .ToListAsync(ct);

    // ── TipoImpuesto ─────────────────────────────────────────────────────
    public async Task<List<TipoImpuesto>> ListarTiposImpuestoAsync(CancellationToken ct = default) =>
        await ctx.Set<TipoImpuesto>()
                 .AsNoTracking()
                 .OrderBy(x => x.Id)
                 .ToListAsync(ct);

    // ── TipoProducto ─────────────────────────────────────────────────────
    public async Task<List<TipoProducto>> ListarTiposProductoAsync(CancellationToken ct = default) =>
        await ctx.Set<TipoProducto>()
                 .AsNoTracking()
                 .OrderBy(x => x.Id)
                 .ToListAsync(ct);

    // ── UnidadMedida ─────────────────────────────────────────────────────
    public async Task<List<UnidadMedida>> ListarUnidadesMedidaAsync(bool soloActivas = true, CancellationToken ct = default)
    {
        var query = ctx.Set<UnidadMedida>().AsNoTracking();
        if (soloActivas) query = query.Where(x => x.Activo);
        return await query.OrderBy(x => x.Nombre).ToListAsync(ct);
    }

    public async Task<UnidadMedida> ObtenerUnidadMedidaAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<UnidadMedida>().FirstOrDefaultAsync(x => x.Id == id, ct)
        ?? throw new KeyNotFoundException($"Unidad de medida {id} no encontrada.");

    public async Task AgregarUnidadMedidaAsync(UnidadMedida um, CancellationToken ct = default)
    {
        await ctx.Set<UnidadMedida>().AddAsync(um, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarUnidadMedidaAsync(UnidadMedida um, CancellationToken ct = default)
    {
        ctx.Set<UnidadMedida>().Update(um);
        await ctx.SaveChangesAsync(ct);
    }

    // ── Categoria ────────────────────────────────────────────────────────
    public async Task<List<Categoria>> ListarCategoriasAsync(bool soloActivas = true, CancellationToken ct = default)
    {
        var query = ctx.Set<Categoria>().AsNoTracking();
        if (soloActivas) query = query.Where(x => x.Activo);
        return await query.OrderBy(x => x.Descripcion).ToListAsync(ct);
    }

    public async Task<Categoria> ObtenerCategoriaAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Categoria>().FirstOrDefaultAsync(x => x.Id == id, ct)
        ?? throw new KeyNotFoundException($"Categoría {id} no encontrada.");

    public async Task AgregarCategoriaAsync(Categoria cat, CancellationToken ct = default)
    {
        await ctx.Set<Categoria>().AddAsync(cat, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarCategoriaAsync(Categoria cat, CancellationToken ct = default)
    {
        ctx.Set<Categoria>().Update(cat);
        await ctx.SaveChangesAsync(ct);
    }

    // ── Almacen ──────────────────────────────────────────────────────────
    public async Task<List<Almacen>> ListarAlmacenesAsync(bool soloActivos = true, CancellationToken ct = default)
    {
        var query = ctx.Set<Almacen>().AsNoTracking();
        if (soloActivos) query = query.Where(x => x.Activo);
        return await query.OrderBy(x => x.Nombre).ToListAsync(ct);
    }

    public async Task<Almacen> ObtenerAlmacenAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Almacen>().FirstOrDefaultAsync(x => x.Id == id, ct)
        ?? throw new KeyNotFoundException($"Almacén {id} no encontrado.");

    public async Task AgregarAlmacenAsync(Almacen almacen, CancellationToken ct = default)
    {
        await ctx.Set<Almacen>().AddAsync(almacen, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAlmacenAsync(Almacen almacen, CancellationToken ct = default)
    {
        ctx.Set<Almacen>().Update(almacen);
        await ctx.SaveChangesAsync(ct);
    }

    // ── Variante ─────────────────────────────────────────────────────────
    public async Task<List<Variante>> ListarVariantesAsync(bool soloActivas = true, CancellationToken ct = default)
    {
        var query = ctx.Set<Variante>().AsNoTracking();
        if (soloActivas) query = query.Where(x => x.Activo);
        return await query.OrderBy(x => x.Nombre).ToListAsync(ct);
    }

    public async Task<Variante> ObtenerVarianteAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Variante>().FirstOrDefaultAsync(x => x.Id == id, ct)
        ?? throw new KeyNotFoundException($"Variante {id} no encontrada.");

    public async Task AgregarVarianteAsync(Variante variante, CancellationToken ct = default)
    {
        await ctx.Set<Variante>().AddAsync(variante, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarVarianteAsync(Variante variante, CancellationToken ct = default)
    {
        ctx.Set<Variante>().Update(variante);
        await ctx.SaveChangesAsync(ct);
    }

    // ── VarianteValor ────────────────────────────────────────────────────
    public async Task<List<VarianteValor>> ListarValoresPorVarianteAsync(int idVariante, CancellationToken ct = default) =>
        await ctx.Set<VarianteValor>()
                 .AsNoTracking()
                 .Where(x => x.IdVariante == idVariante)
                 .OrderBy(x => x.Valor)
                 .ToListAsync(ct);

    public async Task<VarianteValor> ObtenerVarianteValorAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<VarianteValor>().FirstOrDefaultAsync(x => x.Id == id, ct)
        ?? throw new KeyNotFoundException($"VarianteValor {id} no encontrado.");

    public async Task AgregarVarianteValorAsync(VarianteValor vv, CancellationToken ct = default)
    {
        await ctx.Set<VarianteValor>().AddAsync(vv, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarVarianteValorAsync(VarianteValor vv, CancellationToken ct = default)
    {
        ctx.Set<VarianteValor>().Update(vv);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task EliminarVarianteValorAsync(int id, CancellationToken ct = default)
    {
        var vv = await ctx.Set<VarianteValor>().FirstOrDefaultAsync(x => x.Id == id, ct)
                 ?? throw new KeyNotFoundException($"VarianteValor {id} no encontrado.");
        ctx.Set<VarianteValor>().Remove(vv);
        await ctx.SaveChangesAsync(ct);
    }

    /// <summary>Los guarda en una sola transacción: todos o ninguno.</summary>
    public async Task AgregarVariosAsync<T>(List<T> registros, CancellationToken ct = default) where T : class
    {
        ctx.Set<T>().AddRange(registros);
        await ctx.SaveChangesAsync(ct);
    }
}
