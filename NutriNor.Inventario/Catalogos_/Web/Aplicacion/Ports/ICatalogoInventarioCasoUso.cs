using NutriNor.Inventario.Catalogos_.Web.Aplicacion.DTOs;

namespace NutriNor.Inventario.Catalogos_.Web.Aplicacion.Ports;

public interface ICatalogoInventarioCasoUso
{
    // ── UnidadSunat ──────────────────────────────────────────────────────
    Task<List<UnidadSunatDTO>>   ListarUnidadesSunatAsync(CancellationToken ct = default);

    // ── TipoImpuesto ─────────────────────────────────────────────────────
    Task<List<TipoImpuestoDTO>>  ListarTiposImpuestoAsync(CancellationToken ct = default);

    // ── TipoProducto ─────────────────────────────────────────────────────
    Task<List<TipoProductoDTO>>  ListarTiposProductoAsync(CancellationToken ct = default);

    // ── UnidadMedida ─────────────────────────────────────────────────────
    Task<List<UnidadMedidaDTO>>  ListarUnidadesMedidaAsync(bool soloActivas = true, CancellationToken ct = default);
    Task<int>                    RegistrarUnidadMedidaAsync(RegistrarUnidadMedidaDTO r, CancellationToken ct = default);
    Task                         ActualizarUnidadMedidaAsync(int id, ActualizarUnidadMedidaDTO r, CancellationToken ct = default);

    // ── Categoria ────────────────────────────────────────────────────────
    Task<List<CategoriaDTO>>     ListarCategoriasAsync(bool soloActivas = true, CancellationToken ct = default);
    Task<int>                    RegistrarCategoriaAsync(RegistrarCategoriaDTO r, CancellationToken ct = default);
    Task                         ActualizarCategoriaAsync(int id, ActualizarCategoriaDTO r, CancellationToken ct = default);

    // ── Almacen ──────────────────────────────────────────────────────────
    Task<List<AlmacenDTO>>       ListarAlmacenesAsync(bool soloActivos = true, CancellationToken ct = default);
    Task<int>                    RegistrarAlmacenAsync(RegistrarAlmacenDTO r, CancellationToken ct = default);
    Task                         ActualizarAlmacenAsync(int id, ActualizarAlmacenDTO r, CancellationToken ct = default);

    // ── Variante ─────────────────────────────────────────────────────────
    Task<List<VarianteDTO>>      ListarVariantesAsync(bool soloActivas = true, CancellationToken ct = default);
    Task<int>                    RegistrarVarianteAsync(RegistrarVarianteDTO r, CancellationToken ct = default);
    Task                         ActualizarVarianteAsync(int id, ActualizarVarianteDTO r, CancellationToken ct = default);

    // ── VarianteValor ────────────────────────────────────────────────────
    Task<List<VarianteValorDTO>> ListarValoresPorVarianteAsync(int idVariante, CancellationToken ct = default);
    Task<int>                    RegistrarVarianteValorAsync(RegistrarVarianteValorDTO r, CancellationToken ct = default);
    Task                         ActualizarVarianteValorAsync(int id, ActualizarVarianteValorDTO r, CancellationToken ct = default);
    Task                         EliminarVarianteValorAsync(int id, CancellationToken ct = default);
}
