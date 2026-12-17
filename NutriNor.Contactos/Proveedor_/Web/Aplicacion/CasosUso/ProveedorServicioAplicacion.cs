using NutriNor.Compartido.Comun;
using NutriNor.Contactos.Proveedor_.Web.Aplicacion.DTOs;
using NutriNor.Contactos.Proveedor_.Web.Aplicacion.Ports;
using NutriNor.Contactos.Proveedor_.Web.Dominio.Entidad;
using NutriNor.Contactos.Proveedor_.Web.Dominio.Interface;

namespace NutriNor.Contactos.Proveedor_.Web.Aplicacion.CasosUso;

public class ProveedorServicioAplicacion(IProveedorRepositorio proveedorRepositorio, IFuncionesBd funcionesBd) : IProveedorCasoUso
{
    public async Task<ProveedorDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var p = await proveedorRepositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(p);
    }

    public async Task<RespuestaPaginada<ProveedorListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await proveedorRepositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<ProveedorListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<ProveedorListadoDTO>> ListarActivosAsync(CancellationToken ct = default)
    {
        var lista = await proveedorRepositorio.ListarActivosAsync(ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<int> RegistrarAsync(RegistrarProveedorDTO request, CancellationToken ct = default)
    {
        await ValidarAsync(0, request.IdTipoDocumento, request.NumeroDocumento, request.Correo, ct);
        var proveedor = Proveedor.Registrar(
            request.RazonSocial,
            request.IdTipoDocumento,
            request.NumeroDocumento,
            request.Direccion,
            request.Telefono,
            request.Correo,
            request.IdCategoriaProveedor,
            request.IdEmpleado);

        await proveedorRepositorio.AgregarAsync(proveedor, ct);
        return proveedor.Id;
    }

    public async Task ActualizarAsync(int id, ActualizarProveedorDTO request, CancellationToken ct = default)
    {
        await ValidarAsync(id, request.IdTipoDocumento, request.NumeroDocumento, request.Correo, ct);
        var proveedor = await proveedorRepositorio.ObtenerPorIdAsync(id, ct);
        proveedor.Actualizar(
            request.RazonSocial,
            request.IdTipoDocumento,
            request.NumeroDocumento,
            request.Direccion,
            request.Telefono,
            request.Correo,
            request.IdCategoriaProveedor,
            request.IdEmpleado);

        await proveedorRepositorio.ActualizarAsync(proveedor, ct);
    }

    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var proveedor = await proveedorRepositorio.ObtenerPorIdAsync(id, ct);
        proveedor.EliminarLogico();
        await proveedorRepositorio.ActualizarAsync(proveedor, ct);
    }

    public async Task RestaurarAsync(int id, CancellationToken ct = default)
    {
        var proveedor = await proveedorRepositorio.ObtenerPorIdAsync(id, ct);
        proveedor.Restaurar();
        await proveedorRepositorio.ActualizarAsync(proveedor, ct);
    }

    // ── Mapeos privados ──────────────────────────────────────────────────
    private static ProveedorListadoDTO ToListadoDTO(Proveedor p) =>
        new(p.Id, p.RazonSocial, p.NumeroDocumento, p.Telefono, p.Correo, p.Activo);

    private static ProveedorDetalleDTO ToDetalleDTO(Proveedor p) =>
        new(p.Id, p.RazonSocial, p.IdTipoDocumento, p.NumeroDocumento,
            p.Direccion, p.Telefono, p.Correo, p.IdCategoriaProveedor,
            p.IdEmpleado, p.Activo, p.FechaRegistro);

    private async Task ValidarAsync(int id, short idTipoDocumento, string? numero, string? correo, CancellationToken ct)
    {
        ValidadorDatos.ValidarDocumento(idTipoDocumento, numero);
        ValidadorDatos.ValidarCorreo(correo);
        if (string.IsNullOrWhiteSpace(numero)) return;
        var n = numero.Trim();
        var existe = await funcionesBd.EscalarAsync<int>(
            $"SELECT count(*)::int AS \"Value\" FROM proveedor WHERE id_tipo_documento = {idTipoDocumento} AND trim(numero_documento) = {n} AND fecha_eliminacion IS NULL AND id_proveedor <> {id}", ct);
        if (existe > 0)
            throw new ArgumentException($"Ya existe un proveedor con el documento {n}.");
    }
}
