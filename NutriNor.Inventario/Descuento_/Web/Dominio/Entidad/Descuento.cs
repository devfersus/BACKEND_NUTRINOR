using NutriNor.Inventario.Descuento_.Web.Dominio.Excepciones;

namespace NutriNor.Inventario.Descuento_.Web.Dominio.Entidad;

/// <summary>
/// Descuento configurable por monto o porcentaje.
/// tipo_valor: 'M' (monto S/) | 'P' (porcentaje).
/// aplicar_a: 'P' (productos) | 'C' (categorías).
/// </summary>
public class Descuento
{
    public int      Id            { get; private set; }
    public char     TipoValor     { get; private set; }   // 'M' | 'P'
    public decimal  Valor         { get; private set; }
    public DateOnly FechaDesde    { get; private set; }
    public DateOnly FechaHasta    { get; private set; }
    public int?     LimiteUso     { get; private set; }   // NULL = ilimitado
    public int      VecesUsado    { get; private set; }
    public char     AplicarA      { get; private set; }   // 'P' | 'C'
    public bool     Activo        { get; private set; } = true;
    public DateTime FechaCreacion { get; private set; }

    // Navegación
    public ICollection<DescuentoProducto>  Productos   { get; private set; } = [];
    public ICollection<DescuentoCategoria> Categorias  { get; private set; } = [];

    private Descuento() { }

    public static Descuento Registrar(
        char    tipoValor,
        decimal valor,
        DateOnly fechaDesde,
        DateOnly fechaHasta,
        int?    limiteUso,
        char    aplicarA)
    {
        ValidarTipoValor(tipoValor);
        ValidarAplicarA(aplicarA);
        if (valor <= 0)
            throw new DescuentoExcepcionDominio("El valor del descuento debe ser mayor a cero.");
        if (tipoValor == 'P' && valor > 100)
            throw new DescuentoExcepcionDominio("El porcentaje de descuento no puede ser mayor a 100.");
        if (fechaHasta < fechaDesde)
            throw new DescuentoExcepcionDominio("La fecha hasta no puede ser anterior a la fecha desde.");

        return new Descuento
        {
            TipoValor     = tipoValor,
            Valor         = valor,
            FechaDesde    = fechaDesde,
            FechaHasta    = fechaHasta,
            LimiteUso     = limiteUso,
            VecesUsado    = 0,
            AplicarA      = aplicarA,
            Activo        = true,
            FechaCreacion = DateTime.Now
        };
    }

    public void Actualizar(char tipoValor, decimal valor, DateOnly fechaDesde, DateOnly fechaHasta, int? limiteUso)
    {
        ValidarTipoValor(tipoValor);
        if (valor <= 0)
            throw new DescuentoExcepcionDominio("El valor del descuento debe ser mayor a cero.");
        if (tipoValor == 'P' && valor > 100)
            throw new DescuentoExcepcionDominio("El porcentaje de descuento no puede ser mayor a 100.");
        if (fechaHasta < fechaDesde)
            throw new DescuentoExcepcionDominio("La fecha hasta no puede ser anterior a la fecha desde.");

        TipoValor  = tipoValor;
        Valor      = valor;
        FechaDesde = fechaDesde;
        FechaHasta = fechaHasta;
        LimiteUso  = limiteUso;
    }

    public void Desactivar() => Activo = false;
    public void Activar()    => Activo = true;

    public void IncrementarUso()
    {
        if (LimiteUso.HasValue && VecesUsado >= LimiteUso.Value)
            throw new DescuentoExcepcionDominio("El descuento ha alcanzado su límite de uso.");
        VecesUsado++;
    }

    private static void ValidarTipoValor(char tipo)
    {
        if (tipo != 'M' && tipo != 'P')
            throw new DescuentoExcepcionDominio("El tipo de valor debe ser 'M' (monto) o 'P' (porcentaje).");
    }

    private static void ValidarAplicarA(char aplicarA)
    {
        if (aplicarA != 'P' && aplicarA != 'C')
            throw new DescuentoExcepcionDominio("El campo 'AplicarA' debe ser 'P' (productos) o 'C' (categorías).");
    }
}
