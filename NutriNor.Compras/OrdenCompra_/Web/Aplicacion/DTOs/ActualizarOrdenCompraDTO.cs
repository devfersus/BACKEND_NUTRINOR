namespace NutriNor.Compras.OrdenCompra_.Web.Aplicacion.DTOs;

public record ActualizarOrdenCompraDTO(
    int                                 IdProveedor,
    DateOnly                            FechaOrden,
    int                                 IdMoneda,
    decimal                             TipoCambio,
    int                                 IdAlmacen,
    string?                             Observacion,
    List<RegistrarDetalleOrdenCompraDTO> Detalles);
