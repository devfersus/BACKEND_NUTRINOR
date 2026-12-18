using System.Runtime.CompilerServices;
using NutriNor.Compartido.Comun;
using NutriNor.Ventas.Reporte_.Web.Aplicacion.DTOs;
using NutriNor.Ventas.Reporte_.Web.Dominio.Interface;

namespace NutriNor.Ventas.Reporte_.Web.Infraestructura.Adaptador;

/// <summary>
/// Reportes calculados directamente en PostgreSQL (solo SELECT).
/// Cuentan las ventas emitidas (PENDIENTE o PAGADO) por fecha de emisión; no cuentan proformas,
/// ventas guardadas sin emitir ni eliminadas. Las notas de crédito restan.
/// </summary>
public class ReporteRepositorioSql(IFuncionesBd bd) : IReporteRepositorio
{
    // {0} = desde, {1} = hasta (siempre como parámetros SQL)

    /// <summary>
    /// Vendedor de una venta "v": el empleado elegido en la venta; si no se eligió,
    /// el usuario que la registró o la emitió (o el empleado ligado a ese usuario).
    /// </summary>
    private const string JoinVendedor = """
        LEFT JOIN LATERAL (
            SELECT c.id_usuario FROM comprobante_venta c
            WHERE c.id_venta = v.id_venta ORDER BY c.id_comprobante_venta LIMIT 1
        ) cv ON TRUE
        LEFT JOIN usuario  u ON u.id_usuario  = COALESCE(v.id_usuario, cv.id_usuario)
        LEFT JOIN empleado e ON e.id_empleado = COALESCE(v.id_empleado, u.id_empleado)
        """;

    private const string Ventas = """
        WITH ventas AS (
            SELECT v.*,
                   CASE WHEN v.id_tipo_comprobante = 4 THEN -1 ELSE 1 END AS signo,
                   -- una nota de crédito solo recupera el costo si devuelve el stock
                   CASE WHEN v.id_tipo_comprobante <> 4 THEN 1
                        WHEN COALESCE(m.devuelve_stock, FALSE) THEN -1 ELSE 0 END AS signo_costo
            FROM venta v
            LEFT JOIN motivo_nota_credito m ON m.id_motivo_nota_credito = v.id_motivo_nota_credito
            WHERE v.estado IN ('PENDIENTE', 'PAGADO')
              AND v.id_tipo_comprobante <> 6
              AND v.fecha_emision BETWEEN {0} AND {1}
        )
        """;

    private const string SqlVendedor = Ventas + """
        , costos AS (
            SELECT d.id_venta, SUM(d.cantidad_base * COALESCE(d.costo_unitario, 0)) AS costo
            FROM detalle_venta d JOIN ventas v ON v.id_venta = d.id_venta
            GROUP BY d.id_venta
        ), filas AS (
            SELECT e.id_empleado,
                   CASE WHEN e.id_empleado IS NULL THEN u.id_usuario END AS id_usuario,
                   COALESCE(e.nombre_completo, u.nombre, 'Sin vendedor') AS vendedor,
                   v.id_tipo_comprobante,
                   v.signo * v.total    * v.tipo_cambio AS total,
                   v.signo * v.subtotal * v.tipo_cambio AS neta,
                   v.signo_costo * COALESCE(c.costo, 0) AS costo
            FROM ventas v
            LEFT JOIN costos c ON c.id_venta = v.id_venta
        """ + "\n" + JoinVendedor + """

        )
        SELECT vendedor,
               (COUNT(*) FILTER (WHERE id_tipo_comprobante NOT IN (4, 5)))::int AS cantidad_ventas,
               ROUND(SUM(total), 2)                         AS total,
               ROUND(SUM(neta), 2)                          AS venta_neta,
               ROUND(SUM(costo), 2)                         AS costo,
               ROUND(SUM(neta), 2) - ROUND(SUM(costo), 2)   AS ganancia
        FROM filas
        GROUP BY id_empleado, id_usuario, vendedor
        ORDER BY 3 DESC, 1
        """;

    // Reparte el descuento global e impuestos por línea igual que fn_venta_recalcular
    private const string SqlProducto = Ventas + """
        , lineas AS (
            SELECT d.id_producto, d.cantidad_base, d.costo_unitario,
                   v.signo, v.signo_costo, v.tipo_cambio, v.igv_incluido, v.descuento_global,
                   ti.porcentaje / 100 AS tasa,
                   CASE WHEN a.es_gratuito THEN 0 ELSE d.importe END AS importe,
                   SUM(CASE WHEN a.es_gratuito THEN 0 ELSE d.importe END) OVER (PARTITION BY d.id_venta) AS cobrable
            FROM ventas v
            JOIN detalle_venta d  ON d.id_venta = v.id_venta
            JOIN afectacion_igv a ON a.id_afectacion_igv = d.id_afectacion_igv
            JOIN tipo_impuesto ti ON ti.id_tipo_impuesto = a.id_tipo_impuesto
        ), netas AS (
            SELECT *, CASE WHEN cobrable = 0 THEN 0 ELSE importe * (cobrable - descuento_global) / cobrable END AS imp
            FROM lineas
        ), filas AS (
            SELECT id_producto,
                   signo_costo * cantidad_base AS cantidad,
                   signo * tipo_cambio * ROUND(CASE WHEN igv_incluido THEN imp ELSE imp * (1 + tasa) END, 2) AS total,
                   signo * tipo_cambio * ROUND(CASE WHEN igv_incluido THEN imp / (1 + tasa) ELSE imp END, 2) AS neta,
                   signo_costo * cantidad_base * COALESCE(costo_unitario, 0) AS costo
            FROM netas
        )
        SELECT p.id_producto, p.descripcion AS producto, COALESCE(um.prefijo, um.descripcion) AS unidad,
               SUM(f.cantidad)                                  AS cantidad,
               ROUND(SUM(f.total), 2)                           AS total,
               ROUND(SUM(f.neta), 2)                            AS venta_neta,
               ROUND(SUM(f.costo), 2)                           AS costo,
               ROUND(SUM(f.neta), 2) - ROUND(SUM(f.costo), 2)   AS ganancia
        FROM filas f
        JOIN producto p       ON p.id_producto = f.id_producto
        JOIN unidad_medida um ON um.id_unidad_medida = p.id_unidad_medida
        GROUP BY p.id_producto, p.descripcion, um.prefijo, um.descripcion
        ORDER BY 5 DESC, 2
        """;

    // Salidas de almacén aplicadas por merma, desmedro, destrucción, ajuste o un motivo de pérdida,
    // y faltantes de tomas de inventario. El costo es el que registró el kardex al salir.
    private const string SqlPerdidas = """
        SELECT m.fecha::date AS fecha, m.numero_documento AS documento,
               COALESCE(mo.nombre, o.nombre, 'Pérdida') AS motivo,
               p.descripcion AS producto, al.nombre AS almacen, COALESCE(um.prefijo, um.descripcion) AS unidad,
               k.cantidad, ROUND(k.cantidad * k.precio_compra, 2) AS costo
        FROM movimiento_inventario m
        JOIN kardex k ON k.origen = 'SALIDA' AND k.tipo_movimiento = 'S' AND k.id_origen = m.id_movimiento_inventario
        JOIN producto p       ON p.id_producto = k.id_producto
        JOIN unidad_medida um ON um.id_unidad_medida = p.id_unidad_medida
        JOIN almacen al       ON al.id_almacen = k.id_almacen
        LEFT JOIN tipo_operacion o     ON o.id_tipo_operacion = m.id_tipo_operacion
        LEFT JOIN motivo_movimiento mo ON mo.id_motivo_movimiento = m.id_motivo_movimiento
        WHERE m.tipo_movimiento = 'S' AND m.estado = 'APLICADO'
          AND m.fecha >= {0} AND m.fecha < {1}::date + 1
          AND (o.codigo_sunat IN ('13', '14', '15', '28')
               OR mo.nombre ~* '(vencim|p[eé]rdida|deterioro|contaminaci|merma|faltante)')
        UNION ALL
        SELECT k.fecha_hora::date, 'TOMA ' || k.id_origen, 'Faltante en toma de inventario',
               p.descripcion, al.nombre, COALESCE(um.prefijo, um.descripcion),
               k.cantidad, ROUND(k.cantidad * k.precio_compra, 2)
        FROM kardex k
        JOIN producto p       ON p.id_producto = k.id_producto
        JOIN unidad_medida um ON um.id_unidad_medida = p.id_unidad_medida
        JOIN almacen al       ON al.id_almacen = k.id_almacen
        WHERE k.origen = 'AJUSTE' AND k.tipo_movimiento = 'S'
          AND k.descripcion LIKE 'AJUSTE POR TOMA DE INVENTARIO%'
          AND k.fecha_hora >= {0} AND k.fecha_hora < {1}::date + 1
        ORDER BY 1 DESC, 2, 4
        """;

    private const string SqlEliminadas = """
        SELECT v.id_venta AS id, v.numero_comprobante, v.fecha_emision, v.fecha_eliminacion,
               COALESCE(v.nombre_cliente, '—') AS cliente,
               COALESCE(e.nombre_completo, u.nombre, 'Sin vendedor') AS vendedor,
               EXISTS (SELECT 1 FROM comprobante_venta c WHERE c.id_venta = v.id_venta) AS estaba_emitida,
               ROUND(v.total * v.tipo_cambio, 2) AS total
        FROM venta v
        """ + "\n" + JoinVendedor + """

        WHERE v.estado = 'ELIMINADA' AND v.id_tipo_comprobante <> 6
          AND v.fecha_eliminacion >= {0} AND v.fecha_eliminacion < {1}::date + 1
        ORDER BY v.fecha_eliminacion DESC
        """;

    public Task<List<VentaVendedorDTO>> VentasPorVendedorAsync(DateOnly desde, DateOnly hasta, CancellationToken ct = default) =>
        Consultar<VentaVendedorDTO>(SqlVendedor, desde, hasta, ct);

    public Task<List<VentaProductoDTO>> VentasPorProductoAsync(DateOnly desde, DateOnly hasta, CancellationToken ct = default) =>
        Consultar<VentaProductoDTO>(SqlProducto, desde, hasta, ct);

    public Task<List<PerdidaDTO>> PerdidasAsync(DateOnly desde, DateOnly hasta, CancellationToken ct = default) =>
        Consultar<PerdidaDTO>(SqlPerdidas, desde, hasta, ct);

    public Task<List<VentaEliminadaDTO>> VentasEliminadasAsync(DateOnly desde, DateOnly hasta, CancellationToken ct = default) =>
        Consultar<VentaEliminadaDTO>(SqlEliminadas, desde, hasta, ct);

    private Task<List<T>> Consultar<T>(string sql, DateOnly desde, DateOnly hasta, CancellationToken ct) =>
        bd.ListaAsync<T>(FormattableStringFactory.Create(sql, desde, hasta), ct);
}
