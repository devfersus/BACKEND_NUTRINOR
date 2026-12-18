namespace NutriNor.Api.Login_.Web.Dominio.Entidad;

/// <summary>Perfiles de acceso (columna usuario.perfil).</summary>
public static class Perfiles
{
    /// <summary>Acceso completo.</summary>
    public const string Administrador = "ADMINISTRADOR";

    /// <summary>Solo su caja, ventas y traslados entre almacenes.</summary>
    public const string Vendedor = "VENDEDOR";
}
