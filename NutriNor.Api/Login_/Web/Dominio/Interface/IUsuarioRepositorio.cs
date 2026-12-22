using NutriNor.Api.Login_.Web.Dominio.Entidad;

namespace NutriNor.Api.Login_.Web.Dominio.Interface;

public interface IUsuarioRepositorio
{
    Task<Usuario> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default);
    Task<Usuario> ObtenerPorIdAsync(int idUsuario,                    CancellationToken ct = default);
    Task<List<Usuario>> ListarAsync(CancellationToken ct = default);

    /// <summary>Guarda un usuario nuevo o los cambios de uno leído con este repositorio.</summary>
    Task GuardarAsync(Usuario usuario, CancellationToken ct = default);
}
