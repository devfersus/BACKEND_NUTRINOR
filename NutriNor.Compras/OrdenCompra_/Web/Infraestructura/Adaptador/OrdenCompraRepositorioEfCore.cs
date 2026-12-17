using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Compras.OrdenCompra_.Web.Dominio.Entidad;
using NutriNor.Compras.OrdenCompra_.Web.Dominio.Excepciones;
using NutriNor.Compras.OrdenCompra_.Web.Dominio.Interface;

namespace NutriNor.Compras.OrdenCompra_.Web.Infraestructura.Adaptador;

public class OrdenCompraRepositorioEfCore(NutriNorDbContext ctx) : IOrdenCompraRepositorio
{
    public async Task<OrdenCompra> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<OrdenCompra>()
                 .Include(o => o.Detalles)
                 .FirstOrDefaultAsync(o => o.Id == id, ct)
        ?? throw new OrdenCompraNoEncontradaException(id);

    public async Task<RespuestaPaginada<OrdenCompra>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<OrdenCompra>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(o => EF.Functions.ILike(o.Serie, $"%{filtro.Busqueda}%") ||
                                     (o.NumeroComprobante != null && EF.Functions.ILike(o.NumeroComprobante, $"%{filtro.Busqueda}%")));

        query = (filtro.OrdenarPor?.ToLower(), filtro.Descendente) switch
        {
            ("fecha",    false) => query.OrderBy(o => o.FechaOrden),
            ("fecha",    true)  => query.OrderByDescending(o => o.FechaOrden),
            ("total",    false) => query.OrderBy(o => o.Total),
            ("total",    true)  => query.OrderByDescending(o => o.Total),
            ("registro", false) => query.OrderBy(o => o.FechaRegistro),
            ("registro", true)  => query.OrderByDescending(o => o.FechaRegistro),
            _                   => query.OrderByDescending(o => o.FechaRegistro)
        };

        var total = await query.CountAsync(ct);
        var items = await query.Skip(filtro.Saltar).Take(filtro.TamanoPagina).ToListAsync(ct);
        return RespuestaPaginada<OrdenCompra>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<OrdenCompra>> ListarPendientesAsync(int? idProveedor, CancellationToken ct = default)
    {
        var query = ctx.Set<OrdenCompra>()
                       .AsNoTracking()
                       .Where(o => o.Estado == "PENDIENTE");
        if (idProveedor.HasValue)
            query = query.Where(o => o.IdProveedor == idProveedor.Value);
        return await query.OrderByDescending(o => o.FechaRegistro).ToListAsync(ct);
    }

    public async Task AgregarAsync(OrdenCompra orden, CancellationToken ct = default)
    {
        await ctx.Set<OrdenCompra>().AddAsync(orden, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(OrdenCompra orden, CancellationToken ct = default)
    {
        ctx.Set<OrdenCompra>().Update(orden);
        await ctx.SaveChangesAsync(ct);
    }
}
