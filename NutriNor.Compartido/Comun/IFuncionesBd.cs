namespace NutriNor.Compartido.Comun;

/// <summary>
/// Ejecuta funciones de negocio de PostgreSQL (fn_venta_emitir, fn_caja_abrir, …).
/// Las funciones de BD concentran reglas de stock, caja y pagos; el backend solo las invoca.
/// Los parámetros de la cadena interpolada se envían como parámetros SQL (sin inyección).
/// </summary>
public interface IFuncionesBd
{
    /// <summary>Ejecuta una sentencia (por ejemplo <c>SELECT fn_x({id})</c>) sin leer resultado.</summary>
    Task EjecutarAsync(FormattableString sql, CancellationToken ct = default);

    /// <summary>Ejecuta una consulta que devuelve un único valor en una columna llamada "Value".</summary>
    Task<T> EscalarAsync<T>(FormattableString sql, CancellationToken ct = default);

    /// <summary>Ejecuta una consulta que devuelve una columna "Value" con varias filas.</summary>
    Task<List<T>> ListaAsync<T>(FormattableString sql, CancellationToken ct = default);

    /// <summary>Ejecuta <paramref name="accion"/> dentro de una transacción de BD (si no hay una abierta).</summary>
    Task EnTransaccionAsync(Func<Task> accion, CancellationToken ct = default);
}
