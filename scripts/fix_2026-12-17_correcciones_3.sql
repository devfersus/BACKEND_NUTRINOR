-- Correcciones 17/12/2026 (parte 3)
BEGIN;

-- N8: correlativo de órdenes de compra por serie (antes era una secuencia global)
CREATE OR REPLACE FUNCTION fn_orden_compra_correlativo() RETURNS trigger
LANGUAGE plpgsql AS $$
BEGIN
    PERFORM pg_advisory_xact_lock(hashtext('orden_compra:' || NEW.serie));
    SELECT COALESCE(MAX(correlativo), 0) + 1 INTO NEW.correlativo
    FROM orden_compra WHERE serie = NEW.serie;
    RETURN NEW;
END;
$$;
DROP TRIGGER IF EXISTS tg_orden_compra_correlativo ON orden_compra;
CREATE TRIGGER tg_orden_compra_correlativo BEFORE INSERT ON orden_compra
    FOR EACH ROW EXECUTE FUNCTION fn_orden_compra_correlativo();

-- N11: motivos para mermas, desmedros y ajustes (los existentes se mantienen)
INSERT INTO motivo_movimiento (nombre, id_tipo_operacion)
SELECT v.nombre, v.tipo FROM (VALUES
    ('Vencimiento del producto', 22::smallint), ('Pérdida', 22), ('Deterioro', 22), ('Merma natural', 22),
    ('Vencimiento del producto', 18), ('Deterioro', 18), ('Contaminación', 18),
    ('Sobrante de inventario', 1), ('Faltante de inventario', 1)
) AS v(nombre, tipo)
WHERE NOT EXISTS (SELECT 1 FROM motivo_movimiento m WHERE m.nombre = v.nombre AND m.id_tipo_operacion = v.tipo);

COMMIT;
