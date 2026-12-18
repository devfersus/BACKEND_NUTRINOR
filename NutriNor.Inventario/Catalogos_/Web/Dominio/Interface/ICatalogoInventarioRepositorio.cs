using NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Catalogos_.Web.Dominio.Interface;

public interface ICatalogoInventarioRepositorio
{
    Task AgregarVariosAsync<T>(List<T> registros, CancellationToken ct = default) where T : class;

    // ── UnidadSunat ──────────────────────────────────────────────────────
    Task<List<UnidadSunat>>  ListarUnidadesSunatAsync(CancellationToken ct = default);

    // ── TipoImpuesto ─────────────────────────────────────────────────────
    Task<List<TipoImpuesto>> ListarTiposImpuestoAsync(CancellationToken ct = default);

    // ── TipoProducto ─────────────────────────────────────────────────────
    Task<List<TipoProducto>> ListarTiposProductoAsync(CancellationToken ct = default);

    // ── UnidadMedida ─────────────────────────────────────────────────────
    Task<List<UnidadMedida>> ListarUnidadesMedidaAsync(bool soloActivas = true, CancellationToken ct = default);
    Task<UnidadMedida>       ObtenerUnidadMedidaAsync(int id,               CancellationToken ct = default);
    Task                     AgregarUnidadMedidaAsync(UnidadMedida um,      CancellationToken ct = default);
    Task                     ActualizarUnidadMedidaAsync(UnidadMedida um,   CancellationToken ct = default);

    // ── Categoria ────────────────────────────────────────────────────────
    Task<List<Categoria>>    ListarCategoriasAsync(bool soloActivas = true,  CancellationToken ct = default);
    Task<Categoria>          ObtenerCategoriaAsync(int id,                   CancellationToken ct = default);
    Task                     AgregarCategoriaAsync(Categoria cat,            CancellationToken ct = default);
    Task                     ActualizarCategoriaAsync(Categoria cat,         CancellationToken ct = default);

    // ── Almacen ──────────────────────────────────────────────────────────
    Task<List<Almacen>>      ListarAlmacenesAsync(bool soloActivos = true,   CancellationToken ct = default);
    Task<Almacen>            ObtenerAlmacenAsync(int id,                     CancellationToken ct = default);
    Task                     AgregarAlmacenAsync(Almacen almacen,            CancellationToken ct = default);
    Task                     ActualizarAlmacenAsync(Almacen almacen,         CancellationToken ct = default);

    // ── Variante ─────────────────────────────────────────────────────────
    Task<List<Variante>>     ListarVariantesAsync(bool soloActivas = true,   CancellationToken ct = default);
    Task<Variante>           ObtenerVarianteAsync(int id,                    CancellationToken ct = default);
    Task                     AgregarVarianteAsync(Variante variante,         CancellationToken ct = default);
    Task                     ActualizarVarianteAsync(Variante variante,      CancellationToken ct = default);

    // ── VarianteValor ────────────────────────────────────────────────────
    Task<List<VarianteValor>> ListarValoresPorVarianteAsync(int idVariante,  CancellationToken ct = default);
    Task<VarianteValor>       ObtenerVarianteValorAsync(int id,              CancellationToken ct = default);
    Task                      AgregarVarianteValorAsync(VarianteValor vv,    CancellationToken ct = default);
    Task                      ActualizarVarianteValorAsync(VarianteValor vv, CancellationToken ct = default);
    Task                      EliminarVarianteValorAsync(int id,             CancellationToken ct = default);
}
