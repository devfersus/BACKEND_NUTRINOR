namespace NutriNor.Contactos.Catalogos_.Web.Dominio.Entidad;

public class Rol
{
    public int    Id     { get; private set; }
    public string Nombre { get; private set; } = default!;
    public bool   Activo { get; private set; }

    private Rol() { }

    public static Rol Registrar(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del rol no puede estar vacío.");
        return new Rol { Nombre = nombre.Trim(), Activo = true };
    }

    public void Actualizar(string nombre) => Nombre = nombre.Trim();
    public void Activar()    => Activo = true;
    public void Desactivar() => Activo = false;
}
