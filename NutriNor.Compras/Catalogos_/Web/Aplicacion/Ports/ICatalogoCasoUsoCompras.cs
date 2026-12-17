using NutriNor.Compras.Catalogos_.Web.Aplicacion.DTOs;

namespace NutriNor.Compras.Catalogos_.Web.Aplicacion.Ports;

public interface ICatalogoCasoUsoCompras
{
    // TipoDocumentoCompra
    Task<List<TipoDocumentoCompraDTO>>      ListarTiposDocumentoCompraAsync(bool soloActivos = true, CancellationToken ct = default);

    // EntidadFinanciera
    Task<List<EntidadFinancieraDTO>>        ListarEntidadesFinancierasAsync(bool soloActivas = true, CancellationToken ct = default);
    Task<EntidadFinancieraDTO>              ObtenerEntidadFinancieraAsync(int id,                    CancellationToken ct = default);
    Task<int>                               RegistrarEntidadFinancieraAsync(RegistrarEntidadFinancieraDTO request,   CancellationToken ct = default);
    Task                                    ActualizarEntidadFinancieraAsync(int id, ActualizarEntidadFinancieraDTO request, CancellationToken ct = default);

    // ConfiguracionAbastecimiento
    Task<ConfiguracionAbastecimientoDTO>    ObtenerConfiguracionAbastecimientoAsync(CancellationToken ct = default);
    Task                                    ActualizarConfiguracionAbastecimientoAsync(ActualizarConfiguracionAbastecimientoDTO request, CancellationToken ct = default);

    // ProductoAbastecimiento
    Task<List<ProductoAbastecimientoDTO>>   ListarProductosAbastecimientoAsync(CancellationToken ct = default);
    Task<int>                               RegistrarProductoAbastecimientoAsync(RegistrarProductoAbastecimientoDTO request, CancellationToken ct = default);
    Task                                    ActualizarProductoAbastecimientoAsync(int id, ActualizarProductoAbastecimientoDTO request, CancellationToken ct = default);
    Task                                    EliminarProductoAbastecimientoAsync(int id, CancellationToken ct = default);
}
