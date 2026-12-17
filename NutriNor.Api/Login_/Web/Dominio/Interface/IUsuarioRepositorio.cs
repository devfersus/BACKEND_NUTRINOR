using NutriNor.Api.Login_.Web.Dominio.Entidad;

namespace NutriNor.Api.Login_.Web.Dominio.Interface;

public interface IUsuarioRepositorio
{
    Task<Usuario> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default);
    Task<Usuario> ObtenerPorIdAsync(int idUsuario,                    CancellationToken ct = default);
}
