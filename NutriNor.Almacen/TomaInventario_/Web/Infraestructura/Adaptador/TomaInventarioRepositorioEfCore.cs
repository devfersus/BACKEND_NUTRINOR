using Microsoft.EntityFrameworkCore;
using NutriNor.Almacen.TomaInventario_.Web.Dominio.Entidad;
using NutriNor.Almacen.TomaInventario_.Web.Dominio.Excepciones;
using NutriNor.Almacen.TomaInventario_.Web.Dominio.Interface;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;

namespace NutriNor.Almacen.TomaInventario_.Web.Infraestructura.Adaptador;

public class TomaInventarioRepositorioEfCore(NutriNorDbContext ctx) : ITomaInventarioRepositorio
{
    public async Task<TomaInventario> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<TomaInventario>()
                 .Include(t => t.Detalles)
                 .Include(t => t.Historial)
                 .FirstOrDefaultAsync(t => t.Id == id, ct)
        ?? throw new TomaInventarioNoEncontradaException(id);

    public async Task<RespuestaPaginada<TomaInventario>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<TomaInventario>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(t =>
                t.Observacion != null &&
                EF.Functions.ILike(t.Observacion, $"%{filtro.Busqueda}%"));

        query = (filtro.OrdenarPor?.ToLower(), filtro.Descendente) switch
        {
            ("inicio",   false) => query.OrderBy(t => t.FechaInicio),
            ("inicio",   true)  => query.OrderByDescending(t => t.FechaInicio),
            ("registro", false) => query.OrderBy(t => t.FechaRegistro),
            ("registro", true)  => query.OrderByDescending(t => t.FechaRegistro),
            _                   => query.OrderByDescending(t => t.FechaRegistro)
        };

        var total = await query.CountAsync(ct);
        var items = await query.Skip(filtro.Saltar).Take(filtro.TamanoPagina).ToListAsync(ct);

        return RespuestaPaginada<TomaInventario>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<TomaInventario>> ListarPorAlmacenAsync(int idAlmacen, CancellationToken ct = default) =>
        await ctx.Set<TomaInventario>()
                 .AsNoTracking()
                 .Where(t => t.IdAlmacen == idAlmacen)
                 .OrderByDescending(t => t.FechaRegistro)
                 .ToListAsync(ct);

    public async Task<TomaInventario?> ObtenerAbiertaPorAlmacenAsync(int idAlmacen, CancellationToken ct = default) =>
        await ctx.Set<TomaInventario>()
                 .AsNoTracking()
                 .FirstOrDefaultAsync(t => t.IdAlmacen == idAlmacen && t.Estado == "ABIERTA", ct);

    public async Task AgregarAsync(TomaInventario toma, CancellationToken ct = default)
    {
        await ctx.Set<TomaInventario>().AddAsync(toma, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(TomaInventario toma, CancellationToken ct = default)
    {
        ctx.Set<TomaInventario>().Update(toma);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task<DetalleTomaInventario?> ObtenerDetalleAsync(int idDetalle, CancellationToken ct = default) =>
        await ctx.Set<DetalleTomaInventario>()
                 .FirstOrDefaultAsync(d => d.Id == idDetalle, ct);

    public async Task AgregarHistorialAsync(HistorialTomaInventario historial, CancellationToken ct = default)
    {
        await ctx.Set<HistorialTomaInventario>().AddAsync(historial, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task<List<(int IdProducto, decimal Stock)>> ObtenerStockAlmacenAsync(int idAlmacen, CancellationToken ct = default)
    {
        var items = await ctx.Database
            .SqlQuery<StockItem>(
                $"SELECT id_producto, cantidad AS stock FROM stock_almacen WHERE id_almacen = {idAlmacen} AND cantidad > 0 ORDER BY id_producto")
            .ToListAsync(ct);
        return items.Select(x => (x.IdProducto, x.Stock)).ToList();
    }

    private sealed record StockItem(int IdProducto, decimal Stock);
}
