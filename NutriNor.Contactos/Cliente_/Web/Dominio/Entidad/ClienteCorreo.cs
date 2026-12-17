namespace NutriNor.Contactos.Cliente_.Web.Dominio.Entidad;

/// <summary>Correo electrónico secundario del cliente.</summary>
public class ClienteCorreo
{
    public int    Id         { get; private set; }
    public int    IdCliente  { get; private set; }
    public string Correo     { get; private set; } = default!;

    public Cliente? ClienteNav { get; private set; }

    private ClienteCorreo() { }

    public static ClienteCorreo Crear(int idCliente, string correo)
    {
        if (string.IsNullOrWhiteSpace(correo))
            throw new ArgumentException("El correo no puede estar vacío.");
        return new ClienteCorreo { IdCliente = idCliente, Correo = correo.Trim().ToLowerInvariant() };
    }
}
