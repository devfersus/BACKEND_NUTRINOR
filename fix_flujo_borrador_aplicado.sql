-- ============================================================
-- Fix: flujo BORRADOR → APLICADO → ANULADO
-- Problemas:
--   1. aceptado DEFAULT true → kardex se dispara al insertar
--   2. detalle_movimiento.id_almacen NOT NULL sin default
--   3. fn_detalle_movimiento_kardex no derive id_almacen
-- ============================================================

-- ── 1. Cambiar aceptado a DEFAULT false ───────────────────────
--       (movimientos nuevos empiezan sin kardex hasta ser APLICADOS)
ALTER TABLE movimiento_inventario ALTER COLUMN aceptado SET DEFAULT FALSE;

-- Marcar como no aceptados los que están en BORRADOR
UPDATE movimiento_inventario SET aceptado = FALSE WHERE estado = 'BORRADOR';

-- ── 2. observacion: permitir NULL (EF Core no siempre la envía) ─
ALTER TABLE movimiento_inventario ALTER COLUMN observacion DROP NOT NULL;

-- ── 3. id_almacen en detalle: permitir NULL (el trigger lo deriva) ──
ALTER TABLE detalle_movimiento ALTER COLUMN id_almacen DROP NOT NULL;

-- ── 4. Actualizar fn_detalle_movimiento_kardex ────────────────
--       - Deriva id_almacen del movimiento si viene NULL
--       - Salta kardex si movimiento no está aceptado (BORRADOR)
CREATE OR REPLACE FUNCTION public.fn_detalle_movimiento_kardex()
RETURNS trigger
LANGUAGE plpgsql
AS $function$
DECLARE
    m          movimiento_inventario%ROWTYPE;
    v_desc     VARCHAR(300);
    v_saldo    NUMERIC(12,4);
    v_producto VARCHAR(200);
BEGIN
    SELECT * INTO m
    FROM movimiento_inventario
    WHERE id_movimiento_inventario = NEW.id_movimiento;

    -- Derivar id_almacen desde cabecera si no viene seteado
    IF NEW.id_almacen IS NULL THEN
        NEW.id_almacen := CASE m.tipo_movimiento
            WHEN 'I' THEN m.id_almacen_destino
            WHEN 'S' THEN m.id_almacen_origen
            ELSE          m.id_almacen_origen   -- T: sale del origen
        END;
    END IF;

    -- Si el movimiento no está aceptado (BORRADOR), solo setear id_almacen y retornar
    IF m.aceptado IS NOT TRUE THEN
        RETURN NEW;
    END IF;

    -- ── Movimiento aceptado: actualizar kardex ────────────────
    SELECT descripcion INTO v_producto FROM producto WHERE id_producto = NEW.id_producto;
    NEW.cantidad_base := NEW.cantidad * fn_factor_unidad(NEW.id_producto, NEW.id_unidad_medida);

    IF m.tipo_movimiento = 'I' THEN
        v_desc := left('INGRESO ' || m.numero_documento || ' - ' || COALESCE(v_producto, ''), 300);
        INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, fecha_hora,
                            tipo_movimiento, origen, id_origen, descripcion, cantidad, precio_compra)
        VALUES (NEW.id_producto, NEW.id_almacen, NEW.id_producto_lote, m.fecha,
                'E', 'ENTRADA', m.id_movimiento_inventario, v_desc,
                NEW.cantidad_base,
                NEW.costo_unitario * m.tipo_cambio / NULLIF(fn_factor_unidad(NEW.id_producto, NEW.id_unidad_medida), 0))
        RETURNING existencia INTO v_saldo;

        IF m.cambiar_precio_compra THEN
            UPDATE producto
               SET precio_compra = NEW.costo_unitario * m.tipo_cambio
                                   / NULLIF(fn_factor_unidad(NEW.id_producto, NEW.id_unidad_medida), 0)
             WHERE id_producto = NEW.id_producto;
        END IF;

    ELSIF m.tipo_movimiento = 'S' THEN
        v_desc := left('SALIDA ' || m.numero_documento || ' - ' || COALESCE(v_producto, ''), 300);
        INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, fecha_hora,
                            tipo_movimiento, origen, id_origen, descripcion, cantidad)
        VALUES (NEW.id_producto, NEW.id_almacen, NEW.id_producto_lote, m.fecha,
                'S', 'SALIDA', m.id_movimiento_inventario, v_desc, NEW.cantidad_base)
        RETURNING existencia INTO v_saldo;

    ELSE  -- T: traslado
        v_desc := left('TRASLADO ' || m.numero_documento || ' - ' || COALESCE(v_producto, ''), 280);
        INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, fecha_hora,
                            tipo_movimiento, origen, id_origen, descripcion, cantidad)
        VALUES (NEW.id_producto, m.id_almacen_origen, NEW.id_producto_lote, m.fecha,
                'S', 'TRANSFERENCIA', m.id_movimiento_inventario, v_desc || ' (SALIDA)', NEW.cantidad_base)
        RETURNING existencia INTO v_saldo;

        INSERT INTO kardex (id_producto, id_almacen, fecha_hora,
                            tipo_movimiento, origen, id_origen, descripcion, cantidad, precio_compra)
        SELECT NEW.id_producto, m.id_almacen_destino, m.fecha,
               'E', 'TRANSFERENCIA', m.id_movimiento_inventario, v_desc || ' (ENTRADA)',
               NEW.cantidad_base, p.costo_promedio
          FROM producto p WHERE p.id_producto = NEW.id_producto;
    END IF;

    NEW.stock_nuevo := v_saldo;
    RETURN NEW;
END
$function$;

-- ── 5. Crear trigger BEFORE UPDATE para sincronizar estado → aceptado
--       y ejecutar kardex al APLICAR desde EF Core ───────────────────
CREATE OR REPLACE FUNCTION fn_movimiento_estado_sync()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
DECLARE
    d          detalle_movimiento%ROWTYPE;
    v_almacen  INTEGER;
    v_producto VARCHAR(200);
    v_desc     VARCHAR(300);
BEGIN
    -- ── APLICAR: estado → APLICADO y aun no aceptado ─────────
    IF NEW.estado = 'APLICADO' AND NOT COALESCE(OLD.aceptado, FALSE) THEN
        NEW.aceptado := TRUE;

        -- Procesar kardex para cada línea de detalle
        FOR d IN
            SELECT * FROM detalle_movimiento
            WHERE id_movimiento = NEW.id_movimiento_inventario
        LOOP
            -- Derivar almacen de la línea si no está seteado
            v_almacen := COALESCE(d.id_almacen,
                CASE NEW.tipo_movimiento
                    WHEN 'I' THEN NEW.id_almacen_destino
                    WHEN 'S' THEN NEW.id_almacen_origen
                    ELSE          NEW.id_almacen_origen
                END);

            IF d.id_almacen IS NULL THEN
                UPDATE detalle_movimiento
                   SET id_almacen = v_almacen
                 WHERE id_detalle_movimiento = d.id_detalle_movimiento;
            END IF;

            SELECT descripcion INTO v_producto FROM producto WHERE id_producto = d.id_producto;

            IF NEW.tipo_movimiento = 'I' THEN
                v_desc := left('INGRESO ' || NEW.numero_documento || ' - ' || COALESCE(v_producto,''), 300);
                INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, fecha_hora,
                                    tipo_movimiento, origen, id_origen, descripcion, cantidad, precio_compra)
                VALUES (d.id_producto, v_almacen, d.id_producto_lote, NEW.fecha,
                        'E', 'ENTRADA', NEW.id_movimiento_inventario, v_desc,
                        d.cantidad_base,
                        d.costo_unitario * NEW.tipo_cambio
                        / NULLIF(fn_factor_unidad(d.id_producto, d.id_unidad_medida), 0));

                IF NEW.cambiar_precio_compra THEN
                    UPDATE producto
                       SET precio_compra = d.costo_unitario * NEW.tipo_cambio
                                           / NULLIF(fn_factor_unidad(d.id_producto, d.id_unidad_medida), 0)
                     WHERE id_producto = d.id_producto;
                END IF;

            ELSIF NEW.tipo_movimiento = 'S' THEN
                v_desc := left('SALIDA ' || NEW.numero_documento || ' - ' || COALESCE(v_producto,''), 300);
                INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, fecha_hora,
                                    tipo_movimiento, origen, id_origen, descripcion, cantidad)
                VALUES (d.id_producto, v_almacen, d.id_producto_lote, NEW.fecha,
                        'S', 'SALIDA', NEW.id_movimiento_inventario, v_desc, d.cantidad_base);

            ELSE  -- T
                INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, fecha_hora,
                                    tipo_movimiento, origen, id_origen, descripcion, cantidad)
                VALUES (d.id_producto, NEW.id_almacen_origen, d.id_producto_lote, NEW.fecha,
                        'S', 'TRANSFERENCIA', NEW.id_movimiento_inventario,
                        left('TRASLADO ' || NEW.numero_documento || ' - ' || COALESCE(v_producto,'') || ' (SALIDA)', 300),
                        d.cantidad_base);
                INSERT INTO kardex (id_producto, id_almacen, fecha_hora,
                                    tipo_movimiento, origen, id_origen, descripcion, cantidad, precio_compra)
                SELECT d.id_producto, NEW.id_almacen_destino, NEW.fecha,
                       'E', 'TRANSFERENCIA', NEW.id_movimiento_inventario,
                       left('TRASLADO ' || NEW.numero_documento || ' - ' || COALESCE(v_producto,'') || ' (ENTRADA)', 300),
                       d.cantidad_base, p.costo_promedio
                  FROM producto p WHERE p.id_producto = d.id_producto;
            END IF;
        END LOOP;
    END IF;

    -- ── ANULAR: estado → ANULADO y estaba aceptado ───────────
    IF NEW.estado = 'ANULADO' AND COALESCE(OLD.aceptado, FALSE) THEN
        NEW.aceptado        := FALSE;
        NEW.fecha_anulacion := COALESCE(NEW.fecha_anulacion, now());
        -- La reversión de kardex la maneja fn_movimiento_anular (trigger existente)
    END IF;

    RETURN NEW;
END
$$;

DROP TRIGGER IF EXISTS trg_movimiento_estado_sync ON movimiento_inventario;
CREATE TRIGGER trg_movimiento_estado_sync
    BEFORE UPDATE ON movimiento_inventario
    FOR EACH ROW
    EXECUTE FUNCTION fn_movimiento_estado_sync();

-- ── Resultado ─────────────────────────────────────────────────
SELECT 'Fix completado. Reinicia el backend.' AS resultado;
