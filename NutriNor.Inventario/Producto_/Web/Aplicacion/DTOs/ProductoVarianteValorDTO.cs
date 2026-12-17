namespace NutriNor.Inventario.Producto_.Web.Aplicacion.DTOs;

public record ProductoVarianteValorDTO(
    int Id,
    int IdProducto,
    int IdVarianteValor);

public record AsignarVarianteValorDTO(
    int IdProducto,
    int IdVarianteValor);
