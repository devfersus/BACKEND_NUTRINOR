using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Inventario.Descuento_.Web.Dominio.Entidad;
using NutriNor.Inventario.Descuento_.Web.Dominio.Excepciones;
using NutriNor.Inventario.Descuento_.Web.Dominio.Interface;

namespace NutriNor.Inventario.Descuento_.Web.Infraestructura.Adaptador;

public class DescuentoRepositorioEfCore(NutriNorDbContext ctx) : IDescuentoRepositorio
{
    public async Task<RespuestaPaginada<Descuento>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<Descuento>()
                       .AsNoTracking()
                       .Include(d => d.Productos)
                       .Include(d => d.Categorias);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(d => d.FechaCreacion)
            .Skip(filtro.Saltar)
            .Take(filtro.TamanoPagina)
            .ToListAsync(ct);

        return RespuestaPaginada<Descuento>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<Descuento>> ListarVigentesAsync(CancellationToken ct = default)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Now);
        return await ctx.Set<Descuento>()
                        .AsNoTracking()
                        .Include(d => d.Productos)
                        .Include(d => d.Categorias)
                        .Where(d => d.Activo && d.FechaDesde <= hoy && d.FechaHasta >= hoy)
                        .OrderBy(d => d.FechaDesde)
                        .ToListAsync(ct);
    }

    public async Task<Descuento> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Descuento>()
                 .Include(d => d.Productos)
                 .Include(d => d.Categorias)
                 .FirstOrDefaultAsync(d => d.Id == id, ct)
        ?? throw new DescuentoNoEncontradoException(id);

    public async Task AgregarAsync(Descuento descuento, CancellationToken ct = default)
    {
        await ctx.Set<Descuento>().AddAsync(descuento, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(Descuento descuento, CancellationToken ct = default)
    {
        ctx.Set<Descuento>().Update(descuento);
        await ctx.SaveChangesAsync(ct);
    }

    /// <summary>Incluye inactivos, con sus productos y categorías.</summary>
    public async Task<List<Descuento>> ListarTodosAsync(CancellationToken ct = default) =>
        await ctx.Set<Descuento>()
                 .AsNoTracking()
                 .Include(x => x.Productos)
                 .Include(x => x.Categorias)
                 .ToListAsync(ct);

    /// <summary>Los guarda en una sola transacción: todos o ninguno.</summary>
    public async Task AgregarVariosAsync(List<Descuento> descuentos, CancellationToken ct = default)
    {
        ctx.Set<Descuento>().AddRange(descuentos);
        await ctx.SaveChangesAsync(ct);
    }
}
