namespace NutriNor.Contactos.Cliente_.Web.Dominio.Entidad;

/// <summary>Dirección secundaria del cliente (usada en facturación).</summary>
public class ClienteDireccion
{
    public int    Id         { get; private set; }
    public int    IdCliente  { get; private set; }
    public string Direccion  { get; private set; } = default!;

    public Cliente? ClienteNav { get; private set; }

    private ClienteDireccion() { }

    public static ClienteDireccion Crear(int idCliente, string direccion)
    {
        if (string.IsNullOrWhiteSpace(direccion))
            throw new ArgumentException("La dirección no puede estar vacía.");
        return new ClienteDireccion { IdCliente = idCliente, Direccion = direccion.Trim() };
    }
}
