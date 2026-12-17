using NutriNor.Compartido.Comun;
using NutriNor.Contactos.Cliente_.Web.Aplicacion.DTOs;
using NutriNor.Contactos.Cliente_.Web.Aplicacion.Ports;
using NutriNor.Contactos.Cliente_.Web.Dominio.Entidad;
using NutriNor.Contactos.Cliente_.Web.Dominio.Interface;

namespace NutriNor.Contactos.Cliente_.Web.Aplicacion.CasosUso;

public class ClienteServicioAplicacion(IClienteRepositorio clienteRepositorio, IFuncionesBd funcionesBd) : IClienteCasoUso
{
    public async Task<ClienteDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var c = await clienteRepositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(c);
    }

    public async Task<RespuestaPaginada<ClienteListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await clienteRepositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<ClienteListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<ClienteListadoDTO>> ListarActivosAsync(CancellationToken ct = default)
    {
        var lista = await clienteRepositorio.ListarActivosAsync(ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<int> RegistrarAsync(RegistrarClienteDTO request, CancellationToken ct = default)
    {
        await ValidarAsync(0, request.IdTipoDocumento, request.NumeroDocumento, request.Correo, request.FechaNacimiento, request.CorreosAdicionales, ct);
        var cliente = Cliente.Registrar(
            request.NombreCompleto,
            request.IdTipoDocumento,
            request.NumeroDocumento,
            request.TipoCliente,
            request.Correo,
            request.Telefono,
            request.Direccion,
            request.Referencia,
            request.Ubigeo,
            request.EstadoCivil,
            request.Sexo,
            request.FechaNacimiento,
            request.Encargado,
            request.IdCategoriaCliente,
            request.IdSubcategoriaCliente,
            request.LineaCredito);

        foreach (var correo in request.CorreosAdicionales ?? [])
            cliente.Correos.Add(ClienteCorreo.Crear(0, correo));

        foreach (var dir in request.DireccionesAdicionales ?? [])
            cliente.Direcciones.Add(ClienteDireccion.Crear(0, dir));

        await clienteRepositorio.AgregarAsync(cliente, ct);
        return cliente.Id;
    }

    public async Task ActualizarAsync(int id, ActualizarClienteDTO request, CancellationToken ct = default)
    {
        await ValidarAsync(id, request.IdTipoDocumento, request.NumeroDocumento, request.Correo, request.FechaNacimiento, null, ct);
        var cliente = await clienteRepositorio.ObtenerPorIdAsync(id, ct);
        cliente.Actualizar(
            request.NombreCompleto,
            request.IdTipoDocumento,
            request.NumeroDocumento,
            request.TipoCliente,
            request.Correo,
            request.Telefono,
            request.Direccion,
            request.Referencia,
            request.Ubigeo,
            request.EstadoCivil,
            request.Sexo,
            request.FechaNacimiento,
            request.Encargado,
            request.IdCategoriaCliente,
            request.IdSubcategoriaCliente,
            request.LineaCredito,
            request.Imagen);

        await clienteRepositorio.ActualizarAsync(cliente, ct);
    }

    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var cliente = await clienteRepositorio.ObtenerPorIdAsync(id, ct);
        cliente.EliminarLogico();
        await clienteRepositorio.ActualizarAsync(cliente, ct);
    }

    public async Task RestaurarAsync(int id, CancellationToken ct = default)
    {
        var cliente = await clienteRepositorio.ObtenerPorIdAsync(id, ct);
        cliente.Restaurar();
        await clienteRepositorio.ActualizarAsync(cliente, ct);
    }

    // ── Mapeos privados ──────────────────────────────────────────────────
    private static ClienteListadoDTO ToListadoDTO(Cliente c) =>
        new(c.Id, c.NombreCompleto, c.NumeroDocumento, c.TipoCliente, c.Correo, c.Telefono, c.Activo);

    private static ClienteDetalleDTO ToDetalleDTO(Cliente c) =>
        new(c.Id,
            c.NombreCompleto,
            c.IdTipoDocumento,
            c.NumeroDocumento,
            c.TipoCliente,
            c.Correo,
            c.Telefono,
            c.Direccion,
            c.Referencia,
            c.Ubigeo,
            c.EstadoCivil,
            c.Sexo,
            c.FechaNacimiento,
            c.Encargado,
            c.IdCategoriaCliente,
            c.IdSubcategoriaCliente,
            c.LineaCredito,
            c.Imagen,
            c.Slug,
            c.Activo,
            c.FechaRegistro,
            c.Correos.Select(x => x.Correo).ToList(),
            c.Direcciones.Select(x => x.Direccion).ToList());

    private async Task ValidarAsync(int id, short idTipoDocumento, string? numero, string? correo, DateOnly? nacimiento,
                                    List<string>? correosAdicionales, CancellationToken ct)
    {
        ValidadorDatos.ValidarDocumento(idTipoDocumento, numero);
        ValidadorDatos.ValidarCorreo(correo);
        foreach (var c in correosAdicionales ?? []) ValidadorDatos.ValidarCorreo(c);
        ValidadorDatos.ValidarFechaNacimiento(nacimiento);
        if (string.IsNullOrWhiteSpace(numero)) return;
        var n = numero.Trim();
        var existe = await funcionesBd.EscalarAsync<int>(
            $"SELECT count(*)::int AS \"Value\" FROM cliente WHERE id_tipo_documento = {idTipoDocumento} AND trim(numero_documento) = {n} AND fecha_eliminacion IS NULL AND id_cliente <> {id}", ct);
        if (existe > 0)
            throw new ArgumentException($"Ya existe un cliente con el documento {n}.");
    }
}
