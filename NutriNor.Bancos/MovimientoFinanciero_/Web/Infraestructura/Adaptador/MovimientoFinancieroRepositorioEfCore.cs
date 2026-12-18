using Microsoft.EntityFrameworkCore;
using NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Entidad;
using NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Excepciones;
using NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Interface;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;

namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Infraestructura.Adaptador;

public class MovimientoFinancieroRepositorioEfCore(NutriNorDbContext ctx) : IMovimientoFinancieroRepositorio
{
    // ── MovimientoFinanciero ─────────────────────────────────────────────
    public async Task<MovimientoFinanciero> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<MovimientoFinanciero>()
                 .FirstOrDefaultAsync(m => m.Id == id, ct)
        ?? throw new MovimientoFinancieroNoEncontradoException(id);

    public async Task<RespuestaPaginada<MovimientoFinanciero>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        // Estado: ELIMINADO = solo eliminados, TODOS = todos, otro/vacío = vigentes
        var query = ctx.Set<MovimientoFinanciero>().AsNoTracking();
        query = filtro.Estado?.ToUpperInvariant() switch
        {
            "ELIMINADO" or "ELIMINADOS" => query.Where(m => m.Eliminado),
            "TODOS"                     => query,
            _                           => query.Where(m => !m.Eliminado),
        };

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(m =>
                (m.Glosa != null && EF.Functions.ILike(m.Glosa, $"%{filtro.Busqueda}%")) ||
                (m.NumeroRecibo != null && EF.Functions.ILike(m.NumeroRecibo, $"%{filtro.Busqueda}%")));

        query = (filtro.OrdenarPor?.ToLower(), filtro.Descendente) switch
        {
            ("fecha",  false) => query.OrderBy(m => m.Fecha),
            ("fecha",  true)  => query.OrderByDescending(m => m.Fecha),
            ("monto",  false) => query.OrderBy(m => m.Monto),
            ("monto",  true)  => query.OrderByDescending(m => m.Monto),
            _                 => query.OrderByDescending(m => m.Fecha).ThenByDescending(m => m.Id) // el Id evita repetir u omitir filas entre páginas
        };

        var total = await query.CountAsync(ct);
        var items = await query.Skip(filtro.Saltar).Take(filtro.TamanoPagina).ToListAsync(ct);

        return RespuestaPaginada<MovimientoFinanciero>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<MovimientoFinanciero>> ListarPorCuentaAsync(int idCuenta, CancellationToken ct = default) =>
        await ctx.Set<MovimientoFinanciero>()
                 .AsNoTracking()
                 .Where(m => m.IdCuenta == idCuenta && !m.Eliminado)
                 .OrderByDescending(m => m.Fecha)
                 .ToListAsync(ct);

    public async Task AgregarAsync(MovimientoFinanciero movimiento, CancellationToken ct = default)
    {
        await ctx.Set<MovimientoFinanciero>().AddAsync(movimiento, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(MovimientoFinanciero movimiento, CancellationToken ct = default)
    {
        ctx.Set<MovimientoFinanciero>().Update(movimiento);
        await ctx.SaveChangesAsync(ct);
    }

    // ── Transferencia ────────────────────────────────────────────────────
    public async Task<Transferencia> ObtenerTransferenciaPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Transferencia>()
                 .FirstOrDefaultAsync(t => t.Id == id, ct)
        ?? throw new TransferenciaNoEncontradaException(id);

    public async Task<RespuestaPaginada<Transferencia>> ListarTransferenciasAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<Transferencia>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(t =>
                t.Glosa != null && EF.Functions.ILike(t.Glosa, $"%{filtro.Busqueda}%"));

        query = (filtro.OrdenarPor?.ToLower(), filtro.Descendente) switch
        {
            ("fecha", false) => query.OrderBy(t => t.Fecha),
            ("fecha", true)  => query.OrderByDescending(t => t.Fecha),
            _                => query.OrderByDescending(t => t.Fecha)
        };

        var total = await query.CountAsync(ct);
        var items = await query.Skip(filtro.Saltar).Take(filtro.TamanoPagina).ToListAsync(ct);

        return RespuestaPaginada<Transferencia>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task AgregarTransferenciaAsync(Transferencia transferencia, CancellationToken ct = default)
    {
        await ctx.Set<Transferencia>().AddAsync(transferencia, ct);
        await ctx.SaveChangesAsync(ct);
    }

    // ── Conciliacion ─────────────────────────────────────────────────────
    public async Task<Conciliacion> ObtenerConciliacionPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Conciliacion>()
                 .FirstOrDefaultAsync(c => c.Id == id, ct)
        ?? throw new ConciliacionNoEncontradaException(id);

    public async Task<RespuestaPaginada<Conciliacion>> ListarConciliacionesAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<Conciliacion>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(c => c.Estado == filtro.Busqueda.ToUpper());

        query = (filtro.OrdenarPor?.ToLower(), filtro.Descendente) switch
        {
            ("fecha",  false) => query.OrderBy(c => c.FechaInicio),
            ("fecha",  true)  => query.OrderByDescending(c => c.FechaInicio),
            _                 => query.OrderByDescending(c => c.FechaInicio)
        };

        var total = await query.CountAsync(ct);
        var items = await query.Skip(filtro.Saltar).Take(filtro.TamanoPagina).ToListAsync(ct);

        return RespuestaPaginada<Conciliacion>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task AgregarConciliacionAsync(Conciliacion conciliacion, CancellationToken ct = default)
    {
        await ctx.Set<Conciliacion>().AddAsync(conciliacion, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarConciliacionAsync(Conciliacion conciliacion, CancellationToken ct = default)
    {
        ctx.Set<Conciliacion>().Update(conciliacion);
        await ctx.SaveChangesAsync(ct);
    }
}
