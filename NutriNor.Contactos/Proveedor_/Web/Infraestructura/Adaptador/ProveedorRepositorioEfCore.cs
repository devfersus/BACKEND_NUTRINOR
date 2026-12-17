using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Contactos.Proveedor_.Web.Dominio.Entidad;
using NutriNor.Contactos.Proveedor_.Web.Dominio.Excepciones;
using NutriNor.Contactos.Proveedor_.Web.Dominio.Interface;

namespace NutriNor.Contactos.Proveedor_.Web.Infraestructura.Adaptador;

public class ProveedorRepositorioEfCore(NutriNorDbContext ctx) : IProveedorRepositorio
{
    public async Task<Proveedor> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Proveedor>()
                 .FirstOrDefaultAsync(p => p.Id == id, ct)
        ?? throw new ProveedorNoEncontradoException(id);

    public async Task<RespuestaPaginada<Proveedor>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<Proveedor>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(p =>
                EF.Functions.ILike(p.RazonSocial, $"%{filtro.Busqueda}%") ||
                (p.NumeroDocumento != null && EF.Functions.ILike(p.NumeroDocumento, $"%{filtro.Busqueda}%")));

        query = (filtro.OrdenarPor?.ToLower(), filtro.Descendente) switch
        {
            ("razon",    false) => query.OrderBy(p => p.RazonSocial),
            ("razon",    true)  => query.OrderByDescending(p => p.RazonSocial),
            ("registro", false) => query.OrderBy(p => p.FechaRegistro),
            ("registro", true)  => query.OrderByDescending(p => p.FechaRegistro),
            _                   => query.OrderBy(p => p.RazonSocial)
        };

        var total = await query.CountAsync(ct);
        var items = await query.Skip(filtro.Saltar).Take(filtro.TamanoPagina).ToListAsync(ct);

        return RespuestaPaginada<Proveedor>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<Proveedor>> ListarActivosAsync(CancellationToken ct = default) =>
        await ctx.Set<Proveedor>()
                 .AsNoTracking()
                 .Where(p => p.Activo)
                 .OrderBy(p => p.RazonSocial)
                 .ToListAsync(ct);

    public async Task AgregarAsync(Proveedor proveedor, CancellationToken ct = default)
    {
        await ctx.Set<Proveedor>().AddAsync(proveedor, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(Proveedor proveedor, CancellationToken ct = default)
    {
        ctx.Set<Proveedor>().Update(proveedor);
        await ctx.SaveChangesAsync(ct);
    }
}
