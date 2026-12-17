-- 2026-12-17 (tarde): numero_documento de movimientos pasa de 10 a 30 caracteres.
-- Los lotes de producción usan su número (hasta 20) como documento de sus movimientos y fallaban con números de más de 10.
BEGIN;
DROP VIEW v_movimiento_inventario;
ALTER TABLE movimiento_inventario ALTER COLUMN numero_documento TYPE varchar(30);
CREATE VIEW v_movimiento_inventario AS
 SELECT m.id_movimiento_inventario AS id_movimiento,
    m.tipo_movimiento,
    m.numero_documento AS numero_movimiento,
    m.fecha,
    ao.nombre AS almacen_origen,
    ad.nombre AS almacen_destino,
    m.observacion AS motivo,
    mm.nombre AS motivo_catalogo,
    t.descripcion AS tipo_operacion,
        CASE
            WHEN m.aceptado THEN 'Aceptado'::text
            ELSE 'Anulado'::text
        END AS estado,
    COALESCE(sum(d.cantidad), 0::numeric) AS total_productos,
    COALESCE(sum(d.importe), 0::numeric) AS total_importe
   FROM movimiento_inventario m
     LEFT JOIN almacen ao ON ao.id_almacen = m.id_almacen_origen
     LEFT JOIN almacen ad ON ad.id_almacen = m.id_almacen_destino
     LEFT JOIN motivo_movimiento mm ON mm.id_motivo_movimiento = m.id_motivo_movimiento
     LEFT JOIN tipo_operacion t ON t.id_tipo_operacion = m.id_tipo_operacion
     LEFT JOIN detalle_movimiento d ON d.id_movimiento = m.id_movimiento_inventario
  GROUP BY m.id_movimiento_inventario, ao.nombre, ad.nombre, mm.nombre, t.descripcion;
COMMIT;
