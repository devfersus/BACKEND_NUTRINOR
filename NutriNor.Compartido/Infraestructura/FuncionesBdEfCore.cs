using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Comun;

namespace NutriNor.Compartido.Infraestructura;

public class FuncionesBdEfCore(NutriNorDbContext db) : IFuncionesBd
{
    public async Task EjecutarAsync(FormattableString sql, CancellationToken ct = default)
        => await db.Database.ExecuteSqlInterpolatedAsync(sql, ct);

    public async Task<T> EscalarAsync<T>(FormattableString sql, CancellationToken ct = default)
    {
        var filas = await db.Database.SqlQuery<T>(sql).ToListAsync(ct);
        return filas.Single();
    }

    public Task<List<T>> ListaAsync<T>(FormattableString sql, CancellationToken ct = default)
        => db.Database.SqlQuery<T>(sql).ToListAsync(ct);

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
