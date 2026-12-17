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
                 .AsNoTracking()
                 .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario, ct)
        ?? throw new CredencialesInvalidasException();

    public async Task<Usuario> ObtenerPorIdAsync(int idUsuario, CancellationToken ct = default) =>
        await ctx.Set<Usuario>()
                 .AsNoTracking()
                 .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario, ct)
        ?? throw new UsuarioNoEncontradoException(idUsuario);
}
