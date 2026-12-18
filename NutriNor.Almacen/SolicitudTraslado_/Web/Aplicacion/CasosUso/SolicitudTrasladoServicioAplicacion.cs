using NutriNor.Almacen.SolicitudTraslado_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.SolicitudTraslado_.Web.Aplicacion.Ports;
using NutriNor.Almacen.SolicitudTraslado_.Web.Dominio.Entidad;
using NutriNor.Almacen.SolicitudTraslado_.Web.Dominio.Interface;
using NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.Ports;
using NutriNor.Almacen.SolicitudTraslado_.Web.Dominio.Excepciones;
using NutriNor.Compartido.Comun;

namespace NutriNor.Almacen.SolicitudTraslado_.Web.Aplicacion.CasosUso;

public class SolicitudTrasladoServicioAplicacion(
    ISolicitudTrasladoRepositorio repositorio,
    IMovimientoInventarioCasoUso  movimientoService,
    IConversorUnidades            conversor,
    IFuncionesBd                  funcionesBd)
    : ISolicitudTrasladoCasoUso
{
    public async Task<SolicitudTrasladoDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var s = await repositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(s);
    }

    public async Task<RespuestaPaginada<SolicitudTrasladoListadoDTO>> ListarAsync(
        FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await repositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<SolicitudTrasladoListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<SolicitudTrasladoListadoDTO>> ListarPorAlmacenAsync(int idAlmacen, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarPorAlmacenAsync(idAlmacen, ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<List<SolicitudTrasladoListadoDTO>> ListarPorEstadoAsync(string estado, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarPorEstadoAsync(estado, ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<int> RegistrarAsync(RegistrarSolicitudTrasladoDTO request, CancellationToken ct = default)
    {
        var solicitud = SolicitudTraslado.Registrar(
            request.IdAlmacenOrigen,
            request.IdAlmacenDestino,
            request.FechaSolicitud,
            request.Observacion,
            request.IdUsuarioSolicita);

        foreach (var d in request.Detalles)
        {
            // Sin equivalencia no se podría completar el traslado: se avisa desde el registro
            await conversor.FactorAsync(d.IdProducto, d.IdUnidadMedida, ct);
            var detalle = DetalleSolicitudTraslado.Crear(
                d.NumeroItem,
                d.IdProducto,
                d.IdUnidadMedida,
                d.Cantidad);
            solicitud.AgregarDetalle(detalle);
        }

        await repositorio.AgregarAsync(solicitud, ct);
        return solicitud.Id;
    }

    public async Task AprobarAsync(int id, AprobarSolicitudTrasladoDTO request, CancellationToken ct = default)
    {
        var solicitud = await repositorio.ObtenerPorIdAsync(id, ct);
        solicitud.Aprobar(request.IdUsuarioAprueba);
        await repositorio.ActualizarAsync(solicitud, ct);
    }

    public async Task RechazarAsync(int id, RechazarSolicitudTrasladoDTO request, CancellationToken ct = default)
    {
        var solicitud = await repositorio.ObtenerPorIdAsync(id, ct);
        solicitud.Rechazar(request.IdUsuarioAprueba);
        await repositorio.ActualizarAsync(solicitud, ct);
    }

    public async Task CompletarAsync(int id, CompletarSolicitudTrasladoDTO request, CancellationToken ct = default)
    {
        const short TipoTransferencia = 36;
        var solicitud = await repositorio.ObtenerPorIdAsync(id, ct);
        if (solicitud.Estado != "APROBADO")
            throw new SolicitudTrasladoExcepcionDominio("Solo se puede completar una solicitud en estado APROBADO.");

        await funcionesBd.EnTransaccionAsync(async () =>
        {
            int idMovimiento;
            if (request.IdMovimientoInventario is > 0)
            {
                var mov = await movimientoService.ObtenerPorIdAsync(request.IdMovimientoInventario.Value, ct);
                if (mov.IdTipoOperacion != TipoTransferencia || mov.IdAlmacenOrigen != solicitud.IdAlmacenOrigen
                    || mov.IdAlmacenDestino != solicitud.IdAlmacenDestino)
                    throw new SolicitudTrasladoExcepcionDominio(
                        "El movimiento indicado no es una transferencia entre los almacenes de la solicitud.");
                if (mov.Estado != "APLICADO")
                    throw new SolicitudTrasladoExcepcionDominio("El movimiento indicado todavía no está aplicado.");
                idMovimiento = mov.Id;
            }
            else
            {
                // Crear y aplicar la transferencia con los productos de la solicitud
                var detalles = solicitud.Detalles
                    .OrderBy(d => d.NumeroItem)
                    .Select((d, i) => new RegistrarDetalleMovimientoDTO(
                        NumeroItem:     (short)(i + 1),
                        IdProducto:     d.IdProducto,
                        IdUnidadMedida: d.IdUnidadMedida,
                        Cantidad:       d.Cantidad,
                        CantidadBase:   d.Cantidad,
                        CostoUnitario:  0,
                        IdProductoLote: null))
                    .ToList();
                idMovimiento = await movimientoService.RegistrarAsync(new RegistrarMovimientoInventarioDTO(
                    IdTipoOperacion:    TipoTransferencia,
                    IdMotivoMovimiento: null,
                    IdAlmacenOrigen:    solicitud.IdAlmacenOrigen,
                    IdAlmacenDestino:   solicitud.IdAlmacenDestino,
                    Fecha:              DateTime.Now,
                    NumeroDocumento:    $"ST-{solicitud.Id}",
                    Observacion:        $"Traslado por la solicitud {solicitud.Id}",
                    IdOrigen:           solicitud.Id,
                    Origen:             "SOLICITUD_TRASLADO",
                    IdUsuario:          request.IdUsuario,
                    Detalles:           detalles), ct);
                await movimientoService.AplicarAsync(idMovimiento, ct);
            }

            solicitud.Completar(idMovimiento);
            await repositorio.ActualizarAsync(solicitud, ct);
        }, ct);
    }

    // ── Mapeos privados ──────────────────────────────────────────────────
    private static SolicitudTrasladoListadoDTO ToListadoDTO(SolicitudTraslado s) =>
        new(s.Id, s.IdAlmacenOrigen, s.IdAlmacenDestino, s.FechaSolicitud, s.Estado, s.FechaRegistro);

    private static SolicitudTrasladoDetalleDTO ToDetalleDTO(SolicitudTraslado s) =>
        new(s.Id,
            s.IdAlmacenOrigen,
            s.IdAlmacenDestino,
            s.FechaSolicitud,
            s.FechaAprobacion,
            s.Observacion,
            s.Estado,
            s.IdMovimientoInventario,
            s.IdUsuarioSolicita,
            s.IdUsuarioAprueba,
            s.FechaRegistro,
            s.Detalles.Select(d => new DetalleSolicitudTrasladoDTO(
                d.Id, d.NumeroItem, d.IdProducto, d.IdUnidadMedida, d.Cantidad)).ToList());
}
