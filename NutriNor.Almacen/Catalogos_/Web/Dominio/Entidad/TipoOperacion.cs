namespace NutriNor.Almacen.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Catálogo fijo de tipos de operación de almacén.
/// ids fijos: 1=Entrada por compra, 2=Salida por venta, etc.
/// tipo_movimiento: 'E'=Entrada, 'S'=Salida, 'T'=Traslado
/// </summary>
public class TipoOperacion
{
    public short  Id             { get; private set; }
    public string Nombre         { get; private set; } = default!;
    public char   TipoMovimiento { get; private set; } // 'E' | 'S' | 'T'

    private TipoOperacion() { }
}
