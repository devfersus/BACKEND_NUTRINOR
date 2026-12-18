namespace NutriNor.Ventas.Reporte_.Web.Aplicacion.DTOs;

/// <summary>Reporte completo de un periodo. Montos en soles.</summary>
public record ReporteVentasDTO(
    string   Periodo,
    DateOnly Desde,
    DateOnly Hasta,
    ResumenReporteDTO Resumen,
    List<VentaVendedorDTO>  PorVendedor,
    List<VentaProductoDTO>  PorProducto,
    List<PerdidaDTO>        Perdidas,
    List<VentaEliminadaDTO> Eliminadas);

public record ResumenReporteDTO(
    int     CantidadVentas,
    decimal TotalVentas,
    decimal VentaNeta,
    decimal Costo,
    decimal Ganancia,
    decimal TotalPerdidas,
    int     CantidadEliminadas,
    decimal TotalEliminadas);

public class VentaVendedorDTO
{
    public string  Vendedor       { get; set; } = string.Empty;
    public int     CantidadVentas { get; set; }
    /// <summary>Total cobrado al cliente (con IGV).</summary>
    public decimal Total          { get; set; }
    /// <summary>Venta sin impuestos.</summary>
    public decimal VentaNeta      { get; set; }
    public decimal Costo          { get; set; }
    /// <summary>VentaNeta - Costo.</summary>
    public decimal Ganancia       { get; set; }
}

public class VentaProductoDTO
{
    public int     IdProducto { get; set; }
    public string  Producto   { get; set; } = string.Empty;
    public string  Unidad     { get; set; } = string.Empty;
    /// <summary>Cantidad en la unidad base del producto.</summary>
    public decimal Cantidad   { get; set; }
    public decimal Total      { get; set; }
    public decimal VentaNeta  { get; set; }
    public decimal Costo      { get; set; }
    public decimal Ganancia   { get; set; }
}

public class PerdidaDTO
{
    public DateOnly Fecha     { get; set; }
    public string   Documento { get; set; } = string.Empty;
    public string   Motivo    { get; set; } = string.Empty;
    public string   Producto  { get; set; } = string.Empty;
    public string   Almacen   { get; set; } = string.Empty;
    public string   Unidad    { get; set; } = string.Empty;
    public decimal  Cantidad  { get; set; }
    public decimal  Costo     { get; set; }
}

public class VentaEliminadaDTO
{
    public int      Id                { get; set; }
    public string   NumeroComprobante { get; set; } = string.Empty;
    public DateOnly FechaEmision      { get; set; }
    public DateTime FechaEliminacion  { get; set; }
    public string   Cliente           { get; set; } = string.Empty;
    public string   Vendedor          { get; set; } = string.Empty;
    /// <summary>True si ya se había emitido (había descontado stock) cuando se eliminó.</summary>
    public bool     EstabaEmitida     { get; set; }
    public decimal  Total             { get; set; }
}
