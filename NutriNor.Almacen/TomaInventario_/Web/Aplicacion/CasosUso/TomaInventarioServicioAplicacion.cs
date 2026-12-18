using NutriNor.Almacen.TomaInventario_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.TomaInventario_.Web.Aplicacion.Ports;
using NutriNor.Almacen.TomaInventario_.Web.Dominio.Entidad;
using NutriNor.Almacen.TomaInventario_.Web.Dominio.Excepciones;
using NutriNor.Almacen.TomaInventario_.Web.Dominio.Interface;
using NutriNor.Compartido.Comun;

namespace NutriNor.Almacen.TomaInventario_.Web.Aplicacion.CasosUso;

public class TomaInventarioServicioAplicacion(ITomaInventarioRepositorio repositorio, IFuncionesBd funcionesBd)
    : ITomaInventarioCasoUso
{
    public async Task<TomaInventarioDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var t = await repositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(t);
    }

    public async Task<RespuestaPaginada<TomaInventarioListadoDTO>> ListarAsync(
        FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await repositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<TomaInventarioListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<TomaInventarioListadoDTO>> ListarPorAlmacenAsync(int idAlmacen, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarPorAlmacenAsync(idAlmacen, ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    public async Task<int> AbrirAsync(AbrirTomaInventarioDTO request, CancellationToken ct = default)
    {
        // Verificar que no haya una toma abierta para el mismo almacén
        var tomaAbierta = await repositorio.ObtenerAbiertaPorAlmacenAsync(request.IdAlmacen, ct);
        if (tomaAbierta is not null)
            throw new TomaInventarioExcepcionDominio($"Ya existe una toma de inventario abierta para el almacén {request.IdAlmacen}.");

        var toma = TomaInventario.Registrar(request.IdAlmacen, request.Observacion, request.IdUsuario);

        // Auto-poblar detalles con el stock actual del almacén
        var stocks = await repositorio.ObtenerStockAlmacenAsync(request.IdAlmacen, ct);
        foreach (var (idProducto, stock) in stocks)
        {
            var detalle = DetalleTomaInventario.Crear(0, idProducto, stock);
            toma.AgregarDetalle(detalle);
        }

        await repositorio.AgregarAsync(toma, ct);
        return toma.Id;
    }

    public async Task AgregarDetalleAsync(int idToma, AgregarDetalleTomaDTO request, CancellationToken ct = default)
    {
        var toma    = await repositorio.ObtenerPorIdAsync(idToma, ct);
        var detalle = DetalleTomaInventario.Crear(idToma, request.IdProducto, request.StockSistema);
        toma.AgregarDetalle(detalle);
        await repositorio.ActualizarAsync(toma, ct);
    }

    public async Task RegistrarConteoAsync(int idToma, RegistrarConteoDTO request, CancellationToken ct = default)
    {
        var toma = await repositorio.ObtenerPorIdAsync(idToma, ct);
        if (toma.Estado != "ABIERTA")
            throw new TomaInventarioExcepcionDominio("La toma de inventario está cerrada: no se puede registrar el conteo.");
        if (request.StockContado < 0)
            throw new TomaInventarioExcepcionDominio("La cantidad contada no puede ser negativa.");
        var detalle = toma.Detalles.FirstOrDefault(d => d.Id == request.IdDetalle)
            ?? throw new TomaInventarioExcepcionDominio($"El detalle {request.IdDetalle} no pertenece a la toma {idToma}.");
        if (detalle.Ajustado)
            throw new TomaInventarioExcepcionDominio("Ese producto ya fue ajustado: no se puede cambiar su conteo.");

        detalle.RegistrarConteo(request.StockContado);
        await repositorio.ActualizarAsync(toma, ct);
    }

    /// <summary>Registra varios conteos; agrega a la toma los productos que no estaban.</summary>
    public async Task RegistrarConteosAsync(int idToma, List<ConteoProductoDTO> conteos, CancellationToken ct = default)
    {
        var toma = await repositorio.ObtenerPorIdAsync(idToma, ct);
        if (toma.Estado != "ABIERTA")
            throw new TomaInventarioExcepcionDominio("La toma de inventario está cerrada: no se puede registrar el conteo.");
        foreach (var c in conteos)
        {
            var detalle = toma.Detalles.FirstOrDefault(d => d.IdProducto == c.IdProducto);
            if (detalle is null)
            {
                detalle = DetalleTomaInventario.Crear(idToma, c.IdProducto, c.StockSistema);
                toma.AgregarDetalle(detalle);
            }
            if (detalle.Ajustado)
                throw new TomaInventarioExcepcionDominio("Uno de los productos ya fue ajustado: no se puede cambiar su conteo.");
            detalle.RegistrarConteo(c.StockContado);
        }
        await repositorio.ActualizarAsync(toma, ct);
    }

    public async Task AjustarDetalleAsync(int idToma, int idDetalle, CancellationToken ct = default)
    {
        var toma = await repositorio.ObtenerPorIdAsync(idToma, ct);
        if (toma.Estado != "ABIERTA")
            throw new TomaInventarioExcepcionDominio("La toma de inventario está cerrada.");
        var detalle = toma.Detalles.FirstOrDefault(d => d.Id == idDetalle)
            ?? throw new TomaInventarioExcepcionDominio($"No se encontró el detalle con id {idDetalle} en la toma {idToma}.");
        if (detalle.StockContado is null)
            throw new TomaInventarioExcepcionDominio("No se puede ajustar un producto sin conteo registrado.");
        if (detalle.Ajustado)
            throw new TomaInventarioExcepcionDominio("Ese producto ya fue ajustado.");

        await funcionesBd.EnTransaccionAsync(async () =>
        {
            await AjustarAsync(toma, detalle, ct);
            await repositorio.ActualizarAsync(toma, ct);
        }, ct);
    }

    public async Task CerrarAsync(int id, CancellationToken ct = default)
    {
        var toma = await repositorio.ObtenerPorIdAsync(id, ct);
        if (toma.Estado != "ABIERTA")
            throw new TomaInventarioExcepcionDominio("Solo se puede cerrar una toma de inventario en estado ABIERTA.");
        var sinContar = toma.Detalles.Count(d => d.StockContado is null);
        if (sinContar > 0)
            throw new TomaInventarioExcepcionDominio(
                $"Faltan contar {sinContar} producto(s): registre el conteo de todos antes de cerrar la toma.");

        // Al cerrar se ajusta el stock de los productos con diferencia que aún no se ajustaron
        await funcionesBd.EnTransaccionAsync(async () =>
        {
            foreach (var d in toma.Detalles.Where(d => !d.Ajustado))
                await AjustarAsync(toma, d, ct);
            toma.Cerrar();
            await repositorio.ActualizarAsync(toma, ct);
        }, ct);
    }

    /// <summary>
    /// Lleva el stock del almacén a lo contado: registra en el kardex una entrada o salida
    /// de tipo AJUSTE por la diferencia contra el stock actual (el trigger del kardex actualiza el stock).
    /// </summary>
    private async Task AjustarAsync(TomaInventario toma, DetalleTomaInventario detalle, CancellationToken ct)
    {
        var contado = detalle.StockContado!.Value;
        var actual = (await funcionesBd.ListaAsync<decimal>(
            $"SELECT cantidad AS \"Value\" FROM stock_almacen WHERE id_producto = {detalle.IdProducto} AND id_almacen = {toma.IdAlmacen}", ct))
            .FirstOrDefault();
        var diferencia = contado - actual;
        if (diferencia != 0)
        {
            var tipo   = diferencia > 0 ? "E" : "S";
            var cant   = Math.Abs(diferencia);
            var glosa  = $"AJUSTE POR TOMA DE INVENTARIO {toma.Id} ({(diferencia > 0 ? "SOBRANTE" : "FALTANTE")})";
            await funcionesBd.EjecutarAsync($"""
                INSERT INTO kardex (id_producto, id_almacen, fecha_hora, tipo_movimiento, origen, id_origen, descripcion, cantidad, precio_compra)
                SELECT {detalle.IdProducto}, {toma.IdAlmacen}, now(), {tipo}, 'AJUSTE', {toma.Id}, {glosa}, {cant},
                       COALESCE((SELECT costo_promedio FROM producto WHERE id_producto = {detalle.IdProducto}), 0)
                """, ct);
        }
        toma.AgregarHistorial(HistorialTomaInventario.Registrar(toma.Id, detalle.IdProducto, actual, contado));
        detalle.MarcarAjustado();
    }

    // ── Mapeos privados ──────────────────────────────────────────────────
    private static TomaInventarioListadoDTO ToListadoDTO(TomaInventario t) =>
        new(t.Id, t.IdAlmacen, t.FechaInicio, t.FechaFin, t.Estado, t.FechaRegistro);

    private static TomaInventarioDetalleDTO ToDetalleDTO(TomaInventario t) =>
        new(t.Id,
            t.IdAlmacen,
            t.FechaInicio,
            t.FechaFin,
            t.Observacion,
            t.Estado,
            t.IdUsuario,
            t.FechaRegistro,
            t.Detalles.Select(d => new DetalleTomaInventarioDTO(
                d.Id, d.IdProducto, d.StockSistema, d.StockContado, d.Diferencia, d.Ajustado)).ToList(),
            t.Historial.Select(h => new HistorialTomaInventarioDTO(
                h.Id, h.IdTomaInventario, h.IdProducto, h.StockAntes, h.StockDespues, h.Fecha)).ToList());
}
