using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Inventario.Producto_.Web.Dominio.Entidad;
using NutriNor.Inventario.Producto_.Web.Dominio.Excepciones;
using NutriNor.Inventario.Producto_.Web.Dominio.Interface;

namespace NutriNor.Inventario.Producto_.Web.Infraestructura.Adaptador;

public class ProductoRepositorioEfCore(NutriNorDbContext ctx) : IProductoRepositorio
{
    // ── Producto ─────────────────────────────────────────────────────────
    public async Task<Producto> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Producto>()
                 .Include(p => p.Stocks)
                 .Include(p => p.Lotes)
                 .Include(p => p.PreciosUnidad)
                 .Include(p => p.PreciosAlmacen)
                 .Include(p => p.Componentes)
                 .Include(p => p.VarianteValores)
                 .Include(p => p.HistorialPrecios)
                 .FirstOrDefaultAsync(p => p.Id == id, ct)
        ?? throw new ProductoNoEncontradoException(id);

    public async Task<RespuestaPaginada<Producto>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<Producto>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(p =>
                EF.Functions.ILike(p.Descripcion, $"%{filtro.Busqueda}%") ||
                (p.CodigoBarra   != null && EF.Functions.ILike(p.CodigoBarra,   $"%{filtro.Busqueda}%")) ||
                (p.CodigoInterno != null && EF.Functions.ILike(p.CodigoInterno, $"%{filtro.Busqueda}%")));

        query = (filtro.OrdenarPor?.ToLower(), filtro.Descendente) switch
        {
            ("descripcion", false) => query.OrderBy(p => p.Descripcion),
            ("descripcion", true)  => query.OrderByDescending(p => p.Descripcion),
            ("precio",      false) => query.OrderBy(p => p.PrecioVenta),
            ("precio",      true)  => query.OrderByDescending(p => p.PrecioVenta),
            ("registro",    false) => query.OrderBy(p => p.FechaRegistro),
            ("registro",    true)  => query.OrderByDescending(p => p.FechaRegistro),
            _                      => query.OrderBy(p => p.Descripcion)
        };

        var total = await query.CountAsync(ct);
        var items = await query.Skip(filtro.Saltar).Take(filtro.TamanoPagina).ToListAsync(ct);

        return RespuestaPaginada<Producto>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<Producto>> ListarActivosAsync(CancellationToken ct = default) =>
        await ctx.Set<Producto>()
                 .AsNoTracking()
                 .Where(p => p.FechaEliminacion == null)
                 .OrderBy(p => p.Descripcion)
                 .ToListAsync(ct);

    public async Task AgregarAsync(Producto producto, CancellationToken ct = default)
    {
        await ctx.Set<Producto>().AddAsync(producto, ct);
        await ctx.SaveChangesAsync(ct);
    }

    /// <summary>Activos e inactivos.</summary>
    public async Task<List<Producto>> ListarTodosAsync(CancellationToken ct = default) =>
        await ctx.Set<Producto>().AsNoTracking().ToListAsync(ct);

    /// <summary>Los guarda en una sola transacción: todos o ninguno.</summary>
    public async Task AgregarVariosAsync(List<Producto> productos, CancellationToken ct = default)
    {
        ctx.Set<Producto>().AddRange(productos);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(Producto producto, CancellationToken ct = default)
    {
        ctx.Set<Producto>().Update(producto);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task<bool> ExisteCodigoBarraAsync(string codigo, int? excluirId, CancellationToken ct = default) =>
        await ctx.Set<Producto>()
                 .AsNoTracking()
                 .AnyAsync(p => p.CodigoBarra == codigo && p.Id != excluirId, ct);

    public async Task<bool> ExisteCodigoInternoAsync(string codigo, int? excluirId, CancellationToken ct = default) =>
        await ctx.Set<Producto>()
                 .AsNoTracking()
                 .AnyAsync(p => p.CodigoInterno == codigo && p.Id != excluirId, ct);

    // ── StockAlmacen ─────────────────────────────────────────────────────
    public async Task<StockAlmacen?> ObtenerStockAsync(int idProducto, int idAlmacen, CancellationToken ct = default) =>
        await ctx.Set<StockAlmacen>()
                 .FirstOrDefaultAsync(s => s.IdProducto == idProducto && s.IdAlmacen == idAlmacen, ct);

    public async Task<List<StockAlmacen>> ListarStocksPorProductoAsync(int idProducto, CancellationToken ct = default) =>
        await ctx.Set<StockAlmacen>()
                 .AsNoTracking()
                 .Where(s => s.IdProducto == idProducto)
                 .ToListAsync(ct);

    public async Task AgregarStockAsync(StockAlmacen stock, CancellationToken ct = default)
    {
        await ctx.Set<StockAlmacen>().AddAsync(stock, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarStockAsync(StockAlmacen stock, CancellationToken ct = default)
    {
        ctx.Set<StockAlmacen>().Update(stock);
        await ctx.SaveChangesAsync(ct);
    }

    // ── ProductoLote ─────────────────────────────────────────────────────
    public async Task<List<ProductoLote>> ListarLotesPorProductoAsync(int idProducto, CancellationToken ct = default) =>
        await ctx.Set<ProductoLote>()
                 .AsNoTracking()
                 .Where(l => l.IdProducto == idProducto)
                 .OrderByDescending(l => l.FechaVencimiento)
                 .ToListAsync(ct);

    public async Task<ProductoLote> ObtenerLoteAsync(int idLote, CancellationToken ct = default) =>
        await ctx.Set<ProductoLote>().FirstOrDefaultAsync(l => l.Id == idLote, ct)
        ?? throw new KeyNotFoundException($"Lote {idLote} no encontrado.");

    public async Task AgregarLoteAsync(ProductoLote lote, CancellationToken ct = default)
    {
        await ctx.Set<ProductoLote>().AddAsync(lote, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarLoteAsync(ProductoLote lote, CancellationToken ct = default)
    {
        ctx.Set<ProductoLote>().Update(lote);
        await ctx.SaveChangesAsync(ct);
    }

    // ── ProductoPrecioUnidad ─────────────────────────────────────────────
    public async Task<List<ProductoPrecioUnidad>> ListarPreciosUnidadAsync(int idProducto, CancellationToken ct = default) =>
        await ctx.Set<ProductoPrecioUnidad>()
                 .AsNoTracking()
                 .Where(x => x.IdProducto == idProducto)
                 .ToListAsync(ct);

    public async Task<ProductoPrecioUnidad> ObtenerPrecioUnidadAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<ProductoPrecioUnidad>().FirstOrDefaultAsync(x => x.Id == id, ct)
        ?? throw new KeyNotFoundException($"PrecioUnidad {id} no encontrado.");

    public async Task AgregarPrecioUnidadAsync(ProductoPrecioUnidad precio, CancellationToken ct = default)
    {
        await ctx.Set<ProductoPrecioUnidad>().AddAsync(precio, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarPrecioUnidadAsync(ProductoPrecioUnidad precio, CancellationToken ct = default)
    {
        ctx.Set<ProductoPrecioUnidad>().Update(precio);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task EliminarPrecioUnidadAsync(int id, CancellationToken ct = default)
    {
        var precio = await ctx.Set<ProductoPrecioUnidad>().FirstOrDefaultAsync(x => x.Id == id, ct)
                     ?? throw new KeyNotFoundException($"PrecioUnidad {id} no encontrado.");
        ctx.Set<ProductoPrecioUnidad>().Remove(precio);
        await ctx.SaveChangesAsync(ct);
    }

    // ── ProductoPrecioAlmacen ────────────────────────────────────────────
    public async Task<List<ProductoPrecioAlmacen>> ListarPreciosAlmacenAsync(int idProducto, CancellationToken ct = default) =>
        await ctx.Set<ProductoPrecioAlmacen>()
                 .AsNoTracking()
                 .Where(x => x.IdProducto == idProducto)
                 .ToListAsync(ct);

    public async Task<ProductoPrecioAlmacen> ObtenerPrecioAlmacenAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<ProductoPrecioAlmacen>().FirstOrDefaultAsync(x => x.Id == id, ct)
        ?? throw new KeyNotFoundException($"PrecioAlmacen {id} no encontrado.");

    public async Task AgregarPrecioAlmacenAsync(ProductoPrecioAlmacen precio, CancellationToken ct = default)
    {
        await ctx.Set<ProductoPrecioAlmacen>().AddAsync(precio, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarPrecioAlmacenAsync(ProductoPrecioAlmacen precio, CancellationToken ct = default)
    {
        ctx.Set<ProductoPrecioAlmacen>().Update(precio);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task EliminarPrecioAlmacenAsync(int id, CancellationToken ct = default)
    {
        var precio = await ctx.Set<ProductoPrecioAlmacen>().FirstOrDefaultAsync(x => x.Id == id, ct)
                     ?? throw new KeyNotFoundException($"PrecioAlmacen {id} no encontrado.");
        ctx.Set<ProductoPrecioAlmacen>().Remove(precio);
        await ctx.SaveChangesAsync(ct);
    }

    // ── ProductoComponente ───────────────────────────────────────────────
    public async Task<List<ProductoComponente>> ListarComponentesAsync(int idProducto, CancellationToken ct = default) =>
        await ctx.Set<ProductoComponente>()
                 .AsNoTracking()
                 .Where(x => x.IdProducto == idProducto)
                 .ToListAsync(ct);

    public async Task<ProductoComponente> ObtenerComponenteAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<ProductoComponente>().FirstOrDefaultAsync(x => x.Id == id, ct)
        ?? throw new KeyNotFoundException($"Componente {id} no encontrado.");

    public async Task AgregarComponenteAsync(ProductoComponente comp, CancellationToken ct = default)
    {
        await ctx.Set<ProductoComponente>().AddAsync(comp, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarComponenteAsync(ProductoComponente comp, CancellationToken ct = default)
    {
        ctx.Set<ProductoComponente>().Update(comp);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task EliminarComponenteAsync(int id, CancellationToken ct = default)
    {
        var comp = await ctx.Set<ProductoComponente>().FirstOrDefaultAsync(x => x.Id == id, ct)
                   ?? throw new KeyNotFoundException($"Componente {id} no encontrado.");
        ctx.Set<ProductoComponente>().Remove(comp);
        await ctx.SaveChangesAsync(ct);
    }

    // ── ProductoVarianteValor ────────────────────────────────────────────
    public async Task<List<ProductoVarianteValor>> ListarVarianteValoresAsync(int idProducto, CancellationToken ct = default) =>
        await ctx.Set<ProductoVarianteValor>()
                 .AsNoTracking()
                 .Where(x => x.IdProducto == idProducto)
                 .ToListAsync(ct);

    public async Task AgregarVarianteValorAsync(ProductoVarianteValor pvv, CancellationToken ct = default)
    {
        await ctx.Set<ProductoVarianteValor>().AddAsync(pvv, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task EliminarVarianteValorAsync(int id, CancellationToken ct = default)
    {
        var pvv = await ctx.Set<ProductoVarianteValor>().FirstOrDefaultAsync(x => x.Id == id, ct)
                  ?? throw new KeyNotFoundException($"ProductoVarianteValor {id} no encontrado.");
        ctx.Set<ProductoVarianteValor>().Remove(pvv);
        await ctx.SaveChangesAsync(ct);
    }

    // ── ProductoHistorialPrecio ──────────────────────────────────────────
    public async Task<List<ProductoHistorialPrecio>> ListarHistorialPrecioAsync(int idProducto, CancellationToken ct = default) =>
        await ctx.Set<ProductoHistorialPrecio>()
                 .AsNoTracking()
                 .Where(x => x.IdProducto == idProducto)
                 .OrderByDescending(x => x.Fecha)
                 .ToListAsync(ct);

    public async Task AgregarHistorialPrecioAsync(ProductoHistorialPrecio h, CancellationToken ct = default)
    {
        await ctx.Set<ProductoHistorialPrecio>().AddAsync(h, ct);
        await ctx.SaveChangesAsync(ct);
    }
}
