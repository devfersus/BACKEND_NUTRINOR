namespace NutriNor.Compras.Catalogos_.Web.Aplicacion.DTOs;

public record ConfiguracionAbastecimientoDTO(
    string Periodo,
    short  DiasDisponibles);

public record ActualizarConfiguracionAbastecimientoDTO(
    string Periodo,
    short  DiasDisponibles);
