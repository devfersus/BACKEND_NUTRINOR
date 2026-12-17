using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Compras.Compra_.Web.Dominio.Entidad;
using NutriNor.Compras.Compra_.Web.Dominio.Excepciones;
using NutriNor.Compras.Compra_.Web.Dominio.Interface;

namespace NutriNor.Compras.Compra_.Web.Infraestructura.Adaptador;

public class CompraRepositorioEfCore(NutriNorDbContext ctx) : ICompraRepositorio
{
    public async Task<Compra> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Compra>()
                 .Include(c => c.Detalles).ThenInclude(d => d.PreciosUnidad)
                 .Include(c => c.Gastos)
                 .Include(c => c.Pagos)
                 .FirstOrDefaultAsync(c => c.Id == id, ct)
        ?? throw new CompraNoEncontradaException(id);

    public async Task<RespuestaPaginada<Compra>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<Compra>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(c =>
                c.NumeroDocumento != null &&
                EF.Functions.ILike(c.NumeroDocumento, $"%{filtro.Busqueda}%"));

        if (!string.IsNullOrWhiteSpace(filtro.Estado))
            query = query.Where(c => c.Estado == filtro.Estado);

        query = (filtro.OrdenarPor?.ToLower(), filtro.Descendente) switch
        {
            ("fecha",    false) => query.OrderBy(c => c.FechaCompra),
            ("fecha",    true)  => query.OrderByDescending(c => c.FechaCompra),
            ("total",    false) => query.OrderBy(c => c.Total),
            ("total",    true)  => query.OrderByDescending(c => c.Total),
            ("registro", false) => query.OrderBy(c => c.FechaRegistro),
            ("registro", true)  => query.OrderByDescending(c => c.FechaRegistro),
            _                   => query.OrderByDescending(c => c.FechaRegistro)
        };

        var total = await query.CountAsync(ct);
        var items = await query.Skip(filtro.Saltar).Take(filtro.TamanoPagina).ToListAsync(ct);
        return RespuestaPaginada<Compra>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<Compra>> ListarPorProveedorAsync(int idProveedor, CancellationToken ct = default) =>
        await ctx.Set<Compra>()
                 .AsNoTracking()
                 .Where(c => c.IdProveedor == idProveedor && c.Estado != "ELIMINADO")
                 .OrderByDescending(c => c.FechaRegistro)
                 .ToListAsync(ct);

    public async Task AgregarAsync(Compra compra, CancellationToken ct = default)
    {
        await ctx.Set<Compra>().AddAsync(compra, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(Compra compra, CancellationToken ct = default)
    {
        ctx.Set<Compra>().Update(compra);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task<bool> ExisteNumeroDocumentoAsync(string numero, int idTipo, int? excluirId, CancellationToken ct = default) =>
        await ctx.Set<Compra>()
                 .AsNoTracking()
                 .AnyAsync(c => c.NumeroDocumento == numero &&
                                c.IdTipoDocumentoCompra == idTipo &&
                                c.Id != excluirId &&
                                c.Estado != "ELIMINADO", ct);
}
