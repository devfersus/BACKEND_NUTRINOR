using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Produccion.FormulaBalanceado_.Web.Dominio.Entidad;
using NutriNor.Produccion.FormulaBalanceado_.Web.Dominio.Excepciones;
using NutriNor.Produccion.FormulaBalanceado_.Web.Dominio.Interface;

namespace NutriNor.Produccion.FormulaBalanceado_.Web.Infraestructura.Adaptador;

public class FormulaBalanceadoRepositorioEfCore(NutriNorDbContext ctx) : IFormulaBalanceadoRepositorio
{
    public async Task<RespuestaPaginada<FormulaBalanceado>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        IQueryable<FormulaBalanceado> query = ctx.Set<FormulaBalanceado>()
                       .AsNoTracking()
                       .Include(f => f.Insumos);

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(f => EF.Functions.ILike(f.Nombre, $"%{filtro.Busqueda.Trim()}%") ||
                                     (f.Descripcion != null && EF.Functions.ILike(f.Descripcion, $"%{filtro.Busqueda.Trim()}%")));

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(f => f.Nombre)
            .Skip(filtro.Saltar)
            .Take(filtro.TamanoPagina)
            .ToListAsync(ct);

        return RespuestaPaginada<FormulaBalanceado>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<FormulaBalanceado>> ListarActivasAsync(CancellationToken ct = default) =>
        await ctx.Set<FormulaBalanceado>()
                 .AsNoTracking()
                 .Include(f => f.Insumos)
                 .Where(f => f.Activo)
                 .OrderBy(f => f.Nombre)
                 .ToListAsync(ct);

    public async Task<FormulaBalanceado> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<FormulaBalanceado>()
                 .Include(f => f.Insumos)
                 .FirstOrDefaultAsync(f => f.Id == id, ct)
        ?? throw new FormulaBalanceadoNoEncontradaException(id);

    public async Task AgregarAsync(FormulaBalanceado formula, CancellationToken ct = default)
    {
        await ctx.Set<FormulaBalanceado>().AddAsync(formula, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(FormulaBalanceado formula, CancellationToken ct = default)
    {
        ctx.Set<FormulaBalanceado>().Update(formula);
        await ctx.SaveChangesAsync(ct);
    }
}
