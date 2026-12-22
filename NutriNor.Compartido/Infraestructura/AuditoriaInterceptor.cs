using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NutriNor.Compartido.Comun;

namespace NutriNor.Compartido.Infraestructura;

/// <summary>
/// Al iniciar cada transacción informa a PostgreSQL el usuario y la petición (fn_auditar los lee).
/// Se fijan solo para la transacción, así no pasan a otro usuario al reutilizar la conexión.
/// </summary>
public class AuditoriaInterceptor(IContextoAuditoria contexto) : DbTransactionInterceptor
{
    public override DbTransaction TransactionStarted(
        DbConnection connection, TransactionEndEventData eventData, DbTransaction result)
    {
        if (contexto.Activo)
        {
            using var cmd = CrearComando(connection, result);
            cmd.ExecuteNonQuery();
        }
        return result;
    }

    public override async ValueTask<DbTransaction> TransactionStartedAsync(
        DbConnection connection, TransactionEndEventData eventData, DbTransaction result, CancellationToken ct = default)
    {
        if (contexto.Activo)
        {
            await using var cmd = CrearComando(connection, result);
            await cmd.ExecuteNonQueryAsync(ct);
        }
        return result;
    }

    private DbCommand CrearComando(DbConnection conexion, DbTransaction tx)
    {
        var cmd = conexion.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "SELECT set_config('nutrinor.id_usuario', @usuario, TRUE), set_config('nutrinor.peticion', @peticion, TRUE)";
        Agregar(cmd, "usuario",  contexto.IdUsuario?.ToString() ?? "");
        Agregar(cmd, "peticion", contexto.Peticion ?? "");
        return cmd;
    }

    private static void Agregar(DbCommand cmd, string nombre, string valor)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = nombre;
        p.Value = valor;
        cmd.Parameters.Add(p);
    }
}
