using NutriNor.Compartido.Importacion;
using NutriNor.Inventario.Importacion_.Web.Aplicacion.DTOs;

namespace NutriNor.Inventario.Importacion_.Web.Aplicacion.Ports;

/// <summary>
/// Cargas desde Excel. Solo crean registros nuevos: los que ya existen no se modifican y las filas
/// con errores se omiten. Las filas válidas se guardan todas juntas o ninguna.
/// </summary>
public interface IImportarInventarioCasoUso
{
    Task<ResultadoImportacionDTO> ImportarProductosAsync(ImportarDTO<FilaProductoDTO> request,          CancellationToken ct = default);
    Task<ResultadoImportacionDTO> ImportarCategoriasAsync(ImportarDTO<FilaCategoriaDTO> request,        CancellationToken ct = default);
    Task<ResultadoImportacionDTO> ImportarAlmacenesAsync(ImportarDTO<FilaAlmacenDTO> request,           CancellationToken ct = default);
    Task<ResultadoImportacionDTO> ImportarUnidadesMedidaAsync(ImportarDTO<FilaUnidadMedidaDTO> request, CancellationToken ct = default);
    Task<ResultadoImportacionDTO> ImportarDescuentosAsync(ImportarDTO<FilaDescuentoDTO> request,        CancellationToken ct = default);
    Task<ResultadoImportacionDTO> ImportarBonificacionesAsync(ImportarDTO<FilaBonificacionDTO> request, CancellationToken ct = default);
}
