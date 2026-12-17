namespace NutriNor.Almacen.Catalogos_.Web.Aplicacion.DTOs;

public record MotivoMovimientoDTO(
    int    Id,
    string Nombre,
    short  IdTipoOperacion,
    bool   Activo);

public record RegistrarMotivoMovimientoDTO(
    string Nombre,
    short  IdTipoOperacion);

public record ActualizarMotivoMovimientoDTO(
    string Nombre,
    short  IdTipoOperacion,
    bool   Activo);
