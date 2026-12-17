-- =============================================================
-- NUTRINOR - Migración: Tablas nuevas de Bonificaciones y Fórmulas
-- Ejecutar una sola vez contra la base de datos existente.
-- Idempotente: usa CREATE TABLE IF NOT EXISTS.
-- =============================================================

-- ─── 1. BONIFICACIONES ────────────────────────────────────────────────────────

CREATE TABLE IF NOT EXISTS bonificacion (
    id_bonificacion          SERIAL       PRIMARY KEY,
    nombre                   VARCHAR(120) NOT NULL,
    tipo_bonificacion        CHAR(1)      NOT NULL CHECK (tipo_bonificacion IN ('P','M')),
    id_producto_bonificacion INTEGER,
    cantidad_bonificacion    NUMERIC(12,4),
    valor_bonificacion       NUMERIC(12,4),
    es_porcentaje            BOOLEAN      NOT NULL DEFAULT FALSE,
    cantidad_minima          NUMERIC(12,4) NOT NULL,
    id_unidad_medida         INTEGER      NOT NULL,
    fecha_desde              DATE         NOT NULL,
    fecha_hasta              DATE         NOT NULL,
    limite_uso               INTEGER,
    veces_usado              INTEGER      NOT NULL DEFAULT 0,
    aplicar_a                CHAR(1)      NOT NULL CHECK (aplicar_a IN ('P','C')),
    activo                   BOOLEAN      NOT NULL DEFAULT TRUE,
    fecha_creacion           TIMESTAMP    NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS bonificacion_producto (
    id_bonificacion_producto SERIAL  PRIMARY KEY,
    id_bonificacion          INTEGER NOT NULL
        REFERENCES bonificacion(id_bonificacion) ON DELETE CASCADE,
    id_producto              INTEGER NOT NULL,
    CONSTRAINT uq_bonificacion_producto UNIQUE (id_bonificacion, id_producto)
);

CREATE TABLE IF NOT EXISTS bonificacion_categoria (
    id_bonificacion_categoria SERIAL  PRIMARY KEY,
    id_bonificacion           INTEGER NOT NULL
        REFERENCES bonificacion(id_bonificacion) ON DELETE CASCADE,
    id_categoria              INTEGER NOT NULL,
    CONSTRAINT uq_bonificacion_categoria UNIQUE (id_bonificacion, id_categoria)
);

-- Índices de búsqueda frecuente
CREATE INDEX IF NOT EXISTS ix_bonificacion_activo_fechas
    ON bonificacion (activo, fecha_desde, fecha_hasta);

CREATE INDEX IF NOT EXISTS ix_bonificacion_producto_producto
    ON bonificacion_producto (id_producto);

CREATE INDEX IF NOT EXISTS ix_bonificacion_categoria_categoria
    ON bonificacion_categoria (id_categoria);


-- ─── 2. FÓRMULAS DE ALIMENTO BALANCEADO ───────────────────────────────────────

CREATE TABLE IF NOT EXISTS formula_balanceado (
    id_formula_balanceado SERIAL        PRIMARY KEY,
    nombre                VARCHAR(120)  NOT NULL,
    descripcion           VARCHAR(400),
    id_producto           INTEGER       NOT NULL,
    activo                BOOLEAN       NOT NULL DEFAULT TRUE,
    fecha_registro        TIMESTAMP     NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS formula_insumo (
    id_formula_insumo     SERIAL         PRIMARY KEY,
    id_formula_balanceado INTEGER        NOT NULL
        REFERENCES formula_balanceado(id_formula_balanceado) ON DELETE CASCADE,
    id_producto           INTEGER        NOT NULL,
    id_almacen            INTEGER        NOT NULL,
    id_unidad_medida      INTEGER        NOT NULL,
    cantidad              NUMERIC(12,4)  NOT NULL,
    descripcion           VARCHAR(200)
);

-- Índices
CREATE INDEX IF NOT EXISTS ix_formula_balanceado_activo
    ON formula_balanceado (activo);

CREATE INDEX IF NOT EXISTS ix_formula_insumo_formula
    ON formula_insumo (id_formula_balanceado);
