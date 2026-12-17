-- ============================================================
-- Fix: agregar columnas nombre y tipo_movimiento a tipo_operacion
-- La tabla existe con descripcion/es_entrada/es_salida
-- EF Core espera nombre y tipo_movimiento
-- ============================================================

-- 1. Agregar columna nombre (copiar desde descripcion)
ALTER TABLE tipo_operacion
    ADD COLUMN IF NOT EXISTS nombre VARCHAR(40);

UPDATE tipo_operacion
   SET nombre = LEFT(descripcion, 40)
 WHERE nombre IS NULL;

DO $$ BEGIN
    ALTER TABLE tipo_operacion ALTER COLUMN nombre SET NOT NULL;
EXCEPTION WHEN OTHERS THEN
    RAISE NOTICE 'nombre NOT NULL: %', SQLERRM;
END $$;

-- 2. Agregar columna tipo_movimiento (derivar de es_entrada / es_salida)
--    es_entrada=true,  es_salida=false → 'E'
--    es_entrada=false, es_salida=true  → 'S'
--    ambos true o ambos false          → 'T'
ALTER TABLE tipo_operacion
    ADD COLUMN IF NOT EXISTS tipo_movimiento CHAR(1);

UPDATE tipo_operacion
   SET tipo_movimiento = CASE
       WHEN es_entrada AND NOT es_salida THEN 'E'
       WHEN NOT es_entrada AND es_salida THEN 'S'
       ELSE 'T'
   END
 WHERE tipo_movimiento IS NULL;

DO $$ BEGIN
    ALTER TABLE tipo_operacion ALTER COLUMN tipo_movimiento SET NOT NULL;
    ALTER TABLE tipo_operacion
        ADD CONSTRAINT tipo_operacion_tipo_movimiento_check
            CHECK (tipo_movimiento IN ('E','S','T'));
EXCEPTION WHEN OTHERS THEN
    RAISE NOTICE 'tipo_movimiento: %', SQLERRM;
END $$;

SELECT id_tipo_operacion, nombre, tipo_movimiento FROM tipo_operacion ORDER BY 1;
