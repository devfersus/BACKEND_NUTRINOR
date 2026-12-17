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

public record RegistrarConteoDTO(
    int     IdDetalle,
    decimal StockContado);
