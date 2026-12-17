using NutriNor.Compras.Catalogos_.Web.Aplicacion.DTOs;
using NutriNor.Compras.Catalogos_.Web.Aplicacion.Ports;
using NutriNor.Compras.Catalogos_.Web.Dominio.Entidad;
using NutriNor.Compras.Catalogos_.Web.Dominio.Interface;

namespace NutriNor.Compras.Catalogos_.Web.Aplicacion.CasosUso;

public class CatalogoComprasServicioAplicacion(ICatalogoComprasRepositorio repositorio) : ICatalogoCasoUsoCompras
{
    // ── TipoDocumentoCompra ──────────────────────────────────────────────
    public async Task<List<TipoDocumentoCompraDTO>> ListarTiposDocumentoCompraAsync(bool soloActivos = true, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarTiposDocumentoCompraAsync(soloActivos, ct);
        return lista.Select(t => new TipoDocumentoCompraDTO(t.Id, t.Nombre, t.CodigoSunat, t.Activo)).ToList();
    }

    // ── EntidadFinanciera ────────────────────────────────────────────────
    public async Task<List<EntidadFinancieraDTO>> ListarEntidadesFinancierasAsync(bool soloActivas = true, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarEntidadesFinancierasAsync(soloActivas, ct);
        return lista.Select(ToEntidadDTO).ToList();
    }

    public async Task<EntidadFinancieraDTO> ObtenerEntidadFinancieraAsync(int id, CancellationToken ct = default)
    {
        var entidad = await repositorio.ObtenerEntidadFinancieraAsync(id, ct);
        return ToEntidadDTO(entidad);
    }

    public async Task<int> RegistrarEntidadFinancieraAsync(RegistrarEntidadFinancieraDTO request, CancellationToken ct = default)
    {
        var entidad = EntidadFinanciera.Registrar(request.Nombre, request.Ruc, request.Activo);
        await repositorio.AgregarEntidadFinancieraAsync(entidad, ct);
        return entidad.Id;
    }

    public async Task ActualizarEntidadFinancieraAsync(int id, ActualizarEntidadFinancieraDTO request, CancellationToken ct = default)
    {
        var entidad = await repositorio.ObtenerEntidadFinancieraAsync(id, ct);
        entidad.Actualizar(request.Nombre, request.Ruc, request.Activo);
        await repositorio.ActualizarEntidadFinancieraAsync(entidad, ct);
    }

    // ── ConfiguracionAbastecimiento ──────────────────────────────────────
    public async Task<ConfiguracionAbastecimientoDTO> ObtenerConfiguracionAbastecimientoAsync(CancellationToken ct = default)
    {
        var config = await repositorio.ObtenerConfiguracionAbastecimientoAsync(ct);
        return new ConfiguracionAbastecimientoDTO(config.Periodo, config.DiasDisponibles);
    }

    public async Task ActualizarConfiguracionAbastecimientoAsync(ActualizarConfiguracionAbastecimientoDTO request, CancellationToken ct = default)
    {
        var config = await repositorio.ObtenerConfiguracionAbastecimientoAsync(ct);
        config.Actualizar(request.Periodo, request.DiasDisponibles);
        await repositorio.ActualizarConfiguracionAbastecimientoAsync(config, ct);
    }

    // ── ProductoAbastecimiento ───────────────────────────────────────────
    public async Task<List<ProductoAbastecimientoDTO>> ListarProductosAbastecimientoAsync(CancellationToken ct = default)
    {
        var lista = await repositorio.ListarProductosAbastecimientoAsync(ct);
        return lista.Select(p => new ProductoAbastecimientoDTO(p.Id, p.IdProducto, p.PeriodosOptimos)).ToList();
    }

    public async Task<int> RegistrarProductoAbastecimientoAsync(RegistrarProductoAbastecimientoDTO request, CancellationToken ct = default)
    {
        var producto = ProductoAbastecimiento.Registrar(request.IdProducto, request.PeriodosOptimos);
        await repositorio.AgregarProductoAbastecimientoAsync(producto, ct);
        return producto.Id;
    }

    public async Task ActualizarProductoAbastecimientoAsync(int id, ActualizarProductoAbastecimientoDTO request, CancellationToken ct = default)
    {
        var existente = await repositorio.ListarProductosAbastecimientoAsync(ct);
        var producto  = existente.FirstOrDefault(p => p.Id == id)
            ?? throw new KeyNotFoundException($"ProductoAbastecimiento {id} no encontrado.");
        producto.Actualizar(request.PeriodosOptimos);
        await repositorio.ActualizarProductoAbastecimientoAsync(producto, ct);
    }

    public async Task EliminarProductoAbastecimientoAsync(int id, CancellationToken ct = default) =>
        await repositorio.EliminarProductoAbastecimientoAsync(id, ct);

    // ── Mapeos privados ──────────────────────────────────────────────────
    private static EntidadFinancieraDTO ToEntidadDTO(EntidadFinanciera e) =>
        new(e.Id, e.Nombre, e.Ruc, e.Activo);
}
