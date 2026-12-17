using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Contactos.Empleado_.Web.Dominio.Entidad;
using NutriNor.Contactos.Empleado_.Web.Dominio.Excepciones;
using NutriNor.Contactos.Empleado_.Web.Dominio.Interface;

namespace NutriNor.Contactos.Empleado_.Web.Infraestructura.Adaptador;

public class EmpleadoRepositorioEfCore(NutriNorDbContext ctx) : IEmpleadoRepositorio
{
    public async Task<Empleado> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Empleado>()
                 .FirstOrDefaultAsync(e => e.Id == id, ct)
        ?? throw new EmpleadoNoEncontradoException(id);

    public async Task<RespuestaPaginada<Empleado>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<Empleado>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(e =>
                EF.Functions.ILike(e.NombreCompleto, $"%{filtro.Busqueda}%") ||
                (e.NumeroDocumento != null && EF.Functions.ILike(e.NumeroDocumento, $"%{filtro.Busqueda}%")));

        query = (filtro.OrdenarPor?.ToLower(), filtro.Descendente) switch
        {
            ("nombre",   false) => query.OrderBy(e => e.NombreCompleto),
            ("nombre",   true)  => query.OrderByDescending(e => e.NombreCompleto),
            ("registro", false) => query.OrderBy(e => e.FechaRegistro),
            ("registro", true)  => query.OrderByDescending(e => e.FechaRegistro),
            _                   => query.OrderBy(e => e.NombreCompleto)
        };

        var total = await query.CountAsync(ct);
        var items = await query.Skip(filtro.Saltar).Take(filtro.TamanoPagina).ToListAsync(ct);

        return RespuestaPaginada<Empleado>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<Empleado>> ListarActivosAsync(CancellationToken ct = default) =>
        await ctx.Set<Empleado>()
                 .AsNoTracking()
                 .Where(e => e.Activo)
                 .OrderBy(e => e.NombreCompleto)
                 .ToListAsync(ct);

    public async Task AgregarAsync(Empleado empleado, CancellationToken ct = default)
    {
        await ctx.Set<Empleado>().AddAsync(empleado, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(Empleado empleado, CancellationToken ct = default)
    {
        ctx.Set<Empleado>().Update(empleado);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task<bool> ExisteDocumentoAsync(string numeroDoc, int? excluirId, CancellationToken ct = default) =>
        await ctx.Set<Empleado>()
                 .AsNoTracking()
                 .AnyAsync(e => e.NumeroDocumento == numeroDoc && e.Id != excluirId, ct);
}
