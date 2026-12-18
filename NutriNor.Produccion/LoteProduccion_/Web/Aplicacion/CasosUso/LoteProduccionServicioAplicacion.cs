using NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.Ports;
using NutriNor.Compartido.Comun;
using NutriNor.Produccion.FormulaBalanceado_.Web.Dominio.Interface;
using NutriNor.Produccion.LoteProduccion_.Web.Aplicacion.DTOs;
using NutriNor.Produccion.LoteProduccion_.Web.Aplicacion.Ports;
using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Entidad;
using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Excepciones;
using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Interface;

namespace NutriNor.Produccion.LoteProduccion_.Web.Aplicacion.CasosUso;

public class LoteProduccionServicioAplicacion(
    ILoteProduccionRepositorio       repositorio,
    IFormulaBalanceadoRepositorio    formulaRepositorio,
    IMovimientoInventarioCasoUso     movimientoService,
    IFuncionesBd                     funcionesBd) : ILoteProduccionCasoUso
{
    /// <summary>
    /// ID del TipoOperacion de SALIDA en la tabla tipo_operacion.
    /// Verificar que coincida con el registro en la base de datos.
    /// </summary>
    private const short TipoOperacionSalidaId = 29; // "SALIDA A PRODUCCIÓN"

    /// <summary>ID del TipoOperacion de ENTRADA del producto terminado.</summary>
    private const short TipoOperacionEntradaId = 10; // "ENTRADA DE PRODUCCIÓN"

    // ── Lote: Consultas ──────────────────────────────────────────────────

    public async Task<LoteProduccionDetalleDTO> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var lote = await repositorio.ObtenerPorIdAsync(id, ct);
        return ToDetalleDTO(lote);
    }

    public async Task<RespuestaPaginada<LoteProduccionListadoDTO>> ListarAsync(FiltroPaginado filtro, CancellationToken ct = default)
    {
        var pagina = await repositorio.ListarAsync(filtro, ct);
        return RespuestaPaginada<LoteProduccionListadoDTO>.Crear(
            pagina.Items.Select(ToListadoDTO).ToList(),
            pagina.Total,
            pagina.Pagina,
            pagina.TamanoPagina);
    }

    public async Task<List<LoteProduccionListadoDTO>> ListarPorEstadoAsync(string estado, CancellationToken ct = default)
    {
        var lista = await repositorio.ListarPorEstadoAsync(estado, ct);
        return lista.Select(ToListadoDTO).ToList();
    }

    // ── Lote: Comandos ───────────────────────────────────────────────────

    public async Task<int> RegistrarAsync(RegistrarLoteProduccionDTO request, CancellationToken ct = default)
    {
        var existeLote = await repositorio.ExisteNumeroLoteAsync(request.NumeroLote, null, ct);
        if (existeLote)
            throw new LoteProduccionExcepcionDominio(
                $"Ya existe un lote con el número '{request.NumeroLote}'.");

        var lote = LoteProduccion.Registrar(
            request.NumeroLote,
            request.IdProducto,
            request.IdAlmacen,
            request.CantidadPlanificada,
            request.FechaInicio,
            request.Observacion,
            request.IdUsuario);

        // Si se envía una fórmula, crear paso automático con sus insumos
        if (request.IdFormula.HasValue)
        {
            var formula = await formulaRepositorio.ObtenerPorIdAsync(request.IdFormula.Value, ct);
            var pasoFormula = PasoProduccion.Registrar(
                0,
                numeroPaso: 1,
                nombre: $"Preparación — {formula.Nombre}",
                descripcion: formula.Descripcion,
                idUsuario: request.IdUsuario);

            short numItem = 1;
            foreach (var insumo in formula.Insumos)
            {
                pasoFormula.MateriasPrimas.Add(PasoMateriaPrima.Registrar(
                    0,
                    insumo.IdProducto,
                    insumo.IdAlmacen,
                    insumo.IdUnidadMedida,
                    cantidadPlanificada: insumo.Cantidad,
                    costoUnitario: 0m));
                numItem++;
            }
            lote.Pasos.Add(pasoFormula);
        }

        // Pasos adicionales enviados en el request
        short numeroPaso = (short)(request.IdFormula.HasValue ? 2 : 1);
        foreach (var pasoDto in request.Pasos ?? [])
        {
            var paso = PasoProduccion.Registrar(
                0,
                pasoDto.NumeroPaso > 0 ? pasoDto.NumeroPaso : numeroPaso,
                pasoDto.Nombre,
                pasoDto.Descripcion,
                pasoDto.IdUsuario);

            AgregarDetallesPaso(paso, pasoDto);
            lote.Pasos.Add(paso);
            numeroPaso++;
        }

        await repositorio.AgregarAsync(lote, ct);
        return lote.IdLoteProduccion;
    }

    public async Task ActualizarAsync(int id, ActualizarLoteProduccionDTO request, CancellationToken ct = default)
    {
        var lote = await repositorio.ObtenerPorIdAsync(id, ct);
        lote.Actualizar(
            request.IdProducto,
            request.IdAlmacen,
            request.CantidadPlanificada,
            request.FechaInicio,
            request.FechaFin,
            request.Observacion);

        await repositorio.ActualizarAsync(lote, ct);
    }

    public async Task IniciarProcesoAsync(int id, CancellationToken ct = default)
    {
        var lote = await repositorio.ObtenerPorIdAsync(id, ct);
        lote.IniciarProceso();

        // Cambio de estado + salida de insumos en una sola transacción:
        // si falta stock de algún insumo, el lote sigue PLANIFICADO.
        await funcionesBd.EnTransaccionAsync(async () =>
        {
            await repositorio.ActualizarAsync(lote, ct);
            await DescontarStockInsumosAsync(lote, ct);
        }, ct);
    }

    public async Task CompletarAsync(int id, decimal cantidadProducida, decimal costoTotal, DateOnly fechaFin, CancellationToken ct = default)
    {
        if (cantidadProducida <= 0)
            throw new LoteProduccionExcepcionDominio("Ingrese la cantidad producida (mayor a cero).");
        if (costoTotal < 0)
            throw new LoteProduccionExcepcionDominio("El costo total no puede ser negativo.");

        var lote = await repositorio.ObtenerPorIdAsync(id, ct);

        await funcionesBd.EnTransaccionAsync(async () =>
        {
            // Si no se indica costo, se usa el costo de los insumos consumidos (kardex de las salidas del lote)
            if (costoTotal == 0)
                costoTotal = await funcionesBd.EscalarAsync<decimal>($"""
                    SELECT COALESCE(SUM(k.cantidad * k.precio_compra), 0) AS "Value"
                    FROM kardex k
                    JOIN movimiento_inventario m ON m.id_movimiento_inventario = k.id_origen
                    WHERE k.origen = 'SALIDA' AND k.tipo_movimiento = 'S'
                      AND m.origen = 'PRODUCCION' AND m.id_origen = {id} AND m.estado = 'APLICADO'
                    """, ct);

            lote.Completar(cantidadProducida, Math.Round(costoTotal, 2), fechaFin);
            await repositorio.ActualizarAsync(lote, ct);

            // Ingreso del producto terminado al almacén del lote
            var idUnidad = await funcionesBd.EscalarAsync<int>(
                $"SELECT id_unidad_medida AS \"Value\" FROM producto WHERE id_producto = {lote.IdProducto}", ct);
            var costoUnitario = Math.Round(costoTotal / cantidadProducida, 6);

            var entrada = new RegistrarMovimientoInventarioDTO(
                IdTipoOperacion:    TipoOperacionEntradaId,
                IdMotivoMovimiento: null,
                IdAlmacenOrigen:    null,
                IdAlmacenDestino:   lote.IdAlmacen,
                Fecha:              DateTime.Now,
                NumeroDocumento:    lote.NumeroLote,
                Observacion:        $"Producto terminado - Lote de producción {lote.NumeroLote}",
                IdOrigen:           lote.IdLoteProduccion,
                Origen:             "PRODUCCION",
                IdUsuario:          lote.IdUsuario,
                Detalles:
                [
                    new RegistrarDetalleMovimientoDTO(
                        NumeroItem:     1,
                        IdProducto:     lote.IdProducto,
                        IdUnidadMedida: idUnidad,
                        Cantidad:       cantidadProducida,
                        CantidadBase:   cantidadProducida,
                        CostoUnitario:  costoUnitario,
                        IdProductoLote: null)
                ]);

            var idMovimiento = await movimientoService.RegistrarAsync(entrada, ct);
            await movimientoService.AplicarAsync(idMovimiento, ct);
        }, ct);
    }

    public async Task AnularAsync(int id, CancellationToken ct = default)
    {
        var lote = await repositorio.ObtenerPorIdAsync(id, ct);
        lote.Anular();

        await funcionesBd.EnTransaccionAsync(async () =>
        {
            await repositorio.ActualizarAsync(lote, ct);

            // Devolver al almacén los insumos que salieron al iniciar el lote
            // (anular un movimiento APLICADO revierte su kardex en la BD)
            var movimientos = await funcionesBd.ListaAsync<int>($"""
                SELECT id_movimiento_inventario AS "Value"
                FROM movimiento_inventario
                WHERE origen = 'PRODUCCION' AND id_origen = {id} AND estado <> 'ANULADO'
                ORDER BY id_movimiento_inventario DESC
                """, ct);
            foreach (var idMov in movimientos)
                await movimientoService.AnularAsync(idMov, ct);
        }, ct);
    }

    // ── Pasos: Comandos ──────────────────────────────────────────────────

    public async Task<int> AgregarPasoAsync(int idLote, AgregarPasoProduccionDTO request, CancellationToken ct = default)
    {
        await repositorio.ObtenerPorIdAsync(idLote, ct);

        var paso = PasoProduccion.Registrar(
            idLote,
            request.NumeroPaso,
            request.Nombre,
            request.Descripcion,
            request.IdUsuario);

        AgregarDetallesPaso(paso, request);
        await repositorio.AgregarPasoAsync(paso, ct);
        return paso.IdPasoProduccion;
    }

    public async Task ActualizarPasoAsync(int idPaso, AgregarPasoProduccionDTO request, CancellationToken ct = default)
    {
        var paso = await repositorio.ObtenerPasoPorIdAsync(idPaso, ct);
        paso.Actualizar(request.Nombre, request.Descripcion);

        paso.MateriasPrimas.Clear();
        foreach (var mp in request.MateriasPrimas ?? [])
            paso.MateriasPrimas.Add(PasoMateriaPrima.Registrar(
                idPaso, mp.IdProducto, mp.IdAlmacen, mp.IdUnidadMedida,
                mp.CantidadPlanificada, mp.CostoUnitario));

        paso.Insumos.Clear();
        foreach (var ins in request.Insumos ?? [])
            paso.Insumos.Add(PasoInsumo.Registrar(
                idPaso, ins.Descripcion, ins.Cantidad, ins.CostoUnitario));

        paso.ProductosProcesados.Clear();
        foreach (var pp in request.ProductosProcesados ?? [])
            paso.ProductosProcesados.Add(PasoProductoProcesado.Registrar(
                idPaso, pp.IdProducto, pp.IdAlmacen, pp.IdUnidadMedida,
                pp.Cantidad, pp.IdProductoLote));

        await repositorio.ActualizarPasoAsync(paso, ct);
    }

    public async Task IniciarPasoAsync(int idPaso, CancellationToken ct = default)
    {
        var paso = await repositorio.ObtenerPasoPorIdAsync(idPaso, ct);
        paso.IniciarProceso();
        await repositorio.ActualizarPasoAsync(paso, ct);
    }

    public async Task CompletarPasoAsync(int idPaso, CancellationToken ct = default)
    {
        var paso = await repositorio.ObtenerPasoPorIdAsync(idPaso, ct);
        paso.Completar();
        await repositorio.ActualizarPasoAsync(paso, ct);
    }

    public async Task EliminarPasoAsync(int idPaso, CancellationToken ct = default)
    {
        var paso = await repositorio.ObtenerPasoPorIdAsync(idPaso, ct);
        await repositorio.EliminarPasoAsync(paso, ct);
    }

    // ── Stock: Jalado automático al iniciar lote ─────────────────────────

    private async Task DescontarStockInsumosAsync(LoteProduccion lote, CancellationToken ct)
    {
        // Recopilar todas las materias primas de todos los pasos
        var todasLasMaterias = lote.Pasos
            .SelectMany(p => p.MateriasPrimas)
            .Where(mp => mp.CantidadPlanificada > 0)
            .ToList();

        if (todasLasMaterias.Count == 0) return;

        // Crear un MovimientoInventario de SALIDA por cada almacén de origen
        var grupos = todasLasMaterias.GroupBy(mp => mp.IdAlmacen);

        foreach (var grupo in grupos)
        {
            var detalles = grupo
                .Select((mp, idx) => new RegistrarDetalleMovimientoDTO(
                    NumeroItem:    (short)(idx + 1),
                    IdProducto:    mp.IdProducto,
                    IdUnidadMedida: mp.IdUnidadMedida,
                    Cantidad:      mp.CantidadPlanificada,
                    CantidadBase:  mp.CantidadPlanificada, // RegistrarAsync la convierte a la unidad del producto
                    CostoUnitario: mp.CostoUnitario,
                    IdProductoLote: null))
                .ToList();

            var registrarDto = new RegistrarMovimientoInventarioDTO(
                IdTipoOperacion:    TipoOperacionSalidaId,
                IdMotivoMovimiento: null,
                IdAlmacenOrigen:    grupo.Key,
                IdAlmacenDestino:   null,
                Fecha:              DateTime.Now,
                NumeroDocumento:    lote.NumeroLote,
                Observacion:        $"Consumo de insumos - Lote de producción {lote.NumeroLote}",
                IdOrigen:           lote.IdLoteProduccion,
                Origen:             "PRODUCCION",
                IdUsuario:          lote.IdUsuario,
                Detalles:           detalles);

            var idMovimiento = await movimientoService.RegistrarAsync(registrarDto, ct);
            await movimientoService.AplicarAsync(idMovimiento, ct);
        }
    }

    // ── Mapeos privados ──────────────────────────────────────────────────

    private static LoteProduccionListadoDTO ToListadoDTO(LoteProduccion l) =>
        new(l.IdLoteProduccion,
            l.NumeroLote,
            l.IdProducto,
            l.IdAlmacen,
            l.CantidadPlanificada,
            l.CantidadProducida,
            l.FechaInicio,
            l.FechaFin,
            l.CostoTotal,
            l.Estado,
            l.FechaRegistro);

    private static LoteProduccionDetalleDTO ToDetalleDTO(LoteProduccion l) =>
        new(l.IdLoteProduccion,
            l.NumeroLote,
            l.IdProducto,
            l.IdAlmacen,
            l.CantidadPlanificada,
            l.CantidadProducida,
            l.FechaInicio,
            l.FechaFin,
            l.CostoTotal,
            l.Estado,
            l.Observacion,
            l.IdUsuario,
            l.FechaRegistro,
            l.Pasos.Select(ToPasoDetalleDTO).ToList());

    private static PasoProduccionDetalleDTO ToPasoDetalleDTO(PasoProduccion p) =>
        new(p.IdPasoProduccion,
            p.NumeroPaso,
            p.Nombre,
            p.Descripcion,
            p.FechaInicio,
            p.FechaFin,
            p.Estado,
            p.MateriasPrimas.Select(mp => new PasoMateriaPrimaDTO(
                mp.IdPasoMateriaPrima,
                mp.IdProducto,
                mp.IdAlmacen,
                mp.IdUnidadMedida,
                mp.CantidadPlanificada,
                mp.CantidadUsada,
                mp.CostoUnitario)).ToList(),
            p.Insumos.Select(i => new PasoInsumoDTO(
                i.IdPasoInsumo,
                i.Descripcion,
                i.Cantidad,
                i.CostoUnitario)).ToList(),
            p.ProductosProcesados.Select(pp => new PasoProductoProcesadoDTO(
                pp.IdPasoProductoProcesado,
                pp.IdProducto,
                pp.IdAlmacen,
                pp.IdUnidadMedida,
                pp.Cantidad,
                pp.IdProductoLote)).ToList());

    private static void AgregarDetallesPaso(PasoProduccion paso, AgregarPasoProduccionDTO dto)
    {
        foreach (var mp in dto.MateriasPrimas ?? [])
            paso.MateriasPrimas.Add(PasoMateriaPrima.Registrar(
                0, mp.IdProducto, mp.IdAlmacen, mp.IdUnidadMedida,
                mp.CantidadPlanificada, mp.CostoUnitario));

        foreach (var ins in dto.Insumos ?? [])
            paso.Insumos.Add(PasoInsumo.Registrar(
                0, ins.Descripcion, ins.Cantidad, ins.CostoUnitario));

        foreach (var pp in dto.ProductosProcesados ?? [])
            paso.ProductosProcesados.Add(PasoProductoProcesado.Registrar(
                0, pp.IdProducto, pp.IdAlmacen, pp.IdUnidadMedida,
                pp.Cantidad, pp.IdProductoLote));
    }
}
