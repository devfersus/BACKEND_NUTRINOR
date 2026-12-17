using NutriNor.Compras.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Compras.Catalogos_.Web.Dominio.Interface;

public interface ICatalogoComprasRepositorio
{
    // TipoDocumentoCompra
    Task<List<TipoDocumentoCompra>> ListarTiposDocumentoCompraAsync(bool soloActivos = true, CancellationToken ct = default);
    Task<TipoDocumentoCompra>       ObtenerTipoDocumentoCompraAsync(short id,                CancellationToken ct = default);

    // EntidadFinanciera
    Task<List<EntidadFinanciera>>   ListarEntidadesFinancierasAsync(bool soloActivas = true, CancellationToken ct = default);
    Task<EntidadFinanciera>         ObtenerEntidadFinancieraAsync(int id,                    CancellationToken ct = default);
    Task                            AgregarEntidadFinancieraAsync(EntidadFinanciera entidad, CancellationToken ct = default);
    Task                            ActualizarEntidadFinancieraAsync(EntidadFinanciera entidad, CancellationToken ct = default);

    // ConfiguracionAbastecimiento
    Task<ConfiguracionAbastecimiento>  ObtenerConfiguracionAbastecimientoAsync(CancellationToken ct = default);
    Task                               ActualizarConfiguracionAbastecimientoAsync(ConfiguracionAbastecimiento config, CancellationToken ct = default);

    // ProductoAbastecimiento
    Task<List<ProductoAbastecimiento>> ListarProductosAbastecimientoAsync(CancellationToken ct = default);
    Task<ProductoAbastecimiento?>      ObtenerProductoAbastecimientoPorProductoAsync(int idProducto, CancellationToken ct = default);
    Task                               AgregarProductoAbastecimientoAsync(ProductoAbastecimiento producto, CancellationToken ct = default);
    Task                               ActualizarProductoAbastecimientoAsync(ProductoAbastecimiento producto, CancellationToken ct = default);
    Task                               EliminarProductoAbastecimientoAsync(int id, CancellationToken ct = default);
}
