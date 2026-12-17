namespace NutriNor.Ventas.Catalogos_.Web.Aplicacion.DTOs;

public record AfectacionIgvDTO(
    short   Id,
    string  Nombre,
    short   IdTipoImpuesto,
    bool    EsGratuito,
    string? CodigoSunat);
