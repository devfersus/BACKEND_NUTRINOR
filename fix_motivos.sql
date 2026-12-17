-- ============================================================
-- Fix: Crear motivo_movimiento si no existe y poblar con datos
-- ============================================================

-- ── 1. Crear tabla si no existe ───────────────────────────────
CREATE TABLE IF NOT EXISTS motivo_movimiento (
    id_motivo_movimiento SERIAL      PRIMARY KEY,
    nombre               VARCHAR(80) NOT NULL UNIQUE,
    id_tipo_operacion    SMALLINT    NOT NULL
        REFERENCES tipo_operacion(id_tipo_operacion) ON DELETE RESTRICT,
    activo               BOOLEAN     NOT NULL DEFAULT TRUE
);

-- ── 2. Insertar motivos usando los IDs reales de tipo_operacion
--      Se asignan según tipo_movimiento ('E', 'S', 'T').
--      Ajusta los ids si tu tabla tiene otros valores.

DO $$
DECLARE
    id_entrada  SMALLINT;
    id_salida   SMALLINT;
    id_traslado SMALLINT;
BEGIN
    -- Tomar el primer tipo de cada categoría
    SELECT id_tipo_operacion INTO id_entrada
    FROM tipo_operacion WHERE tipo_movimiento = 'E' ORDER BY id_tipo_operacion LIMIT 1;

    SELECT id_tipo_operacion INTO id_salida
    FROM tipo_operacion WHERE tipo_movimiento = 'S' ORDER BY id_tipo_operacion LIMIT 1;

    SELECT id_tipo_operacion INTO id_traslado
    FROM tipo_operacion WHERE tipo_movimiento = 'T' ORDER BY id_tipo_operacion LIMIT 1;

    -- Insertar motivos solo si no existen
    INSERT INTO motivo_movimiento (nombre, id_tipo_operacion, activo) VALUES
        ('Orden de compra',              id_entrada,  TRUE),
        ('Compra directa',               id_entrada,  TRUE),
        ('Ajuste por diferencia (+)',     id_entrada,  TRUE),
        ('Producción terminada',         id_entrada,  TRUE),
        ('Devolución a proveedor',       id_salida,   TRUE),
        ('Ajuste por diferencia (-)',     id_salida,   TRUE),
        ('Consumo en producción',        id_salida,   TRUE),
        ('Venta directa',                id_salida,   TRUE),
        ('Merma / pérdida',              id_salida,   TRUE),
        ('Reposición entre almacenes',   id_traslado, TRUE)
    ON CONFLICT (nombre) DO NOTHING;

    RAISE NOTICE 'Motivos insertados correctamente.';
END $$;

SELECT id_motivo_movimiento, nombre, id_tipo_operacion, activo
FROM motivo_movimiento
ORDER BY id_tipo_operacion, nombre;
