-- ============================================================
-- Fix: motivo_movimiento — reemplazar tipo_movimiento (char)
--      por id_tipo_operacion (FK a tipo_operacion)
-- ============================================================

-- ── 1. Agregar columna nueva (nullable primero) ───────────────
DO $$ BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_name = 'motivo_movimiento' AND column_name = 'id_tipo_operacion'
    ) THEN
        ALTER TABLE motivo_movimiento ADD COLUMN id_tipo_operacion SMALLINT;
        RAISE NOTICE 'Columna id_tipo_operacion agregada.';
    ELSE
        RAISE NOTICE 'Columna id_tipo_operacion ya existe.';
    END IF;
END $$;

-- ── 2. Poblar id_tipo_operacion según tipo_movimiento actual ──
--      'S' o 'I' (Ingreso) → primer tipo con tipo_movimiento='E' o 'S'
UPDATE motivo_movimiento m
SET id_tipo_operacion = (
    SELECT t.id_tipo_operacion
    FROM tipo_operacion t
    WHERE t.tipo_movimiento = CASE
        WHEN m.tipo_movimiento IN ('E', 'I') THEN 'E'
        WHEN m.tipo_movimiento = 'S'          THEN 'S'
        WHEN m.tipo_movimiento = 'T'          THEN 'T'
        ELSE 'S'
    END
    ORDER BY t.id_tipo_operacion
    LIMIT 1
)
WHERE m.id_tipo_operacion IS NULL;

-- ── 3. Verificar que todos tienen valor ───────────────────────
DO $$ BEGIN
    IF EXISTS (SELECT 1 FROM motivo_movimiento WHERE id_tipo_operacion IS NULL) THEN
        RAISE EXCEPTION 'Hay motivos sin id_tipo_operacion asignado. Revisar tipo_operacion.';
    END IF;
END $$;

-- ── 4. Hacer NOT NULL y agregar FK ───────────────────────────
ALTER TABLE motivo_movimiento ALTER COLUMN id_tipo_operacion SET NOT NULL;

DO $$ BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints
        WHERE constraint_name = 'fk_motivo_tipo_operacion'
          AND table_name = 'motivo_movimiento'
    ) THEN
        ALTER TABLE motivo_movimiento
            ADD CONSTRAINT fk_motivo_tipo_operacion
            FOREIGN KEY (id_tipo_operacion)
            REFERENCES tipo_operacion(id_tipo_operacion)
            ON DELETE RESTRICT;
        RAISE NOTICE 'FK agregada.';
    ELSE
        RAISE NOTICE 'FK ya existe.';
    END IF;
END $$;

-- ── 5. Eliminar columna antigua tipo_movimiento ───────────────
DO $$ BEGIN
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_name = 'motivo_movimiento' AND column_name = 'tipo_movimiento'
    ) THEN
        ALTER TABLE motivo_movimiento DROP COLUMN tipo_movimiento;
        RAISE NOTICE 'Columna tipo_movimiento eliminada.';
    ELSE
        RAISE NOTICE 'Columna tipo_movimiento ya no existe.';
    END IF;
END $$;

-- ── 6. Resultado final ────────────────────────────────────────
SELECT m.id_motivo_movimiento, m.nombre, m.id_tipo_operacion,
       t.nombre AS tipo_operacion, t.tipo_movimiento, m.activo
FROM motivo_movimiento m
JOIN tipo_operacion t ON t.id_tipo_operacion = m.id_tipo_operacion
ORDER BY m.id_tipo_operacion, m.nombre;
