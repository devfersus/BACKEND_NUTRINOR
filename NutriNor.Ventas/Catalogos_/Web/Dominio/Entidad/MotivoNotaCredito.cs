namespace NutriNor.Ventas.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Motivos para emitir una Nota de Crédito. Mapea la tabla "motivo_nota_credito".
/// </summary>
public class MotivoNotaCredito
{
    public short   Id               { get; private set; }
    public string  Nombre           { get; private set; } = default!;
    public string? CodigoSunat      { get; private set; }
    public bool    DevuelveStock    { get; private set; }
    public bool    Activo           { get; private set; } = true;

    private MotivoNotaCredito() { }

    public static MotivoNotaCredito Registrar(string nombre, string? codigoSunat, bool devuelveStock)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del motivo no puede estar vacío.");
        return new MotivoNotaCredito
        {
            Nombre        = nombre.Trim(),
            CodigoSunat   = codigoSunat?.Trim(),
            DevuelveStock = devuelveStock,
            Activo        = true
        };
    }

    public void Actualizar(string nombre, string? codigoSunat, bool devuelveStock)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del motivo no puede estar vacío.");
        Nombre        = nombre.Trim();
        CodigoSunat   = codigoSunat?.Trim();
        DevuelveStock = devuelveStock;
    }

    public void Activar()    => Activo = true;
    public void Desactivar() => Activo = false;
}
