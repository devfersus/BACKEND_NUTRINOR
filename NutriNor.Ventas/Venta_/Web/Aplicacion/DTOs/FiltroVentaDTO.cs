using NutriNor.Compartido.Comun;

namespace NutriNor.Ventas.Venta_.Web.Aplicacion.DTOs;

public class FiltroVentaDTO : FiltroPaginado
{
    public DateOnly?  FechaDesde           { get; set; }
    public DateOnly?  FechaHasta           { get; set; }
    public int?       IdCliente            { get; set; }
    public short?     IdTipoComprobante    { get; set; }
    public string?    Estado               { get; set; }
    public bool?      EsCredito            { get; set; }
    public int?       IdAlmacen            { get; set; }
}
