using NutriNor.Compartido.Comun;
using NutriNor.Contactos.Empleado_.Web.Aplicacion.DTOs;
using NutriNor.Contactos.Empleado_.Web.Aplicacion.Ports;
using NutriNor.Contactos.Empleado_.Web.Dominio.Entidad;
using NutriNor.Contactos.Empleado_.Web.Dominio.Interface;

namespace NutriNor.Contactos.Empleado_.Web.Aplicacion.CasosUso;

public class EmpleadoServicioAplicacion(IEmpleadoRepositorio empleadoRepositorio, IFuncionesBd funcionesBd) : IEmpleadoCasoUso
{
    public async Task<EmpleadoDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var e = await empleadoRepositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(e);
    }

    public async Task<RespuestaPaginada<EmpleadoListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await empleadoRepositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<EmpleadoListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<EmpleadoListadoDTO>> ListarActivosAsync(CancellationToken ct = default)
    {
        var lista = await empleadoRepositorio.ListarActivosAsync(ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<int> RegistrarAsync(RegistrarEmpleadoDTO request, CancellationToken ct = default)
    {
        await ValidarAsync(0, request.NumeroDocumento, request.Correo, request.FechaNacimiento, ct);
        var empleado = Empleado.Registrar(
            request.Nombres,
            request.Apellidos,
            request.NumeroDocumento,
            request.Direccion,
            request.Correo,
            request.Telefono,
            request.IdRol,
            request.FechaNacimiento,
            request.Sexo);

        await empleadoRepositorio.AgregarAsync(empleado, ct);
        return empleado.Id;
    }

    public async Task ActualizarAsync(int id, ActualizarEmpleadoDTO request, CancellationToken ct = default)
    {
        await ValidarAsync(id, request.NumeroDocumento, request.Correo, request.FechaNacimiento, ct);
        var empleado = await empleadoRepositorio.ObtenerPorIdAsync(id, ct);
        empleado.Actualizar(
            request.Nombres,
            request.Apellidos,
            request.NumeroDocumento,
            request.Direccion,
            request.Correo,
            request.Telefono,
            request.IdRol,
            request.FechaNacimiento,
            request.Sexo,
            request.Imagen);

        await empleadoRepositorio.ActualizarAsync(empleado, ct);
    }

    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var empleado = await empleadoRepositorio.ObtenerPorIdAsync(id, ct);
        empleado.EliminarLogico();
        await empleadoRepositorio.ActualizarAsync(empleado, ct);
    }

    public async Task RestaurarAsync(int id, CancellationToken ct = default)
    {
        var empleado = await empleadoRepositorio.ObtenerPorIdAsync(id, ct);
        empleado.Restaurar();
        await empleadoRepositorio.ActualizarAsync(empleado, ct);
    }

    // ── Mapeos privados ──────────────────────────────────────────────────
    private static EmpleadoListadoDTO ToListadoDTO(Empleado e) =>
        new(e.Id, e.NombreCompleto, e.NumeroDocumento, e.Correo, e.Telefono, e.IdRol, e.Activo);

    private static EmpleadoDetalleDTO ToDetalleDTO(Empleado e) =>
        new(e.Id, e.Nombres, e.Apellidos, e.NombreCompleto, e.NumeroDocumento,
            e.Direccion, e.Correo, e.Telefono, e.IdRol, e.FechaNacimiento,
            e.Sexo, e.Imagen, e.Slug, e.Activo, e.FechaRegistro);

    private async Task ValidarAsync(int id, string? numero, string? correo, DateOnly? nacimiento, CancellationToken ct)
    {
        // El empleado no guarda tipo de documento: 8 dígitos se valida como DNI, otro valor como documento genérico
        var tipo = numero?.Trim().Length == 8 ? ValidadorDatos.TipoDni : (short)3;
        ValidadorDatos.ValidarDocumento(tipo, numero);
        ValidadorDatos.ValidarCorreo(correo);
        ValidadorDatos.ValidarFechaNacimiento(nacimiento);
        if (string.IsNullOrWhiteSpace(numero)) return;
        var n = numero.Trim();
        var existe = await funcionesBd.EscalarAsync<int>(
            $"SELECT count(*)::int AS \"Value\" FROM empleado WHERE trim(numero_documento) = {n} AND fecha_eliminacion IS NULL AND id_empleado <> {id}", ct);
        if (existe > 0)
            throw new ArgumentException($"Ya existe un empleado con el documento {n}.");
    }
}
