using Microsoft.EntityFrameworkCore;
using NutriNor.Almacen.SolicitudTraslado_.Web.Dominio.Entidad;
using NutriNor.Almacen.SolicitudTraslado_.Web.Dominio.Excepciones;
using NutriNor.Almacen.SolicitudTraslado_.Web.Dominio.Interface;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;

namespace NutriNor.Almacen.SolicitudTraslado_.Web.Infraestructura.Adaptador;

public class SolicitudTrasladoRepositorioEfCore(NutriNorDbContext ctx) : ISolicitudTrasladoRepositorio
{
    public async Task<SolicitudTraslado> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<SolicitudTraslado>()
                 .Include(s => s.Detalles)
                 .FirstOrDefaultAsync(s => s.Id == id, ct)
        ?? throw new SolicitudTrasladoNoEncontradaException(id);

    public async Task<RespuestaPaginada<SolicitudTraslado>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<SolicitudTraslado>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(s =>
                s.Observacion != null &&
                EF.Functions.ILike(s.Observacion, $"%{filtro.Busqueda}%"));

        query = (filtro.OrdenarPor?.ToLower(), filtro.Descendente) switch
        {
            ("fecha",    false) => query.OrderBy(s => s.FechaSolicitud),
            ("fecha",    true)  => query.OrderByDescending(s => s.FechaSolicitud),
            ("registro", false) => query.OrderBy(s => s.FechaRegistro),
            ("registro", true)  => query.OrderByDescending(s => s.FechaRegistro),
            _                   => query.OrderByDescending(s => s.FechaRegistro)
        };

        var total = await query.CountAsync(ct);
        var items = await query.Skip(filtro.Saltar).Take(filtro.TamanoPagina).ToListAsync(ct);

        return RespuestaPaginada<SolicitudTraslado>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<SolicitudTraslado>> ListarPorAlmacenAsync(int idAlmacen, CancellationToken ct = default) =>
        await ctx.Set<SolicitudTraslado>()
                 .AsNoTracking()
                 .Where(s => s.IdAlmacenOrigen == idAlmacen || s.IdAlmacenDestino == idAlmacen)
                 .OrderByDescending(s => s.FechaRegistro)
                 .ToListAsync(ct);

    public async Task<List<SolicitudTraslado>> ListarPorEstadoAsync(string estado, CancellationToken ct = default) =>
        await ctx.Set<SolicitudTraslado>()
                 .AsNoTracking()
                 .Where(s => s.Estado == estado)
                 .OrderByDescending(s => s.FechaRegistro)
                 .ToListAsync(ct);

    public async Task AgregarAsync(SolicitudTraslado solicitud, CancellationToken ct = default)
    {
        await ctx.Set<SolicitudTraslado>().AddAsync(solicitud, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(SolicitudTraslado solicitud, CancellationToken ct = default)
    {
        ctx.Set<SolicitudTraslado>().Update(solicitud);
        await ctx.SaveChangesAsync(ct);
    }
}
