using Microsoft.EntityFrameworkCore;
using NutriNor.Caja.Caja_.Web.Dominio.Excepciones;
using NutriNor.Caja.Caja_.Web.Dominio.Interface;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;

namespace NutriNor.Caja.Caja_.Web.Infraestructura.Adaptador;

public class CajaRepositorioEfCore(NutriNorDbContext ctx) : ICajaRepositorio
{
    public async Task<Dominio.Entidad.Caja> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Dominio.Entidad.Caja>()
                 .Include(c => c.CambiosMonto)
                 .FirstOrDefaultAsync(c => c.IdCaja == id, ct)
        ?? throw new CajaNoEncontradaException(id);

    public async Task<Dominio.Entidad.Caja?> ObtenerCajaAbiertaAsync(int idUsuario, CancellationToken ct = default) =>
        await ctx.Set<Dominio.Entidad.Caja>()
                 .AsNoTracking()
                 .Include(c => c.CambiosMonto)
                 .FirstOrDefaultAsync(c => c.IdUsuario == idUsuario && c.Estado == "ABIERTA", ct);

    public async Task<RespuestaPaginada<Dominio.Entidad.Caja>> ListarAsync(FiltroPaginado filtro, int? soloDelUsuario, CancellationToken ct = default)
    {
        var query = ctx.Set<Dominio.Entidad.Caja>().AsNoTracking();

        if (soloDelUsuario is not null)
            query = query.Where(c => c.IdUsuario == soloDelUsuario);

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
        {
            if (int.TryParse(filtro.Busqueda, out var idBusqueda))
                query = query.Where(c => c.IdCaja == idBusqueda || c.IdUsuario == idBusqueda);
            else
                query = query.Where(c => EF.Functions.ILike(c.Estado, $"%{filtro.Busqueda}%"));
        }

        query = (filtro.OrdenarPor?.ToLower(), filtro.Descendente) switch
        {
            ("apertura",  false) => query.OrderBy(c => c.FechaApertura),
            ("apertura",  true)  => query.OrderByDescending(c => c.FechaApertura),
            ("cierre",    false) => query.OrderBy(c => c.FechaCierre),
            ("cierre",    true)  => query.OrderByDescending(c => c.FechaCierre),
            ("estado",    false) => query.OrderBy(c => c.Estado),
            ("estado",    true)  => query.OrderByDescending(c => c.Estado),
            _                    => query.OrderByDescending(c => c.FechaApertura)
        };

        var total = await query.CountAsync(ct);
        var items = await query.Skip(filtro.Saltar).Take(filtro.TamanoPagina).ToListAsync(ct);

        return RespuestaPaginada<Dominio.Entidad.Caja>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task RegistrarAsync(Dominio.Entidad.Caja caja, CancellationToken ct = default)
    {
        await ctx.Set<Dominio.Entidad.Caja>().AddAsync(caja, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(Dominio.Entidad.Caja caja, CancellationToken ct = default)
    {
        ctx.Set<Dominio.Entidad.Caja>().Update(caja);
        await ctx.SaveChangesAsync(ct);
    }
}
