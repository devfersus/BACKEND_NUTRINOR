using NutriNor.Inventario.Catalogos_.Web.Aplicacion.DTOs;
using NutriNor.Inventario.Catalogos_.Web.Aplicacion.Ports;
using NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;
using NutriNor.Inventario.Catalogos_.Web.Dominio.Interface;

namespace NutriNor.Inventario.Catalogos_.Web.Aplicacion.CasosUso;

public class CatalogoInventarioServicioAplicacion(ICatalogoInventarioRepositorio repo) : ICatalogoInventarioCasoUso
{
    // ── UnidadSunat ──────────────────────────────────────────────────────
    public async Task<List<UnidadSunatDTO>> ListarUnidadesSunatAsync(CancellationToken ct = default)
    {
        var lista = await repo.ListarUnidadesSunatAsync(ct);
        return lista.Select(x => new UnidadSunatDTO(x.Id, x.Descripcion)).ToList();
    }

    // ── TipoImpuesto ─────────────────────────────────────────────────────
    public async Task<List<TipoImpuestoDTO>> ListarTiposImpuestoAsync(CancellationToken ct = default)
    {
        var lista = await repo.ListarTiposImpuestoAsync(ct);
        return lista.Select(x => new TipoImpuestoDTO(x.Id, x.Nombre, x.Porcentaje)).ToList();
    }

    // ── TipoProducto ─────────────────────────────────────────────────────
    public async Task<List<TipoProductoDTO>> ListarTiposProductoAsync(CancellationToken ct = default)
    {
        var lista = await repo.ListarTiposProductoAsync(ct);
        return lista.Select(x => new TipoProductoDTO(x.Id, x.Nombre)).ToList();
    }

    // ── UnidadMedida ─────────────────────────────────────────────────────
    public async Task<List<UnidadMedidaDTO>> ListarUnidadesMedidaAsync(bool soloActivas = true, CancellationToken ct = default)
    {
        var lista = await repo.ListarUnidadesMedidaAsync(soloActivas, ct);
        return lista.Select(x => new UnidadMedidaDTO(x.Id, x.Nombre, x.Abreviatura, x.IdUnidadSunat, x.Activo)).ToList();
    }

    public async Task<int> RegistrarUnidadMedidaAsync(RegistrarUnidadMedidaDTO r, CancellationToken ct = default)
    {
        var um = UnidadMedida.Registrar(r.Nombre, r.Abreviatura, r.IdUnidadSunat);
        await repo.AgregarUnidadMedidaAsync(um, ct);
        return um.Id;
    }

    public async Task ActualizarUnidadMedidaAsync(int id, ActualizarUnidadMedidaDTO r, CancellationToken ct = default)
    {
        var um = await repo.ObtenerUnidadMedidaAsync(id, ct);
        um.Actualizar(r.Nombre, r.Abreviatura, r.IdUnidadSunat);
        if (r.Activo) um.Activar(); else um.Desactivar();
        await repo.ActualizarUnidadMedidaAsync(um, ct);
    }

    // ── Categoria ────────────────────────────────────────────────────────
    public async Task<List<CategoriaDTO>> ListarCategoriasAsync(bool soloActivas = true, CancellationToken ct = default)
    {
        var lista = await repo.ListarCategoriasAsync(soloActivas, ct);
        return lista.Select(x => new CategoriaDTO(x.Id, x.Descripcion, x.Activo)).ToList();
    }

    public async Task<int> RegistrarCategoriaAsync(RegistrarCategoriaDTO r, CancellationToken ct = default)
    {
        var cat = Categoria.Registrar(r.Descripcion);
        await repo.AgregarCategoriaAsync(cat, ct);
        return cat.Id;
    }

    public async Task ActualizarCategoriaAsync(int id, ActualizarCategoriaDTO r, CancellationToken ct = default)
    {
        var cat = await repo.ObtenerCategoriaAsync(id, ct);
        cat.Actualizar(r.Descripcion);
        if (r.Activo) cat.Activar(); else cat.Desactivar();
        await repo.ActualizarCategoriaAsync(cat, ct);
    }

    // ── Almacen ──────────────────────────────────────────────────────────
    public async Task<List<AlmacenDTO>> ListarAlmacenesAsync(bool soloActivos = true, CancellationToken ct = default)
    {
        var lista = await repo.ListarAlmacenesAsync(soloActivos, ct);
        return lista.Select(x => new AlmacenDTO(x.Id, x.Nombre, x.Ubicacion, x.Activo)).ToList();
    }

    public async Task<int> RegistrarAlmacenAsync(RegistrarAlmacenDTO r, CancellationToken ct = default)
    {
        var almacen = Almacen.Registrar(r.Nombre, r.Ubicacion);
        await repo.AgregarAlmacenAsync(almacen, ct);
        return almacen.Id;
    }

    public async Task ActualizarAlmacenAsync(int id, ActualizarAlmacenDTO r, CancellationToken ct = default)
    {
        var almacen = await repo.ObtenerAlmacenAsync(id, ct);
        almacen.Actualizar(r.Nombre, r.Ubicacion);
        if (r.Activo) almacen.Activar(); else almacen.Desactivar();
        await repo.ActualizarAlmacenAsync(almacen, ct);
    }

    // ── Variante ─────────────────────────────────────────────────────────
    public async Task<List<VarianteDTO>> ListarVariantesAsync(bool soloActivas = true, CancellationToken ct = default)
    {
        var lista = await repo.ListarVariantesAsync(soloActivas, ct);
        return lista.Select(x => new VarianteDTO(x.Id, x.Nombre, x.Activo)).ToList();
    }

    public async Task<int> RegistrarVarianteAsync(RegistrarVarianteDTO r, CancellationToken ct = default)
    {
        var variante = Variante.Registrar(r.Nombre);
        await repo.AgregarVarianteAsync(variante, ct);
        return variante.Id;
    }

    public async Task ActualizarVarianteAsync(int id, ActualizarVarianteDTO r, CancellationToken ct = default)
    {
        var variante = await repo.ObtenerVarianteAsync(id, ct);
        variante.Actualizar(r.Nombre);
        if (r.Activo) variante.Activar(); else variante.Desactivar();
        await repo.ActualizarVarianteAsync(variante, ct);
    }

    // ── VarianteValor ────────────────────────────────────────────────────
    public async Task<List<VarianteValorDTO>> ListarValoresPorVarianteAsync(int idVariante, CancellationToken ct = default)
    {
        var lista = await repo.ListarValoresPorVarianteAsync(idVariante, ct);
        return lista.Select(x => new VarianteValorDTO(x.Id, x.IdVariante, x.Valor)).ToList();
    }

    public async Task<int> RegistrarVarianteValorAsync(RegistrarVarianteValorDTO r, CancellationToken ct = default)
    {
        var vv = VarianteValor.Registrar(r.IdVariante, r.Valor);
        await repo.AgregarVarianteValorAsync(vv, ct);
        return vv.Id;
    }

    public async Task ActualizarVarianteValorAsync(int id, ActualizarVarianteValorDTO r, CancellationToken ct = default)
    {
        var vv = await repo.ObtenerVarianteValorAsync(id, ct);
        vv.ActualizarValor(r.Valor);
        await repo.ActualizarVarianteValorAsync(vv, ct);
    }

    public async Task EliminarVarianteValorAsync(int id, CancellationToken ct = default) =>
        await repo.EliminarVarianteValorAsync(id, ct);
}
