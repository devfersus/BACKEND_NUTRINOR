using NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.Ports;
using NutriNor.Almacen.MovimientoInventario_.Web.Dominio.Entidad;
using NutriNor.Almacen.MovimientoInventario_.Web.Dominio.Interface;
using NutriNor.Almacen.MovimientoInventario_.Web.Dominio.Excepciones;
using NutriNor.Compartido.Comun;

namespace NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.CasosUso;

public class MovimientoInventarioServicioAplicacion(IMovimientoInventarioRepositorio repositorio, IConversorUnidades conversor)
    : IMovimientoInventarioCasoUso
{
    public async Task<MovimientoInventarioDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var m = await repositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(m);
    }

    public async Task<RespuestaPaginada<MovimientoInventarioListadoDTO>> ListarAsync(
        FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await repositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<MovimientoInventarioListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<MovimientoInventarioListadoDTO>> ListarPorAlmacenAsync(int idAlmacen, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarPorAlmacenAsync(idAlmacen, ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<int> RegistrarAsync(RegistrarMovimientoInventarioDTO request, CancellationToken ct = default)
    {
        if (request.Detalles is null || request.Detalles.Count == 0)
            throw new MovimientoInventarioExcepcionDominio("Agregue al menos un producto al movimiento.");
        if (request.Detalles.Any(d => d.Cantidad <= 0))
            throw new MovimientoInventarioExcepcionDominio("Las cantidades deben ser mayores a cero.");
        var movimiento = MovimientoInventario.Registrar(
            request.IdTipoOperacion,
            request.IdMotivoMovimiento,
            request.IdAlmacenOrigen,
            request.IdAlmacenDestino,
            request.Fecha,
            request.NumeroDocumento,
            request.Observacion,
            request.IdOrigen,
            request.Origen,
            request.IdUsuario);

        foreach (var d in request.Detalles)
        {
            // El stock se mueve por la cantidad base: se calcula aquí y no se confía en la que llega
            var factor = await conversor.FactorAsync(d.IdProducto, d.IdUnidadMedida, ct);
            var detalle = DetalleMovimiento.Crear(
                d.NumeroItem,
                d.IdProducto,
                d.IdUnidadMedida,
                d.Cantidad,
                d.Cantidad * factor,
                d.CostoUnitario,
                d.IdProductoLote);
            movimiento.AgregarDetalle(detalle);
        }

        await repositorio.AgregarAsync(movimiento, ct);
        return movimiento.Id;
    }

    public async Task ActualizarAsync(int id, ActualizarMovimientoInventarioDTO request, CancellationToken ct = default)
    {
        var movimiento = await repositorio.ObtenerPorIdAsync(id, ct);
        movimiento.ActualizarNumeroDocumento(request.NumeroDocumento);
        movimiento.ActualizarObservacion(request.Observacion);
        await repositorio.ActualizarAsync(movimiento, ct);
    }

    public async Task AplicarAsync(int id, CancellationToken ct = default)
    {
        var movimiento = await repositorio.ObtenerPorIdAsync(id, ct);
        if (movimiento.Detalles.Count == 0)
            throw new MovimientoInventarioExcepcionDominio("El movimiento no tiene productos: no se puede aplicar.");
        movimiento.Aplicar();
        await repositorio.ActualizarAsync(movimiento, ct);
    }

    public async Task AnularAsync(int id, CancellationToken ct = default)
    {
        var movimiento = await repositorio.ObtenerPorIdAsync(id, ct);
        movimiento.Anular();
        await repositorio.ActualizarAsync(movimiento, ct);
    }

    // ── Mapeos privados ──────────────────────────────────────────────────
    private static MovimientoInventarioListadoDTO ToListadoDTO(MovimientoInventario m) =>
        new(m.Id, m.IdTipoOperacion, m.IdMotivoMovimiento, m.IdAlmacenOrigen, m.IdAlmacenDestino,
            m.Fecha, m.NumeroDocumento, m.Estado, m.Origen, m.FechaRegistro);

    private static MovimientoInventarioDetalleDTO ToDetalleDTO(MovimientoInventario m) =>
        new(m.Id,
            m.IdTipoOperacion,
            m.IdMotivoMovimiento,
            m.IdAlmacenOrigen,
            m.IdAlmacenDestino,
            m.Fecha,
            m.NumeroDocumento,
            m.Observacion,
            m.Estado,
            m.IdOrigen,
            m.Origen,
            m.IdUsuario,
            m.FechaRegistro,
            m.Detalles.Select(d => new DetalleMovimientoDTO(
                d.Id, d.NumeroItem, d.IdProducto, d.IdUnidadMedida,
                d.Cantidad, d.CantidadBase, d.CostoUnitario, d.IdProductoLote)).ToList());
}
