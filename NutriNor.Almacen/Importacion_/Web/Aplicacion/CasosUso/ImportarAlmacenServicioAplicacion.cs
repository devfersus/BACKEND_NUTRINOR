using NutriNor.Almacen.Catalogos_.Web.Dominio.Interface;
using NutriNor.Almacen.Importacion_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.Importacion_.Web.Aplicacion.Ports;
using NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.MovimientoInventario_.Web.Aplicacion.Ports;
using NutriNor.Almacen.SolicitudTraslado_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.SolicitudTraslado_.Web.Aplicacion.Ports;
using NutriNor.Almacen.TomaInventario_.Web.Aplicacion.DTOs;
using NutriNor.Almacen.TomaInventario_.Web.Aplicacion.Ports;
using NutriNor.Compartido.Comun;
using NutriNor.Compartido.Importacion;
using static NutriNor.Compartido.Importacion.LectorCeldas;

namespace NutriNor.Almacen.Importacion_.Web.Aplicacion.CasosUso;

public class ImportarAlmacenServicioAplicacion(
    ICatalogosAlmacenRepositorio catalogos,
    IMovimientoInventarioCasoUso movimientos,
    ISolicitudTrasladoCasoUso solicitudes,
    ITomaInventarioCasoUso tomas,
    IFuncionesBd bd) : IImportarAlmacenCasoUso
{
    private const decimal MaximaCantidad = 99_999_999m;   // numeric(12,4)

    /// <summary>Una fila ya interpretada. `Clave` es el documento al que pertenece.</summary>
    private sealed class Linea<T>(int fila, string clave) where T : class
    {
        public int Fila { get; } = fila;
        public string Clave { get; } = clave;
        public List<string> Errores { get; } = [];
        public string? Titulo { get; set; }
        public string? Detalle { get; set; }
        public string? Existe { get; set; }
        public T? Datos { get; set; }
    }

    /// <summary>Un documento se guarda completo o no se guarda: si una de sus filas tiene errores, se omiten todas.</summary>
    private async Task<ResultadoImportacionDTO> TerminarAsync<T>(
        List<Linea<T>> lineas, bool soloValidar, string documentoConArticulo, Func<List<Linea<T>>, Task> guardar, CancellationToken ct)
        where T : class
    {
        var listos = new List<List<Linea<T>>>();
        foreach (var documento in lineas.GroupBy(l => l.Clave))
        {
            var nuevas = documento.Where(l => l.Existe is null).ToList();
            var filasConError = nuevas.Where(l => l.Errores.Count > 0).Select(l => l.Fila).ToList();
            if (filasConError.Count > 0)
                foreach (var l in nuevas.Where(l => l.Errores.Count == 0))
                    l.Errores.Add($"No se carga {documentoConArticulo} porque hay errores en la fila {string.Join(", ", filasConError.Take(5))}");
            else if (nuevas.Count > 0)
                listos.Add(nuevas);
        }

        if (!soloValidar && listos.Count > 0)
            await bd.EnTransaccionAsync(async () => { foreach (var documento in listos) await guardar(documento); }, ct);

        return new(soloValidar ? 0 : listos.Sum(d => d.Count), lineas.Select(l => new ResultadoFilaDTO(
            l.Fila, l.Titulo,
            l.Existe is not null ? "EXISTE" : l.Errores.Count > 0 ? "ERROR" : "NUEVO",
            l.Existe ?? (l.Errores.Count > 0 ? string.Join(". ", l.Errores) + "." : l.Detalle))).ToList());
    }

    private static void ValidarEquivalencia(decimal cantidad, decimal factor, List<string> errores)
    {
        if (cantidad * factor > MaximaCantidad) errores.Add("La cantidad es demasiado grande");
    }

    // ── Movimientos ──────────────────────────────────────────────────────
    private sealed record CabeceraMovimiento(
        DateOnly Fecha, short IdTipo, int? IdMotivo, int? IdOrigen, int? IdDestino, string? Observacion);
    private sealed record LineaMovimiento(CabeceraMovimiento Cabecera, string Numero, RegistrarDetalleMovimientoDTO Detalle);
    private sealed record DocumentoItem(string Tipo, string Numero, string Estado);

    public async Task<ResultadoImportacionDTO> ImportarMovimientosAsync(
        ImportarDTO<FilaMovimientoDTO> r, int? idUsuario, CancellationToken ct = default)
    {
        ValidarCantidadFilas(r);
        var catalogo = await CatalogoAlmacen.LeerAsync(bd, ct);
        var tipos    = await catalogos.ListarTiposOperacionAsync(ct);
        var motivos  = await catalogos.ListarMotivosAsync(true, ct);
        // El número es único por entrada, salida o traslado (uq_movimiento_tipo_numero)
        var registrados = (await bd.ListaAsync<DocumentoItem>(
                $"SELECT CASE tipo_movimiento WHEN 'I' THEN 'E' ELSE tipo_movimiento::text END AS tipo, numero_documento AS numero, estado FROM movimiento_inventario", ct))
            .GroupBy(d => (d.Tipo, SinTildes(d.Numero))).ToDictionary(g => g.Key, g => g.First().Estado);

        var cabeceras = new Dictionary<string, (int Fila, CabeceraMovimiento Datos)>();
        var lineas = r.Filas.Select(f =>
        {
            var errores = new List<string>();
            var numero = Texto(f.NumeroDocumento, "el N° de documento", 30, true, errores);
            var linea  = new Linea<LineaMovimiento>(f.Fila, numero is null ? $"fila|{f.Fila}" : SinTildes(numero));

            var fecha = Fecha(f.Fecha, "la fecha", errores);
            var nombreTipo = Limpiar(f.TipoOperacion);
            var tipo = tipos.FirstOrDefault(t => Igual(t.Nombre, nombreTipo));
            if (tipo is null) errores.Add(nombreTipo is null ? "Falta el tipo de operación" : $"No existe el tipo de operación {nombreTipo}");

            var nombreMotivo = Limpiar(f.Motivo);
            var motivo = motivos.FirstOrDefault(m => m.IdTipoOperacion == tipo?.Id && Igual(m.Nombre, nombreMotivo));
            if (nombreMotivo is not null && tipo is not null && motivo is null)
                errores.Add($"El motivo {nombreMotivo} no corresponde a {tipo.Nombre}");

            var mov     = tipo?.TipoMovimiento;
            var origen  = catalogo.Almacen(f.AlmacenOrigen,  "almacén de origen",  mov is 'S' or 'T', errores);
            var destino = catalogo.Almacen(f.AlmacenDestino, "almacén de destino", mov is 'E' or 'T', errores);
            if (mov == 'E' && origen is not null)  errores.Add("Una entrada no lleva almacén de origen");
            if (mov == 'S' && destino is not null) errores.Add("Una salida no lleva almacén de destino");
            if (mov == 'T' && origen is not null && origen == destino) errores.Add("El almacén de origen y el de destino son el mismo");

            var observacion = Texto(f.Observacion, "la observación", 255, false, errores);
            var producto    = catalogo.Producto(f.Producto, errores);
            var unidad      = producto is null ? null : catalogo.Unidad(f.Unidad, producto, errores);
            var cantidad    = NumeroPositivo(f.Cantidad, "la cantidad", errores);
            // Una entrada sin costo bajaría el costo promedio del producto: se pide escribirlo, aunque sea 0
            var costo       = Numero(f.CostoUnitario, "el costo unitario", mov == 'E', errores);
            if (unidad is not null) ValidarEquivalencia(cantidad, unidad.Value.Factor, errores);

            linea.Titulo = $"{numero ?? "Sin número"} - {producto?.Descripcion ?? Limpiar(f.Producto)}";
            if (tipo is not null && numero is not null
                && registrados.TryGetValue((tipo.TipoMovimiento.ToString(), linea.Clave), out var estado))
            {
                linea.Existe = $"El documento {numero} ya está registrado ({estado.ToLowerInvariant()}).";
                return linea;
            }

            if (errores.Count == 0)
            {
                var cabecera = new CabeceraMovimiento(fecha, tipo!.Id, motivo?.Id, origen, destino, observacion);
                if (!cabeceras.TryAdd(linea.Clave, (f.Fila, cabecera)) && cabeceras[linea.Clave].Datos != cabecera)
                    errores.Add($"La fecha, el tipo, el motivo, los almacenes y la observación deben ser iguales a los de la fila {cabeceras[linea.Clave].Fila}, que tiene el mismo documento");
                var (u, factor) = unidad!.Value;
                linea.Datos = new(cabecera, numero!, new(0, producto!.IdProducto, u.IdUnidadMedida, cantidad,
                    cantidad * factor, mov == 'E' ? costo : 0, null));
                var recorrido = mov switch
                {
                    'E' => $"Entra a {catalogo.NombreAlmacen(destino)}",
                    'S' => $"Sale de {catalogo.NombreAlmacen(origen)}",
                    _   => $"Pasa de {catalogo.NombreAlmacen(origen)} a {catalogo.NombreAlmacen(destino)}",
                };
                linea.Detalle = $"{recorrido}: {catalogo.Cantidad(cantidad, u, factor, producto)}"
                    + (mov == 'E' ? $" a S/ {CatalogoAlmacen.Numero(costo)}" : "") + $", {fecha:dd/MM/yyyy}.";
            }
            linea.Errores.AddRange(errores);
            return linea;
        }).ToList();

        return await TerminarAsync(lineas, r.SoloValidar, "el documento", async documento =>
        {
            var (cabecera, numero, _) = documento[0].Datos!;
            await movimientos.RegistrarAsync(new RegistrarMovimientoInventarioDTO(
                cabecera.IdTipo, cabecera.IdMotivo, cabecera.IdOrigen, cabecera.IdDestino,
                cabecera.Fecha.ToDateTime(TimeOnly.FromDateTime(DateTime.Now)), numero, cabecera.Observacion, null, null, idUsuario,
                documento.Select((l, i) => l.Datos!.Detalle with { NumeroItem = (short)(i + 1) }).ToList()), ct);
        }, ct);
    }

    // ── Solicitudes de traslado ──────────────────────────────────────────
    private sealed record LineaSolicitud(
        int IdOrigen, int IdDestino, DateOnly Fecha, string? Observacion, int IdProducto, int IdUnidad, decimal Cantidad);
    private sealed record SolicitudItem(
        int Id, int Origen, int Destino, DateOnly Fecha, string? Observacion, int IdProducto, decimal Cantidad);

    private static string ClaveSolicitud(int? origen, int? destino, DateOnly fecha, string? observacion) =>
        $"{origen}|{destino}|{fecha:yyyyMMdd}|{SinTildes(observacion ?? "")}";

    public async Task<ResultadoImportacionDTO> ImportarSolicitudesAsync(
        ImportarDTO<FilaSolicitudTrasladoDTO> r, int? idUsuario, CancellationToken ct = default)
    {
        ValidarCantidadFilas(r);
        var catalogo = await CatalogoAlmacen.LeerAsync(bd, ct);
        // Las solicitudes no tienen un número que el usuario escriba: se reconocen por sus datos y productos
        var registradas = (await bd.ListaAsync<SolicitudItem>($"""
                SELECT s.id_solicitud_traslado AS id, s.id_almacen_origen AS origen, s.id_almacen_destino AS destino,
                       s.fecha_solicitud AS fecha, s.observacion, d.id_producto, d.cantidad
                FROM solicitud_traslado s JOIN detalle_solicitud_traslado d ON d.id_solicitud_traslado = s.id_solicitud_traslado
                WHERE s.estado <> 'RECHAZADO' AND s.id_almacen_destino IS NOT NULL
                """, ct))
            .GroupBy(s => s.Id)
            .ToLookup(g => ClaveSolicitud(g.First().Origen, g.First().Destino, g.First().Fecha, g.First().Observacion),
                g => (Id: g.Key, Productos: g.Select(d => (d.IdProducto, d.Cantidad)).ToHashSet()));

        var vistos = new Dictionary<(string, int), int>();
        var lineas = r.Filas.Select(f =>
        {
            var errores = new List<string>();
            var origen  = catalogo.Almacen(f.AlmacenOrigen,  "almacén de origen",  true, errores);
            var destino = catalogo.Almacen(f.AlmacenDestino, "almacén de destino", true, errores);
            if (origen is not null && origen == destino) errores.Add("El almacén de origen y el de destino son el mismo");
            var fecha       = Fecha(f.Fecha, "la fecha", errores);
            var observacion = Texto(f.Observacion, "la observación", 255, false, errores);
            var clave       = errores.Count == 0 ? ClaveSolicitud(origen, destino, fecha, observacion) : null;

            var producto = catalogo.Producto(f.Producto, errores);
            var unidad   = producto is null ? null : catalogo.Unidad(f.Unidad, producto, errores);
            var cantidad = NumeroPositivo(f.Cantidad, "la cantidad", errores);
            if (unidad is not null) ValidarEquivalencia(cantidad, unidad.Value.Factor, errores);
            if (clave is not null && producto is not null && !vistos.TryAdd((clave, producto.IdProducto), f.Fila))
                errores.Add($"El producto se repite en la fila {vistos[(clave, producto.IdProducto)]} de la misma solicitud");

            var linea = new Linea<LineaSolicitud>(f.Fila, clave ?? $"fila|{f.Fila}")
            {
                Titulo = $"{Limpiar(f.AlmacenOrigen)} a {Limpiar(f.AlmacenDestino)} - {producto?.Descripcion ?? Limpiar(f.Producto)}",
            };
            if (errores.Count == 0)
            {
                var (u, factor) = unidad!.Value;
                // Se guarda ya convertida a la unidad del producto, para comparar con las solicitudes registradas
                linea.Datos = new(origen!.Value, destino!.Value, fecha, observacion,
                    producto!.IdProducto, producto.IdUnidadMedida, Math.Round(cantidad * factor, 4));
                linea.Detalle = $"{catalogo.Cantidad(cantidad, u, factor, producto)}, {fecha:dd/MM/yyyy}. " +
                    $"Hay {CatalogoAlmacen.Numero(catalogo.Stock(producto.IdProducto, origen.Value))} en {catalogo.NombreAlmacen(origen)}.";
            }
            linea.Errores.AddRange(errores);
            return linea;
        }).ToList();

        foreach (var grupo in lineas.GroupBy(l => l.Clave).Where(g => g.All(l => l.Errores.Count == 0)))
        {
            var productos = grupo.Select(l => (l.Datos!.IdProducto, l.Datos.Cantidad)).ToHashSet();
            var igual = registradas[grupo.Key].Where(s => s.Productos.SetEquals(productos)).Select(s => (int?)s.Id).FirstOrDefault();
            if (igual is null) continue;
            foreach (var l in grupo)
                l.Existe = $"Ya hay una solicitud igual (#{igual}). Si es otra, escriba una observación distinta.";
        }

        return await TerminarAsync(lineas, r.SoloValidar, "la solicitud", async documento =>
        {
            var c = documento[0].Datos!;
            await solicitudes.RegistrarAsync(new RegistrarSolicitudTrasladoDTO(
                c.IdOrigen, c.IdDestino, c.Fecha, c.Observacion, idUsuario,
                documento.Select((l, i) => new RegistrarDetalleSolicitudTrasladoDTO(
                    (short)(i + 1), l.Datos!.IdProducto, l.Datos.IdUnidad, l.Datos.Cantidad)).ToList()), ct);
        }, ct);
    }

    // ── Tomas de inventario ──────────────────────────────────────────────
    private sealed record LineaConteo(int IdAlmacen, ConteoProductoDTO Conteo, string? Observacion);

    public async Task<ResultadoImportacionDTO> ImportarConteosAsync(
        ImportarDTO<FilaConteoDTO> r, int? idUsuario, CancellationToken ct = default)
    {
        ValidarCantidadFilas(r);
        var catalogo = await CatalogoAlmacen.LeerAsync(bd, ct);

        // Si el almacén ya tiene una toma abierta, los conteos van a esa
        var abiertas = new Dictionary<int, TomaInventarioDetalleDTO>();
        foreach (var id in await bd.ListaAsync<int>(
                     $"SELECT id_toma_inventario AS \"Value\" FROM toma_inventario WHERE estado = 'ABIERTA' ORDER BY 1 DESC", ct))
        {
            var toma = await tomas.ObtenerPorIdAsync(id, ct);
            abiertas[toma.IdAlmacen] = toma;
        }

        var vistos = new Dictionary<(int, int), int>();
        var lineas = r.Filas.Select(f =>
        {
            var errores     = new List<string>();
            var almacen     = catalogo.Almacen(f.Almacen, "almacén", true, errores);
            var producto    = catalogo.Producto(f.Producto, errores, almacen);
            var contado     = Numero(f.Cantidad, "la cantidad contada", true, errores);
            var observacion = Texto(f.Observacion, "la observación", 255, false, errores);
            if (almacen is not null && producto is not null && !vistos.TryAdd((almacen.Value, producto.IdProducto), f.Fila))
                errores.Add($"El producto se repite en la fila {vistos[(almacen.Value, producto.IdProducto)]}");

            var linea = new Linea<LineaConteo>(f.Fila, almacen is null ? $"fila|{f.Fila}" : $"{almacen}")
            {
                Titulo = $"{Limpiar(f.Almacen)} - {producto?.Descripcion ?? Limpiar(f.Producto)}",
            };
            if (errores.Count == 0)
            {
                var toma   = abiertas.GetValueOrDefault(almacen!.Value);
                var previo = toma?.Detalles.FirstOrDefault(d => d.IdProducto == producto!.IdProducto);
                if (previo?.StockContado is not null)
                    linea.Existe = $"La toma #{toma!.Id} ya tiene contado {CatalogoAlmacen.Numero(previo.StockContado.Value)}. Para cambiarlo, hágalo en la toma.";

                var sistema    = previo?.StockSistema ?? catalogo.Stock(producto!.IdProducto, almacen.Value);
                var diferencia = contado - sistema;
                linea.Datos   = new(almacen.Value, new(producto!.IdProducto, sistema, contado), observacion);
                linea.Detalle = $"Sistema {CatalogoAlmacen.Numero(sistema)}, contado {CatalogoAlmacen.Numero(contado)} {catalogo.UnidadDe(producto).Descripcion}, "
                    + $"diferencia {(diferencia > 0 ? "+" : "")}{CatalogoAlmacen.Numero(diferencia)}. "
                    + (toma is null ? "Se abrirá una toma nueva." : $"Va a la toma abierta #{toma.Id}.");
            }
            linea.Errores.AddRange(errores);
            return linea;
        }).ToList();

        return await TerminarAsync(lineas, r.SoloValidar, "el conteo de este almacén", async documento =>
        {
            var idAlmacen = documento[0].Datos!.IdAlmacen;
            var idToma = abiertas.GetValueOrDefault(idAlmacen)?.Id ?? await tomas.AbrirAsync(new AbrirTomaInventarioDTO(
                idAlmacen, documento.Select(l => l.Datos!.Observacion).FirstOrDefault(o => o is not null), idUsuario), ct);
            await tomas.RegistrarConteosAsync(idToma, documento.Select(l => l.Datos!.Conteo).ToList(), ct);
        }, ct);
    }
}
