namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Aplicacion.DTOs;

public record RegistrarMovimientoFinancieroDTO(
    bool     EsIngreso,
    int?     IdCuenta,
    int      IdConcepto,
    short    IdMetodoPago,
    int      IdMoneda,
    decimal  TipoCambio,
    decimal  Monto,
    DateTime Fecha,
    int?     IdCliente      = null,
    int?     IdProveedor    = null,
    string?  Glosa          = null,
    string?  Descripcion    = null,
    string?  TipoRecibo     = null,
    string?  NumeroRecibo   = null,
    int?     IdVenta        = null,
    int?     IdCompra       = null,
    int?     IdCaja         = null,
    int?     IdTransferencia = null,
    int?     IdLetraCredito = null,
    int?     IdUsuario      = null);
