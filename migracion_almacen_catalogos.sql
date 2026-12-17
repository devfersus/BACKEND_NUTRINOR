-- ============================================================
-- Migración: Crear tablas tipo_operacion y motivo_movimiento
-- (nuevas tablas del módulo Almacén — no existían en BD original)
-- ============================================================

-- ── 1. tipo_operacion ────────────────────────────────────────
CREATE TABLE IF NOT EXISTS tipo_operacion (
    id_tipo_operacion SMALLSERIAL   PRIMARY KEY,
    nombre            VARCHAR(40)   NOT NULL UNIQUE,
    tipo_movimiento   CHAR(1)       NOT NULL CHECK (tipo_movimiento IN ('E','S','T'))
);

-- Datos iniciales
INSERT INTO tipo_operacion (nombre, tipo_movimiento) VALUES
    ('Compra',                   'E'),
    ('Devolución a proveedor',   'S'),
    ('Ajuste de entrada',        'E'),
    ('Ajuste de salida',         'S'),
    ('Traslado entre almacenes', 'T'),
    ('Consumo interno',          'S'),
    ('Venta',                    'S'),
    ('Producción entrada',       'E'),
    ('Producción salida',        'S')
ON CONFLICT (nombre) DO NOTHING;

-- ── 2. motivo_movimiento ─────────────────────────────────────
CREATE TABLE IF NOT EXISTS motivo_movimiento (
    id_motivo_movimiento SERIAL       PRIMARY KEY,
    nombre               VARCHAR(80)  NOT NULL UNIQUE,
    id_tipo_operacion    SMALLINT     NOT NULL
        REFERENCES tipo_operacion(id_tipo_operacion) ON DELETE RESTRICT,
    activo               BOOLEAN      NOT NULL DEFAULT TRUE
);

-- Datos iniciales
INSERT INTO motivo_movimiento (nombre, id_tipo_operacion, activo)
SELECT nombre, id_tipo_op, TRUE FROM (VALUES
    ('Orden de compra',                (SELECT id_tipo_operacion FROM tipo_operacion WHERE nombre = 'Compra')),
    ('Compra directa',                 (SELECT id_tipo_operacion FROM tipo_operacion WHERE nombre = 'Compra')),
    ('Devolución por defecto',         (SELECT id_tipo_operacion FROM tipo_operacion WHERE nombre = 'Devolución a proveedor')),
    ('Diferencia de inventario (+)',   (SELECT id_tipo_operacion FROM tipo_operacion WHERE nombre = 'Ajuste de entrada')),
    ('Diferencia de inventario (-)',   (SELECT id_tipo_operacion FROM tipo_operacion WHERE nombre = 'Ajuste de salida')),
    ('Reposición entre almacenes',     (SELECT id_tipo_operacion FROM tipo_operacion WHERE nombre = 'Traslado entre almacenes')),
    ('Uso en producción',              (SELECT id_tipo_operacion FROM tipo_operacion WHERE nombre = 'Consumo interno'))
) AS t(nombre, id_tipo_op)
ON CONFLICT (nombre) DO NOTHING;

SELECT 'Catálogos de almacén creados.' AS resultado;
