namespace NutriNor.Inventario.Bonificacion_.Web.Dominio.Entidad;

/// <summary>Vinculación entre una bonificación y una categoría de productos.</summary>
public class BonificacionCategoria
{
    public int Id              { get; private set; }
    public int IdBonificacion  { get; private set; }
    public int IdCategoria     { get; private set; }

    public Bonificacion? BonificacionNav { get; private set; }

    private BonificacionCategoria() { }

    public static BonificacionCategoria Crear(int idBonificacion, int idCategoria) =>
        new() { IdBonificacion = idBonificacion, IdCategoria = idCategoria };
}
