using NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Excepciones;

namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Entidad;

/// <summary>
/// Movimiento financiero (ingreso o egreso) registrado en una cuenta.
/// </summary>
public class MovimientoFinanciero
{
    public int       Id                     { get; private set; }
    public bool      EsIngreso              { get; private set; }
    public int?      IdCuenta               { get; private set; }
    public int       IdConcepto             { get; private set; }
    public short     IdMetodoPago           { get; private set; }
    public int       IdMoneda               { get; private set; }
    public decimal   TipoCambio             { get; private set; }
    public decimal   Monto                  { get; private set; }
    public DateTime  Fecha                  { get; private set; }
    public int?      IdCliente              { get; private set; }   // FK cross-módulo
    public int?      IdProveedor            { get; private set; }   // FK cross-módulo
    public string?   Glosa                  { get; private set; }
    public string?   Descripcion            { get; private set; }
    public string?   TipoRecibo             { get; private set; }
    public string?   NumeroRecibo           { get; private set; }
    public int?      IdVenta                { get; private set; }   // FK cross-módulo
    public int?      IdCompra               { get; private set; }   // FK cross-módulo
    public int?      IdCaja                 { get; private set; }   // FK cross-módulo
    public int?      IdTransferencia        { get; private set; }
    public int?      IdLetraCredito         { get; private set; }   // FK cross-módulo
    public bool      Eliminado              { get; private set; }
    public DateTime? FechaEliminacion       { get; private set; }
    public DateTime  FechaRegistro          { get; private set; }
    public int?      IdUsuario              { get; private set; }

    private MovimientoFinanciero() { }

    /// <summary>Crea un nuevo movimiento financiero.</summary>
    public static MovimientoFinanciero Registrar(
        bool    esIngreso,
        int?    idCuenta,
        int     idConcepto,
        short   idMetodoPago,
        int     idMoneda,
        decimal tipoCambio,
        decimal monto,
        DateTime fecha,
        int?    idCliente          = null,
        int?    idProveedor        = null,
        string? glosa              = null,
        string? descripcion        = null,
        string? tipoRecibo         = null,
        string? numeroRecibo       = null,
        int?    idVenta            = null,
        int?    idCompra           = null,
        int?    idCaja             = null,
        int?    idTransferencia    = null,
        int?    idLetraCredito     = null,
        int?    idUsuario          = null)
    {
        if (monto <= 0)
            throw new MovimientoFinancieroExcepcionDominio("El monto del movimiento debe ser mayor a cero.");

        return new MovimientoFinanciero
        {
            EsIngreso        = esIngreso,
            IdCuenta         = idCuenta,
            IdConcepto       = idConcepto,
            IdMetodoPago     = idMetodoPago,
            IdMoneda         = idMoneda,
            TipoCambio       = tipoCambio,
            Monto            = monto,
            Fecha            = fecha,
            IdCliente        = idCliente,
            IdProveedor      = idProveedor,
            Glosa            = glosa?.Trim(),
            Descripcion      = descripcion?.Trim(),
            TipoRecibo       = tipoRecibo?.Trim(),
            NumeroRecibo     = numeroRecibo?.Trim(),
            IdVenta          = idVenta,
            IdCompra         = idCompra,
            IdCaja           = idCaja,
            IdTransferencia  = idTransferencia,
            IdLetraCredito   = idLetraCredito,
            Eliminado        = false,
            FechaRegistro    = DateTime.Now,
            IdUsuario        = idUsuario
        };
    }

    public void EliminarLogico()
    {
        Eliminado        = true;
        FechaEliminacion = DateTime.Now;
    }

    public void Restaurar()
    {
        Eliminado        = false;
        FechaEliminacion = null;
    }
}
