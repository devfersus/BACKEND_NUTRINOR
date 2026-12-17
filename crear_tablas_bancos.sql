-- ============================================================
-- Creación de tablas del módulo Bancos
-- Incluye catálogos, cuentas financieras y movimientos
-- ============================================================

-- ═══════════════════════════════════════════════════════════
-- 1. CATÁLOGOS
-- ═══════════════════════════════════════════════════════════

-- 1a. moneda
CREATE TABLE IF NOT EXISTS moneda (
    id_moneda   SERIAL      PRIMARY KEY,
    nombre      VARCHAR(40) NOT NULL UNIQUE,
    simbolo     VARCHAR(5)  NOT NULL,
    codigo_iso  CHAR(3)     NOT NULL UNIQUE,
    activo      BOOLEAN     NOT NULL DEFAULT TRUE
);

INSERT INTO moneda (nombre, simbolo, codigo_iso, activo) VALUES
    ('Sol',    'S/', 'PEN', TRUE),
    ('Dólar',  '$',  'USD', TRUE),
    ('Euro',   '€',  'EUR', TRUE)
ON CONFLICT (nombre) DO NOTHING;

-- 1b. tipo_cuenta
CREATE TABLE IF NOT EXISTS tipo_cuenta (
    id_tipo_cuenta  SMALLSERIAL PRIMARY KEY,
    nombre          VARCHAR(40) NOT NULL UNIQUE
);

INSERT INTO tipo_cuenta (nombre) VALUES
    ('Corriente'),
    ('Ahorro'),
    ('Efectivo'),
    ('Billetera Digital'),
    ('Caja Chica')
ON CONFLICT (nombre) DO NOTHING;

-- 1c. metodo_pago
CREATE TABLE IF NOT EXISTS metodo_pago (
    id_metodo_pago  SMALLSERIAL PRIMARY KEY,
    nombre          VARCHAR(40) NOT NULL UNIQUE,
    activo          BOOLEAN     NOT NULL DEFAULT TRUE
);

INSERT INTO metodo_pago (nombre, activo) VALUES
    ('Efectivo',              TRUE),
    ('Tarjeta Débito',        TRUE),
    ('Tarjeta Crédito',       TRUE),
    ('Transferencia Bancaria',TRUE),
    ('Cheque',                TRUE),
    ('Yape/Plin',             TRUE),
    ('Depósito',              TRUE)
ON CONFLICT (nombre) DO NOTHING;

-- 1d. tipo_concepto
CREATE TABLE IF NOT EXISTS tipo_concepto (
    id_tipo_concepto    SMALLSERIAL PRIMARY KEY,
    nombre              VARCHAR(40) NOT NULL UNIQUE
);

INSERT INTO tipo_concepto (nombre) VALUES
    ('Ingreso'),
    ('Egreso'),
    ('Mixto')
ON CONFLICT (nombre) DO NOTHING;

-- 1e. concepto
CREATE TABLE IF NOT EXISTS concepto (
    id_concepto         SERIAL      PRIMARY KEY,
    nombre              VARCHAR(80) NOT NULL UNIQUE,
    id_tipo_concepto    SMALLINT    NOT NULL
        REFERENCES tipo_concepto(id_tipo_concepto) ON DELETE RESTRICT,
    pide                VARCHAR(10) NOT NULL DEFAULT 'GLOSA'
        CHECK (pide IN ('GLOSA','CLIENTE','PROVEEDOR','NINGUNO')),
    es_sistema          BOOLEAN     NOT NULL DEFAULT FALSE,
    activo              BOOLEAN     NOT NULL DEFAULT TRUE
);

INSERT INTO concepto (nombre, id_tipo_concepto, pide, es_sistema) VALUES
    ('Cobro de venta',              1, 'CLIENTE',   TRUE),
    ('Pago a proveedor',            2, 'PROVEEDOR',  TRUE),
    ('Apertura de caja',            1, 'NINGUNO',    TRUE),
    ('Cierre de caja',              2, 'NINGUNO',    TRUE),
    ('Transferencia entre cuentas', 3, 'NINGUNO',    TRUE),
    ('Pago de gastos',              2, 'GLOSA',      FALSE),
    ('Cobro de servicio',           1, 'GLOSA',      FALSE),
    ('Ajuste de saldo',             3, 'GLOSA',      TRUE),
    ('Pago de planilla',            2, 'NINGUNO',    FALSE),
    ('Otros ingresos',              1, 'GLOSA',      FALSE),
    ('Otros egresos',               2, 'GLOSA',      FALSE)
ON CONFLICT (nombre) DO NOTHING;

-- ═══════════════════════════════════════════════════════════
-- 2. CUENTAS FINANCIERAS
-- ═══════════════════════════════════════════════════════════

-- 2a. cuenta_financiera
CREATE TABLE IF NOT EXISTS cuenta_financiera (
    id_cuenta       SERIAL          PRIMARY KEY,
    nombre          VARCHAR(80)     NOT NULL UNIQUE,
    id_tipo_cuenta  SMALLINT        NOT NULL
        REFERENCES tipo_cuenta(id_tipo_cuenta),
    id_moneda       INT             NOT NULL
        REFERENCES moneda(id_moneda),
    numero_cuenta   VARCHAR(30),
    saldo_inicial   NUMERIC(14,2)   NOT NULL DEFAULT 0,
    saldo_actual    NUMERIC(14,2)   NOT NULL DEFAULT 0,
    activo          BOOLEAN         NOT NULL DEFAULT TRUE
);

-- 2b. billetera_digital
CREATE TABLE IF NOT EXISTS billetera_digital (
    id_billetera_digital    SERIAL       PRIMARY KEY,
    id_cuenta               INT          NOT NULL UNIQUE
        REFERENCES cuenta_financiera(id_cuenta) ON DELETE CASCADE,
    numero_celular          VARCHAR(15)  NOT NULL,
    titular                 VARCHAR(120)
);

-- ═══════════════════════════════════════════════════════════
-- 3. MOVIMIENTOS FINANCIEROS
-- ═══════════════════════════════════════════════════════════

-- 3a. transferencia (creada antes que movimiento_financiero
--     para que la FK id_transferencia pueda referenciarla)
CREATE TABLE IF NOT EXISTS transferencia (
    id_transferencia    SERIAL          PRIMARY KEY,
    id_cuenta_origen    INT
        REFERENCES cuenta_financiera(id_cuenta),
    id_cuenta_destino   INT             NOT NULL
        REFERENCES cuenta_financiera(id_cuenta),
    monto_salida        NUMERIC(14,2)   NOT NULL,
    monto_llegada       NUMERIC(14,2)   NOT NULL,
    fecha               DATE            NOT NULL DEFAULT CURRENT_DATE,
    glosa               VARCHAR(200),
    id_caja             INT,
    id_usuario          INT
);

-- 3b. movimiento_financiero
CREATE TABLE IF NOT EXISTS movimiento_financiero (
    id_movimiento_financiero    SERIAL          PRIMARY KEY,
    es_ingreso                  BOOLEAN         NOT NULL,
    id_cuenta                   INT
        REFERENCES cuenta_financiera(id_cuenta),
    id_concepto                 INT             NOT NULL
        REFERENCES concepto(id_concepto),
    id_metodo_pago              SMALLINT        NOT NULL
        REFERENCES metodo_pago(id_metodo_pago),
    id_moneda                   INT             NOT NULL
        REFERENCES moneda(id_moneda),
    tipo_cambio                 NUMERIC(10,4)   NOT NULL DEFAULT 1,
    monto                       NUMERIC(14,2)   NOT NULL,
    fecha                       TIMESTAMP       NOT NULL DEFAULT NOW(),
    id_cliente                  INT,
    id_proveedor                INT,
    glosa                       VARCHAR(200),
    descripcion                 TEXT,
    tipo_recibo                 VARCHAR(20),
    numero_recibo               VARCHAR(20),
    id_venta                    INT,
    id_compra                   INT,
    id_caja                     INT,
    id_transferencia            INT
        REFERENCES transferencia(id_transferencia),
    id_letra_credito            INT,
    eliminado                   BOOLEAN         NOT NULL DEFAULT FALSE,
    fecha_eliminacion           TIMESTAMP,
    fecha_registro              TIMESTAMP       NOT NULL DEFAULT NOW(),
    id_usuario                  INT
);

-- 3c. conciliacion
CREATE TABLE IF NOT EXISTS conciliacion (
    id_conciliacion SERIAL          PRIMARY KEY,
    id_cuenta       INT             NOT NULL
        REFERENCES cuenta_financiera(id_cuenta),
    fecha_inicio    DATE            NOT NULL,
    fecha_fin       DATE            NOT NULL,
    saldo_banco     NUMERIC(14,2)   NOT NULL,
    saldo_sistema   NUMERIC(14,2)   NOT NULL,
    diferencia      NUMERIC(14,2)
        GENERATED ALWAYS AS (saldo_banco - saldo_sistema) STORED,
    estado          VARCHAR(10)     NOT NULL DEFAULT 'PENDIENTE'
        CHECK (estado IN ('PENDIENTE','COMPLETADA')),
    fecha_registro  TIMESTAMP       NOT NULL DEFAULT NOW(),
    id_usuario      INT
);

-- ═══════════════════════════════════════════════════════════
-- FIN
-- ═══════════════════════════════════════════════════════════
SELECT 'Tablas Bancos creadas correctamente.' AS resultado;
