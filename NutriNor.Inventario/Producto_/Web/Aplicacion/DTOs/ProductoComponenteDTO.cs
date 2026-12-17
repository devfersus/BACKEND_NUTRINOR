namespace NutriNor.Inventario.Producto_.Web.Aplicacion.DTOs;

public record ProductoComponenteDTO(
    int     Id,
    int     IdProducto,
    int     IdComponente,
    decimal Cantidad);

public record RegistrarComponenteDTO(
    int     IdProducto,
    int     IdComponente,
    decimal Cantidad);

public record ActualizarComponenteDTO(
    decimal Cantidad);
