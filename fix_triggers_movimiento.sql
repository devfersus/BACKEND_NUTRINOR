-- ============================================================
-- Fix: actualizar triggers de movimiento_inventario
-- - numero_movimiento → numero_documento
-- - fn_movimiento_numerar: deriva tipo_movimiento de id_tipo_operacion
-- ============================================================

-- ── 1. fn_movimiento_numerar ──────────────────────────────────────────────
-- Antes: usaba NEW.numero_movimiento y NEW.tipo_movimiento (precargado)
-- Ahora: usa NEW.numero_documento, deriva tipo_movimiento desde tipo_operacion
CREATE OR REPLACE FUNCTION public.fn_movimiento_numerar()
 RETURNS trigger
 LANGUAGE plpgsql
AS $function$
DECLARE
    v_tipo CHAR(1);
BEGIN
    -- Derivar tipo_movimiento desde tipo_operacion si no viene seteado
    IF (NEW.tipo_movimiento IS NULL OR NEW.tipo_movimiento = '')
       AND NEW.id_tipo_operacion IS NOT NULL THEN
        SELECT tipo_movimiento INTO v_tipo
          FROM tipo_operacion
         WHERE id_tipo_operacion = NEW.id_tipo_operacion;
        -- Mapear 'E' (Entrada) → 'I' para mantener compatibilidad con kardex
        NEW.tipo_movimiento := CASE v_tipo WHEN 'E' THEN 'I' ELSE v_tipo END;
    END IF;

    -- Autonumerar numero_documento si viene vacío
    IF NEW.numero_documento IS NULL OR NEW.numero_documento = '' THEN
        NEW.numero_documento := lpad(
            nextval(CASE NEW.tipo_movimiento
                WHEN 'I' THEN 'seq_numero_ingreso'
                WHEN 'S' THEN 'seq_numero_salida'
                ELSE          'seq_numero_traslado'
            END)::TEXT,
            10, '0'
        );
    END IF;
    RETURN NEW;
END;
$function$;

-- ── 2. fn_detalle_movimiento_kardex ───────────────────────────────────────
-- Antes: usaba m.numero_movimiento en los textos de kardex
-- Ahora: usa m.numero_documento
CREATE OR REPLACE FUNCTION public.fn_detalle_movimiento_kardex()
 RETURNS trigger
 LANGUAGE plpgsql
AS $function$
DECLARE
    m          movimiento_inventario%ROWTYPE;
    v_desc     VARCHAR(300);
    v_origen   VARCHAR(20);
    v_saldo    NUMERIC(12,4);
    v_producto VARCHAR(200);
BEGIN
    SELECT * INTO m FROM movimiento_inventario WHERE id_movimiento_inventario = NEW.id_movimiento;
    IF NOT m.aceptado THEN
        RAISE EXCEPTION 'El movimiento % está anulado', m.numero_documento;
    END IF;

    SELECT descripcion INTO v_producto FROM producto WHERE id_producto = NEW.id_producto;
    NEW.cantidad_base  := NEW.cantidad * fn_factor_unidad(NEW.id_producto, NEW.id_unidad_medida);
    SELECT COALESCE(MAX(cantidad), 0) INTO NEW.stock_anterior
      FROM stock_almacen WHERE id_producto = NEW.id_producto AND id_almacen = NEW.id_almacen;

    IF m.tipo_movimiento = 'I' THEN
        v_origen := 'ENTRADA';
        v_desc   := left('INGRESO ' || m.numero_documento || ' DEL PRODUCTO ' || v_producto || ' (' || COALESCE(m.observacion,'') || ')', 300);
        INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, fecha_hora, tipo_movimiento, origen, id_origen, descripcion, cantidad, precio_compra)
        VALUES (NEW.id_producto, NEW.id_almacen, NEW.id_producto_lote, m.fecha, 'E', v_origen, m.id_movimiento_inventario, v_desc,
                NEW.cantidad_base, NEW.costo_unitario * m.tipo_cambio / fn_factor_unidad(NEW.id_producto, NEW.id_unidad_medida))
        RETURNING existencia INTO v_saldo;
        IF m.cambiar_precio_compra THEN
            UPDATE producto SET precio_compra = NEW.costo_unitario * m.tipo_cambio / fn_factor_unidad(NEW.id_producto, NEW.id_unidad_medida)
            WHERE id_producto = NEW.id_producto;
        END IF;

    ELSIF m.tipo_movimiento = 'S' THEN
        v_origen := 'SALIDA';
        v_desc   := left('SALIDA ' || m.numero_documento || ' DEL PRODUCTO ' || v_producto || ' (' || COALESCE(m.observacion,'') || ')', 300);
        INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, fecha_hora, tipo_movimiento, origen, id_origen, descripcion, cantidad)
        VALUES (NEW.id_producto, NEW.id_almacen, NEW.id_producto_lote, m.fecha, 'S', v_origen, m.id_movimiento_inventario, v_desc, NEW.cantidad_base)
        RETURNING existencia INTO v_saldo;

    ELSE  -- T: traslado
        IF NEW.id_almacen <> m.id_almacen_origen THEN
            RAISE EXCEPTION 'En un traslado la línea debe salir del almacén de origen';
        END IF;
        v_desc := left('TRASLADO ' || m.numero_documento || ' DEL PRODUCTO ' || v_producto, 280);
        INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, fecha_hora, tipo_movimiento, origen, id_origen, descripcion, cantidad)
        VALUES (NEW.id_producto, m.id_almacen_origen, NEW.id_producto_lote, m.fecha, 'S', 'TRANSFERENCIA', m.id_movimiento_inventario, v_desc || ' (SALIDA)', NEW.cantidad_base)
        RETURNING existencia INTO v_saldo;
        INSERT INTO kardex (id_producto, id_almacen, fecha_hora, tipo_movimiento, origen, id_origen, descripcion, cantidad, precio_compra)
        SELECT NEW.id_producto, m.id_almacen_destino, m.fecha, 'E', 'TRANSFERENCIA', m.id_movimiento_inventario, v_desc || ' (ENTRADA)',
               NEW.cantidad_base, p.costo_promedio
          FROM producto p WHERE p.id_producto = NEW.id_producto;
        IF m.cambiar_precio_compra AND NEW.costo_unitario > 0 THEN
            UPDATE producto SET precio_compra = NEW.costo_unitario WHERE id_producto = NEW.id_producto;
        END IF;
        IF m.cambiar_precio_venta AND NEW.precio_venta IS NOT NULL THEN
            INSERT INTO producto_precio_almacen (id_producto, id_almacen, precio_venta)
            VALUES (NEW.id_producto, m.id_almacen_destino, NEW.precio_venta)
            ON CONFLICT (id_producto, id_almacen) DO UPDATE SET precio_venta = EXCLUDED.precio_venta;
        END IF;
    END IF;

    NEW.stock_nuevo := v_saldo;
    RETURN NEW;
END;
$function$;

-- ── 3. fn_movimiento_anular ───────────────────────────────────────────────
-- Antes: usaba NEW.numero_movimiento en textos de kardex
-- Ahora: usa NEW.numero_documento
CREATE OR REPLACE FUNCTION public.fn_movimiento_anular()
 RETURNS trigger
 LANGUAGE plpgsql
AS $function$
DECLARE
    d detalle_movimiento%ROWTYPE;
BEGIN
    IF OLD.aceptado AND NOT NEW.aceptado THEN
        NEW.fecha_anulacion := COALESCE(NEW.fecha_anulacion, now());
        FOR d IN SELECT * FROM detalle_movimiento WHERE id_movimiento = NEW.id_movimiento_inventario LOOP
            IF NEW.tipo_movimiento IN ('S','T') THEN
                INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, tipo_movimiento, origen, id_origen, descripcion, cantidad, precio_compra)
                SELECT d.id_producto, d.id_almacen, d.id_producto_lote, 'E', 'AJUSTE', NEW.id_movimiento_inventario,
                       'ANULACIÓN DEL MOVIMIENTO ' || NEW.numero_documento, d.cantidad_base, p.costo_promedio
                  FROM producto p WHERE p.id_producto = d.id_producto;
            END IF;
            IF NEW.tipo_movimiento IN ('I','T') THEN
                INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, tipo_movimiento, origen, id_origen, descripcion, cantidad)
                VALUES (d.id_producto,
                        CASE WHEN NEW.tipo_movimiento = 'I' THEN d.id_almacen ELSE NEW.id_almacen_destino END,
                        CASE WHEN NEW.tipo_movimiento = 'I' THEN d.id_producto_lote END,
                        'S', 'AJUSTE', NEW.id_movimiento_inventario,
                        'ANULACIÓN DEL MOVIMIENTO ' || NEW.numero_documento, d.cantidad_base);
            END IF;
        END LOOP;
    ELSIF NOT OLD.aceptado AND NEW.aceptado THEN
        RAISE EXCEPTION 'Un movimiento anulado no se puede reactivar';
    END IF;
    RETURN NEW;
END;
$function$;

SELECT 'Triggers actualizados correctamente.' AS resultado;
