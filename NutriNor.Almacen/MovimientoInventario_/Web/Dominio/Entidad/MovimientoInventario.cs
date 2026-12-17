using NutriNor.Almacen.MovimientoInventario_.Web.Dominio.Excepciones;

namespace NutriNor.Almacen.MovimientoInventario_.Web.Dominio.Entidad;

/// <summary>
/// Cabecera del movimiento de inventario.
/// FK cruzadas (almacén origen/destino, usuario, origen) son enteros simples.
/// </summary>
public class MovimientoInventario
{
    public int       Id                     { get; private set; }
    public short     IdTipoOperacion        { get; private set; }
    public int?      IdMotivoMovimiento     { get; private set; }
    public int?      IdAlmacenOrigen        { get; private set; }
    public int?      IdAlmacenDestino       { get; private set; }
    public DateTime  Fecha                  { get; private set; }
    public string?   NumeroDocumento        { get; private set; }
    public string?   Observacion            { get; private set; }
    public string    Estado                 { get; private set; } = "BORRADOR";
    public int?      IdOrigen               { get; private set; }
    public string?   Origen                 { get; private set; }
    public int?      IdUsuario              { get; private set; }
    public DateTime  FechaRegistro          { get; private set; }

    // Colección de detalles
    public ICollection<DetalleMovimiento> Detalles { get; private set; } = [];

    private MovimientoInventario() { }

    /// <summary>Crea un nuevo movimiento en estado BORRADOR.</summary>
    public static MovimientoInventario Registrar(
        short    idTipoOperacion,
        int?     idMotivoMovimiento,
        int?     idAlmacenOrigen,
        int?     idAlmacenDestino,
        DateTime fecha,
        string?  numeroDocumento,
        string?  observacion,
        int?     idOrigen,
        string?  origen,
        int?     idUsuario)
    {
        ValidarTipoOperacion(idTipoOperacion);

        return new MovimientoInventario
        {
            IdTipoOperacion    = idTipoOperacion,
            IdMotivoMovimiento = idMotivoMovimiento,
            IdAlmacenOrigen    = idAlmacenOrigen,
            IdAlmacenDestino   = idAlmacenDestino,
            Fecha              = fecha,
            NumeroDocumento    = numeroDocumento?.Trim(),
            Observacion        = observacion?.Trim(),
            Estado             = "BORRADOR",
            IdOrigen           = idOrigen,
            Origen             = origen?.Trim().ToUpperInvariant(),
            IdUsuario          = idUsuario,
            FechaRegistro      = DateTime.Now
        };
    }

    public void Aplicar()
    {
        if (Estado != "BORRADOR")
            throw new MovimientoInventarioExcepcionDominio("Solo se puede aplicar un movimiento en estado BORRADOR.");
        if (!Detalles.Any())
            throw new MovimientoInventarioExcepcionDominio("El movimiento debe tener al menos un detalle.");
        Estado = "APLICADO";
    }

    public void Anular()
    {
        if (Estado == "ANULADO")
            throw new MovimientoInventarioExcepcionDominio("El movimiento ya se encuentra anulado.");
        Estado = "ANULADO";
    }

    public void ActualizarObservacion(string? observacion) =>
        Observacion = observacion?.Trim();

    public void ActualizarNumeroDocumento(string? numeroDocumento) =>
        NumeroDocumento = numeroDocumento?.Trim();

    public void AgregarDetalle(DetalleMovimiento detalle)
    {
        if (Estado != "BORRADOR")
            throw new MovimientoInventarioExcepcionDominio("Solo se pueden agregar detalles a un movimiento en estado BORRADOR.");
        Detalles.Add(detalle);
    }

    private static void ValidarTipoOperacion(short idTipoOperacion)
    {
        if (idTipoOperacion <= 0)
            throw new MovimientoInventarioExcepcionDominio("El tipo de operación no es válido.");
    }
}
