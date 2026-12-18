using NutriNor.Almacen.Importacion_.Web.Aplicacion.DTOs;
using NutriNor.Compartido.Importacion;

namespace NutriNor.Almacen.Importacion_.Web.Aplicacion.Ports;

/// <summary>
/// Crea documentos de almacén desde las filas de un Excel. Nada de esto mueve stock: los movimientos quedan
/// en BORRADOR, las solicitudes en PENDIENTE y las tomas ABIERTAS, y siguen su proceso normal.
/// </summary>
public interface IImportarAlmacenCasoUso
{
    Task<ResultadoImportacionDTO> ImportarMovimientosAsync(ImportarDTO<FilaMovimientoDTO> request, int? idUsuario, CancellationToken ct = default);
    Task<ResultadoImportacionDTO> ImportarSolicitudesAsync(ImportarDTO<FilaSolicitudTrasladoDTO> request, int? idUsuario, CancellationToken ct = default);
    Task<ResultadoImportacionDTO> ImportarConteosAsync(ImportarDTO<FilaConteoDTO> request, int? idUsuario, CancellationToken ct = default);
}
