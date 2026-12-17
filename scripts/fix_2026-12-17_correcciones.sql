-- =====================================================================
-- NutriNor · Correcciones del informe de pruebas del 17/12/2026
-- Respaldo previo: respaldo_2026-12-17/nutrinor_completo.dump
-- Ejecutar en orden, una sola vez (es idempotente: se puede repetir).
-- =====================================================================
BEGIN;

-- ---------------------------------------------------------------------
-- N1 + C8 · Movimientos de inventario: anular borrador y revertir aplicado
--   * Un BORRADOR anulado recibe fecha_anulacion (antes violaba el CHECK).
--   * Un APLICADO anulado revierte el kardex aquí mismo. El trigger
--     tg_movimiento_anular (UPDATE OF aceptado) nunca se disparaba porque
--     EF no escribe la columna "aceptado"; se retira para no duplicar.
-- ---------------------------------------------------------------------
CREATE OR REPLACE FUNCTION public.fn_movimiento_estado_sync() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE
    d          detalle_movimiento%ROWTYPE;
    v_almacen  INTEGER;
    v_producto VARCHAR(200);
    v_desc     VARCHAR(300);
BEGIN
    IF OLD.estado = 'ANULADO' AND NEW.estado <> 'ANULADO' THEN
        RAISE EXCEPTION 'Un movimiento anulado no se puede reactivar';
    END IF;

    -- ── APLICAR ─────────────────────────────────────────────
    IF NEW.estado = 'APLICADO' AND NOT COALESCE(OLD.aceptado, FALSE) THEN
        NEW.aceptado := TRUE;

        FOR d IN SELECT * FROM detalle_movimiento WHERE id_movimiento = NEW.id_movimiento_inventario LOOP
            v_almacen := COALESCE(d.id_almacen,
                CASE NEW.tipo_movimiento WHEN 'I' THEN NEW.id_almacen_destino ELSE NEW.id_almacen_origen END);

            IF d.id_almacen IS NULL THEN
                UPDATE detalle_movimiento SET id_almacen = v_almacen
                 WHERE id_detalle_movimiento = d.id_detalle_movimiento;
            END IF;

            SELECT descripcion INTO v_producto FROM producto WHERE id_producto = d.id_producto;

            IF NEW.tipo_movimiento = 'I' THEN
                v_desc := left('INGRESO ' || NEW.numero_documento || ' - ' || COALESCE(v_producto,''), 300);
                INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, fecha_hora,
                                    tipo_movimiento, origen, id_origen, descripcion, cantidad, precio_compra)
                VALUES (d.id_producto, v_almacen, d.id_producto_lote, NEW.fecha,
                        'E', 'ENTRADA', NEW.id_movimiento_inventario, v_desc, d.cantidad_base,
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
            ELSE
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

    -- ── ANULAR ──────────────────────────────────────────────
    IF NEW.estado = 'ANULADO' AND OLD.estado <> 'ANULADO' THEN
        NEW.fecha_anulacion := COALESCE(NEW.fecha_anulacion, now());

        IF COALESCE(OLD.aceptado, FALSE) THEN
            NEW.aceptado := FALSE;
            FOR d IN SELECT * FROM detalle_movimiento WHERE id_movimiento = NEW.id_movimiento_inventario LOOP
                v_almacen := COALESCE(d.id_almacen,
                    CASE NEW.tipo_movimiento WHEN 'I' THEN NEW.id_almacen_destino ELSE NEW.id_almacen_origen END);
                -- lo que salió vuelve a entrar
                IF NEW.tipo_movimiento IN ('S','T') THEN
                    INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, tipo_movimiento, origen,
                                        id_origen, descripcion, cantidad, precio_compra)
                    SELECT d.id_producto,
                           CASE WHEN NEW.tipo_movimiento = 'T' THEN NEW.id_almacen_origen ELSE v_almacen END,
                           d.id_producto_lote, 'E', 'AJUSTE', NEW.id_movimiento_inventario,
                           'ANULACIÓN DEL MOVIMIENTO ' || NEW.numero_documento, d.cantidad_base, p.costo_promedio
                      FROM producto p WHERE p.id_producto = d.id_producto;
                END IF;
                -- lo que entró vuelve a salir
                IF NEW.tipo_movimiento IN ('I','T') THEN
                    INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, tipo_movimiento, origen,
                                        id_origen, descripcion, cantidad)
                    VALUES (d.id_producto,
                            CASE WHEN NEW.tipo_movimiento = 'I' THEN v_almacen ELSE NEW.id_almacen_destino END,
                            CASE WHEN NEW.tipo_movimiento = 'I' THEN d.id_producto_lote END,
                            'S', 'AJUSTE', NEW.id_movimiento_inventario,
                            'ANULACIÓN DEL MOVIMIENTO ' || NEW.numero_documento, d.cantidad_base);
                END IF;
            END LOOP;
        END IF;
    END IF;

    RETURN NEW;
END
$$;

DROP TRIGGER IF EXISTS tg_movimiento_anular ON public.movimiento_inventario;

-- ---------------------------------------------------------------------
-- A11 · No permitir que una salida deje el stock del almacén en negativo
-- ---------------------------------------------------------------------
CREATE OR REPLACE FUNCTION public.fn_kardex_registrar() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE
    v_stock_total  NUMERIC(14,4);
    v_costo        NUMERIC(14,6);
    v_saldo        NUMERIC(12,4);
    v_prod         VARCHAR(200);
    v_alm          VARCHAR(100);
BEGIN
    SELECT COALESCE(SUM(cantidad), 0) INTO v_stock_total FROM stock_almacen WHERE id_producto = NEW.id_producto;
    SELECT costo_promedio INTO v_costo FROM producto WHERE id_producto = NEW.id_producto FOR UPDATE;

    IF NEW.tipo_movimiento = 'E' THEN
        IF v_stock_total + NEW.cantidad > 0 THEN
            v_costo := (GREATEST(v_stock_total, 0) * v_costo + NEW.cantidad * COALESCE(NEW.precio_compra, v_costo))
                       / (GREATEST(v_stock_total, 0) + NEW.cantidad);
        END IF;
        INSERT INTO stock_almacen (id_producto, id_almacen, cantidad)
        VALUES (NEW.id_producto, NEW.id_almacen, NEW.cantidad)
        ON CONFLICT (id_producto, id_almacen) DO UPDATE SET cantidad = stock_almacen.cantidad + EXCLUDED.cantidad
        RETURNING cantidad INTO v_saldo;
    ELSE
        INSERT INTO stock_almacen (id_producto, id_almacen, cantidad)
        VALUES (NEW.id_producto, NEW.id_almacen, -NEW.cantidad)
        ON CONFLICT (id_producto, id_almacen) DO UPDATE SET cantidad = stock_almacen.cantidad + EXCLUDED.cantidad
        RETURNING cantidad INTO v_saldo;
        IF v_saldo < 0 THEN
            SELECT descripcion INTO v_prod FROM producto WHERE id_producto = NEW.id_producto;
            SELECT nombre INTO v_alm FROM almacen WHERE id_almacen = NEW.id_almacen;
            RAISE EXCEPTION 'Stock insuficiente de % en %: hay %, se pide %',
                COALESCE(v_prod, NEW.id_producto::text), COALESCE(v_alm, NEW.id_almacen::text),
                round(v_saldo + NEW.cantidad, 4), round(NEW.cantidad, 4);
        END IF;
        IF COALESCE(NEW.precio_compra, 0) = 0 THEN NEW.precio_compra := v_costo; END IF;
    END IF;

    NEW.costo_promedio := v_costo;
    NEW.existencia     := v_saldo;
    UPDATE producto SET costo_promedio = v_costo WHERE id_producto = NEW.id_producto;
    RETURN NEW;
END;
$$;

-- ---------------------------------------------------------------------
-- C1 · Producción: el stock de insumos sale al INICIAR el lote (C#),
--      no al crear sus pasos. Los triggers de pasos solo completan el costo.
-- ---------------------------------------------------------------------
CREATE OR REPLACE FUNCTION public.fn_paso_materia_prima_salida() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
    IF NEW.costo_unitario = 0 THEN
        SELECT costo_promedio * fn_factor_unidad(NEW.id_producto, NEW.id_unidad_medida)
          INTO NEW.costo_unitario FROM producto WHERE id_producto = NEW.id_producto;
    END IF;
    RETURN NEW;
END;
$$;

CREATE OR REPLACE FUNCTION public.fn_paso_insumo_salida() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
    IF NEW.costo_unitario = 0 AND NEW.id_producto > 0 THEN
        SELECT costo_promedio * fn_factor_unidad(NEW.id_producto, NEW.id_unidad_medida)
          INTO NEW.costo_unitario FROM producto WHERE id_producto = NEW.id_producto;
    END IF;
    RETURN NEW;
END;
$$;

CREATE OR REPLACE FUNCTION public.fn_paso_linea_bloqueo() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE
    v_estado VARCHAR(12);
BEGIN
    SELECT l.estado INTO v_estado
    FROM lote_produccion l JOIN paso_produccion p USING (id_lote_produccion)
    WHERE p.id_paso_produccion = COALESCE(NEW.id_paso_produccion, OLD.id_paso_produccion);
    IF v_estado NOT IN ('PLANIFICADO', 'EN_PROCESO') THEN
        RAISE EXCEPTION 'El lote ya está % y no se puede modificar', v_estado;
    END IF;
    IF TG_OP = 'DELETE' THEN RETURN OLD; END IF;
    RETURN NEW;
END;
$$;

-- ---------------------------------------------------------------------
-- A7 · Ventas y proformas respetan "IGV incluido"
--   igv_incluido = TRUE  → el importe ya trae IGV (cálculo anterior)
--   igv_incluido = FALSE → el importe es valor de venta y se le suma el IGV
-- ---------------------------------------------------------------------
CREATE OR REPLACE FUNCTION public.fn_venta_recalcular(p_id_venta integer) RETURNS void
    LANGUAGE plpgsql
    AS $$
DECLARE
    v_cobrable   NUMERIC(14,2);
    v_factor     NUMERIC(20,10);
    v_desc_glob  NUMERIC(14,2);
    v_desc_item  NUMERIC(14,2);
    v_base       NUMERIC(14,2);
    v_neto       NUMERIC(14,2);
    v_icbper     NUMERIC(14,2);
    v_incluido   BOOLEAN;
BEGIN
    SELECT descuento_global, igv_incluido INTO v_desc_glob, v_incluido FROM venta WHERE id_venta = p_id_venta;

    SELECT COALESCE(SUM(d.importe) FILTER (WHERE NOT a.es_gratuito), 0),
           COALESCE(SUM(d.descuento), 0)
      INTO v_cobrable, v_desc_item
    FROM detalle_venta d JOIN afectacion_igv a ON a.id_afectacion_igv = d.id_afectacion_igv
    WHERE d.id_venta = p_id_venta;

    IF v_desc_glob > v_cobrable THEN
        RAISE EXCEPTION 'El descuento global (%) supera el importe de la venta (%)', v_desc_glob, v_cobrable;
    END IF;
    v_factor := CASE WHEN v_cobrable = 0 THEN 1 ELSE (v_cobrable - v_desc_glob) / v_cobrable END;

    IF v_incluido THEN
        SELECT COALESCE(SUM(round(d.importe * v_factor / (1 + ti.porcentaje / 100), 2)), 0)
          INTO v_base
        FROM detalle_venta d
        JOIN afectacion_igv a ON a.id_afectacion_igv = d.id_afectacion_igv
        JOIN tipo_impuesto ti ON ti.id_tipo_impuesto = a.id_tipo_impuesto
        WHERE d.id_venta = p_id_venta AND NOT a.es_gratuito;
        v_neto := v_cobrable - v_desc_glob;
    ELSE
        SELECT COALESCE(SUM(round(d.importe * v_factor, 2)), 0),
               COALESCE(SUM(round(d.importe * v_factor * (1 + ti.porcentaje / 100), 2)), 0)
          INTO v_base, v_neto
        FROM detalle_venta d
        JOIN afectacion_igv a ON a.id_afectacion_igv = d.id_afectacion_igv
        JOIN tipo_impuesto ti ON ti.id_tipo_impuesto = a.id_tipo_impuesto
        WHERE d.id_venta = p_id_venta AND NOT a.es_gratuito;
    END IF;

    SELECT COALESCE(SUM(d.cantidad_base), 0) * COALESCE(
               (SELECT monto FROM tasa_icbper WHERE anio = extract(year FROM v.fecha_emision)), 0)
      INTO v_icbper
    FROM venta v
    LEFT JOIN detalle_venta d ON d.id_venta = v.id_venta
       AND d.id_producto IN (SELECT id_producto FROM producto WHERE afecto_icbper)
    WHERE v.id_venta = p_id_venta
    GROUP BY v.fecha_emision;

    UPDATE venta
       SET subtotal        = v_base,
           igv             = v_neto - v_base,
           descuento_total = v_desc_item + v_desc_glob,
           icbper          = COALESCE(v_icbper, 0),
           total           = v_neto + COALESCE(v_icbper, 0) + isc
     WHERE id_venta = p_id_venta;
END;
$$;

CREATE OR REPLACE FUNCTION public.fn_proforma_recalcular() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE
    v_id INT := COALESCE(NEW.id_proforma, OLD.id_proforma);
    v_incluido BOOLEAN;
BEGIN
    SELECT igv_incluido INTO v_incluido FROM proforma WHERE id_proforma = v_id;
    UPDATE proforma p SET
        total    = x.total,
        subtotal = x.base,
        igv      = x.total - x.base
    FROM (SELECT CASE WHEN v_incluido
                      THEN COALESCE(SUM(d.importe) FILTER (WHERE NOT a.es_gratuito), 0)
                      ELSE COALESCE(SUM(round(d.importe * (1 + ti.porcentaje / 100), 2)) FILTER (WHERE NOT a.es_gratuito), 0)
                 END AS total,
                 CASE WHEN v_incluido
                      THEN COALESCE(SUM(round(d.importe / (1 + ti.porcentaje / 100), 2)) FILTER (WHERE NOT a.es_gratuito), 0)
                      ELSE COALESCE(SUM(d.importe) FILTER (WHERE NOT a.es_gratuito), 0)
                 END AS base
          FROM detalle_proforma d
          JOIN afectacion_igv a ON a.id_afectacion_igv = d.id_afectacion_igv
          JOIN tipo_impuesto ti ON ti.id_tipo_impuesto = a.id_tipo_impuesto
          WHERE d.id_proforma = v_id) x
    WHERE p.id_proforma = v_id;
    RETURN NULL;
END;
$$;

-- ---------------------------------------------------------------------
-- M9 · El saldo de cada cuenta sigue a sus movimientos financieros
--      (los saldos actuales se conservan como punto de partida)
-- ---------------------------------------------------------------------
CREATE OR REPLACE FUNCTION public.fn_cuenta_saldo() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
    IF TG_OP IN ('UPDATE','DELETE') AND OLD.id_cuenta IS NOT NULL AND NOT OLD.eliminado THEN
        UPDATE cuenta_financiera
           SET saldo_actual = saldo_actual - CASE WHEN OLD.es_ingreso THEN OLD.monto ELSE -OLD.monto END
         WHERE id_cuenta = OLD.id_cuenta;
    END IF;
    IF TG_OP IN ('INSERT','UPDATE') AND NEW.id_cuenta IS NOT NULL AND NOT NEW.eliminado THEN
        UPDATE cuenta_financiera
           SET saldo_actual = saldo_actual + CASE WHEN NEW.es_ingreso THEN NEW.monto ELSE -NEW.monto END
         WHERE id_cuenta = NEW.id_cuenta;
    END IF;
    RETURN NULL;
END;
$$;

DROP TRIGGER IF EXISTS tg_cuenta_saldo ON public.movimiento_financiero;
CREATE TRIGGER tg_cuenta_saldo AFTER INSERT OR DELETE OR UPDATE ON public.movimiento_financiero
    FOR EACH ROW EXECUTE FUNCTION public.fn_cuenta_saldo();

-- ---------------------------------------------------------------------
-- N2 · Series para boleta (B001) y factura (F001)
-- ---------------------------------------------------------------------
INSERT INTO serie (id_serie, id_tipo_comprobante, serie, correlativo, activo)
SELECT (SELECT COALESCE(MAX(id_serie), 0) + 1 FROM serie), 2, 'B001', 0, TRUE
WHERE NOT EXISTS (SELECT 1 FROM serie WHERE id_tipo_comprobante = 2);
INSERT INTO serie (id_serie, id_tipo_comprobante, serie, correlativo, activo)
SELECT (SELECT COALESCE(MAX(id_serie), 0) + 1 FROM serie), 3, 'F001', 0, TRUE
WHERE NOT EXISTS (SELECT 1 FROM serie WHERE id_tipo_comprobante = 3);

-- ---------------------------------------------------------------------
-- M5 · motivo_nota_credito necesita "activo"
-- ---------------------------------------------------------------------
ALTER TABLE motivo_nota_credito ADD COLUMN IF NOT EXISTS activo BOOLEAN NOT NULL DEFAULT TRUE;

-- ---------------------------------------------------------------------
-- A4 · Historial de precios: precio_compra con valor por defecto
-- A5 · Unidad de medida: plural y prefijo con valor por defecto
-- ---------------------------------------------------------------------
ALTER TABLE producto_historial_precio ALTER COLUMN precio_compra SET DEFAULT 0;
ALTER TABLE unidad_medida ALTER COLUMN plural  SET DEFAULT '';
ALTER TABLE unidad_medida ALTER COLUMN prefijo SET DEFAULT '';

COMMIT;
