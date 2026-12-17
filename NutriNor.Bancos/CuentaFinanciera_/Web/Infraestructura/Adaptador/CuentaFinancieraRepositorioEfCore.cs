using Microsoft.EntityFrameworkCore;
using NutriNor.Bancos.CuentaFinanciera_.Web.Dominio.Entidad;
using NutriNor.Bancos.CuentaFinanciera_.Web.Dominio.Excepciones;
using NutriNor.Bancos.CuentaFinanciera_.Web.Dominio.Interface;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;

namespace NutriNor.Bancos.CuentaFinanciera_.Web.Infraestructura.Adaptador;

public class CuentaFinancieraRepositorioEfCore(NutriNorDbContext ctx) : ICuentaFinancieraRepositorio
{
    public async Task<CuentaFinanciera> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<CuentaFinanciera>()
                 .Include(c => c.BilleteraDigitalNav)
                 .FirstOrDefaultAsync(c => c.Id == id, ct)
        ?? throw new CuentaFinancieraNoEncontradaException(id);

    public async Task<RespuestaPaginada<CuentaFinanciera>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<CuentaFinanciera>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(c =>
                EF.Functions.ILike(c.Nombre, $"%{filtro.Busqueda}%") ||
                (c.NumeroCuenta != null && EF.Functions.ILike(c.NumeroCuenta, $"%{filtro.Busqueda}%")));

        query = (filtro.OrdenarPor?.ToLower(), filtro.Descendente) switch
        {
            ("nombre",  false) => query.OrderBy(c => c.Nombre),
            ("nombre",  true)  => query.OrderByDescending(c => c.Nombre),
            ("saldo",   false) => query.OrderBy(c => c.SaldoActual),
            ("saldo",   true)  => query.OrderByDescending(c => c.SaldoActual),
            _                  => query.OrderBy(c => c.Nombre)
        };

        var total = await query.CountAsync(ct);
        var items = await query.Skip(filtro.Saltar).Take(filtro.TamanoPagina).ToListAsync(ct);

        return RespuestaPaginada<CuentaFinanciera>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<CuentaFinanciera>> ListarActivasAsync(CancellationToken ct = default) =>
        await ctx.Set<CuentaFinanciera>()
                 .AsNoTracking()
                 .Where(c => c.Activo)
                 .OrderBy(c => c.Nombre)
                 .ToListAsync(ct);

    public async Task AgregarAsync(CuentaFinanciera cuenta, CancellationToken ct = default)
    {
        await ctx.Set<CuentaFinanciera>().AddAsync(cuenta, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(CuentaFinanciera cuenta, CancellationToken ct = default)
    {
        ctx.Set<CuentaFinanciera>().Update(cuenta);
        await ctx.SaveChangesAsync(ct);
    }

    // ── BilleteraDigital ─────────────────────────────────────────────────
    public async Task<BilleteraDigital?> ObtenerBilleteraPorCuentaAsync(int idCuenta, CancellationToken ct = default) =>
        await ctx.Set<BilleteraDigital>()
                 .FirstOrDefaultAsync(b => b.IdCuenta == idCuenta, ct);

    public async Task AgregarBilleteraAsync(BilleteraDigital billetera, CancellationToken ct = default)
    {
        await ctx.Set<BilleteraDigital>().AddAsync(billetera, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarBilleteraAsync(BilleteraDigital billetera, CancellationToken ct = default)
    {
        ctx.Set<BilleteraDigital>().Update(billetera);
        await ctx.SaveChangesAsync(ct);
    }
}
