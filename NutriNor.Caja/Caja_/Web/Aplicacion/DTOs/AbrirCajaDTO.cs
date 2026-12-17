namespace NutriNor.Caja.Caja_.Web.Aplicacion.DTOs;

/// <summary>
/// Apertura de caja. IdUsuario se toma de la sesión si no se envía.
/// IdCuenta = cuenta donde se deposita el efectivo al cerrar (por defecto 1, CAJA GENERAL).
/// MontoInicial null = se arrastra lo contado en la última caja cerrada del usuario.
/// IdCajaAnterior y MontoAnterior los calcula la BD (se ignoran si se envían).
/// </summary>
public record AbrirCajaDTO(
    int?     IdUsuario,
    int?     IdEmpleado,
    int?     IdCuenta,
    int?     IdCajaAnterior,
    decimal? MontoAnterior,
    decimal? MontoInicial,
    string?  Observacion);
