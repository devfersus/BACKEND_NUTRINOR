-- ============================================================
-- Migración: Alinear tablas Almacén con la capa de dominio
-- v2 — sin transacción global, con manejo de errores por paso
-- Ejecutar ROLLBACK primero si quedó una transacción abierta.
-- ============================================================

-- ═══════════════════════════════════════════════════════════════
-- 1. movimiento_inventario
-- ═══════════════════════════════════════════════════════════════

-- 1a. id_movimiento → id_movimiento_inventario
DO $$ BEGIN
    ALTER TABLE movimiento_inventario RENAME COLUMN id_movimiento TO id_movimiento_inventario;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE 'movimiento_inventario.id_movimiento: ya renombrada o no existe, omitiendo.';
END $$;

-- 1b. numero_movimiento → numero_documento
DO $$ BEGIN
    ALTER TABLE movimiento_inventario RENAME COLUMN numero_movimiento TO numero_documento;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE 'movimiento_inventario.numero_movimiento: ya renombrada o no existe, omitiendo.';
END $$;

-- 1c. Agregar columna estado
ALTER TABLE movimiento_inventario
    ADD COLUMN IF NOT EXISTS estado VARCHAR(10) DEFAULT 'APLICADO';

UPDATE movimiento_inventario
   SET estado = CASE WHEN aceptado THEN 'APLICADO' ELSE 'ANULADO' END
 WHERE estado IS NULL OR estado = 'APLICADO';

DO $$ BEGIN
    ALTER TABLE movimiento_inventario ALTER COLUMN estado SET NOT NULL;
EXCEPTION WHEN OTHERS THEN
    RAISE NOTICE 'No se pudo poner NOT NULL en estado: %', SQLERRM;
END $$;

-- 1d. Columnas adicionales
ALTER TABLE movimiento_inventario
    ADD COLUMN IF NOT EXISTS id_origen      INT,
    ADD COLUMN IF NOT EXISTS origen         VARCHAR(20),
    ADD COLUMN IF NOT EXISTS fecha_registro TIMESTAMP NOT NULL DEFAULT now();

-- ═══════════════════════════════════════════════════════════════
-- 2. detalle_movimiento
-- ═══════════════════════════════════════════════════════════════

-- 2a. precio_compra → costo_unitario
DO $$ BEGIN
    ALTER TABLE detalle_movimiento RENAME COLUMN precio_compra TO costo_unitario;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE 'detalle_movimiento.precio_compra: ya renombrada o no existe, omitiendo.';
END $$;

-- 2b. Agregar numero_item
ALTER TABLE detalle_movimiento
    ADD COLUMN IF NOT EXISTS numero_item SMALLINT DEFAULT 1;

WITH numbered AS (
    SELECT id_detalle_movimiento,
           ROW_NUMBER() OVER (
               PARTITION BY id_movimiento
               ORDER BY id_detalle_movimiento
           )::smallint AS rn
    FROM detalle_movimiento
    WHERE numero_item = 1
)
UPDATE detalle_movimiento d
   SET numero_item = n.rn
  FROM numbered n
 WHERE d.id_detalle_movimiento = n.id_detalle_movimiento;

DO $$ BEGIN
    ALTER TABLE detalle_movimiento ALTER COLUMN numero_item SET NOT NULL;
EXCEPTION WHEN OTHERS THEN
    RAISE NOTICE 'No se pudo SET NOT NULL en numero_item detalle_movimiento: %', SQLERRM;
END $$;

-- Unique constraint
ALTER TABLE detalle_movimiento DROP CONSTRAINT IF EXISTS uq_detalle_movimiento;
DO $$ BEGIN
    ALTER TABLE detalle_movimiento
        ADD CONSTRAINT uq_detalle_movimiento UNIQUE (id_movimiento, numero_item);
EXCEPTION WHEN duplicate_table THEN
    RAISE NOTICE 'uq_detalle_movimiento ya existe, omitiendo.';
END $$;

-- ═══════════════════════════════════════════════════════════════
-- 3. toma_inventario
-- ═══════════════════════════════════════════════════════════════

-- 3a. fecha → fecha_inicio
DO $$ BEGIN
    ALTER TABLE toma_inventario RENAME COLUMN fecha TO fecha_inicio;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE 'toma_inventario.fecha: ya renombrada o no existe, omitiendo.';
END $$;

-- 3b. Agregar fecha_fin
ALTER TABLE toma_inventario
    ADD COLUMN IF NOT EXISTS fecha_fin TIMESTAMP;

-- ═══════════════════════════════════════════════════════════════
-- 4. detalle_toma_inventario
-- ═══════════════════════════════════════════════════════════════

-- 4a. PK: id_detalle_toma_inventario → id_detalle_toma
DO $$ BEGIN
    ALTER TABLE detalle_toma_inventario RENAME COLUMN id_detalle_toma_inventario TO id_detalle_toma;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE 'detalle_toma_inventario.id_detalle_toma_inventario: ya renombrada o no existe, omitiendo.';
END $$;

-- 4b. Eliminar columna GENERATED antes de renombrar dependencias
ALTER TABLE detalle_toma_inventario DROP COLUMN IF EXISTS diferencia;

-- 4c. cantidad_sistema → stock_sistema
DO $$ BEGIN
    ALTER TABLE detalle_toma_inventario RENAME COLUMN cantidad_sistema TO stock_sistema;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE 'detalle_toma_inventario.cantidad_sistema: ya renombrada o no existe, omitiendo.';
END $$;

-- 4d. cantidad_real → stock_contado
DO $$ BEGIN
    ALTER TABLE detalle_toma_inventario RENAME COLUMN cantidad_real TO stock_contado;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE 'detalle_toma_inventario.cantidad_real: ya renombrada o no existe, omitiendo.';
END $$;

-- 4e. Recrear diferencia GENERATED
DO $$ BEGIN
    ALTER TABLE detalle_toma_inventario
        ADD COLUMN diferencia NUMERIC(12,4)
            GENERATED ALWAYS AS (stock_contado - stock_sistema) STORED;
EXCEPTION WHEN duplicate_column THEN
    RAISE NOTICE 'detalle_toma_inventario.diferencia ya existe, omitiendo.';
END $$;

-- ═══════════════════════════════════════════════════════════════
-- 5. historial_toma_inventario
-- ═══════════════════════════════════════════════════════════════

-- 5a. PK: id_historial_toma_inventario → id_historial_toma
DO $$ BEGIN
    ALTER TABLE historial_toma_inventario RENAME COLUMN id_historial_toma_inventario TO id_historial_toma;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE 'historial_toma_inventario.id_historial_toma_inventario: ya renombrada o no existe, omitiendo.';
END $$;

-- 5b. fecha_hora → fecha
DO $$ BEGIN
    ALTER TABLE historial_toma_inventario RENAME COLUMN fecha_hora TO fecha;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE 'historial_toma_inventario.fecha_hora: ya renombrada o no existe, omitiendo.';
END $$;

-- 5c. Columnas adicionales
ALTER TABLE historial_toma_inventario
    ADD COLUMN IF NOT EXISTS id_producto   INT,
    ADD COLUMN IF NOT EXISTS stock_antes   NUMERIC(12,4),
    ADD COLUMN IF NOT EXISTS stock_despues NUMERIC(12,4);

-- ═══════════════════════════════════════════════════════════════
-- 6. solicitud_traslado
-- ═══════════════════════════════════════════════════════════════

-- 6a. id_almacen_solicitante → id_almacen_origen
DO $$ BEGIN
    ALTER TABLE solicitud_traslado RENAME COLUMN id_almacen_solicitante TO id_almacen_origen;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE 'solicitud_traslado.id_almacen_solicitante: ya renombrada o no existe, omitiendo.';
END $$;

-- 6b. Columnas faltantes
ALTER TABLE solicitud_traslado
    ADD COLUMN IF NOT EXISTS id_almacen_destino       INT,
    ADD COLUMN IF NOT EXISTS fecha_solicitud          DATE,
    ADD COLUMN IF NOT EXISTS fecha_aprobacion         DATE,
    ADD COLUMN IF NOT EXISTS id_movimiento_inventario INT,
    ADD COLUMN IF NOT EXISTS id_usuario_solicita      INT,
    ADD COLUMN IF NOT EXISTS id_usuario_aprueba       INT,
    ADD COLUMN IF NOT EXISTS fecha_registro           TIMESTAMP NOT NULL DEFAULT now();

-- 6c. Backfill fecha_solicitud desde columna fecha existente
DO $$ BEGIN
    UPDATE solicitud_traslado
       SET fecha_solicitud = fecha::date
     WHERE fecha_solicitud IS NULL;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE 'solicitud_traslado.fecha: columna no encontrada, saltando backfill.';
END $$;

DO $$ BEGIN
    ALTER TABLE solicitud_traslado ALTER COLUMN fecha_solicitud SET NOT NULL;
    ALTER TABLE solicitud_traslado ALTER COLUMN fecha_solicitud SET DEFAULT CURRENT_DATE;
EXCEPTION WHEN OTHERS THEN
    RAISE NOTICE 'No se pudo SET NOT NULL en fecha_solicitud: %', SQLERRM;
END $$;

-- 6d. Migrar estados antes de agregar constraint
ALTER TABLE solicitud_traslado DROP CONSTRAINT IF EXISTS solicitud_traslado_estado_check;

UPDATE solicitud_traslado SET estado = 'COMPLETADA' WHERE estado = 'ATENDIDA';
UPDATE solicitud_traslado SET estado = 'RECHAZADA'  WHERE estado = 'ANULADA';

DO $$ BEGIN
    ALTER TABLE solicitud_traslado
        ADD CONSTRAINT solicitud_traslado_estado_check
            CHECK (estado IN ('PENDIENTE','APROBADA','RECHAZADA','COMPLETADA'));
EXCEPTION WHEN duplicate_table THEN
    RAISE NOTICE 'solicitud_traslado_estado_check ya existe, omitiendo.';
END $$;

-- ═══════════════════════════════════════════════════════════════
-- 7. detalle_solicitud_traslado
-- ═══════════════════════════════════════════════════════════════

-- 7a. PK: id_detalle_solicitud_traslado → id_detalle_solicitud
DO $$ BEGIN
    ALTER TABLE detalle_solicitud_traslado RENAME COLUMN id_detalle_solicitud_traslado TO id_detalle_solicitud;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE 'detalle_solicitud_traslado.id_detalle_solicitud_traslado: ya renombrada o no existe, omitiendo.';
END $$;

-- 7b. Agregar numero_item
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
    RAISE NOTICE 'No se pudo SET NOT NULL en numero_item detalle_solicitud_traslado: %', SQLERRM;
END $$;

-- Unique constraint
ALTER TABLE detalle_solicitud_traslado DROP CONSTRAINT IF EXISTS uq_detalle_solicitud;
DO $$ BEGIN
    ALTER TABLE detalle_solicitud_traslado
        ADD CONSTRAINT uq_detalle_solicitud UNIQUE (id_solicitud_traslado, numero_item);
EXCEPTION WHEN duplicate_table THEN
    RAISE NOTICE 'uq_detalle_solicitud ya existe, omitiendo.';
END $$;

-- ═══════════════════════════════════════════════════════════════
-- FIN
-- ═══════════════════════════════════════════════════════════════
SELECT 'Migración completada. Revisar mensajes NOTICE arriba.' AS resultado;
