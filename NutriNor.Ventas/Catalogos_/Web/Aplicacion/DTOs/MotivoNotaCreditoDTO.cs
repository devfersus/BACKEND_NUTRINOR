namespace NutriNor.Ventas.Catalogos_.Web.Aplicacion.DTOs;

public record MotivoNotaCreditoDTO(
    short   Id,
    string  Nombre,
    string? CodigoSunat,
    bool    DevuelveStock,
    bool    Activo);

public record RegistrarMotivoNotaCreditoDTO(
    string  Nombre,
    string? CodigoSunat,
    bool    DevuelveStock);

public record ActualizarMotivoNotaCreditoDTO(
    string  Nombre,
    string? CodigoSunat,
    bool    DevuelveStock,
    bool    Activo);
