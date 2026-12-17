using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Contactos.Cliente_.Web.Dominio.Entidad;
using NutriNor.Contactos.Cliente_.Web.Dominio.Excepciones;
using NutriNor.Contactos.Cliente_.Web.Dominio.Interface;

namespace NutriNor.Contactos.Cliente_.Web.Infraestructura.Adaptador;

public class ClienteRepositorioEfCore(NutriNorDbContext ctx) : IClienteRepositorio
{
    public async Task<Cliente> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Cliente>()
                 .Include(c => c.Correos)
                 .Include(c => c.Direcciones)
                 .FirstOrDefaultAsync(c => c.Id == id, ct)
        ?? throw new ClienteNoEncontradoException(id);

    public async Task<RespuestaPaginada<Cliente>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<Cliente>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(c =>
                EF.Functions.ILike(c.NombreCompleto, $"%{filtro.Busqueda}%") ||
                (c.NumeroDocumento != null && EF.Functions.ILike(c.NumeroDocumento, $"%{filtro.Busqueda}%")));

        query = (filtro.OrdenarPor?.ToLower(), filtro.Descendente) switch
        {
            ("nombre",   false) => query.OrderBy(c => c.NombreCompleto),
            ("nombre",   true)  => query.OrderByDescending(c => c.NombreCompleto),
            ("registro", false) => query.OrderBy(c => c.FechaRegistro),
            ("registro", true)  => query.OrderByDescending(c => c.FechaRegistro),
            _                   => query.OrderBy(c => c.NombreCompleto)
        };

        var total = await query.CountAsync(ct);
        var items = await query.Skip(filtro.Saltar).Take(filtro.TamanoPagina).ToListAsync(ct);

        return RespuestaPaginada<Cliente>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<Cliente>> ListarActivosAsync(CancellationToken ct = default) =>
        await ctx.Set<Cliente>()
                 .AsNoTracking()
                 .Where(c => c.Activo)
                 .OrderBy(c => c.NombreCompleto)
                 .ToListAsync(ct);

    public async Task AgregarAsync(Cliente cliente, CancellationToken ct = default)
    {
        await ctx.Set<Cliente>().AddAsync(cliente, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(Cliente cliente, CancellationToken ct = default)
    {
        ctx.Set<Cliente>().Update(cliente);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task<bool> ExisteDocumentoAsync(string numeroDoc, int? excluirId, CancellationToken ct = default) =>
        await ctx.Set<Cliente>()
                 .AsNoTracking()
                 .AnyAsync(c => c.NumeroDocumento == numeroDoc && c.Id != excluirId, ct);
}
