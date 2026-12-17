namespace NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;

/// <summary>
/// Valor de una variante (tabla variante_valor). Ej: Rojo, Azul para Color.
/// </summary>
public class VarianteValor
{
    public int    Id         { get; private set; }
    public int    IdVariante { get; private set; }
    public string Valor      { get; private set; } = default!;

    // Navegación
    public Variante? VarianteNav { get; private set; }

    private VarianteValor() { }

    public static VarianteValor Registrar(int idVariante, string valor)
    {
        if (idVariante <= 0)
            throw new ArgumentException("El identificador de variante no es válido.");
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException("El valor de la variante no puede estar vacío.");
        if (valor.Length > 40)
            throw new ArgumentException("El valor no puede superar los 40 caracteres.");

        return new VarianteValor { IdVariante = idVariante, Valor = valor.Trim() };
    }

    public void ActualizarValor(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException("El valor de la variante no puede estar vacío.");
        if (valor.Length > 40)
            throw new ArgumentException("El valor no puede superar los 40 caracteres.");

        Valor = valor.Trim();
    }
}
