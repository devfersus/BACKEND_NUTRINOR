using Microsoft.EntityFrameworkCore;
using NutriNor.Api.Login_.Web.Dominio.Entidad;
using NutriNor.Api.Login_.Web.Dominio.Excepciones;
using NutriNor.Api.Login_.Web.Dominio.Interface;
using NutriNor.Compartido.Infraestructura;

namespace NutriNor.Api.Login_.Web.Infraestructura.Adaptador;

public class UsuarioRepositorioEfCore(NutriNorDbContext ctx) : IUsuarioRepositorio
{
    public async Task<Usuario> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default) =>
        await ctx.Set<Usuario>()
                 .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario, ct)
        ?? throw new CredencialesInvalidasException();

    public async Task<Usuario> ObtenerPorIdAsync(int idUsuario, CancellationToken ct = default) =>
        await ctx.Set<Usuario>()
                 .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario, ct)
        ?? throw new UsuarioNoEncontradoException(idUsuario);

    public Task<List<Usuario>> ListarAsync(CancellationToken ct = default) =>
        ctx.Set<Usuario>().AsNoTracking().OrderBy(u => u.Nombre).ToListAsync(ct);

    public async Task GuardarAsync(Usuario usuario, CancellationToken ct = default)
    {
        if (usuario.IdUsuario == 0) ctx.Add(usuario);
        await ctx.SaveChangesAsync(ct);
    }
}
