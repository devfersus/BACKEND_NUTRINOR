-- ============================================================
-- Fix: continúa la migración desde donde falló (sección 4+)
-- Los pasos 1-3 ya se ejecutaron correctamente.
-- ============================================================

-- ═══════════════════════════════════════════════════════════════
-- 4. detalle_toma_inventario  (con manejo de vista dependiente)
-- ═══════════════════════════════════════════════════════════════

DO $$
DECLARE
    v_def  TEXT;
    v_ok   BOOLEAN := FALSE;
BEGIN
    -- ── 4a. Renombrar PK ────────────────────────────────────
    BEGIN
        ALTER TABLE detalle_toma_inventario
            RENAME COLUMN id_detalle_toma_inventario TO id_detalle_toma;
    EXCEPTION WHEN undefined_column THEN
        RAISE NOTICE '4a: id_detalle_toma_inventario ya renombrada, omitiendo.';
    END;

    -- ── 4b. Guardar y eliminar la vista dependiente ─────────
    SELECT EXISTS(SELECT 1 FROM pg_views WHERE viewname = 'v_toma_inventario')
    INTO v_ok;

    IF v_ok THEN
        SELECT definition INTO v_def
          FROM pg_views WHERE viewname = 'v_toma_inventario';
        DROP VIEW v_toma_inventario;
        RAISE NOTICE '4b: Vista v_toma_inventario eliminada temporalmente.';
    END IF;

    -- ── 4c. Eliminar diferencia GENERATED ───────────────────
    ALTER TABLE detalle_toma_inventario DROP COLUMN IF EXISTS diferencia;

    -- ── 4d. Renombrar columnas ───────────────────────────────
    BEGIN
        ALTER TABLE detalle_toma_inventario RENAME COLUMN cantidad_sistema TO stock_sistema;
    EXCEPTION WHEN undefined_column THEN
        RAISE NOTICE '4d: cantidad_sistema ya renombrada, omitiendo.';
    END;

    BEGIN
        ALTER TABLE detalle_toma_inventario RENAME COLUMN cantidad_real TO stock_contado;
    EXCEPTION WHEN undefined_column THEN
        RAISE NOTICE '4d: cantidad_real ya renombrada, omitiendo.';
    END;

    -- ── 4e. Recrear diferencia GENERATED ────────────────────
    BEGIN
        ALTER TABLE detalle_toma_inventario
            ADD COLUMN diferencia NUMERIC(12,4)
                GENERATED ALWAYS AS (stock_contado - stock_sistema) STORED;
    EXCEPTION WHEN duplicate_column THEN
        RAISE NOTICE '4e: diferencia ya existe, omitiendo.';
    END;

    -- ── 4f. Recrear la vista con nombres actualizados ───────
    IF v_ok AND v_def IS NOT NULL THEN
        v_def := replace(v_def, 'cantidad_sistema', 'stock_sistema');
        v_def := replace(v_def, 'cantidad_real',    'stock_contado');
        EXECUTE 'CREATE VIEW v_toma_inventario AS ' || v_def;
        RAISE NOTICE '4f: Vista v_toma_inventario recreada con nuevos nombres.';
    END IF;
END $$;


-- ═══════════════════════════════════════════════════════════════
-- 5. historial_toma_inventario
-- ═══════════════════════════════════════════════════════════════

DO $$ BEGIN
    ALTER TABLE historial_toma_inventario
        RENAME COLUMN id_historial_toma_inventario TO id_historial_toma;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE '5a: id_historial_toma_inventario ya renombrada, omitiendo.';
END $$;

DO $$ BEGIN
    ALTER TABLE historial_toma_inventario RENAME COLUMN fecha_hora TO fecha;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE '5b: fecha_hora ya renombrada, omitiendo.';
END $$;

ALTER TABLE historial_toma_inventario
    ADD COLUMN IF NOT EXISTS id_producto   INT,
    ADD COLUMN IF NOT EXISTS stock_antes   NUMERIC(12,4),
    ADD COLUMN IF NOT EXISTS stock_despues NUMERIC(12,4);


-- ═══════════════════════════════════════════════════════════════
-- 6. solicitud_traslado
-- ═══════════════════════════════════════════════════════════════

DO $$ BEGIN
    ALTER TABLE solicitud_traslado
        RENAME COLUMN id_almacen_solicitante TO id_almacen_origen;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE '6a: id_almacen_solicitante ya renombrada, omitiendo.';
END $$;

ALTER TABLE solicitud_traslado
    ADD COLUMN IF NOT EXISTS id_almacen_destino       INT,
    ADD COLUMN IF NOT EXISTS fecha_solicitud          DATE,
    ADD COLUMN IF NOT EXISTS fecha_aprobacion         DATE,
    ADD COLUMN IF NOT EXISTS id_movimiento_inventario INT,
    ADD COLUMN IF NOT EXISTS id_usuario_solicita      INT,
    ADD COLUMN IF NOT EXISTS id_usuario_aprueba       INT,
    ADD COLUMN IF NOT EXISTS fecha_registro           TIMESTAMP NOT NULL DEFAULT now();

DO $$ BEGIN
    UPDATE solicitud_traslado
       SET fecha_solicitud = fecha::date
     WHERE fecha_solicitud IS NULL;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE '6c: columna fecha no encontrada, saltando backfill.';
END $$;

DO $$ BEGIN
    ALTER TABLE solicitud_traslado ALTER COLUMN fecha_solicitud SET NOT NULL;
    ALTER TABLE solicitud_traslado ALTER COLUMN fecha_solicitud SET DEFAULT CURRENT_DATE;
EXCEPTION WHEN OTHERS THEN
    RAISE NOTICE '6c: No se pudo SET NOT NULL en fecha_solicitud: %', SQLERRM;
END $$;

ALTER TABLE solicitud_traslado
    DROP CONSTRAINT IF EXISTS solicitud_traslado_estado_check;

UPDATE solicitud_traslado SET estado = 'COMPLETADA' WHERE estado = 'ATENDIDA';
UPDATE solicitud_traslado SET estado = 'RECHAZADA'  WHERE estado = 'ANULADA';

DO $$ BEGIN
    ALTER TABLE solicitud_traslado
        ADD CONSTRAINT solicitud_traslado_estado_check
            CHECK (estado IN ('PENDIENTE','APROBADA','RECHAZADA','COMPLETADA'));
EXCEPTION WHEN duplicate_table THEN
    RAISE NOTICE '6d: constraint ya existe, omitiendo.';
END $$;


-- ═══════════════════════════════════════════════════════════════
-- 7. detalle_solicitud_traslado
-- ═══════════════════════════════════════════════════════════════

DO $$ BEGIN
    ALTER TABLE detalle_solicitud_traslado
        RENAME COLUMN id_detalle_solicitud_traslado TO id_detalle_solicitud;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE '7a: id_detalle_solicitud_traslado ya renombrada, omitiendo.';
END $$;

ALTER TABLE detalle_solicitud_traslado
    ADD COLUMN IF NOT EXISTS numero_item SMALLINT DEFAULT 1;

WITH numbered AS (
    SELECT id_detalle_solicitud,
           ROW_NUMBER() OVER (
               PARTITION BY id_solicitud_traslado
               ORDER BY id_detalle_solicitud
           )::smallint AS rn
    FROM detalle_solicitud_traslado
    WHERE numero_item = 1
)
UPDATE detalle_solicitud_traslado d
   SET numero_item = n.rn
  FROM numbered n
 WHERE d.id_detalle_solicitud = n.id_detalle_solicitud;

DO $$ BEGIN
    ALTER TABLE detalle_solicitud_traslado ALTER COLUMN numero_item SET NOT NULL;
EXCEPTION WHEN OTHERS THEN
    RAISE NOTICE '7b: No se pudo SET NOT NULL en numero_item: %', SQLERRM;
END $$;

ALTER TABLE detalle_solicitud_traslado
    DROP CONSTRAINT IF EXISTS uq_detalle_solicitud;

DO $$ BEGIN
    ALTER TABLE detalle_solicitud_traslado
        ADD CONSTRAINT uq_detalle_solicitud
            UNIQUE (id_solicitud_traslado, numero_item);
EXCEPTION WHEN duplicate_table THEN
    RAISE NOTICE '7c: uq_detalle_solicitud ya existe, omitiendo.';
END $$;


-- ═══════════════════════════════════════════════════════════════
SELECT 'Fix completado. Reinicia el backend.' AS resultado;
