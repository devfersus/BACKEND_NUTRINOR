namespace NutriNor.Compartido.Comun;

/// <summary>Quién está haciendo la operación actual; lo usan los triggers de la tabla "auditoria".</summary>
public interface IContextoAuditoria
{
    /// <summary>True cuando la petición puede modificar datos (las consultas no se registran).</summary>
    bool    Activo    { get; }
    int?    IdUsuario { get; }

    /// <summary>Identificador que agrupa todo lo que cambia una misma acción del usuario.</summary>
    string? Peticion  { get; }
}
