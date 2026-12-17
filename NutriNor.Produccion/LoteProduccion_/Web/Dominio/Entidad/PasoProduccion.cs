using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Excepciones;

namespace NutriNor.Produccion.LoteProduccion_.Web.Dominio.Entidad;

/// <summary>
/// Entidad PasoProduccion. Mapea la tabla "paso_produccion" de PostgreSQL.
/// Representa un paso/etapa dentro de un lote de producción.
/// </summary>
public class PasoProduccion
{
    public int       IdPasoProduccion  { get; private set; }
    public int       IdLoteProduccion  { get; private set; }
    public short     NumeroPaso        { get; private set; }
    public string    Nombre            { get; private set; } = default!;
    public string?   Descripcion       { get; private set; }
    public DateTime? FechaInicio       { get; private set; }
    public DateTime? FechaFin          { get; private set; }
    public string    Estado            { get; private set; } = "PENDIENTE";
    public int?      IdUsuario         { get; private set; }

    // Navegación
    public LoteProduccion?                    LoteProduccionNav   { get; private set; }
    public ICollection<PasoMateriaPrima>      MateriasPrimas      { get; private set; } = [];
    public ICollection<PasoInsumo>            Insumos             { get; private set; } = [];
    public ICollection<PasoProductoProcesado> ProductosProcesados { get; private set; } = [];

    private PasoProduccion() { }

    /// <summary>Crea un nuevo paso de producción en estado PENDIENTE.</summary>
    public static PasoProduccion Registrar(
        int     idLoteProduccion,
        short   numeroPaso,
        string  nombre,
        string? descripcion,
        int?    idUsuario)
    {
        ValidarNombre(nombre);
        ValidarNumeroPaso(numeroPaso);

        return new PasoProduccion
        {
            IdLoteProduccion = idLoteProduccion,
            NumeroPaso       = numeroPaso,
            Nombre           = nombre.Trim(),
            Descripcion      = descripcion?.Trim(),
            Estado           = "PENDIENTE",
            IdUsuario        = idUsuario
        };
    }

    public void Actualizar(string nombre, string? descripcion)
    {
        ValidarNombre(nombre);
        ValidarEstadoParaEdicion();

        Nombre      = nombre.Trim();
        Descripcion = descripcion?.Trim();
    }

    public void IniciarProceso()
    {
        if (Estado != "PENDIENTE")
            throw new LoteProduccionExcepcionDominio(
                $"Solo se puede iniciar un paso en estado PENDIENTE. Estado actual: {Estado}.");
        Estado      = "EN_PROCESO";
        FechaInicio = DateTime.Now;
    }

    public void Completar()
    {
        if (Estado != "EN_PROCESO")
            throw new LoteProduccionExcepcionDominio(
                $"Solo se puede completar un paso en estado EN_PROCESO. Estado actual: {Estado}.");
        Estado  = "COMPLETADO";
        FechaFin = DateTime.Now;
    }

    // ── Validaciones de dominio ──────────────────────────────────────────
    private static void ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new LoteProduccionExcepcionDominio("El nombre del paso no puede estar vacío.");
        if (nombre.Length > 80)
            throw new LoteProduccionExcepcionDominio("El nombre del paso no puede superar 80 caracteres.");
    }

    private static void ValidarNumeroPaso(short numero)
    {
        if (numero < 1)
            throw new LoteProduccionExcepcionDominio("El número de paso debe ser mayor a cero.");
    }

    private void ValidarEstadoParaEdicion()
    {
        if (Estado == "COMPLETADO")
            throw new LoteProduccionExcepcionDominio("No se puede modificar un paso ya completado.");
    }
}
