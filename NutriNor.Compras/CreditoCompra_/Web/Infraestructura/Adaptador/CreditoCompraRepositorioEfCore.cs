using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Compras.CreditoCompra_.Web.Dominio.Entidad;
using NutriNor.Compras.CreditoCompra_.Web.Dominio.Excepciones;
using NutriNor.Compras.CreditoCompra_.Web.Dominio.Interface;

namespace NutriNor.Compras.CreditoCompra_.Web.Infraestructura.Adaptador;

public class CreditoCompraRepositorioEfCore(NutriNorDbContext ctx) : ICreditoCompraRepositorio
{
    public async Task<CreditoCompra> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<CreditoCompra>()
                 .Include(c => c.Comprobantes)
                 .Include(c => c.Letras)
                 .FirstOrDefaultAsync(c => c.Id == id, ct)
        ?? throw new CreditoCompraNoEncontradaException(id);

    public async Task<RespuestaPaginada<CreditoCompra>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<CreditoCompra>()
                       .AsNoTracking()
                       .Where(c => c.Estado != "ELIMINADO");

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(c => EF.Functions.ILike(c.AsignarA, $"%{filtro.Busqueda}%") ||
                                     EF.Functions.ILike(c.ModoPago, $"%{filtro.Busqueda}%"));

        if (!string.IsNullOrWhiteSpace(filtro.Estado))
            query = query.Where(c => c.Estado == filtro.Estado.ToUpper());

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(c => c.FechaRegistro)
            .Skip(filtro.Saltar)
            .Take(filtro.TamanoPagina)
            .Include(c => c.Comprobantes)
            .Include(c => c.Letras)
            .ToListAsync(ct);

        return RespuestaPaginada<CreditoCompra>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<CreditoCompra>> ListarPorProveedorAsync(int idProveedor, CancellationToken ct = default) =>
        await ctx.Set<CreditoCompra>()
                 .AsNoTracking()
                 .Include(c => c.Comprobantes)
                 .Include(c => c.Letras)
                 .Where(c => c.IdProveedor == idProveedor && c.Estado != "ELIMINADO")
                 .OrderByDescending(c => c.FechaRegistro)
                 .ToListAsync(ct);

    public async Task<List<CreditoCompra>> ListarPendientesAsync(CancellationToken ct = default) =>
        await ctx.Set<CreditoCompra>()
                 .AsNoTracking()
                 .Include(c => c.Letras)
                 .Where(c => c.Estado == "PENDIENTE")
                 .OrderBy(c => c.FechaEmision)
                 .ToListAsync(ct);

    public async Task<List<CreditoCompra>> ListarPagadosAsync(CancellationToken ct = default) =>
        await ctx.Set<CreditoCompra>()
                 .AsNoTracking()
                 .Include(c => c.Letras)
                 .Where(c => c.Estado == "PAGADO")
                 .OrderByDescending(c => c.FechaRegistro)
                 .ToListAsync(ct);

    public async Task AgregarAsync(CreditoCompra credito, CancellationToken ct = default)
    {
        await ctx.Set<CreditoCompra>().AddAsync(credito, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(CreditoCompra credito, CancellationToken ct = default)
    {
        ctx.Set<CreditoCompra>().Update(credito);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task<LetraCredito?> ObtenerLetraPorIdAsync(int idLetra, CancellationToken ct = default) =>
        await ctx.Set<LetraCredito>().FirstOrDefaultAsync(l => l.Id == idLetra, ct);

    public async Task ActualizarLetraAsync(LetraCredito letra, CancellationToken ct = default)
    {
        ctx.Set<LetraCredito>().Update(letra);
        await ctx.SaveChangesAsync(ct);
    }
}
