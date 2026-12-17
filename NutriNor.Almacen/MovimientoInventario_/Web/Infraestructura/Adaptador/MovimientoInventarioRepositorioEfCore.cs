using Microsoft.EntityFrameworkCore;
using NutriNor.Almacen.MovimientoInventario_.Web.Dominio.Entidad;
using NutriNor.Almacen.MovimientoInventario_.Web.Dominio.Excepciones;
using NutriNor.Almacen.MovimientoInventario_.Web.Dominio.Interface;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;

namespace NutriNor.Almacen.MovimientoInventario_.Web.Infraestructura.Adaptador;

public class MovimientoInventarioRepositorioEfCore(NutriNorDbContext ctx) : IMovimientoInventarioRepositorio
{
    public async Task<MovimientoInventario> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<MovimientoInventario>()
                 .Include(m => m.Detalles)
                 .FirstOrDefaultAsync(m => m.Id == id, ct)
        ?? throw new MovimientoInventarioNoEncontradoException(id);

    public async Task<RespuestaPaginada<MovimientoInventario>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<MovimientoInventario>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(m =>
                m.NumeroDocumento != null &&
                EF.Functions.ILike(m.NumeroDocumento, $"%{filtro.Busqueda}%"));

        query = (filtro.OrdenarPor?.ToLower(), filtro.Descendente) switch
        {
            ("fecha",     false) => query.OrderBy(m => m.Fecha),
            ("fecha",     true)  => query.OrderByDescending(m => m.Fecha),
            ("registro",  false) => query.OrderBy(m => m.FechaRegistro),
            ("registro",  true)  => query.OrderByDescending(m => m.FechaRegistro),
            _                    => query.OrderByDescending(m => m.FechaRegistro)
        };

        var total = await query.CountAsync(ct);
        var items = await query.Skip(filtro.Saltar).Take(filtro.TamanoPagina).ToListAsync(ct);

        return RespuestaPaginada<MovimientoInventario>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<MovimientoInventario>> ListarPorAlmacenAsync(int idAlmacen, CancellationToken ct = default) =>
        await ctx.Set<MovimientoInventario>()
                 .AsNoTracking()
                 .Where(m => m.IdAlmacenOrigen == idAlmacen || m.IdAlmacenDestino == idAlmacen)
                 .OrderByDescending(m => m.FechaRegistro)
                 .ToListAsync(ct);

    public async Task<List<MovimientoInventario>> ListarPorOrigenAsync(string origen, int idOrigen, CancellationToken ct = default) =>
        await ctx.Set<MovimientoInventario>()
                 .AsNoTracking()
                 .Where(m => m.Origen == origen && m.IdOrigen == idOrigen)
                 .OrderByDescending(m => m.FechaRegistro)
                 .ToListAsync(ct);

    public async Task AgregarAsync(MovimientoInventario movimiento, CancellationToken ct = default)
    {
        await ctx.Set<MovimientoInventario>().AddAsync(movimiento, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(MovimientoInventario movimiento, CancellationToken ct = default)
    {
        ctx.Set<MovimientoInventario>().Update(movimiento);
        await ctx.SaveChangesAsync(ct);
    }
}
