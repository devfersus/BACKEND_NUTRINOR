using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Contactos.Catalogos_.Web.Dominio.Entidad;
using NutriNor.Contactos.Catalogos_.Web.Dominio.Interface;

namespace NutriNor.Contactos.Catalogos_.Web.Infraestructura.Adaptador;

public class CatalogoRepositorioEfCore(NutriNorDbContext ctx) : ICatalogoRepositorio
{
    // ── TipoDocumento ────────────────────────────────────────────────────
    public async Task<List<TipoDocumento>> ListarTiposDocumentoAsync(bool soloActivos = true, CancellationToken ct = default)
    {
        var query = ctx.Set<TipoDocumento>().AsNoTracking();
        if (soloActivos) query = query.Where(t => t.Activo);
        return await query.OrderBy(t => t.Id).ToListAsync(ct);
    }

    // ── Ubigeo ───────────────────────────────────────────────────────────
    public async Task<List<Ubigeo>> BuscarUbigeoAsync(string termino, CancellationToken ct = default) =>
        await ctx.Set<Ubigeo>()
                 .AsNoTracking()
                 .Where(u => EF.Functions.ILike(u.Departamento, $"%{termino}%") ||
                             EF.Functions.ILike(u.Provincia,    $"%{termino}%") ||
                             EF.Functions.ILike(u.Distrito,     $"%{termino}%"))
                 .OrderBy(u => u.Departamento).ThenBy(u => u.Provincia).ThenBy(u => u.Distrito)
                 .Take(50)
                 .ToListAsync(ct);

    // ── CategoriaCliente ─────────────────────────────────────────────────
    public async Task<List<CategoriaCliente>> ListarCategoriasClienteAsync(CancellationToken ct = default) =>
        await ctx.Set<CategoriaCliente>().AsNoTracking()
                 .OrderBy(c => c.Nombre).ToListAsync(ct);

    public async Task<CategoriaCliente> ObtenerCategoriaClienteAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<CategoriaCliente>().FirstOrDefaultAsync(c => c.Id == id, ct)
        ?? throw new KeyNotFoundException($"Categoría de cliente {id} no encontrada.");

    public async Task AgregarCategoriaClienteAsync(CategoriaCliente cat, CancellationToken ct = default)
    {
        await ctx.Set<CategoriaCliente>().AddAsync(cat, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarCategoriaClienteAsync(CategoriaCliente cat, CancellationToken ct = default)
    {
        ctx.Set<CategoriaCliente>().Update(cat);
        await ctx.SaveChangesAsync(ct);
    }

    // ── CategoriaProveedor ───────────────────────────────────────────────
    public async Task<List<CategoriaProveedor>> ListarCategoriasProveedorAsync(CancellationToken ct = default) =>
        await ctx.Set<CategoriaProveedor>().AsNoTracking()
                 .OrderBy(c => c.Nombre).ToListAsync(ct);

    public async Task<CategoriaProveedor> ObtenerCategoriaProveedorAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<CategoriaProveedor>().FirstOrDefaultAsync(c => c.Id == id, ct)
        ?? throw new KeyNotFoundException($"Categoría de proveedor {id} no encontrada.");

    public async Task AgregarCategoriaProveedorAsync(CategoriaProveedor cat, CancellationToken ct = default)
    {
        await ctx.Set<CategoriaProveedor>().AddAsync(cat, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarCategoriaProveedorAsync(CategoriaProveedor cat, CancellationToken ct = default)
    {
        ctx.Set<CategoriaProveedor>().Update(cat);
        await ctx.SaveChangesAsync(ct);
    }

    // ── Rol ──────────────────────────────────────────────────────────────
    public async Task<List<Rol>> ListarRolesAsync(CancellationToken ct = default) =>
        await ctx.Set<Rol>().AsNoTracking()
                 .OrderBy(r => r.Nombre).ToListAsync(ct);

    public async Task<Rol> ObtenerRolAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Rol>().FirstOrDefaultAsync(r => r.Id == id, ct)
        ?? throw new KeyNotFoundException($"Rol {id} no encontrado.");

    public async Task AgregarRolAsync(Rol rol, CancellationToken ct = default)
    {
        await ctx.Set<Rol>().AddAsync(rol, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarRolAsync(Rol rol, CancellationToken ct = default)
    {
        ctx.Set<Rol>().Update(rol);
        await ctx.SaveChangesAsync(ct);
    }
}
