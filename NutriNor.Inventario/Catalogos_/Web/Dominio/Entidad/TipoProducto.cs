namespace NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Tipo de producto (tabla tipo_producto). PK = SMALLINT.
/// Valores: 1=Producto, 2=Servicio, 3=Combo.
/// </summary>
public class TipoProducto
{
    public short  Id     { get; private set; }
    public string Nombre { get; private set; } = default!;

    private TipoProducto() { }

    public static TipoProducto Registrar(short id, string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del tipo de producto no puede estar vacío.");

        return new TipoProducto { Id = id, Nombre = nombre.Trim() };
    }
}
