using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Comun;

namespace NutriNor.Compartido.Infraestructura;

public class FuncionesBdEfCore(NutriNorDbContext db, IContextoAuditoria auditoria) : IFuncionesBd
{
    public async Task EjecutarAsync(FormattableString sql, CancellationToken ct = default)
        => await ConUsuarioAsync(() => db.Database.ExecuteSqlInterpolatedAsync(sql, ct), ct);

    public async Task<T> EscalarAsync<T>(FormattableString sql, CancellationToken ct = default)
    {
        var filas = await ListaAsync<T>(sql, ct);
        return filas.Single();
    }

    public Task<List<T>> ListaAsync<T>(FormattableString sql, CancellationToken ct = default)
        => ConUsuarioAsync(() => db.Database.SqlQuery<T>(sql).ToListAsync(ct), ct);

    /// <summary>
    /// Las funciones de BD modifican datos aunque se llamen con SELECT: si la petición puede escribir,
    /// van en una transacción para que quede registrado el usuario (AuditoriaInterceptor).
    /// </summary>
    private async Task<T> ConUsuarioAsync<T>(Func<Task<T>> accion, CancellationToken ct)
    {
        if (!auditoria.Activo || db.Database.CurrentTransaction is not null) return await accion();

        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var resultado = await accion();
        await tx.CommitAsync(ct);
        return resultado;
    }

    public async Task EnTransaccionAsync(Func<Task> accion, CancellationToken ct = default)
    {
        if (db.Database.CurrentTransaction is not null)
        {
            await accion();
            return;
        }
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await accion();
        await tx.CommitAsync(ct);
    }
}
