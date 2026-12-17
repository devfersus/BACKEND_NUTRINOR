using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Entidad;
using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Excepciones;
using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Interface;

namespace NutriNor.Produccion.LoteProduccion_.Web.Infraestructura.Adaptador;

public class LoteProduccionRepositorioEfCore(NutriNorDbContext ctx) : ILoteProduccionRepositorio
{
    // ── Lote ────────────────────────────────────────────────────────────

    public async Task<LoteProduccion> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<LoteProduccion>()
                 .Include(l => l.Pasos)
                     .ThenInclude(p => p.MateriasPrimas)
                 .Include(l => l.Pasos)
                     .ThenInclude(p => p.Insumos)
                 .Include(l => l.Pasos)
                     .ThenInclude(p => p.ProductosProcesados)
                 .FirstOrDefaultAsync(l => l.IdLoteProduccion == id, ct)
        ?? throw new LoteProduccionNoEncontradoException(id);

    public async Task<RespuestaPaginada<LoteProduccion>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<LoteProduccion>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
        {
            var patron = $"%{filtro.Busqueda.Trim()}%";
            var productos = ctx.Database.SqlQuery<int>(
                $"SELECT id_producto AS \"Value\" FROM producto WHERE descripcion ILIKE {patron}");
            query = query.Where(l =>
                EF.Functions.ILike(l.NumeroLote, patron) ||
                EF.Functions.ILike(l.Estado, patron) ||
                productos.Contains(l.IdProducto));
        }

        if (!string.IsNullOrWhiteSpace(filtro.Estado))
            query = query.Where(l => l.Estado == filtro.Estado.ToUpper());

        query = (filtro.OrdenarPor?.ToLower(), filtro.Descendente) switch
        {
            ("numero",    false) => query.OrderBy(l => l.NumeroLote),
            ("numero",    true)  => query.OrderByDescending(l => l.NumeroLote),
            ("fecha",     false) => query.OrderBy(l => l.FechaInicio),
            ("fecha",     true)  => query.OrderByDescending(l => l.FechaInicio),
            ("estado",    false) => query.OrderBy(l => l.Estado),
            ("estado",    true)  => query.OrderByDescending(l => l.Estado),
            ("registro",  false) => query.OrderBy(l => l.FechaRegistro),
            ("registro",  true)  => query.OrderByDescending(l => l.FechaRegistro),
            _                    => query.OrderByDescending(l => l.FechaRegistro)
        };

        var total = await query.CountAsync(ct);
        var items = await query.Skip(filtro.Saltar).Take(filtro.TamanoPagina).ToListAsync(ct);

        return RespuestaPaginada<LoteProduccion>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<LoteProduccion>> ListarPorEstadoAsync(string estado, CancellationToken ct = default) =>
        await ctx.Set<LoteProduccion>()
                 .AsNoTracking()
                 .Where(l => l.Estado == estado.ToUpperInvariant())
                 .OrderByDescending(l => l.FechaRegistro)
                 .ToListAsync(ct);

    public async Task<bool> ExisteNumeroLoteAsync(string numeroLote, int? excluirId, CancellationToken ct = default) =>
        await ctx.Set<LoteProduccion>()
                 .AsNoTracking()
                 .AnyAsync(l => l.NumeroLote == numeroLote.Trim().ToUpperInvariant()
                             && l.IdLoteProduccion != excluirId, ct);

    public async Task AgregarAsync(LoteProduccion lote, CancellationToken ct = default)
    {
        await ctx.Set<LoteProduccion>().AddAsync(lote, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(LoteProduccion lote, CancellationToken ct = default)
    {
        ctx.Set<LoteProduccion>().Update(lote);
        await ctx.SaveChangesAsync(ct);
    }

    // ── Pasos ────────────────────────────────────────────────────────────

    public async Task<PasoProduccion> ObtenerPasoPorIdAsync(int idPaso, CancellationToken ct = default) =>
        await ctx.Set<PasoProduccion>()
                 .Include(p => p.MateriasPrimas)
                 .Include(p => p.Insumos)
                 .Include(p => p.ProductosProcesados)
                 .FirstOrDefaultAsync(p => p.IdPasoProduccion == idPaso, ct)
        ?? throw new LoteProduccionExcepcionDominio($"No se encontró el paso de producción con id {idPaso}.");

    public async Task AgregarPasoAsync(PasoProduccion paso, CancellationToken ct = default)
    {
        await ctx.Set<PasoProduccion>().AddAsync(paso, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarPasoAsync(PasoProduccion paso, CancellationToken ct = default)
    {
        ctx.Set<PasoProduccion>().Update(paso);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task EliminarPasoAsync(PasoProduccion paso, CancellationToken ct = default)
    {
        ctx.Set<PasoProduccion>().Remove(paso);
        await ctx.SaveChangesAsync(ct);
    }
}
