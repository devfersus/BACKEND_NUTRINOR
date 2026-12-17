-- Fix 3: columnas t.fecha_registro y m.observacion

-- toma_inventario: agregar fecha_registro
ALTER TABLE toma_inventario
    ADD COLUMN IF NOT EXISTS fecha_registro TIMESTAMP NOT NULL DEFAULT now();

-- movimiento_inventario: motivo → observacion
DO $$ BEGIN
    ALTER TABLE movimiento_inventario RENAME COLUMN motivo TO observacion;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE 'motivo no existe, se agrega observacion directamente.';
END $$;

ALTER TABLE movimiento_inventario
    ADD COLUMN IF NOT EXISTS observacion VARCHAR(400);

SELECT 'Fix 3 completado. Reinicia el backend.' AS resultado;
