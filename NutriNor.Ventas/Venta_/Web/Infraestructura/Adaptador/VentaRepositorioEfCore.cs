using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Ventas.Venta_.Web.Aplicacion.DTOs;
using NutriNor.Ventas.Venta_.Web.Dominio.Entidad;
using NutriNor.Ventas.Venta_.Web.Dominio.Excepciones;
using NutriNor.Ventas.Venta_.Web.Dominio.Interface;

namespace NutriNor.Ventas.Venta_.Web.Infraestructura.Adaptador;

public class VentaRepositorioEfCore(NutriNorDbContext ctx) : IVentaRepositorio
{
    public async Task<Venta> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<Venta>()
                 .Include(v => v.Detalles)
                 .Include(v => v.Cuotas)
                 .Include(v => v.Comprobantes)
                 .FirstOrDefaultAsync(v => v.Id == id, ct)
        ?? throw new VentaNoEncontradaException(id);

    public async Task<RespuestaPaginada<Venta>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var query = ctx.Set<Venta>().AsNoTracking();

        if (filtro is FiltroVentaDTO f)
        {
            if (f.FechaDesde.HasValue)   query = query.Where(v => v.FechaEmision >= f.FechaDesde.Value);
            if (f.FechaHasta.HasValue)   query = query.Where(v => v.FechaEmision <= f.FechaHasta.Value);
            if (f.IdCliente.HasValue)    query = query.Where(v => v.IdCliente == f.IdCliente.Value);
            if (f.IdTipoComprobante.HasValue) query = query.Where(v => v.IdTipoComprobante == f.IdTipoComprobante.Value);
            if (!string.IsNullOrWhiteSpace(f.Estado)) query = query.Where(v => v.Estado == f.Estado);
            if (f.EsCredito.HasValue)    query = query.Where(v => v.EsCredito == f.EsCredito.Value);
            if (f.IdAlmacen.HasValue)    query = query.Where(v => v.IdAlmacen == f.IdAlmacen.Value);
        }

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
            query = query.Where(v =>
                (v.NombreCliente != null && EF.Functions.ILike(v.NombreCliente, $"%{filtro.Busqueda}%")) ||
                (v.DocumentoCliente != null && EF.Functions.ILike(v.DocumentoCliente, $"%{filtro.Busqueda}%")) ||
                EF.Functions.ILike(v.NumeroComprobante, $"%{filtro.Busqueda}%"));

        query = (filtro.OrdenarPor?.ToLower(), filtro.Descendente) switch
        {
            ("fecha",  false) => query.OrderBy(v => v.FechaEmision),
            ("fecha",  true)  => query.OrderByDescending(v => v.FechaEmision),
            ("total",  false) => query.OrderBy(v => v.Total),
            ("total",  true)  => query.OrderByDescending(v => v.Total),
            _                 => query.OrderByDescending(v => v.FechaHora)
        };

        var total = await query.CountAsync(ct);
        var items = await query.Skip(filtro.Saltar).Take(filtro.TamanoPagina).ToListAsync(ct);
        return RespuestaPaginada<Venta>.Crear(items, total, filtro.Pagina, filtro.TamanoPagina);
    }

    public async Task<List<Venta>> ListarPorClienteAsync(int idCliente, CancellationToken ct = default) =>
        await ctx.Set<Venta>()
                 .AsNoTracking()
                 .Where(v => v.IdCliente == idCliente && v.Estado != "ELIMINADA")
                 .OrderByDescending(v => v.FechaHora)
                 .ToListAsync(ct);

    public async Task<List<Venta>> ListarPorFechaAsync(DateOnly desde, DateOnly hasta, CancellationToken ct = default) =>
        await ctx.Set<Venta>()
                 .AsNoTracking()
                 .Where(v => v.FechaEmision >= desde && v.FechaEmision <= hasta && v.Estado != "ELIMINADA")
                 .OrderByDescending(v => v.FechaEmision)
                 .ToListAsync(ct);

    public async Task AgregarAsync(Venta venta, CancellationToken ct = default)
    {
        await ctx.Set<Venta>().AddAsync(venta, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(Venta venta, CancellationToken ct = default)
    {
        ctx.Set<Venta>().Update(venta);
        await ctx.SaveChangesAsync(ct);
    }

    // ── Orden de Despacho ────────────────────────────────────────────────
    public async Task<OrdenDespacho> ObtenerOrdenDespachoAsync(int id, CancellationToken ct = default) =>
        await ctx.Set<OrdenDespacho>()
                 .Include(o => o.Detalles)
                 .FirstOrDefaultAsync(o => o.Id == id, ct)
        ?? throw new KeyNotFoundException($"Orden de despacho {id} no encontrada.");

    public async Task<List<OrdenDespacho>> ListarOrdenesDespachoAsync(int? idVenta, string? estado, CancellationToken ct = default)
    {
        IQueryable<OrdenDespacho> query = ctx.Set<OrdenDespacho>().AsNoTracking().Include(o => o.Detalles);
        if (idVenta.HasValue)                    query = query.Where(o => o.IdVenta == idVenta.Value);
        if (!string.IsNullOrWhiteSpace(estado))  query = query.Where(o => o.Estado == estado);
        return await query.OrderByDescending(o => o.FechaRegistro).ToListAsync(ct);
    }

    public async Task AgregarOrdenDespachoAsync(OrdenDespacho orden, CancellationToken ct = default)
    {
        await ctx.Set<OrdenDespacho>().AddAsync(orden, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarOrdenDespachoAsync(OrdenDespacho orden, CancellationToken ct = default)
    {
        ctx.Set<OrdenDespacho>().Update(orden);
        await ctx.SaveChangesAsync(ct);
    }

    // ── Pago Nota de Crédito ─────────────────────────────────────────────
    public async Task AgregarPagoNotaCreditoAsync(PagoNotaCredito pago, CancellationToken ct = default)
    {
        await ctx.Set<PagoNotaCredito>().AddAsync(pago, ct);
        await ctx.SaveChangesAsync(ct);
    }

    public async Task<List<PagoNotaCredito>> ListarPagosNotaCreditoPorVentaAsync(int idVenta, CancellationToken ct = default) =>
        await ctx.Set<PagoNotaCredito>()
                 .AsNoTracking()
                 .Where(p => p.IdVenta == idVenta)
                 .OrderBy(p => p.Fecha)
                 .ToListAsync(ct);
}
