using NutriNor.Produccion.FormulaBalanceado_.Web.Dominio.Excepciones;

namespace NutriNor.Produccion.FormulaBalanceado_.Web.Dominio.Entidad;

/// <summary>
/// Fórmula predefinida de alimento balanceado.
/// Sirve como plantilla/receta que al asignarse a un LoteProduccion
/// auto-puebla los insumos del lote.
/// </summary>
public class FormulaBalanceado
{
    public int    Id          { get; private set; }
    public string Nombre      { get; private set; } = default!;
    public string? Descripcion { get; private set; }
    /// <summary>Producto final que se elabora con esta fórmula.</summary>
    public int    IdProducto  { get; private set; }
    public bool   Activo      { get; private set; } = true;
    public DateTime FechaRegistro { get; private set; }

    public ICollection<FormulaInsumo> Insumos { get; private set; } = [];

    private FormulaBalanceado() { }

    public static FormulaBalanceado Registrar(string nombre, string? descripcion, int idProducto)
    {
        ValidarNombre(nombre);
        if (idProducto <= 0)
            throw new FormulaBalanceadoExcepcionDominio("El producto de la fórmula es requerido.");

        return new FormulaBalanceado
        {
            Nombre        = nombre.Trim(),
            Descripcion   = descripcion?.Trim(),
            IdProducto    = idProducto,
            Activo        = true,
            FechaRegistro = DateTime.Now
        };
    }

    public void Actualizar(string nombre, string? descripcion, int idProducto)
    {
        ValidarNombre(nombre);
        if (idProducto <= 0)
            throw new FormulaBalanceadoExcepcionDominio("El producto de la fórmula es requerido.");

        Nombre      = nombre.Trim();
        Descripcion = descripcion?.Trim();
        IdProducto  = idProducto;
    }

    public void Activar()    => Activo = true;
    public void Desactivar() => Activo = false;

    private static void ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new FormulaBalanceadoExcepcionDominio("El nombre de la fórmula no puede estar vacío.");
        if (nombre.Length > 120)
            throw new FormulaBalanceadoExcepcionDominio("El nombre no puede superar 120 caracteres.");
    }
}
