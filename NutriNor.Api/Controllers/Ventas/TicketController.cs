using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriNor.Api.Middleware;
using NutriNor.Api.Servicios;
using NutriNor.Inventario.Catalogos_.Web.Aplicacion.Ports;
using NutriNor.Inventario.Producto_.Web.Aplicacion.Ports;
using NutriNor.Ventas.Venta_.Web.Aplicacion.Ports;

namespace NutriNor.Api.Controllers.Ventas;

/// <summary>
/// Generación de tickets ESC/POS para impresora térmica EPSON TM-T20III.
/// El cliente recibe los bytes y los envía al puerto USB de la impresora.
/// </summary>
[ApiController]
[Authorize]
[PermiteVendedor]
[Route("api/ventas")]
public class TicketController(
    IVentaCasoUso             ventaCasoUso,
    IProductoCasoUso          productoCasoUso,
    ICatalogoInventarioCasoUso catalogoCasoUso,
    EscPosService             escPosService) : ControllerBase
{
    /// <summary>
    /// Devuelve los bytes ESC/POS del ticket para enviarlo directo a la impresora.
    /// Content-Type: application/octet-stream
    /// </summary>
    [HttpGet("{id:int}/ticket/escpos")]
    [ProducesResponseType(typeof(byte[]), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerEscPos(int id, CancellationToken ct)
    {
        var data = await ConstruirTicketDataAsync(id, ct);
        var bytes = escPosService.GenerarTicketVenta(data);
        return File(bytes, "application/octet-stream", $"ticket-{id}.bin");
    }

    /// <summary>
    /// Devuelve el ticket como texto plano para previsualización.
    /// </summary>
    [HttpGet("{id:int}/ticket/preview")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerPreview(int id, CancellationToken ct)
    {
        var data    = await ConstruirTicketDataAsync(id, ct);
        var preview = escPosService.GenerarPreviewTexto(data);
        return Ok(new { preview });
    }

    // ── Construcción del TicketVentaData ─────────────────────────────────

    private async Task<TicketVentaData> ConstruirTicketDataAsync(int idVenta, CancellationToken ct)
    {
        var venta = await ventaCasoUso.ObtenerPorIdAsync(idVenta, ct);

        // Nombre del tipo de comprobante (lookup por ID)
        var tipoNombre = venta.IdTipoComprobante switch
        {
            1 => "TICKET INTERNO",
            2 => "BOLETA DE VENTA",
            3 => "FACTURA",
            4 => "NOTA DE CREDITO",
            5 => "NOTA DE DEBITO",
            6 => "PROFORMA",
            _ => "COMPROBANTE"
        };

        // Obtener nombres de productos y unidades de medida en paralelo
        var idsProducto = venta.Detalles.Select(d => d.IdProducto).Distinct().ToList();

        // Mapa de unidades de medida
        var unidades  = await catalogoCasoUso.ListarUnidadesMedidaAsync(true, ct);
        var unidadMap = unidades.ToDictionary(u => u.Id, u => u.Abreviatura);

        // Nombre de productos (consultados en paralelo)
        var productosTask = idsProducto.Select(async idP =>
        {
            try   { var p = await productoCasoUso.ObtenerPorIdAsync(idP, ct); return (idP, Descripcion: p.Descripcion); }
            catch { return (idP, Descripcion: $"Producto {idP}"); }
        });
        var productosResult = await Task.WhenAll(productosTask);
        var productoMap = productosResult.ToDictionary(r => r.idP, r => r.Descripcion);

        // Construir items del ticket
        var items = venta.Detalles.Select(det => new TicketItemData(
            Descripcion:    productoMap.GetValueOrDefault(det.IdProducto, $"Prod.{det.IdProducto}"),
            Cantidad:       det.Cantidad,
            UnidadMedida:   unidadMap.GetValueOrDefault(det.IdUnidadMedida, ""),
            PrecioUnitario: det.PrecioUnitario,
            Total:          det.Importe)).ToList();

        return new TicketVentaData(
            NumeroComprobante: venta.NumeroComprobante,
            TipoComprobante:   tipoNombre,
            FechaHora:         venta.FechaHora,
            NombreCliente:     venta.NombreCliente ?? "CONSUMIDOR FINAL",
            DocumentoCliente:  venta.DocumentoCliente,
            Subtotal:          venta.Subtotal,
            Igv:               venta.Igv,
            DescuentoTotal:    venta.DescuentoTotal,
            Total:             venta.Total,
            Items:             items);
    }
}
