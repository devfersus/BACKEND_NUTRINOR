using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Inventario.Kardex_.Web.Dominio.Entidad;
using NutriNor.Inventario.Kardex_.Web.Dominio.Excepciones;
using NutriNor.Inventario.Kardex_.Web.Dominio.Interface;

namespace NutriNor.Inventario.Kardex_.Web.Infraestructura.Adaptador;

public class KardexRepositorioEfCore(NutriNorDbContext ctx) : IKardexRepositorio
{
    public async Task<RespuestaPaginada<Kardex>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<Kardex>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(k => EF.Functions.ILike(k.Origen, $"%{filtro.Busqueda}%") ||
                                     EF.Functions.ILike(k.Descripcion ?? "", $"%{filtro.Busqueda}%"));

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(k => k.FechaHora).ThenByDescending(k => k.Id) // el Id evita repetir u omitir filas entre páginas
            .Skip(filtro.Saltar)
            .Take(filtro.TamanoPagina)
            .ToListAsync(ct);

        return RespuestaPaginada<Kardex>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<Kardex>> ListarPorProductoAsync(int idProducto, CancellationToken ct = default) =>
        await ctx.Set<Kardex>()
                 .AsNoTracking()
                 .Where(k => k.IdProducto == idProducto)
                 .OrderByDescending(k => k.FechaHora)
                 .ToListAsync(ct);

    public async Task<List<Kardex>> ListarPorProductoYAlmacenAsync(int idProducto, int idAlmacen, CancellationToken ct = default) =>
        await ctx.Set<Kardex>()
                 .AsNoTracking()
                 .Where(k => k.IdProducto == idProducto && k.IdAlmacen == idAlmacen)
                 .OrderByDescending(k => k.FechaHora)
                 .ToListAsync(ct);

    public async Task<Kardex> ObtenerPorIdAsync(long id, CancellationToken ct = default) =>
        await ctx.Set<Kardex>().FirstOrDefaultAsync(k => k.Id == id, ct)
        ?? throw new KardexNoEncontradoException((int)id);

    public async Task AgregarAsync(Kardex kardex, CancellationToken ct = default)
    {
        await ctx.Set<Kardex>().AddAsync(kardex, ct);
        await ctx.SaveChangesAsync(ct);
    }
}
