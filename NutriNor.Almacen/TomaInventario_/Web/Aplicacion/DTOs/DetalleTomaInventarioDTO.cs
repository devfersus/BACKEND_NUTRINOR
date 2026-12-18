namespace NutriNor.Almacen.TomaInventario_.Web.Aplicacion.DTOs;

public record DetalleTomaInventarioDTO(
    int      Id,
    int      IdProducto,
    decimal  StockSistema,
    decimal? StockContado,
    decimal? Diferencia,
    bool     Ajustado);

public record AgregarDetalleTomaDTO(
    int     IdProducto,
    decimal StockSistema);

/// <param name="StockSistema">Se usa solo si el producto todavía no está en la toma.</param>
public record ConteoProductoDTO(
    int     IdProducto,
    decimal StockSistema,
    decimal StockContado);

public record RegistrarConteoDTO(
    int     IdDetalle,
    decimal StockContado);
