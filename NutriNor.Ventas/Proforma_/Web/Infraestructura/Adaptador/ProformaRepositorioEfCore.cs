using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Ventas.Proforma_.Web.Dominio.Entidad;
using NutriNor.Ventas.Proforma_.Web.Dominio.Excepciones;
using NutriNor.Ventas.Proforma_.Web.Dominio.Interface;

namespace NutriNor.Ventas.Proforma_.Web.Infraestructura.Adaptador;

public class ProformaRepositorioEfCore(NutriNorDbContext ctx) : IProformaRepositorio
{
    public async Task<Proforma> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Proforma>()
                 .Include(p => p.Detalles)
                 .FirstOrDefaultAsync(p => p.Id == id, ct)
        ?? throw new ProformaNoEncontradaException(id);

    public async Task<RespuestaPaginada<Proforma>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<Proforma>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
        {
            var patron = $"%{filtro.Busqueda.Trim()}%";
            var clientes = ctx.Database.SqlQuery<int>(
                $"SELECT id_cliente AS \"Value\" FROM cliente WHERE nombre_completo ILIKE {patron} OR numero_documento ILIKE {patron}");
            query = query.Where(p => EF.Functions.ILike(p.NumeroProforma, patron) || clientes.Contains(p.IdCliente));
        }

        if (!string.IsNullOrWhiteSpace(filtro.Estado))
            query = query.Where(p => p.Estado == filtro.Estado.ToUpper());

        query = (filtro.OrdenarPor?.ToLower(), filtro.Descendente) switch
        {
            ("fecha",  false) => query.OrderBy(p => p.FechaEmision),
            ("fecha",  true)  => query.OrderByDescending(p => p.FechaEmision),
            ("total",  false) => query.OrderBy(p => p.Total),
            ("total",  true)  => query.OrderByDescending(p => p.Total),
            _                 => query.OrderByDescending(p => p.FechaRegistro)
        };

        var total = await query.CountAsync(ct);
        var items = await query.Skip(filtro.Saltar).Take(filtro.TamanoPagina).ToListAsync(ct);
        return RespuestaPaginada<Proforma>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<Proforma>> ListarPorClienteAsync(int idCliente, CancellationToken ct = default) =>
        await ctx.Set<Proforma>()
                 .AsNoTracking()
                 .Where(p => p.IdCliente == idCliente && p.Estado != "ELIMINADA")
                 .OrderByDescending(p => p.FechaRegistro)
                 .ToListAsync(ct);

    public async Task AgregarAsync(Proforma proforma, CancellationToken ct = default)
    {
        await ctx.Set<Proforma>().AddAsync(proforma, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(Proforma proforma, CancellationToken ct = default)
    {
        ctx.Set<Proforma>().Update(proforma);
        await ctx.SaveChangesAsync(ct);
    }
}
