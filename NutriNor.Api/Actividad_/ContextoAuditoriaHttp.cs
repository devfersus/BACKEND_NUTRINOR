using NutriNor.Api.Extensiones;
using NutriNor.Compartido.Comun;

namespace NutriNor.Api.Actividad_;

/// <summary>Toma el usuario y la petición de la solicitud HTTP en curso.</summary>
public class ContextoAuditoriaHttp(IHttpContextAccessor http) : IContextoAuditoria
{
    private static readonly object ClavePeticion = new();

    public bool Activo => http.HttpContext is { } ctx
        && !HttpMethods.IsGet(ctx.Request.Method) && !HttpMethods.IsHead(ctx.Request.Method);

    public int? IdUsuario => http.HttpContext?.User.IdUsuario();

    public string? Peticion
    {
        get
        {
            if (http.HttpContext is not { } ctx) return null;
            if (ctx.Items[ClavePeticion] is not string id)
                ctx.Items[ClavePeticion] = id = Guid.NewGuid().ToString("N");
            return id;
        }
    }
}

/// <summary>Anota ingresos, salidas e intentos fallidos (no son cambios de datos: no los ve el trigger).</summary>
public class RegistroAcceso(IFuncionesBd bd)
{
    public Task RegistrarAsync(int idUsuario, string accion, CancellationToken ct = default)
    {
        var peticion = Guid.NewGuid().ToString("N");
        return bd.EjecutarAsync($"""
            INSERT INTO auditoria (peticion, id_usuario, usuario, accion, tabla, nivel, id_registro, referencia)
            SELECT {peticion}, id_usuario, nombre, {accion}, 'acceso', 1, id_usuario, nombre_usuario
            FROM usuario WHERE id_usuario = {idUsuario}
            """, ct);
    }
}
