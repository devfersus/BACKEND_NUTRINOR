namespace NutriNor.Ventas.Catalogos_.Web.Aplicacion.DTOs;

public record TasaIcbperDTO(
    short   Anio,
    decimal Monto);

public record RegistrarTasaIcbperDTO(
    short   Anio,
    decimal Monto);

public record ActualizarTasaIcbperDTO(
    decimal Monto);
