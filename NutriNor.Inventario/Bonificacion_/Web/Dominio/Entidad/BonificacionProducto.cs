namespace NutriNor.Inventario.Bonificacion_.Web.Dominio.Entidad;

/// <summary>Vinculación entre una bonificación y un producto específico.</summary>
public class BonificacionProducto
{
    public int Id              { get; private set; }
    public int IdBonificacion  { get; private set; }
    public int IdProducto      { get; private set; }

    public Bonificacion? BonificacionNav { get; private set; }

    private BonificacionProducto() { }

    public static BonificacionProducto Crear(int idBonificacion, int idProducto) =>
        new() { IdBonificacion = idBonificacion, IdProducto = idProducto };
}
