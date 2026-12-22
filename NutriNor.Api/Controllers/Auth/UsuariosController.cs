using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Api.Extensiones;
using NutriNor.Api.Login_.Web.Aplicacion.Ports;
using NutriNor.Api.Login_.Web.Dominio.Entidad;
using NutriNor.Api.Login_.Web.Dominio.Interface;

namespace NutriNor.Api.Controllers.Auth;

public record UsuarioDTO(int Id, string Nombre, string NombreUsuario, string Perfil, bool Activo, bool TieneClave, bool ClaveTemporal);
public record CrearUsuarioDTO(string Nombre, string NombreUsuario, string Perfil, string Clave);
public record ActualizarUsuarioDTO(string Nombre, string Perfil, bool Activo);
public record AsignarClaveDTO(string Clave);

/// <summary>Usuarios del sistema: sin [PermiteVendedor], solo para ADMINISTRADOR.</summary>
[ApiController]
[Authorize]
[Route("api/usuarios")]
public class UsuariosController(IUsuarioRepositorio repositorio, ITokenCache sesiones) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct)
        => Ok((await repositorio.ListarAsync(ct)).Select(u => new UsuarioDTO(
            u.IdUsuario, u.Nombre, u.NombreUsuario, u.Perfil, u.Activo, u.ClaveHash is not null, u.ClaveTemporal)));

    /// <summary>Crea un usuario con una contraseña temporal, que deberá cambiar al ingresar.</summary>
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearUsuarioDTO request, CancellationToken ct)
    {
        var usuario = Usuario.Crear(request.Nombre, request.NombreUsuario, request.Perfil, request.Clave);
        await repositorio.GuardarAsync(usuario, ct);
        return Ok(new { id = usuario.IdUsuario });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarUsuarioDTO request, CancellationToken ct)
    {
        // Así siempre queda al menos un administrador activo
        if (id == User.IdUsuario() && (!request.Activo || request.Perfil != Perfiles.Administrador))
            throw new ArgumentException("No puedes desactivar tu propio usuario ni quitarte el perfil de administrador.");

        var usuario = await repositorio.ObtenerPorIdAsync(id, ct);
        var cambiaAcceso = usuario.Activo != request.Activo || usuario.Perfil != request.Perfil;
        usuario.Actualizar(request.Nombre, request.Perfil, request.Activo);
        await repositorio.GuardarAsync(usuario, ct);
        if (cambiaAcceso) await sesiones.EliminarSesionAsync(id, ct);
        return NoContent();
    }

    /// <summary>Pone una contraseña temporal (usuario nuevo o que la olvidó) y cierra su sesión.</summary>
    [HttpPost("{id:int}/clave")]
    public async Task<IActionResult> AsignarClave(int id, [FromBody] AsignarClaveDTO request, CancellationToken ct)
    {
        if (id == User.IdUsuario())
            throw new ArgumentException("Para tu propio usuario usa la opción Cambiar contraseña.");

        var usuario = await repositorio.ObtenerPorIdAsync(id, ct);
        usuario.AsignarClave(request.Clave, temporal: true);
        await repositorio.GuardarAsync(usuario, ct);
        await sesiones.EliminarSesionAsync(id, ct);
        return NoContent();
    }
}
