using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Inventario.Bonificacion_.Web.Dominio.Entidad;
using NutriNor.Inventario.Bonificacion_.Web.Dominio.Excepciones;
using NutriNor.Inventario.Bonificacion_.Web.Dominio.Interface;

namespace NutriNor.Inventario.Bonificacion_.Web.Infraestructura.Adaptador;

public class BonificacionRepositorioEfCore(NutriNorDbContext ctx) : IBonificacionRepositorio
{
    public async Task<RespuestaPaginada<Bonificacion>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        IQueryable<Bonificacion> query = ctx.Set<Bonificacion>()
                       .AsNoTracking()
                       .Include(b => b.Productos)
                       .Include(b => b.Categorias);

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(b => EF.Functions.ILike(b.Nombre, $"%{filtro.Busqueda.Trim()}%"));

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(b => b.FechaCreacion)
            .Skip(filtro.Saltar)
            .Take(filtro.TamanoPagina)
            .ToListAsync(ct);

        return RespuestaPaginada<Bonificacion>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<Bonificacion>> ListarVigentesAsync(CancellationToken ct = default)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Now);
        return await ctx.Set<Bonificacion>()
                        .AsNoTracking()
                        .Include(b => b.Productos)
                        .Include(b => b.Categorias)
                        .Where(b => b.Activo && b.FechaDesde <= hoy && b.FechaHasta >= hoy)
                        .OrderBy(b => b.Nombre)
                        .ToListAsync(ct);
    }

    public async Task<List<Bonificacion>> ListarVigentesPorProductoAsync(int idProducto, CancellationToken ct = default)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Now);
        return await ctx.Set<Bonificacion>()
                        .AsNoTracking()
                        .Include(b => b.Productos)
                        .Include(b => b.Categorias)
                        .Where(b =>
                            b.Activo &&
                            b.FechaDesde <= hoy &&
                            b.FechaHasta >= hoy &&
                            b.AplicarA == 'P' &&
                            b.Productos.Any(p => p.IdProducto == idProducto))
                        .OrderBy(b => b.Nombre)
                        .ToListAsync(ct);
    }

    public async Task<List<Bonificacion>> ListarVigentesPorCategoriaAsync(int idCategoria, CancellationToken ct = default)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Now);
        return await ctx.Set<Bonificacion>()
                        .AsNoTracking()
                        .Include(b => b.Productos)
                        .Include(b => b.Categorias)
                        .Where(b =>
                            b.Activo &&
                            b.FechaDesde <= hoy &&
                            b.FechaHasta >= hoy &&
                            b.AplicarA == 'C' &&
                            b.Categorias.Any(c => c.IdCategoria == idCategoria))
                        .OrderBy(b => b.Nombre)
                        .ToListAsync(ct);
    }

    public async Task<Bonificacion> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Bonificacion>()
                 .Include(b => b.Productos)
                 .Include(b => b.Categorias)
                 .FirstOrDefaultAsync(b => b.Id == id, ct)
        ?? throw new BonificacionNoEncontradaException(id);

    public async Task AgregarAsync(Bonificacion bonificacion, CancellationToken ct = default)
    {
        await ctx.Set<Bonificacion>().AddAsync(bonificacion, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(Bonificacion bonificacion, CancellationToken ct = default)
    {
        ctx.Set<Bonificacion>().Update(bonificacion);
        await ctx.SaveChangesAsync(ct);
    }

    /// <summary>Incluye inactivos, con sus productos y categorías.</summary>
    public async Task<List<Bonificacion>> ListarTodasAsync(CancellationToken ct = default) =>
        await ctx.Set<Bonificacion>()
                 .AsNoTracking()
                 .Include(x => x.Productos)
                 .Include(x => x.Categorias)
                 .ToListAsync(ct);

    /// <summary>Los guarda en una sola transacción: todos o ninguno.</summary>
    public async Task AgregarVariosAsync(List<Bonificacion> bonificaciones, CancellationToken ct = default)
    {
        ctx.Set<Bonificacion>().AddRange(bonificaciones);
        await ctx.SaveChangesAsync(ct);
    }
}
