using NutriNor.Compartido.Comun;
using NutriNor.Ventas.Proforma_.Web.Aplicacion.DTOs;
using NutriNor.Ventas.Proforma_.Web.Aplicacion.Ports;
using NutriNor.Ventas.Proforma_.Web.Dominio.Entidad;
using NutriNor.Ventas.Proforma_.Web.Dominio.Interface;
using NutriNor.Ventas.Proforma_.Web.Dominio.Excepciones;

namespace NutriNor.Ventas.Proforma_.Web.Aplicacion.CasosUso;

public class ProformaServicioAplicacion(IProformaRepositorio proformaRepositorio, IFuncionesBd funcionesBd) : IProformaCasoUso
{
    public async Task<ProformaDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var p = await proformaRepositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(p);
    }

    public async Task<RespuestaPaginada<ProformaListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await proformaRepositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<ProformaListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<ProformaListadoDTO>> ListarPorClienteAsync(int idCliente, CancellationToken ct = default)
    {
        var lista = await proformaRepositorio.ListarPorClienteAsync(idCliente, ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<int> ConvertirEnVentaAsync(int id, int idSerie, int? idAlmacen, int? idUsuario, CancellationToken ct = default)
    {
        await proformaRepositorio.ObtenerPorIdAsync(id, ct);   // 404 si no existe
        return await funcionesBd.EscalarAsync<int>(
            $"SELECT fn_proforma_a_venta({id}, {idSerie}, {idAlmacen}, {idUsuario}) AS \"Value\"", ct);
    }

    public async Task<int> RegistrarAsync(RegistrarProformaDTO request, CancellationToken ct = default)
    {
        if (request.Detalles is null || request.Detalles.Count == 0)
            throw new ProformaExcepcionDominio("Agregue al menos un producto a la proforma.");
        if (request.FechaExpiracion is not null && request.FechaExpiracion < request.FechaEmision)
            throw new ProformaExcepcionDominio("La fecha de expiración no puede ser anterior a la fecha de emisión.");
        var proforma = Proforma.Registrar(
            request.IdSerie,
            request.Serie,
            request.IdCliente,
            request.IdMoneda,
            request.FechaEmision,
            request.FechaExpiracion,
            request.Observacion,
            request.IgvIncluido,
            request.TipoImpresion,
            request.Subtotal,
            request.Igv,
            request.Total,
            request.IdUsuario);

        foreach (var d in request.Detalles)
        {
            var detalle = DetalleProforma.Crear(
                0,
                d.NumeroItem,
                d.IdProducto,
                d.IdAlmacen,
                d.IdUnidadMedida,
                d.IdAfectacionIgv,
                d.Cantidad,
                d.PrecioUnitario,
                d.Descuento);
            proforma.Detalles.Add(detalle);
        }

        await proformaRepositorio.AgregarAsync(proforma, ct);
        return proforma.Id;
    }

    public async Task ActualizarAsync(int id, ActualizarProformaDTO request, CancellationToken ct = default)
    {
        var proforma = await proformaRepositorio.ObtenerPorIdAsync(id, ct);
        proforma.Actualizar(
            request.FechaExpiracion,
            request.Observacion,
            request.IgvIncluido,
            request.TipoImpresion,
            request.Subtotal,
            request.Igv,
            request.Total);
        await proformaRepositorio.ActualizarAsync(proforma, ct);
    }

    public async Task ConcretarAsync(int id, int idVenta, CancellationToken ct = default)
    {
        var proforma = await proformaRepositorio.ObtenerPorIdAsync(id, ct);
        proforma.Concretar(idVenta);
        await proformaRepositorio.ActualizarAsync(proforma, ct);
    }

    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var proforma = await proformaRepositorio.ObtenerPorIdAsync(id, ct);
        proforma.EliminarLogico();
        await proformaRepositorio.ActualizarAsync(proforma, ct);
    }

    // ── Mapeos privados ──────────────────────────────────────────────────
    private static ProformaListadoDTO ToListadoDTO(Proforma p) =>
        new(p.Id, p.NumeroProforma, p.FechaEmision, p.FechaExpiracion, p.IdCliente, p.Total, p.Estado, p.IdVenta);

    private static ProformaDetalleDTO ToDetalleDTO(Proforma p) =>
        new(p.Id, p.IdSerie, p.Serie, p.Numero, p.NumeroProforma,
            p.IdCliente, p.IdMoneda,
            p.FechaEmision, p.FechaExpiracion, p.Observacion,
            p.IgvIncluido, p.TipoImpresion,
            p.Subtotal, p.Igv, p.Total,
            p.Estado, p.IdVenta, p.ArchivoAdjunto, p.IdUsuario, p.FechaRegistro,
            p.Detalles.Select(d => new DetalleProformaDTO(
                d.Id, d.NumeroItem, d.IdProducto, d.IdAlmacen, d.IdUnidadMedida,
                d.IdAfectacionIgv, d.Cantidad, d.PrecioUnitario, d.Descuento, d.Importe)).ToList());
}
