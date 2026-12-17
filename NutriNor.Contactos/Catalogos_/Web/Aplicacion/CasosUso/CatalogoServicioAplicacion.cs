using NutriNor.Contactos.Catalogos_.Web.Aplicacion.DTOs;
using NutriNor.Contactos.Catalogos_.Web.Aplicacion.Ports;
using NutriNor.Contactos.Catalogos_.Web.Dominio.Entidad;
using NutriNor.Contactos.Catalogos_.Web.Dominio.Interface;

namespace NutriNor.Contactos.Catalogos_.Web.Aplicacion.CasosUso;

public class CatalogoServicioAplicacion(ICatalogoRepositorio catalogoRepositorio) : ICatalogoCasoUso
{
    // ── TipoDocumento ────────────────────────────────────────────────────
    public async Task<List<TipoDocumentoDTO>> ListarTiposDocumentoAsync(bool soloActivos = true, CancellationToken ct = default)
    {
        var lista = await catalogoRepositorio.ListarTiposDocumentoAsync(soloActivos, ct);
        return lista.Select(x => new TipoDocumentoDTO(x.Id, x.Nombre, x.CodigoSunat, x.Longitud, x.Activo)).ToList();
    }

    // ── Ubigeo ───────────────────────────────────────────────────────────
    public async Task<List<UbigeoDTO>> BuscarUbigeoAsync(string termino, CancellationToken ct = default)
    {
        var lista = await catalogoRepositorio.BuscarUbigeoAsync(termino, ct);
        return lista.Select(x => new UbigeoDTO(x.Id, x.Departamento, x.Provincia, x.Distrito)).ToList();
    }

    // ── CategoriaCliente ─────────────────────────────────────────────────
    public async Task<List<CategoriaClienteDTO>> ListarCategoriasClienteAsync(CancellationToken ct = default)
    {
        var lista = await catalogoRepositorio.ListarCategoriasClienteAsync(ct);
        return lista.Select(x => new CategoriaClienteDTO(x.Id, x.Nombre, x.IdPadre, x.Activo)).ToList();
    }

    public async Task<int> RegistrarCategoriaClienteAsync(RegistrarCategoriaClienteDTO r, CancellationToken ct = default)
    {
        var cat = CategoriaCliente.Registrar(r.Nombre, r.IdPadre);
        await catalogoRepositorio.AgregarCategoriaClienteAsync(cat, ct);
        return cat.Id;
    }

    public async Task ActualizarCategoriaClienteAsync(int id, ActualizarCategoriaClienteDTO r, CancellationToken ct = default)
    {
        var cat = await catalogoRepositorio.ObtenerCategoriaClienteAsync(id, ct);
        cat.Actualizar(r.Nombre, r.IdPadre);
        if (r.Activo) cat.Activar(); else cat.Desactivar();
        await catalogoRepositorio.ActualizarCategoriaClienteAsync(cat, ct);
    }

    // ── CategoriaProveedor ───────────────────────────────────────────────
    public async Task<List<CategoriaProveedorDTO>> ListarCategoriasProveedorAsync(CancellationToken ct = default)
    {
        var lista = await catalogoRepositorio.ListarCategoriasProveedorAsync(ct);
        return lista.Select(x => new CategoriaProveedorDTO(x.Id, x.Nombre, x.Activo)).ToList();
    }

    public async Task<int> RegistrarCategoriaProveedorAsync(RegistrarCategoriaProveedorDTO r, CancellationToken ct = default)
    {
        var cat = CategoriaProveedor.Registrar(r.Nombre);
        await catalogoRepositorio.AgregarCategoriaProveedorAsync(cat, ct);
        return cat.Id;
    }

    public async Task ActualizarCategoriaProveedorAsync(int id, ActualizarCategoriaProveedorDTO r, CancellationToken ct = default)
    {
        var cat = await catalogoRepositorio.ObtenerCategoriaProveedorAsync(id, ct);
        cat.Actualizar(r.Nombre);
        if (r.Activo) cat.Activar(); else cat.Desactivar();
        await catalogoRepositorio.ActualizarCategoriaProveedorAsync(cat, ct);
    }

    // ── Rol ──────────────────────────────────────────────────────────────
    public async Task<List<RolDTO>> ListarRolesAsync(CancellationToken ct = default)
    {
        var lista = await catalogoRepositorio.ListarRolesAsync(ct);
        return lista.Select(x => new RolDTO(x.Id, x.Nombre, x.Activo)).ToList();
    }

    public async Task<int> RegistrarRolAsync(RegistrarRolDTO r, CancellationToken ct = default)
    {
        var rol = Rol.Registrar(r.Nombre);
        await catalogoRepositorio.AgregarRolAsync(rol, ct);
        return rol.Id;
    }

    public async Task ActualizarRolAsync(int id, ActualizarRolDTO r, CancellationToken ct = default)
    {
        var rol = await catalogoRepositorio.ObtenerRolAsync(id, ct);
        rol.Actualizar(r.Nombre);
        if (r.Activo) rol.Activar(); else rol.Desactivar();
        await catalogoRepositorio.ActualizarRolAsync(rol, ct);
    }
}
