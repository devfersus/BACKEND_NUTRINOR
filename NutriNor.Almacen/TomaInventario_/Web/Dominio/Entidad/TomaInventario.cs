using NutriNor.Almacen.TomaInventario_.Web.Dominio.Excepciones;

namespace NutriNor.Almacen.TomaInventario_.Web.Dominio.Entidad;

/// <summary>
/// Toma de inventario físico en un almacén.
/// FK cruzadas: id_almacen, id_usuario son enteros simples.
/// </summary>
public class TomaInventario
{
    public int       Id               { get; private set; }
    public int       IdAlmacen        { get; private set; }
    public DateTime  FechaInicio      { get; private set; }
    public DateTime? FechaFin         { get; private set; }
    public string?   Observacion      { get; private set; }
    public string    Estado           { get; private set; } = "ABIERTA";
    public int?      IdUsuario        { get; private set; }
    public DateTime  FechaRegistro    { get; private set; }

    // Colecciones
    public ICollection<DetalleTomaInventario>  Detalles  { get; private set; } = [];
    public ICollection<HistorialTomaInventario> Historial { get; private set; } = [];

    private TomaInventario() { }

    /// <summary>Abre una nueva toma de inventario en estado ABIERTA.</summary>
    public static TomaInventario Registrar(
        int      idAlmacen,
        string?  observacion,
        int?     idUsuario)
    {
        return new TomaInventario
        {
            IdAlmacen     = idAlmacen,
            FechaInicio   = DateTime.Now,
            Observacion   = observacion?.Trim(),
            Estado        = "ABIERTA",
            IdUsuario     = idUsuario,
            FechaRegistro = DateTime.Now
        };
    }

    public void Cerrar()
    {
        if (Estado != "ABIERTA")
            throw new TomaInventarioExcepcionDominio("Solo se puede cerrar una toma de inventario en estado ABIERTA.");
        Estado    = "CERRADA";
        FechaFin  = DateTime.Now;
    }

    public void ActualizarObservacion(string? observacion) =>
        Observacion = observacion?.Trim();

    public void AgregarDetalle(DetalleTomaInventario detalle)
    {
        if (Estado != "ABIERTA")
            throw new TomaInventarioExcepcionDominio("No se pueden agregar detalles a una toma de inventario cerrada.");
        Detalles.Add(detalle);
    }

    public void AgregarHistorial(HistorialTomaInventario historial)
    {
        Historial.Add(historial);
    }
}
