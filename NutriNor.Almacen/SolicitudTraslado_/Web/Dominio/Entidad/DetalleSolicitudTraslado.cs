namespace NutriNor.Almacen.SolicitudTraslado_.Web.Dominio.Entidad;

/// <summary>
/// Línea de una solicitud de traslado entre almacenes.
/// FK cruzadas: id_producto, id_unidad_medida son enteros simples.
/// </summary>
public class DetalleSolicitudTraslado
{
    public int     Id                    { get; private set; }
    public int     IdSolicitudTraslado   { get; private set; }
    public short   NumeroItem            { get; private set; }
    public int     IdProducto            { get; private set; }
    public int     IdUnidadMedida        { get; private set; }
    public decimal Cantidad              { get; private set; }

    // Navegación
    public SolicitudTraslado? SolicitudTrasladoNav { get; private set; }

    private DetalleSolicitudTraslado() { }

    public static DetalleSolicitudTraslado Crear(
        short   numeroItem,
        int     idProducto,
        int     idUnidadMedida,
        decimal cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero.");

        return new DetalleSolicitudTraslado
        {
            NumeroItem      = numeroItem,
            IdProducto      = idProducto,
            IdUnidadMedida  = idUnidadMedida,
            Cantidad        = cantidad
        };
    }

    public void ActualizarCantidad(decimal cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero.");
        Cantidad = cantidad;
    }
}
