using NutriNor.Inventario.Bonificacion_.Web.Dominio.Excepciones;

namespace NutriNor.Inventario.Bonificacion_.Web.Dominio.Entidad;

/// <summary>
/// Bonificación comercial. Dos tipos:
///   'P' = producto extra gratis cuando se compra/vende >= CantidadMinima.
///   'M' = rebate monetario (monto fijo o porcentaje) sobre la operación.
/// aplicar_a: 'P' (productos específicos) | 'C' (categorías).
/// </summary>
public class Bonificacion
{
    public int      Id                     { get; private set; }
    public string   Nombre                 { get; private set; } = default!;
    public char     TipoBonificacion       { get; private set; }  // 'P' | 'M'
    // Para TipoBonificacion = 'P'
    public int?     IdProductoBonificacion { get; private set; }
    public decimal? CantidadBonificacion   { get; private set; }
    // Para TipoBonificacion = 'M'
    public decimal? ValorBonificacion      { get; private set; }
    public bool     EsPorcentaje           { get; private set; }
    // Umbral de activación
    public decimal  CantidadMinima         { get; private set; }
    public int      IdUnidadMedida         { get; private set; }
    // Vigencia y límite
    public DateOnly FechaDesde             { get; private set; }
    public DateOnly FechaHasta             { get; private set; }
    public int?     LimiteUso              { get; private set; }
    public int      VecesUsado             { get; private set; }
    public char     AplicarA               { get; private set; }  // 'P' | 'C'
    public bool     Activo                 { get; private set; } = true;
    public DateTime FechaCreacion          { get; private set; }

    public ICollection<BonificacionProducto>  Productos  { get; private set; } = [];
    public ICollection<BonificacionCategoria> Categorias { get; private set; } = [];

    private Bonificacion() { }

    public static Bonificacion Registrar(
        string   nombre,
        char     tipoBonificacion,
        int?     idProductoBonificacion,
        decimal? cantidadBonificacion,
        decimal? valorBonificacion,
        bool     esPorcentaje,
        decimal  cantidadMinima,
        int      idUnidadMedida,
        DateOnly fechaDesde,
        DateOnly fechaHasta,
        int?     limiteUso,
        char     aplicarA)
    {
        ValidarNombre(nombre);
        ValidarTipo(tipoBonificacion);
        ValidarAplicarA(aplicarA);
        if (cantidadMinima <= 0)
            throw new BonificacionExcepcionDominio("La cantidad mínima debe ser mayor a cero.");
        if (fechaHasta < fechaDesde)
            throw new BonificacionExcepcionDominio("La fecha hasta no puede ser anterior a la fecha desde.");

        if (tipoBonificacion == 'P')
        {
            if (!idProductoBonificacion.HasValue || idProductoBonificacion <= 0)
                throw new BonificacionExcepcionDominio("Para bonificación de producto se requiere el producto a bonificar.");
            if (!cantidadBonificacion.HasValue || cantidadBonificacion <= 0)
                throw new BonificacionExcepcionDominio("La cantidad bonificada debe ser mayor a cero.");
        }
        else
        {
            if (!valorBonificacion.HasValue || valorBonificacion <= 0)
                throw new BonificacionExcepcionDominio("El valor de la bonificación debe ser mayor a cero.");
            if (esPorcentaje && valorBonificacion > 100)
                throw new BonificacionExcepcionDominio("El porcentaje de bonificación no puede superar 100.");
        }

        return new Bonificacion
        {
            Nombre                 = nombre.Trim(),
            TipoBonificacion       = tipoBonificacion,
            IdProductoBonificacion = tipoBonificacion == 'P' ? idProductoBonificacion : null,
            CantidadBonificacion   = tipoBonificacion == 'P' ? cantidadBonificacion   : null,
            ValorBonificacion      = tipoBonificacion == 'M' ? valorBonificacion      : null,
            EsPorcentaje           = tipoBonificacion == 'M' && esPorcentaje,
            CantidadMinima         = cantidadMinima,
            IdUnidadMedida         = idUnidadMedida,
            FechaDesde             = fechaDesde,
            FechaHasta             = fechaHasta,
            LimiteUso              = limiteUso,
            VecesUsado             = 0,
            AplicarA               = aplicarA,
            Activo                 = true,
            FechaCreacion          = DateTime.Now
        };
    }

    public void Actualizar(
        string   nombre,
        decimal? valorBonificacion,
        decimal? cantidadBonificacion,
        decimal  cantidadMinima,
        DateOnly fechaDesde,
        DateOnly fechaHasta,
        int?     limiteUso)
    {
        ValidarNombre(nombre);
        if (cantidadMinima <= 0)
            throw new BonificacionExcepcionDominio("La cantidad mínima debe ser mayor a cero.");
        if (fechaHasta < fechaDesde)
            throw new BonificacionExcepcionDominio("La fecha hasta no puede ser anterior a la fecha desde.");

        Nombre               = nombre.Trim();
        ValorBonificacion    = valorBonificacion;
        CantidadBonificacion = cantidadBonificacion;
        CantidadMinima       = cantidadMinima;
        FechaDesde           = fechaDesde;
        FechaHasta           = fechaHasta;
        LimiteUso            = limiteUso;
    }

    public void Activar()    => Activo = true;
    public void Desactivar() => Activo = false;

    public void IncrementarUso()
    {
        if (LimiteUso.HasValue && VecesUsado >= LimiteUso.Value)
            throw new BonificacionExcepcionDominio("La bonificación ha alcanzado su límite de uso.");
        VecesUsado++;
    }

    private static void ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new BonificacionExcepcionDominio("El nombre de la bonificación no puede estar vacío.");
        if (nombre.Length > 120)
            throw new BonificacionExcepcionDominio("El nombre no puede superar 120 caracteres.");
    }

    private static void ValidarTipo(char tipo)
    {
        if (tipo != 'P' && tipo != 'M')
            throw new BonificacionExcepcionDominio("El tipo de bonificación debe ser 'P' (producto) o 'M' (monto).");
    }

    private static void ValidarAplicarA(char aplicarA)
    {
        if (aplicarA != 'P' && aplicarA != 'C')
            throw new BonificacionExcepcionDominio("El campo 'AplicarA' debe ser 'P' (productos) o 'C' (categorías).");
    }
}
