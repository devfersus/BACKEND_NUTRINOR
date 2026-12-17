-- =====================================================================
-- NUTRINOR S.A.C. - BASE DE DATOS COMPLETA (PostgreSQL 16)
-- Une los 8 módulos en el orden en que dependen entre sí:
--   1 contactos, 2 bancos, 3 inventario, 4 almacen, 5 produccion,
--   6 ventas, 7 caja, 8 compras
-- Uso: createdb nutrinor && psql -d nutrinor -v ON_ERROR_STOP=1 -f nutrinor_base_datos.sql
-- Reglas: tablas y columnas en español, snake_case, PK = id_<entidad>
-- =====================================================================


-- #####################################################################
-- ##  MÓDULO CONTACTOS
-- #####################################################################
-- =====================================================================
--  NUTRINOR S.A.C. - Módulo de CONTACTOS (Clientes, Empleados, Proveedores)
--  Motor: PostgreSQL 14+
--  Reglas: tablas y columnas en español, snake_case, PK = id_<entidad>
-- ---------------------------------------------------------------------
--  Resumen de pantallas del sistema anterior (revisadas solo mirando):
--
--  CLIENTES
--   Lista: Nombre, Documento, Teléfono, E-mail. Búsqueda por texto,
--          filtro Todos/Eliminados, paginación, selección múltiple.
--   Acciones: Exportar clientes (Excel), Importar clientes,
--             Categorías de clientes, Borrar seleccionados.
--   Formulario: Nombre completo/Razón social*, Tipo de documento
--     (DNI, RUC, Pasaporte, Carnet de extranjería, Cédula diplomática,
--     Otros), N° documento (botón "Extraer desde la Sunat"), Dirección,
--     Email, Teléfono, Tipo cliente (Jurídico/Natural), Fecha de
--     nacimiento, Sexo (Masculino/Femenino/Otros), Estado civil
--     (Soltero/Casado/Otros), Ubigeo (buscador), Encargado, Categoría,
--     Subcategoría, Emails secundarios (varios), Direcciones secundarias
--     (varias), Referencia/observación (máx. 400), Línea de crédito,
--     Imagen.
--   Modal "Categorías de clientes": agregar nombre + lista con buscador.
--   Detalle: datos del cliente + pestañas Ventas y Productos vendidos.
--
--  EMPLEADOS
--   Lista: Nombre, Documento, Rol, Teléfono. Búsqueda, filtro Estado
--          (Todos/Eliminados). Acciones: Exportar, Borrar seleccionados.
--   Formulario: Nombre*, Apellidos*, Dirección, Documento, Email,
--     Rol (Vendedor), Cumpleaños, Sexo, Teléfono, Imagen.
--   Detalle: datos del empleado + pestaña Ventas.
--
--  PROVEEDORES
--   Lista: Razón social, RUC, Dirección, Teléfono. Búsqueda, filtro
--          Todos/Eliminados. Acciones: Exportar, Importar, Borrar sel.
--   Formulario: RUC* (búsqueda Sunat), Razón social*, Dirección*,
--     Categoría (texto con sugerencias), Teléfono, Email.
--   Detalle: datos del proveedor + pestaña Historial de compras.
-- =====================================================================

BEGIN;

-- ---------------------------------------------------------------------
-- 1. CATÁLOGOS COMPARTIDOS
-- ---------------------------------------------------------------------

-- Tipo de documento de identidad (Catálogo SUNAT N° 06 en codigo_sunat).
-- Se mantienen los ids acordados: 1 DNI, 2 RUC.
CREATE TABLE tipo_documento (
    id_tipo_documento  SMALLINT     PRIMARY KEY,
    nombre             VARCHAR(40)  NOT NULL UNIQUE,
    codigo_sunat       CHAR(1)      NOT NULL UNIQUE,
    longitud           SMALLINT,                       -- largo esperado del número (NULL = libre)
    activo             BOOLEAN      NOT NULL DEFAULT TRUE
);

INSERT INTO tipo_documento (id_tipo_documento, nombre, codigo_sunat, longitud) VALUES
    (1, 'DNI',                              '1', 8),
    (2, 'RUC',                              '6', 11),
    (3, 'PASAPORTE',                        '7', NULL),
    (4, 'CARNET DE EXTRANJERÍA',            '4', NULL),
    (5, 'CÉDULA DIPLOMÁTICA DE IDENTIDAD',  'A', NULL),
    (6, 'OTROS / SIN DOCUMENTO',            '0', NULL);

-- Ubigeo INEI (departamento/provincia/distrito). Cargar el catálogo oficial
-- y luego activar la FK de cliente.ubigeo (ver final del script).
CREATE TABLE ubigeo (
    id_ubigeo     CHAR(6)      PRIMARY KEY,
    departamento  VARCHAR(50)  NOT NULL,
    provincia     VARCHAR(50)  NOT NULL,
    distrito      VARCHAR(80)  NOT NULL
);

-- ---------------------------------------------------------------------
-- 2. CLIENTES
-- ---------------------------------------------------------------------

-- Categoría y subcategoría de cliente (subcategoría = hija de una categoría)
CREATE TABLE categoria_cliente (
    id_categoria_cliente        SERIAL        PRIMARY KEY,
    nombre                      VARCHAR(100)  NOT NULL,
    id_categoria_cliente_padre  INT           REFERENCES categoria_cliente(id_categoria_cliente),
    activo                      BOOLEAN       NOT NULL DEFAULT TRUE,
    CONSTRAINT uq_categoria_cliente UNIQUE (nombre, id_categoria_cliente_padre),
    CONSTRAINT ck_categoria_cliente_padre
        CHECK (id_categoria_cliente_padre IS NULL OR id_categoria_cliente_padre <> id_categoria_cliente)
);

CREATE TABLE cliente (
    id_cliente              SERIAL         PRIMARY KEY,
    nombre_completo         VARCHAR(200)   NOT NULL,          -- nombre o razón social
    id_tipo_documento       SMALLINT       NOT NULL REFERENCES tipo_documento(id_tipo_documento),
    numero_documento        VARCHAR(15),                      -- sin UNIQUE: hay documentos de relleno
    tipo_cliente            CHAR(1)        NOT NULL DEFAULT '2', -- 1 jurídico (empresa), 2 natural
    correo                  VARCHAR(120),
    telefono                VARCHAR(20),
    direccion               VARCHAR(255),
    referencia              VARCHAR(400),                     -- observación libre
    ubigeo                  CHAR(6),
    estado_civil            SMALLINT,                         -- 1 soltero, 2 casado, 3 otros
    sexo                    CHAR(1),                          -- M, F, O (migrar como NULL)
    fecha_nacimiento        DATE,
    encargado               VARCHAR(150),
    id_categoria_cliente    INT            REFERENCES categoria_cliente(id_categoria_cliente),
    id_subcategoria_cliente INT            REFERENCES categoria_cliente(id_categoria_cliente),
    linea_credito           NUMERIC(12,2)  CHECK (linea_credito IS NULL OR linea_credito >= 0),
    imagen                  VARCHAR(255),                     -- ruta/URL de la imagen
    slug                    VARCHAR(60)    UNIQUE,
    activo                  BOOLEAN        NOT NULL DEFAULT TRUE, -- FALSE = "Eliminados"
    fecha_registro          TIMESTAMP      NOT NULL DEFAULT now(),
    fecha_eliminacion       TIMESTAMP,
    CONSTRAINT ck_cliente_tipo         CHECK (tipo_cliente IN ('1','2')),
    CONSTRAINT ck_cliente_sexo         CHECK (sexo IS NULL OR sexo IN ('M','F','O')),
    CONSTRAINT ck_cliente_estado_civil CHECK (estado_civil IS NULL OR estado_civil IN (1,2,3))
);

-- Emails secundarios del cliente
CREATE TABLE cliente_correo (
    id_cliente_correo  SERIAL        PRIMARY KEY,
    id_cliente         INT           NOT NULL REFERENCES cliente(id_cliente) ON DELETE CASCADE,
    correo             VARCHAR(120)  NOT NULL,
    CONSTRAINT uq_cliente_correo UNIQUE (id_cliente, correo)
);

-- Direcciones secundarias del cliente (usadas en facturación)
CREATE TABLE cliente_direccion (
    id_cliente_direccion  SERIAL        PRIMARY KEY,
    id_cliente            INT           NOT NULL REFERENCES cliente(id_cliente) ON DELETE CASCADE,
    direccion             VARCHAR(255)  NOT NULL,
    CONSTRAINT uq_cliente_direccion UNIQUE (id_cliente, direccion)
);

CREATE INDEX ix_cliente_nombre    ON cliente (nombre_completo);
CREATE INDEX ix_cliente_documento ON cliente (numero_documento);

-- ---------------------------------------------------------------------
-- 3. EMPLEADOS (antes "vendedor")
-- ---------------------------------------------------------------------

CREATE TABLE rol (
    id_rol  SERIAL       PRIMARY KEY,
    nombre  VARCHAR(50)  NOT NULL UNIQUE,
    activo  BOOLEAN      NOT NULL DEFAULT TRUE
);
INSERT INTO rol (nombre) VALUES ('Vendedor');

CREATE TABLE empleado (
    id_empleado       SERIAL        PRIMARY KEY,
    nombres           VARCHAR(100)  NOT NULL,
    apellidos         VARCHAR(100),                 -- obligatorio en pantalla; NULL solo para datos migrados sin separar
    nombre_completo   VARCHAR(201)  GENERATED ALWAYS AS (trim(nombres || ' ' || coalesce(apellidos, ''))) STORED,
    numero_documento  VARCHAR(15)   UNIQUE,
    direccion         VARCHAR(255),
    correo            VARCHAR(120),
    telefono          VARCHAR(20),
    id_rol            INT           NOT NULL REFERENCES rol(id_rol),
    fecha_nacimiento  DATE,                         -- "Cumpleaños"
    sexo              CHAR(1),
    imagen            VARCHAR(255),
    slug              VARCHAR(60)   UNIQUE,
    activo            BOOLEAN       NOT NULL DEFAULT TRUE,
    fecha_registro    TIMESTAMP     NOT NULL DEFAULT now(),
    fecha_eliminacion TIMESTAMP,
    CONSTRAINT ck_empleado_sexo CHECK (sexo IS NULL OR sexo IN ('M','F','O'))
);

CREATE INDEX ix_empleado_nombre ON empleado (nombre_completo);

-- ---------------------------------------------------------------------
-- 4. PROVEEDORES
-- ---------------------------------------------------------------------

CREATE TABLE categoria_proveedor (
    id_categoria_proveedor  SERIAL        PRIMARY KEY,
    nombre                  VARCHAR(100)  NOT NULL UNIQUE,
    activo                  BOOLEAN       NOT NULL DEFAULT TRUE
);

CREATE TABLE proveedor (
    id_proveedor            SERIAL        PRIMARY KEY,
    razon_social            VARCHAR(200)  NOT NULL,
    id_tipo_documento       SMALLINT      NOT NULL REFERENCES tipo_documento(id_tipo_documento),
    numero_documento        VARCHAR(15),             -- sin UNIQUE: hay documentos de relleno
    direccion               VARCHAR(255),            -- obligatorio en pantalla; NULL para datos migrados vacíos
    telefono                VARCHAR(20),
    correo                  VARCHAR(120),
    id_categoria_proveedor  INT           REFERENCES categoria_proveedor(id_categoria_proveedor),
    id_empleado             INT           REFERENCES empleado(id_empleado), -- si el proveedor es también empleado
    activo                  BOOLEAN       NOT NULL DEFAULT TRUE,
    fecha_registro          TIMESTAMP     NOT NULL DEFAULT now(),
    fecha_eliminacion       TIMESTAMP
);

CREATE INDEX ix_proveedor_razon_social ON proveedor (razon_social);
CREATE INDEX ix_proveedor_documento    ON proveedor (numero_documento);

-- ---------------------------------------------------------------------
-- 5. FK pendiente: activar cuando la tabla ubigeo tenga el catálogo INEI
-- ---------------------------------------------------------------------
-- ALTER TABLE cliente ADD CONSTRAINT fk_cliente_ubigeo
--     FOREIGN KEY (ubigeo) REFERENCES ubigeo(id_ubigeo);

COMMIT;

-- ---------------------------------------------------------------------
-- NOTAS DE MIGRACIÓN
--  * tipo_documento del sistema anterior: clientes usan 1 DNI / 2 RUC;
--    proveedores usan el código SUNAT (6 = RUC) incluso para DNIs, porque
--    la pantalla de proveedor solo pide "RUC". Deducir por largo:
--    11 dígitos = 2 (RUC), 8 dígitos = 1 (DNI), otro = 6 (OTROS).
--  * tipo_cliente: Jurídico -> '1', Natural -> '2'.
--  * Textos vacíos, "-" o "- - LT. -" -> NULL.
--  * sexo de clientes no es confiable -> NULL.
--  * empleado: el JSON trae full_name; cargarlo en nombres y dejar
--    apellidos NULL, o separarlo a mano (son 8 registros).
-- ---------------------------------------------------------------------


-- #####################################################################
-- ##  MÓDULO BANCOS
-- #####################################################################
-- =====================================================================
--  NUTRINOR S.A.C. - Módulo de BANCOS (cuentas, movimientos,
--  transferencias y conciliaciones)
--  Motor: PostgreSQL 14+
--  Reglas: tablas y columnas en español, snake_case, PK = id_<entidad>
-- ---------------------------------------------------------------------
--  Resumen de pantallas del sistema anterior (revisadas solo mirando):
--
--  LISTA DE CUENTAS
--   Tarjeta "Total en soles". Tabla: Nombre de la cuenta, Tipo de
--   cuenta, Número de la cuenta, Saldo. Botón "Nueva cuenta bancaria".
--
--  FORMULARIO NUEVA / EDITAR CUENTA
--   Tipo de cuenta* (Banco, Tarjeta de crédito, Efectivo), Nombre de la
--   cuenta*, Saldo inicial* (en Tarjeta se llama "Saldo deuda inicial"),
--   Moneda, Tasa (tipo de cambio), Número de la cuenta, Descripción.
--   No tiene opción de "ajuste": FALTANTES/SOBRANTES se crearon como Banco.
--
--  DETALLE DE CUENTA
--   Balance de cuenta, moneda, gráfico de ingresos/egresos por concepto.
--   Transacciones: filtro Tipo (Todos/Ingresos/Egresos), rango de fechas,
--   búsqueda, exportar. Columnas: Fecha, Cliente/Beneficiario,
--   Nro. de comprobante, Tipo (ingreso/egreso), Concepto, billetera, Monto.
--   Botones: Agregar dinero, Retirar dinero, Transferencia, Conciliar,
--   Más acciones (Conciliaciones, Editar).
--
--  AGREGAR DINERO (= Nuevo ingreso de Tesorería)
--   Cliente, Concepto (árbol), Forma de pago*, Cuenta banco, Fecha,
--   Descripción, Glosa, Adjuntar archivo, ¿Vinculado a ventas? (Sí/No),
--   Moneda*, Monto*, Tasa*.
--  RETIRAR DINERO (= Nuevo egreso de Tesorería)
--   Beneficiario (proveedor), Concepto (árbol), Forma de pago*,
--   Cuenta de banco*, Fecha, Descripción, Glosa, Adjuntar archivo,
--   ¿Vinculado a compras? (Sí/No), Moneda*, Monto*, Tasa*.
--  TRANSFERENCIA ENTRE CUENTAS (modal)
--   Cuenta de origen*, Cuenta destino*, Monto de salida*, Monto de
--   llegada* (otra moneda), Fecha transferencia, Adjuntar archivo, Glosa*.
--  CONCILIAR
--   Cuenta banco, Fecha, Saldo inicial, Gastos bancarios, Impuestos
--   bancarios, Entradas bancarias, Saldo final*, Diferencia; lista de
--   movimientos con casillas para marcar los conciliados.
--  CONCILIACIONES (historial)
--   Fecha, Gastos bancarios, Impuestos bancarios, Entradas bancarias,
--   Saldo inicial, Saldo final.
-- =====================================================================

BEGIN;

-- ---------------------------------------------------------------------
-- 1. CATÁLOGOS
-- ---------------------------------------------------------------------

-- Moneda (ya acordada; IF NOT EXISTS por si se corre después de otro módulo)
CREATE TABLE IF NOT EXISTS moneda (
    id_moneda      SERIAL         PRIMARY KEY,
    nombre         VARCHAR(30)    NOT NULL,          -- SOL
    codigo_iso     CHAR(3)        NOT NULL UNIQUE,   -- PEN
    simbolo        VARCHAR(5)     NOT NULL,          -- S/
    plural         VARCHAR(30),                      -- Soles
    tipo_cambio    NUMERIC(10,4)  NOT NULL DEFAULT 1,
    idioma         CHAR(2),
    pais           CHAR(2)
);

INSERT INTO moneda (id_moneda, nombre, codigo_iso, simbolo, plural, tipo_cambio, idioma, pais)
VALUES (1, 'SOL', 'PEN', 'S/', 'Soles', 1, 'es', 'PE')
ON CONFLICT DO NOTHING;
SELECT setval(pg_get_serial_sequence('moneda','id_moneda'), (SELECT MAX(id_moneda) FROM moneda));

-- Tipo de cuenta. 1-3 son los del formulario anterior.
-- 4 AJUSTE es nuevo: para FALTANTES y SOBRANTES DE DINERO.
CREATE TABLE tipo_cuenta (
    id_tipo_cuenta  SMALLINT     PRIMARY KEY,
    nombre          VARCHAR(30)  NOT NULL UNIQUE,
    es_deuda        BOOLEAN      NOT NULL DEFAULT FALSE   -- Tarjeta: el saldo es deuda
);

INSERT INTO tipo_cuenta (id_tipo_cuenta, nombre, es_deuda) VALUES
    (1, 'BANCO',              FALSE),
    (2, 'TARJETA DE CRÉDITO', TRUE),
    (3, 'EFECTIVO',           FALSE),
    (4, 'AJUSTE',             FALSE);

-- Forma de pago (Efectivo, Visa, Cheque, Depósito, Yape, Plin).
-- id_tipo_cuenta indica en qué tipo de cuenta cae el dinero.
CREATE TABLE metodo_pago (
    id_metodo_pago  SMALLINT     PRIMARY KEY,
    nombre          VARCHAR(40)  NOT NULL UNIQUE,
    id_tipo_cuenta  SMALLINT     REFERENCES tipo_cuenta(id_tipo_cuenta),
    activo          BOOLEAN      NOT NULL DEFAULT TRUE
);

INSERT INTO metodo_pago (id_metodo_pago, nombre, id_tipo_cuenta) VALUES
    (1, 'EFECTIVO',          3),
    (2, 'VISA',              2),
    (3, 'CHEQUE',            NULL),
    (4, 'DEPÓSITO A CUENTA', 1),
    (5, 'YAPE',              1),
    (6, 'PLIN',              1);

-- Tipo de concepto (naturaleza contable del concepto)
CREATE TABLE tipo_concepto (
    id_tipo_concepto  SMALLINT     PRIMARY KEY,
    nombre            VARCHAR(20)  NOT NULL UNIQUE
);

INSERT INTO tipo_concepto (id_tipo_concepto, nombre) VALUES
    (1, 'INGRESO'), (2, 'EGRESO'), (3, 'PASIVO'), (4, 'PATRIMONIO'), (5, 'ACTIVO');

-- Concepto de movimiento (árbol padre/hijo). Se conservan los ids del
-- sistema anterior para que los movimientos migren sin traducir.
-- pide: qué dato pide el formulario al elegirlo (CLIENTE, PROVEEDOR, GLOSA).
CREATE TABLE concepto (
    id_concepto        INT           PRIMARY KEY,
    nombre             VARCHAR(80)   NOT NULL,
    id_tipo_concepto   SMALLINT      NOT NULL REFERENCES tipo_concepto(id_tipo_concepto),
    id_concepto_padre  INT           REFERENCES concepto(id_concepto),
    pide               VARCHAR(10)   NOT NULL DEFAULT 'GLOSA'
                                     CHECK (pide IN ('CLIENTE','PROVEEDOR','GLOSA')),
    es_sistema         BOOLEAN       NOT NULL DEFAULT FALSE,   -- no editable (transferencias)
    activo             BOOLEAN       NOT NULL DEFAULT TRUE
);

INSERT INTO concepto (id_concepto, nombre, id_tipo_concepto, id_concepto_padre, pide) VALUES
    -- Ingresos
    (1,  'Ventas',                                1, NULL, 'CLIENTE'),
    (2,  'Ingresos no operacionales',             1, NULL, 'GLOSA'),
    (3,  'Otros ingresos',                        1, 2,    'GLOSA'),
    (4,  'Ingresos por interés',                  1, 2,    'GLOSA'),
    (5,  'Devoluciones en ventas',                1, NULL, 'PROVEEDOR'),
    (6,  'Ingreso sin identificar',               1, NULL, 'GLOSA'),
    -- Egresos
    (8,  'Alquiler de equipos y licencias',       2, NULL, 'GLOSA'),
    (9,  'Comisiones y honorarios',               2, NULL, 'GLOSA'),
    (10, 'Transporte y mensajería',               2, NULL, 'GLOSA'),
    (11, 'Legales',                               2, NULL, 'GLOSA'),
    (12, 'Nómina',                                2, NULL, 'GLOSA'),
    (13, 'ESSALUD',                               2, 12,   'GLOSA'),
    (14, 'Gratificaciones',                       2, 12,   'GLOSA'),
    (15, 'EPPS',                                  2, 12,   'GLOSA'),
    (16, 'Dotación',                              2, 12,   'GLOSA'),
    (17, 'Publicidad',                            2, NULL, 'GLOSA'),
    (18, 'Seguros y seguridad',                   2, NULL, 'GLOSA'),
    (19, 'Servicios bancarios',                   2, NULL, 'GLOSA'),
    (20, 'Suscripciones y afiliaciones',          2, NULL, 'GLOSA'),
    (21, 'Mantenimiento e instalaciones',         2, NULL, 'GLOSA'),
    (22, 'Viajes y viáticos',                     2, NULL, 'GLOSA'),
    (23, 'Costo de la mercancía vendida',         2, NULL, 'GLOSA'),
    (24, 'Flete y envíos',                        2, 23,   'GLOSA'),
    (25, 'Mano de obra',                          2, 23,   'GLOSA'),
    (26, 'Materias primas',                       2, 23,   'GLOSA'),
    (27, 'Ajustes al inventario',                 2, 23,   'GLOSA'),
    (28, 'Gastos bancarios',                      2, NULL, 'GLOSA'),
    (29, 'Cuentas incobrables',                   2, NULL, 'GLOSA'),
    (30, 'Otros impuestos',                       2, NULL, 'GLOSA'),
    (31, 'Gastos administrativos',                2, NULL, 'GLOSA'),
    (32, 'Arrendamiento',                         2, 31,   'GLOSA'),
    (33, 'Internet y telecomunicaciones',         2, 31,   'GLOSA'),
    (34, 'Aseo y cafetería',                      2, 31,   'GLOSA'),
    (35, 'Papelería',                             2, 31,   'GLOSA'),
    (36, 'Servicios públicos',                    2, 31,   'GLOSA'),
    (37, 'Costo servicios vendidos',              2, NULL, 'GLOSA'),
    (38, 'Egresos no operacionales',              2, NULL, 'GLOSA'),
    (39, 'Diferencia en cambio',                  2, 38,   'GLOSA'),
    (40, 'Descuento financiero',                  2, 38,   'GLOSA'),
    (41, 'Ajustes por aproximaciones en cálculos',2, 38,   'GLOSA'),
    (74, 'Varios',                                2, NULL, 'GLOSA'),
    -- Pasivos
    (42, 'Cuentas por pagar - proveedores',       3, NULL, 'GLOSA'),
    (43, 'Obligaciones financieras y préstamos a terceros', 3, NULL, 'GLOSA'),
    (44, 'Retenciones por pagar',                 3, NULL, 'GLOSA'),
    (45, 'Detracción por pagar',                  3, 44,   'GLOSA'),
    (46, 'Otro tipo de retención por pagar',      3, 44,   'GLOSA'),
    (47, 'Impuestos por pagar',                   3, NULL, 'GLOSA'),
    (48, 'IGV por pagar',                         3, 47,   'GLOSA'),
    (49, 'Otro tipo de impuesto por pagar',       3, 47,   'GLOSA'),
    (50, 'Cuentas por pagar - tarjetas de crédito', 3, NULL, 'GLOSA'),
    (51, 'Cuentas por pagar - devoluciones',      3, NULL, 'GLOSA'),
    (52, 'Avances y anticipos recibidos',         3, NULL, 'GLOSA'),
    -- Patrimonio
    (53, 'Capital accionistas',                   4, NULL, 'GLOSA'),
    (54, 'Utilidades',                            4, NULL, 'GLOSA'),
    (55, 'Ajustes iniciales - Bancos',            4, NULL, 'GLOSA'),
    (56, 'Ajustes iniciales - Inventario',        4, NULL, 'GLOSA'),
    -- Activos
    (57, 'Inversiones',                           5, NULL, 'GLOSA'),
    (58, 'Préstamos a terceros',                  5, NULL, 'GLOSA'),
    (59, 'Activos fijos',                         5, NULL, 'GLOSA'),
    (60, 'Retenciones a favor',                   5, NULL, 'GLOSA'),
    (61, 'Detracción a favor',                    5, 60,   'GLOSA'),
    (62, 'Otro tipo de retención a favor',        5, 60,   'GLOSA'),
    (63, 'Impuestos a favor',                     5, NULL, 'GLOSA'),
    (64, 'IGV a favor',                           5, 63,   'GLOSA'),
    (65, 'Otro tipo de impuesto a favor',         5, 63,   'GLOSA'),
    (66, 'Activo corriente',                      5, NULL, 'GLOSA'),
    (67, 'Cuentas por cobrar',                    5, 66,   'GLOSA'),
    (68, 'Bancos',                                5, 66,   'GLOSA'),
    (71, 'Inventario',                            5, 66,   'GLOSA'),
    (72, 'Cuentas por cobrar - devoluciones',     5, NULL, 'GLOSA'),
    (73, 'Avances y anticipos entregados',        5, NULL, 'GLOSA');

-- Conceptos internos de transferencias (998 visto en los datos; 999 supuesto)
INSERT INTO concepto (id_concepto, nombre, id_tipo_concepto, pide, es_sistema) VALUES
    (998, 'Ingreso por transferencia', 1, 'GLOSA', TRUE),
    (999, 'Egreso por transferencia',  2, 'GLOSA', TRUE);

-- ---------------------------------------------------------------------
-- 2. CUENTAS
-- ---------------------------------------------------------------------

CREATE TABLE cuenta_financiera (
    id_cuenta        SERIAL         PRIMARY KEY,
    id_tipo_cuenta   SMALLINT       NOT NULL REFERENCES tipo_cuenta(id_tipo_cuenta),
    nombre           VARCHAR(100)   NOT NULL,
    numero_cuenta    VARCHAR(30),
    id_moneda        INT            NOT NULL REFERENCES moneda(id_moneda),
    tipo_cambio      NUMERIC(10,4)  NOT NULL DEFAULT 1,
    saldo_inicial    NUMERIC(14,2)  NOT NULL DEFAULT 0,   -- en Tarjeta = deuda inicial
    saldo            NUMERIC(14,2)  NOT NULL DEFAULT 0,   -- saldo migrado; ver v_saldo_cuenta
    fecha_apertura   DATE,
    descripcion      VARCHAR(255),
    activo           BOOLEAN        NOT NULL DEFAULT TRUE,
    fecha_registro   TIMESTAMP      NOT NULL DEFAULT now(),
    CONSTRAINT uq_cuenta_nombre UNIQUE (nombre)
);

-- Billeteras digitales asociadas a una cuenta (Yape -> cuenta Yape).
-- En el sistema anterior "digital_wallet" es la forma de pago 5/6.
CREATE TABLE billetera_digital (
    id_billetera    SERIAL    PRIMARY KEY,
    id_cuenta       INT       NOT NULL REFERENCES cuenta_financiera(id_cuenta) ON DELETE CASCADE,
    id_metodo_pago  SMALLINT  NOT NULL REFERENCES metodo_pago(id_metodo_pago),
    CONSTRAINT uq_billetera UNIQUE (id_cuenta, id_metodo_pago)
);

-- ---------------------------------------------------------------------
-- 3. CONCILIACIONES
-- ---------------------------------------------------------------------

CREATE TABLE conciliacion (
    id_conciliacion      SERIAL         PRIMARY KEY,
    id_cuenta            INT            NOT NULL REFERENCES cuenta_financiera(id_cuenta),
    fecha                DATE           NOT NULL,
    saldo_inicial        NUMERIC(14,2)  NOT NULL DEFAULT 0,
    gastos_bancarios     NUMERIC(14,2)  NOT NULL DEFAULT 0,
    impuestos_bancarios  NUMERIC(14,2)  NOT NULL DEFAULT 0,
    entradas_bancarias   NUMERIC(14,2)  NOT NULL DEFAULT 0,
    saldo_final          NUMERIC(14,2)  NOT NULL,          -- saldo según el extracto
    diferencia           NUMERIC(14,2)  NOT NULL DEFAULT 0,
    fecha_registro       TIMESTAMP      NOT NULL DEFAULT now()
);

-- ---------------------------------------------------------------------
-- 4. TRANSFERENCIAS
-- ---------------------------------------------------------------------

-- Cabecera de la transferencia. Genera dos movimientos: egreso (999) en
-- origen e ingreso (998) en destino, ambos con id_transferencia.
CREATE TABLE transferencia (
    id_transferencia   SERIAL         PRIMARY KEY,
    id_cuenta_origen   INT            NOT NULL REFERENCES cuenta_financiera(id_cuenta),
    id_cuenta_destino  INT            NOT NULL REFERENCES cuenta_financiera(id_cuenta),
    monto_salida       NUMERIC(14,2)  NOT NULL CHECK (monto_salida > 0),   -- moneda de origen
    monto_llegada      NUMERIC(14,2)  NOT NULL CHECK (monto_llegada > 0),  -- moneda de destino
    fecha              DATE           NOT NULL,
    glosa              TEXT           NOT NULL,
    archivo_adjunto    VARCHAR(255),
    fecha_registro     TIMESTAMP      NOT NULL DEFAULT now(),
    CONSTRAINT ck_transferencia_cuentas CHECK (id_cuenta_origen <> id_cuenta_destino)
);

-- ---------------------------------------------------------------------
-- 5. MOVIMIENTOS (Agregar dinero / Retirar dinero / transferencias)
-- ---------------------------------------------------------------------

CREATE TABLE movimiento_financiero (
    id_movimiento_financiero  SERIAL         PRIMARY KEY,
    es_ingreso                BOOLEAN        NOT NULL,          -- TRUE ingreso, FALSE egreso
    id_cuenta                 INT            NOT NULL REFERENCES cuenta_financiera(id_cuenta),
    id_concepto               INT            NOT NULL REFERENCES concepto(id_concepto),
    id_metodo_pago            SMALLINT       NOT NULL REFERENCES metodo_pago(id_metodo_pago),
    id_moneda                 INT            NOT NULL REFERENCES moneda(id_moneda),
    tipo_cambio               NUMERIC(10,4)  NOT NULL DEFAULT 1,
    monto                     NUMERIC(14,2)  NOT NULL CHECK (monto > 0),
    monto_moneda_extranjera   NUMERIC(14,2)  NOT NULL DEFAULT 0,
    fecha                     TIMESTAMP      NOT NULL,
    id_cliente                INT            REFERENCES cliente(id_cliente),
    id_proveedor              INT            REFERENCES proveedor(id_proveedor),
    glosa                     TEXT,
    descripcion               TEXT,
    -- Comprobante interno (Recibo de ingreso / Recibo de egreso)
    tipo_recibo               VARCHAR(20)    CHECK (tipo_recibo IN ('RECIBO DE INGRESO','RECIBO DE EGRESO')),
    numero_recibo             VARCHAR(20),                       -- 001-00035538
    -- Vínculos con otros módulos (FK cuando existan esas tablas)
    id_venta                  INT,                               -- "vinculado a ventas"
    id_compra                 INT,                               -- "vinculado a compras"
    id_caja                   INT,                               -- turno de caja que lo registró
    id_usuario                INT,                               -- usuario que lo registró
    id_transferencia          INT            REFERENCES transferencia(id_transferencia) ON DELETE CASCADE,
    id_conciliacion           INT            REFERENCES conciliacion(id_conciliacion),
    archivo_adjunto           VARCHAR(255),
    eliminado                 BOOLEAN        NOT NULL DEFAULT FALSE,
    fecha_eliminacion         TIMESTAMP,
    fecha_registro            TIMESTAMP      NOT NULL DEFAULT now(),
    CONSTRAINT ck_mov_contraparte CHECK (NOT (id_cliente IS NOT NULL AND id_proveedor IS NOT NULL))
);

CREATE INDEX ix_mov_cuenta_fecha  ON movimiento_financiero (id_cuenta, fecha DESC);
CREATE INDEX ix_mov_concepto      ON movimiento_financiero (id_concepto);
CREATE INDEX ix_mov_conciliacion  ON movimiento_financiero (id_conciliacion);
CREATE INDEX ix_mov_transferencia ON movimiento_financiero (id_transferencia);

-- ---------------------------------------------------------------------
-- 6. VISTAS
-- ---------------------------------------------------------------------

-- Saldo calculado desde los movimientos, para comparar con el migrado.
CREATE VIEW v_saldo_cuenta AS
SELECT c.id_cuenta,
       c.nombre,
       t.nombre                                   AS tipo_cuenta,
       c.saldo                                    AS saldo_migrado,
       c.saldo_inicial
         + COALESCE(SUM(CASE WHEN m.es_ingreso THEN m.monto ELSE -m.monto END), 0)
                                                  AS saldo_calculado
FROM cuenta_financiera c
JOIN tipo_cuenta t ON t.id_tipo_cuenta = c.id_tipo_cuenta
LEFT JOIN movimiento_financiero m ON m.id_cuenta = c.id_cuenta AND NOT m.eliminado
GROUP BY c.id_cuenta, t.nombre;

-- Lista de transacciones como la muestra el detalle de cuenta.
CREATE VIEW v_transaccion_cuenta AS
SELECT m.id_movimiento_financiero,
       m.id_cuenta,
       m.fecha,
       COALESCE(cl.nombre_completo, pr.razon_social)          AS cliente_beneficiario,
       m.numero_recibo,
       CASE WHEN m.es_ingreso THEN 'INGRESO' ELSE 'EGRESO' END AS tipo,
       co.nombre                                     AS concepto,
       mp.nombre                                     AS forma_pago,
       m.monto,
       m.id_conciliacion IS NOT NULL                 AS conciliado
FROM movimiento_financiero m
JOIN concepto co    ON co.id_concepto = m.id_concepto
JOIN metodo_pago mp ON mp.id_metodo_pago = m.id_metodo_pago
LEFT JOIN cliente cl   ON cl.id_cliente = m.id_cliente
LEFT JOIN proveedor pr ON pr.id_proveedor = m.id_proveedor
WHERE NOT m.eliminado;

-- ---------------------------------------------------------------------
-- 7. DATOS INICIALES: las 7 cuentas actuales
-- ---------------------------------------------------------------------

INSERT INTO cuenta_financiera (id_cuenta, id_tipo_cuenta, nombre, numero_cuenta, id_moneda, saldo, fecha_apertura) VALUES
    (1, 3, 'CAJA GENERAL',           NULL,            1, 334026.78, NULL),
    (2, 1, 'Yape (SOL)',             '902226280',     1, 102938.19, '2025-01-02'),
    (3, 1, 'PLIN',                   NULL,            1,   1945.70, NULL),
    (4, 1, 'Banco de crédito (SOL)', '5707111170074', 1,    611.00, NULL),
    (5, 1, 'Banco Interbank (SOL)',  '8983260479565', 1,    754.00, NULL),
    (6, 4, 'SOBRANTES DE DINERO',    NULL,            1,   5123.22, '2024-12-23'),
    (7, 4, 'FALTANTES DE DINERO',    NULL,            1,     18.40, '2024-12-23');
SELECT setval(pg_get_serial_sequence('cuenta_financiera','id_cuenta'), 7);

INSERT INTO billetera_digital (id_cuenta, id_metodo_pago) VALUES
    (2, 5),   -- Yape
    (3, 6);   -- Plin

COMMIT;

-- ---------------------------------------------------------------------
-- NOTAS DE MIGRACIÓN
--  * Requiere antes: modulo_contactos.sql (cliente, proveedor).
--  * Cambio frente a lo acordado: cuenta_financiera.tipo_cuenta pasa a
--    id_tipo_cuenta (FK a tipo_cuenta) y billetera_digital guarda
--    id_metodo_pago en lugar del texto "Yape"/"Plin".
--  * FALTANTES y SOBRANTES (ids 7 y 6) pasan a tipo 4 AJUSTE.
--  * Endpoint de movimientos: /api/v1/bank/history_movement/<id_cuenta>/
--      id -> id_movimiento_financiero      type -> es_ingreso
--      bank -> id_cuenta                   concept -> id_concepto
--      payment_method -> id_metodo_pago    currency -> id_moneda
--      exchange_rate -> tipo_cambio        amount -> monto
--      foreign_amount -> monto_moneda_extranjera
--      date -> fecha                       client -> id_cliente
--      provider -> id_proveedor            gloss -> glosa
--      voucher_name -> tipo_recibo ("sin voucher" -> NULL)
--      nro_voucher -> numero_recibo        caja -> id_caja
--      user_id -> id_usuario               is_conciliate -> (id_conciliacion)
--      document_path.url_file -> archivo_adjunto ("No adjuntado" -> NULL)
--    Se descartan: date_time, new_date, hdate, concept_name, method_name,
--    beneficiary, import_entry, import_out, currency_data, user (son
--    textos derivados).
--  * client = 1 es el cliente genérico "CLIENTE" del sistema anterior.
--  * sales_receipt (TK01-00032085) es el comprobante de venta: se usa
--    para llenar id_venta cuando se migre Ventas.
--  * Transferencias: en los datos vienen como movimientos con concepto
--    998 y transfer_data.is_transfer = false, sin enlace con su par.
--    Se migran como movimientos sueltos (id_transferencia NULL); las
--    nuevas sí usan la tabla transferencia. El id 999 es supuesto.
--  * Conciliaciones: Interbank no tiene ninguna; revisar las demás en
--    /api/v1/bank/conciliations/<id_cuenta>/.
--  * Después de migrar movimientos, comparar v_saldo_cuenta y ajustar
--    saldo_inicial si saldo_calculado <> saldo_migrado.
-- ---------------------------------------------------------------------


-- #####################################################################
-- ##  MÓDULO INVENTARIO
-- #####################################################################
-- =====================================================================
--  NUTRINOR S.A.C. - Módulo de INVENTARIO
--  (Productos, Variantes, Categorías, Descuentos, Unidades de medida)
--  Motor: PostgreSQL 15+   (usa UNIQUE NULLS NOT DISTINCT)
--  Reglas: tablas y columnas en español, snake_case, PK = id_<entidad>
--  Orden de ejecución: modulo_contactos.sql -> modulo_bancos.sql -> este
--    (usa ubigeo, proveedor y moneda de esos scripts)
-- ---------------------------------------------------------------------
--  Resumen de pantallas del sistema anterior (revisadas solo mirando):
--
--  PRODUCTOS
--   Lista: Producto, SKU, Categoría, Precio de venta, Precio de compra,
--     Stock (con unidad; al pasar el mouse muestra stock por almacén).
--     Búsqueda por texto, filtro por almacén (Todos / ALMACEN GENERAL /
--     INSUMOS / TIENDA / PRODUCTOS ELIMINADOS), paginación.
--   Acciones: Exportar productos, Importar productos, Edición de
--     productos (edición masiva por Excel en 5 pasos), Generar código
--     de barras.
--   Formulario: Código de barras (se genera si se deja vacío), SKU
--     (mín. 3, único), Código SUNAT (8 dígitos), Descripción* (máx. 200,
--     única), Categoría, Tipo de impuesto*, Unidad de medida*, Fecha de
--     vencimiento, Tipo de producto, Es favorito, Es visible para la
--     venta, Vender por monto, Vender a granel, Referencia y
--     Observación (máx. 400), Imagen.
--     Precios: precio variable, venta*, compra, ganancia deseada %,
--     precio sugerido, precio mínimo de venta, precios por punto de
--     venta (almacén).
--     Precios por unidad de medida: Unidad, Abreviación, Cantidad,
--     Precio, Configurar (precio Principal y por punto de venta).
--     Producto compuesto: Producto, Unidad, Almacén, Cantidad, Precio
--     venta; muestra suma de precios de venta y de compra.
--     Ubicación (almacenes), Stock por almacén, Lotes (código y fecha de
--     vencimiento), Notificación de límite de stock.
--   Detalle: datos + Precio promedio + Tasa de cambio; pestañas Ventas,
--     Cotizaciones, Compras, Entradas, Salidas, Historial de precios
--     (por proveedor y laboratorio). Botones Kardex, Editar, Clonar.
--   Kardex: Fecha, Hora, Movimiento, Tipo, Precio de compra, Cantidad,
--     Precio promedio, Existencias; filtro por fechas y almacén.
--   Alertas: por expirar, vencidos, por agotar.
--
--  VARIANTES   Descripción* (ej. Color) + lista de valores (Rojo, Azul).
--  CATEGORÍAS  Nombre + N° de productos asignados.
--  DESCUENTOS  Tipo (S/ o %), Valor, Desde*, Hasta*, Límite de uso
--              (Ilimitado o N), Aplicar a (Productos o Categorías).
--  UNIDADES    Nombre*, Plural*, Etiqueta, Código SUNAT (catálogo 03),
--              Abreviación* (máx. 5), Tipo de dato (ENTERO/DECIMAL),
--              Unidad de dependencia y Equivalencia.
-- =====================================================================

BEGIN;

CREATE EXTENSION IF NOT EXISTS pg_trgm;   -- búsqueda rápida por descripción

-- ---------------------------------------------------------------------
-- 1. CATÁLOGOS
-- ---------------------------------------------------------------------

-- Unidades de medida SUNAT (Catálogo N° 03)
CREATE TABLE unidad_sunat (
    id_unidad_sunat   SMALLINT     PRIMARY KEY,
    codigo            VARCHAR(5)   NOT NULL UNIQUE,
    descripcion       VARCHAR(50)  NOT NULL
);

INSERT INTO unidad_sunat (id_unidad_sunat, codigo, descripcion) VALUES
    (1,  'NIU', 'UNIDAD (BIENES)'),
    (2,  'ZZ',  'UNIDAD (SERVICIO)'),
    (3,  'BJ',  'BALDE'),
    (4,  'BG',  'BOLSA'),
    (5,  'BO',  'BOTELLAS'),
    (6,  'BX',  'CAJA'),
    (7,  'CT',  'CARTÓN'),
    (8,  'CY',  'CILINDRO'),
    (9,  'CJ',  'CONO'),
    (10, 'DZN', 'DOCENA'),
    (11, 'GLL', 'GALÓN'),
    (12, 'GRM', 'GRAMOS'),
    (13, 'SET', 'JUEGO'),
    (14, 'KGM', 'KILOS'),
    (15, 'KT',  'KIT'),
    (16, 'CA',  'LATAS'),
    (17, 'LTR', 'LITRO'),
    (18, 'MTR', 'METRO'),
    (19, 'MTQ', 'METRO CÚBICO'),
    (20, 'MIL', 'MILLAR'),
    (21, 'PK',  'PAQUETE'),
    (22, 'PR',  'PAR'),
    (23, 'TNE', 'TONELADAS');

-- Tipo de impuesto (IGV 18%, Exonerado 0%, Inafecto 0%, IVA 19%)
CREATE TABLE tipo_impuesto (
    id_tipo_impuesto     SMALLINT      PRIMARY KEY,
    descripcion          VARCHAR(50)   NOT NULL UNIQUE,
    porcentaje           NUMERIC(5,2)  NOT NULL DEFAULT 0 CHECK (porcentaje >= 0),
    codigo_afectacion    VARCHAR(2),               -- Catálogo SUNAT N° 07 (10 gravado, 20 exonerado, 30 inafecto)
    activo               BOOLEAN       NOT NULL DEFAULT TRUE
);

INSERT INTO tipo_impuesto (id_tipo_impuesto, descripcion, porcentaje, codigo_afectacion) VALUES
    (1, 'IGV',       18.00, '10'),
    (2, 'Exonerado',  0.00, '20'),
    (3, 'Inafecto',   0.00, '30'),
    (4, 'IVA',       19.00, NULL);

-- Tipo de producto (BIENES / SERVICIOS)
CREATE TABLE tipo_producto (
    id_tipo_producto     SMALLINT      PRIMARY KEY,
    descripcion          VARCHAR(30)   NOT NULL UNIQUE,
    activo               BOOLEAN       NOT NULL DEFAULT TRUE
);

INSERT INTO tipo_producto (id_tipo_producto, descripcion) VALUES
    (1, 'BIENES'),
    (2, 'SERVICIOS');

-- ---------------------------------------------------------------------
-- 2. UNIDADES DE MEDIDA
-- ---------------------------------------------------------------------
CREATE TABLE unidad_medida (
    id_unidad_medida     SERIAL        PRIMARY KEY,
    descripcion          VARCHAR(50)   NOT NULL,                 -- Nombre de la unidad
    plural               VARCHAR(50)   NOT NULL,                 -- Nombre en plural
    etiqueta             VARCHAR(50),
    codigo_sunat         VARCHAR(5)    NOT NULL REFERENCES unidad_sunat(codigo),
    prefijo              VARCHAR(5)    NOT NULL,                 -- Abreviación (máx. 5)
    tipo_unidad          CHAR(1)       NOT NULL DEFAULT 'D',     -- D = DECIMAL, E = ENTERO
    id_unidad_padre      INT           REFERENCES unidad_medida(id_unidad_medida), -- Unidad de dependencia
    cantidad             NUMERIC(12,4) NOT NULL DEFAULT 1 CHECK (cantidad > 0),     -- Equivalencia respecto a la unidad padre
    activo               BOOLEAN       NOT NULL DEFAULT TRUE,
    CONSTRAINT ck_unidad_medida_tipo   CHECK (tipo_unidad IN ('D','E')),
    CONSTRAINT ck_unidad_medida_padre  CHECK (id_unidad_padre IS NULL OR id_unidad_padre <> id_unidad_medida),
    CONSTRAINT ck_unidad_medida_entero CHECK (tipo_unidad = 'D' OR cantidad = trunc(cantidad))
);

-- Ids originales de Negosy. Primero las unidades sin padre.
INSERT INTO unidad_medida (id_unidad_medida, descripcion, prefijo, cantidad, tipo_unidad, id_unidad_padre, plural, codigo_sunat) VALUES
    (1,  'UNIDAD',     'UND',  1,   'D', NULL, 'unidades', 'NIU'),
    (2,  'KILOS',      'KGM',  1,   'D', NULL, 'kilos',    'KGM'),
    (3,  'METRO',      'MTR',  1,   'D', NULL, 'metros',   'MTR'),
    (4,  'LITRO',      'LTR',  1,   'D', NULL, 'litros',   'LTR'),
    (8,  'SACO',       'SACO', 1,   'D', NULL, 'sacos',    'NIU'),
    (5,  'CAJA',       'CJA',  100, 'D', 1,    'cajas',    'NIU'),
    (6,  'SACO',       'SKGM', 100, 'D', 2,    'sacos',    'NIU'),
    (9,  'TIRAS',      'TIRA', 10,  'D', 1,    'tiras',    'NIU'),
    (10, '1/4 CUARTO', 'UND',  1,   'D', 1,    'cuartos',  'NIU');
SELECT setval('unidad_medida_id_unidad_medida_seq', 10);

-- ---------------------------------------------------------------------
-- 3. CATEGORÍAS
-- ---------------------------------------------------------------------
CREATE TABLE categoria (
    id_categoria            SERIAL       PRIMARY KEY,
    descripcion             VARCHAR(100) NOT NULL UNIQUE,
    id_categoria_padre      INT          REFERENCES categoria(id_categoria),
    icono                   VARCHAR(100),
    mostrar_en_restaurante  BOOLEAN      NOT NULL DEFAULT TRUE,
    mostrar_en_veterinaria  BOOLEAN,
    activo                  BOOLEAN      NOT NULL DEFAULT TRUE,
    CONSTRAINT ck_categoria_padre CHECK (id_categoria_padre IS NULL OR id_categoria_padre <> id_categoria)
);

INSERT INTO categoria (descripcion) VALUES
    ('ACCESORIO'), ('ALIMENTO'), ('INSUMO'), ('MEDICAMENTOS'), ('OTROS');

-- ---------------------------------------------------------------------
-- 4. ALMACENES (también son los "puntos de venta")
-- ---------------------------------------------------------------------
CREATE TABLE almacen (
    id_almacen          SERIAL        PRIMARY KEY,
    nombre              VARCHAR(80)   NOT NULL UNIQUE,
    direccion           VARCHAR(200),
    id_ubigeo           CHAR(6)       REFERENCES ubigeo(id_ubigeo),
    mostrar_en_venta    BOOLEAN       NOT NULL DEFAULT TRUE,
    tipo_almacen        VARCHAR(20),
    activo              BOOLEAN       NOT NULL DEFAULT TRUE
);

INSERT INTO almacen (id_almacen, nombre, mostrar_en_venta) VALUES
    (1, 'TIENDA',          TRUE),
    (3, 'INSUMOS',         FALSE),
    (4, 'ALMACEN GENERAL', TRUE);
SELECT setval('almacen_id_almacen_seq', 4);

-- ---------------------------------------------------------------------
-- 5. VARIANTES (atributos: Color, Talla... y sus valores)
-- ---------------------------------------------------------------------
CREATE TABLE variante (
    id_variante     SERIAL        PRIMARY KEY,
    descripcion     VARCHAR(80)   NOT NULL UNIQUE,     -- ej. COLOR
    activo          BOOLEAN       NOT NULL DEFAULT TRUE
);

CREATE TABLE variante_valor (
    id_variante_valor  SERIAL       PRIMARY KEY,
    id_variante        INT          NOT NULL REFERENCES variante(id_variante) ON DELETE CASCADE,
    nombre             VARCHAR(80)  NOT NULL,          -- ej. ROJO
    CONSTRAINT uq_variante_valor UNIQUE (id_variante, nombre)
);

-- ---------------------------------------------------------------------
-- 6. PRODUCTO
-- ---------------------------------------------------------------------
CREATE SEQUENCE seq_codigo_barras START 1;   -- para generar código de barras si no se ingresa uno

CREATE TABLE producto (
    id_producto             SERIAL        PRIMARY KEY,

    -- Información del producto
    codigo_barras           VARCHAR(20)   UNIQUE,
    sku                     VARCHAR(30)   UNIQUE CHECK (sku IS NULL OR length(sku) >= 3),
    codigo_sunat            VARCHAR(8)    CHECK (codigo_sunat IS NULL OR codigo_sunat ~ '^[0-9]{8}$'), -- Catálogo de productos SUNAT
    codigo_interno          VARCHAR(30),                         -- company_code del sistema anterior
    descripcion             VARCHAR(200)  NOT NULL,
    slug                    VARCHAR(220)  UNIQUE,
    id_categoria            INT           REFERENCES categoria(id_categoria),
    id_tipo_impuesto        SMALLINT      NOT NULL DEFAULT 1 REFERENCES tipo_impuesto(id_tipo_impuesto),
    id_unidad_medida        INT           NOT NULL REFERENCES unidad_medida(id_unidad_medida),
    id_tipo_producto        SMALLINT      NOT NULL DEFAULT 1 REFERENCES tipo_producto(id_tipo_producto),
    fecha_vencimiento       DATE,
    es_favorito             BOOLEAN       NOT NULL DEFAULT FALSE,
    visible_para_venta      BOOLEAN       NOT NULL DEFAULT TRUE,
    vender_por_monto        BOOLEAN       NOT NULL DEFAULT FALSE,
    vender_a_granel         BOOLEAN       NOT NULL DEFAULT FALSE,

    -- Más opciones
    referencia              VARCHAR(400),
    observacion             VARCHAR(400),
    imagen                  VARCHAR(255),

    -- Precios y ganancia
    id_moneda               INT           NOT NULL DEFAULT 1 REFERENCES moneda(id_moneda), -- "Tasa de cambio" del detalle
    precio_variable         BOOLEAN       NOT NULL DEFAULT FALSE,
    precio_venta            NUMERIC(12,4) NOT NULL DEFAULT 0 CHECK (precio_venta >= 0),
    precio_compra           NUMERIC(12,4) NOT NULL DEFAULT 0 CHECK (precio_compra >= 0),
    costo_promedio          NUMERIC(14,6) NOT NULL DEFAULT 0 CHECK (costo_promedio >= 0), -- "Precio promedio" (lo actualiza el kardex)
    porcentaje_ganancia     NUMERIC(8,4)  NOT NULL DEFAULT 0,    -- "Ganancia deseada %"
    precio_minimo_venta     NUMERIC(12,4) CHECK (precio_minimo_venta IS NULL OR precio_minimo_venta >= 0), -- NULL = sin mínimo

    -- Stock
    controla_stock          BOOLEAN       NOT NULL DEFAULT FALSE, -- "Activar stock"
    notificar_stock_minimo  BOOLEAN       NOT NULL DEFAULT FALSE, -- "Notificación de límite de stock"
    stock_minimo            NUMERIC(12,4) CHECK (stock_minimo IS NULL OR stock_minimo >= 0), -- "Al quedar sólo"

    es_compuesto            BOOLEAN       NOT NULL DEFAULT FALSE,

    -- Control
    mostrar_modal_precio    BOOLEAN       NOT NULL DEFAULT FALSE,
    bloqueado               BOOLEAN       NOT NULL DEFAULT FALSE,
    fecha_creacion          TIMESTAMP     NOT NULL DEFAULT now(),
    fecha_actualizacion     TIMESTAMP     NOT NULL DEFAULT now(),
    fecha_eliminacion       TIMESTAMP,                            -- borrado lógico ("PRODUCTOS ELIMINADOS")

    CONSTRAINT ck_producto_stock_minimo CHECK (NOT notificar_stock_minimo OR (controla_stock AND stock_minimo IS NOT NULL))
);

-- ---------------------------------------------------------------------
-- 7. TABLAS HIJAS DE PRODUCTO
-- ---------------------------------------------------------------------

-- Ubicación + stock por almacén.
-- Una fila = el producto se muestra en ese almacén; cantidad = stock ahí.
CREATE TABLE stock_almacen (
    id_stock_almacen    SERIAL        PRIMARY KEY,
    id_producto         INT           NOT NULL REFERENCES producto(id_producto) ON DELETE CASCADE,
    id_almacen          INT           NOT NULL REFERENCES almacen(id_almacen),
    cantidad            NUMERIC(12,4) NOT NULL DEFAULT 0,
    bloqueado           BOOLEAN       NOT NULL DEFAULT FALSE,
    CONSTRAINT uq_stock_almacen UNIQUE (id_producto, id_almacen)
);

-- Precio de venta por punto de venta (si no hay fila, se usa producto.precio_venta)
CREATE TABLE producto_precio_almacen (
    id_producto_precio_almacen  SERIAL        PRIMARY KEY,
    id_producto                 INT           NOT NULL REFERENCES producto(id_producto) ON DELETE CASCADE,
    id_almacen                  INT           NOT NULL REFERENCES almacen(id_almacen),
    precio_venta                NUMERIC(12,4) NOT NULL CHECK (precio_venta >= 0),
    CONSTRAINT uq_producto_precio_almacen UNIQUE (id_producto, id_almacen)
);

-- Precios por unidad de medida (CAJA, TIRAS, 1/4 CUARTO...).
-- id_almacen NULL = precio "Principal"; con almacén = precio en ese punto de venta.
CREATE TABLE producto_precio_unidad (
    id_producto_precio_unidad  SERIAL        PRIMARY KEY,
    id_producto                INT           NOT NULL REFERENCES producto(id_producto) ON DELETE CASCADE,
    id_unidad_medida           INT           NOT NULL REFERENCES unidad_medida(id_unidad_medida),
    id_almacen                 INT           REFERENCES almacen(id_almacen),
    cantidad                   NUMERIC(12,4) NOT NULL DEFAULT 1 CHECK (cantidad > 0), -- unidades base que contiene
    precio_compra              NUMERIC(12,4) NOT NULL DEFAULT 0 CHECK (precio_compra >= 0),
    precio_venta               NUMERIC(12,4) NOT NULL DEFAULT 0 CHECK (precio_venta >= 0),
    CONSTRAINT uq_producto_precio_unidad UNIQUE NULLS NOT DISTINCT (id_producto, id_unidad_medida, id_almacen)
);

-- Producto compuesto: productos que lo componen
CREATE TABLE producto_componente (
    id_producto_componente   SERIAL        PRIMARY KEY,
    id_producto              INT           NOT NULL REFERENCES producto(id_producto) ON DELETE CASCADE, -- el compuesto
    id_producto_insumo       INT           NOT NULL REFERENCES producto(id_producto),                   -- el que lo compone
    id_unidad_medida         INT           NOT NULL REFERENCES unidad_medida(id_unidad_medida),
    id_almacen               INT           NOT NULL REFERENCES almacen(id_almacen),                     -- de dónde se descuenta
    cantidad                 NUMERIC(12,4) NOT NULL CHECK (cantidad > 0),
    CONSTRAINT ck_producto_componente_distinto CHECK (id_producto <> id_producto_insumo),
    CONSTRAINT uq_producto_componente UNIQUE (id_producto, id_producto_insumo, id_almacen)
);

-- Lotes: código y fecha de vencimiento por almacén
CREATE TABLE producto_lote (
    id_producto_lote    SERIAL        PRIMARY KEY,
    id_producto         INT           NOT NULL REFERENCES producto(id_producto) ON DELETE CASCADE,
    id_almacen          INT           NOT NULL REFERENCES almacen(id_almacen),
    codigo_lote         VARCHAR(40)   NOT NULL,
    fecha_vencimiento   DATE,
    cantidad            NUMERIC(12,4) NOT NULL DEFAULT 0,
    CONSTRAINT uq_producto_lote UNIQUE (id_producto, id_almacen, codigo_lote)
);

-- Valores de variante que tiene el producto (ej. COLOR = ROJO)
CREATE TABLE producto_variante_valor (
    id_producto_variante_valor  SERIAL  PRIMARY KEY,
    id_producto                 INT     NOT NULL REFERENCES producto(id_producto) ON DELETE CASCADE,
    id_variante_valor           INT     NOT NULL REFERENCES variante_valor(id_variante_valor),
    CONSTRAINT uq_producto_variante_valor UNIQUE (id_producto, id_variante_valor)
);

-- Historial de precio de compra por proveedor (pestaña "Historial de precios")
CREATE TABLE producto_historial_precio (
    id_producto_historial_precio  SERIAL        PRIMARY KEY,
    id_producto                   INT           NOT NULL REFERENCES producto(id_producto) ON DELETE CASCADE,
    id_proveedor                  INT           REFERENCES proveedor(id_proveedor),
    fecha                         DATE          NOT NULL DEFAULT CURRENT_DATE,
    laboratorio                   VARCHAR(100),
    precio_compra                 NUMERIC(12,4) NOT NULL CHECK (precio_compra >= 0)
);

-- Kardex: cada entrada o salida de stock con su costo promedio y saldo.
-- origen + id_origen apuntan al documento (compra, venta, movimiento de almacén, producción).
CREATE TABLE kardex (
    id_kardex           BIGSERIAL     PRIMARY KEY,
    id_producto         INT           NOT NULL REFERENCES producto(id_producto),
    id_almacen          INT           NOT NULL REFERENCES almacen(id_almacen),
    id_producto_lote    INT           REFERENCES producto_lote(id_producto_lote),
    fecha_hora          TIMESTAMP     NOT NULL DEFAULT now(),
    tipo_movimiento     CHAR(1)       NOT NULL CHECK (tipo_movimiento IN ('E','S')),  -- E = entrada, S = salida
    origen              VARCHAR(20)   NOT NULL CHECK (origen IN ('COMPRA','VENTA','ENTRADA','SALIDA','TRANSFERENCIA','AJUSTE','PRODUCCION','INICIAL')),
    id_origen           INT,
    descripcion         VARCHAR(300)  NOT NULL,       -- "INGRESO POR COMPRA DEL PRODUCTO ..."
    cantidad            NUMERIC(12,4) NOT NULL CHECK (cantidad > 0),
    precio_compra       NUMERIC(14,6) NOT NULL DEFAULT 0,  -- costo unitario del movimiento
    costo_promedio      NUMERIC(14,6) NOT NULL DEFAULT 0,  -- después del movimiento
    existencia          NUMERIC(12,4) NOT NULL             -- saldo del producto en el almacén después del movimiento
);

-- ---------------------------------------------------------------------
-- 8. DESCUENTOS
-- ---------------------------------------------------------------------
CREATE TABLE descuento (
    id_descuento        SERIAL        PRIMARY KEY,
    tipo_valor          CHAR(1)       NOT NULL CHECK (tipo_valor IN ('M','P')), -- M = monto S/, P = porcentaje
    valor               NUMERIC(12,4) NOT NULL CHECK (valor > 0),
    fecha_desde         DATE          NOT NULL,
    fecha_hasta         DATE          NOT NULL,
    limite_uso          INT           CHECK (limite_uso IS NULL OR limite_uso > 0), -- NULL = ilimitado
    veces_usado         INT           NOT NULL DEFAULT 0,
    aplicar_a           CHAR(1)       NOT NULL CHECK (aplicar_a IN ('P','C')),       -- P = productos, C = categorías
    activo              BOOLEAN       NOT NULL DEFAULT TRUE,
    fecha_creacion      TIMESTAMP     NOT NULL DEFAULT now(),
    CONSTRAINT ck_descuento_fechas     CHECK (fecha_hasta >= fecha_desde),
    CONSTRAINT ck_descuento_porcentaje CHECK (tipo_valor = 'M' OR valor <= 100)
);

CREATE TABLE descuento_producto (
    id_descuento_producto  SERIAL  PRIMARY KEY,
    id_descuento           INT     NOT NULL REFERENCES descuento(id_descuento) ON DELETE CASCADE,
    id_producto            INT     NOT NULL REFERENCES producto(id_producto) ON DELETE CASCADE,
    CONSTRAINT uq_descuento_producto UNIQUE (id_descuento, id_producto)
);

CREATE TABLE descuento_categoria (
    id_descuento_categoria  SERIAL  PRIMARY KEY,
    id_descuento            INT     NOT NULL REFERENCES descuento(id_descuento) ON DELETE CASCADE,
    id_categoria            INT     NOT NULL REFERENCES categoria(id_categoria),
    CONSTRAINT uq_descuento_categoria UNIQUE (id_descuento, id_categoria)
);

-- ---------------------------------------------------------------------
-- 9. ÍNDICES (todas las FK + búsquedas)
-- ---------------------------------------------------------------------
CREATE INDEX ix_unidad_medida_padre        ON unidad_medida (id_unidad_padre);
CREATE INDEX ix_unidad_medida_sunat        ON unidad_medida (codigo_sunat);
CREATE INDEX ix_categoria_padre            ON categoria (id_categoria_padre);
CREATE INDEX ix_almacen_ubigeo             ON almacen (id_ubigeo);
CREATE INDEX ix_producto_categoria         ON producto (id_categoria);
CREATE INDEX ix_producto_tipo_impuesto     ON producto (id_tipo_impuesto);
CREATE INDEX ix_producto_unidad_medida     ON producto (id_unidad_medida);
CREATE INDEX ix_producto_tipo_producto     ON producto (id_tipo_producto);
CREATE INDEX ix_producto_moneda            ON producto (id_moneda);
CREATE UNIQUE INDEX uq_producto_descripcion ON producto (upper(descripcion)) WHERE fecha_eliminacion IS NULL; -- "La descripción ya existe"
CREATE INDEX ix_producto_descripcion_trgm  ON producto USING gin (descripcion gin_trgm_ops);
CREATE INDEX ix_producto_vencimiento       ON producto (fecha_vencimiento) WHERE fecha_vencimiento IS NOT NULL AND fecha_eliminacion IS NULL;
CREATE INDEX ix_stock_almacen_almacen      ON stock_almacen (id_almacen);
CREATE INDEX ix_precio_almacen_almacen     ON producto_precio_almacen (id_almacen);
CREATE INDEX ix_precio_unidad_unidad       ON producto_precio_unidad (id_unidad_medida);
CREATE INDEX ix_precio_unidad_almacen      ON producto_precio_unidad (id_almacen);
CREATE INDEX ix_componente_insumo          ON producto_componente (id_producto_insumo);
CREATE INDEX ix_componente_unidad          ON producto_componente (id_unidad_medida);
CREATE INDEX ix_componente_almacen         ON producto_componente (id_almacen);
CREATE INDEX ix_lote_almacen               ON producto_lote (id_almacen);
CREATE INDEX ix_lote_vencimiento           ON producto_lote (fecha_vencimiento);
CREATE INDEX ix_producto_variante_valor    ON producto_variante_valor (id_variante_valor);
CREATE INDEX ix_historial_precio_producto  ON producto_historial_precio (id_producto, fecha DESC);
CREATE INDEX ix_historial_precio_proveedor ON producto_historial_precio (id_proveedor);
CREATE INDEX ix_kardex_producto_fecha      ON kardex (id_producto, id_almacen, fecha_hora);
CREATE INDEX ix_kardex_almacen             ON kardex (id_almacen);
CREATE INDEX ix_kardex_lote                ON kardex (id_producto_lote);
CREATE INDEX ix_kardex_origen              ON kardex (origen, id_origen);
CREATE INDEX ix_descuento_vigencia         ON descuento (fecha_desde, fecha_hasta) WHERE activo;
CREATE INDEX ix_descuento_producto_prod    ON descuento_producto (id_producto);
CREATE INDEX ix_descuento_categoria_cat    ON descuento_categoria (id_categoria);

-- ---------------------------------------------------------------------
-- 10. TRIGGERS
-- ---------------------------------------------------------------------
CREATE OR REPLACE FUNCTION fn_actualizar_fecha_actualizacion()
RETURNS TRIGGER AS $$
BEGIN
    NEW.fecha_actualizacion := now();
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_producto_fecha_actualizacion
BEFORE UPDATE ON producto
FOR EACH ROW EXECUTE FUNCTION fn_actualizar_fecha_actualizacion();

-- Al registrar un movimiento en el kardex: calcula costo promedio y saldo,
-- y actualiza stock_almacen y producto.costo_promedio.
CREATE OR REPLACE FUNCTION fn_kardex_registrar()
RETURNS TRIGGER AS $$
DECLARE
    v_stock_total  NUMERIC(14,4);
    v_costo        NUMERIC(14,6);
    v_saldo        NUMERIC(12,4);
BEGIN
    SELECT COALESCE(SUM(cantidad), 0) INTO v_stock_total FROM stock_almacen WHERE id_producto = NEW.id_producto;
    SELECT costo_promedio INTO v_costo FROM producto WHERE id_producto = NEW.id_producto FOR UPDATE;

    IF NEW.tipo_movimiento = 'E' THEN
        IF v_stock_total + NEW.cantidad > 0 THEN
            v_costo := (GREATEST(v_stock_total, 0) * v_costo + NEW.cantidad * NEW.precio_compra)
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
        IF NEW.precio_compra = 0 THEN NEW.precio_compra := v_costo; END IF;
    END IF;

    NEW.costo_promedio := v_costo;
    NEW.existencia     := v_saldo;
    UPDATE producto SET costo_promedio = v_costo WHERE id_producto = NEW.id_producto;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_kardex_registrar
BEFORE INSERT ON kardex
FOR EACH ROW EXECUTE FUNCTION fn_kardex_registrar();

-- ---------------------------------------------------------------------
-- 11. VISTAS
-- ---------------------------------------------------------------------

-- Stock total por producto (columna "Stock" de la lista) y alerta de stock bajo
CREATE OR REPLACE VIEW v_producto_stock AS
SELECT p.id_producto,
       p.descripcion,
       um.prefijo                          AS unidad,
       COALESCE(SUM(sa.cantidad), 0)       AS stock_total,
       p.stock_minimo,
       (p.notificar_stock_minimo
        AND COALESCE(SUM(sa.cantidad), 0) <= p.stock_minimo) AS stock_bajo
FROM producto p
JOIN unidad_medida um ON um.id_unidad_medida = p.id_unidad_medida
LEFT JOIN stock_almacen sa ON sa.id_producto = p.id_producto
WHERE p.fecha_eliminacion IS NULL
GROUP BY p.id_producto, p.descripcion, um.prefijo, p.stock_minimo, p.notificar_stock_minimo;

-- Alertas: Por expirar (30 días), Vencidos, Por agotar
CREATE OR REPLACE VIEW v_producto_alerta AS
SELECT p.id_producto, p.descripcion, 'VENCIDO' AS alerta, p.fecha_vencimiento AS fecha, NULL::NUMERIC AS stock
FROM producto p
WHERE p.fecha_eliminacion IS NULL AND p.fecha_vencimiento < CURRENT_DATE
UNION ALL
SELECT p.id_producto, p.descripcion, 'POR EXPIRAR', p.fecha_vencimiento, NULL
FROM producto p
WHERE p.fecha_eliminacion IS NULL AND p.fecha_vencimiento BETWEEN CURRENT_DATE AND CURRENT_DATE + 30
UNION ALL
SELECT s.id_producto, s.descripcion, 'POR AGOTAR', NULL, s.stock_total
FROM v_producto_stock s
WHERE s.stock_bajo;

-- Categorías con "N° productos asignados"
CREATE OR REPLACE VIEW v_categoria_productos AS
SELECT c.id_categoria, c.descripcion, COUNT(p.id_producto) AS productos_asignados
FROM categoria c
LEFT JOIN producto p ON p.id_categoria = c.id_categoria AND p.fecha_eliminacion IS NULL
WHERE c.activo
GROUP BY c.id_categoria, c.descripcion;

-- Descuentos vigentes hoy, expandidos a producto (directo o por categoría)
CREATE OR REPLACE VIEW v_descuento_vigente AS
SELECT d.id_descuento, dp.id_producto, d.tipo_valor, d.valor
FROM descuento d
JOIN descuento_producto dp ON dp.id_descuento = d.id_descuento
WHERE d.activo AND CURRENT_DATE BETWEEN d.fecha_desde AND d.fecha_hasta
  AND (d.limite_uso IS NULL OR d.veces_usado < d.limite_uso)
UNION
SELECT d.id_descuento, p.id_producto, d.tipo_valor, d.valor
FROM descuento d
JOIN descuento_categoria dc ON dc.id_descuento = d.id_descuento
JOIN producto p ON p.id_categoria = dc.id_categoria AND p.fecha_eliminacion IS NULL
WHERE d.activo AND CURRENT_DATE BETWEEN d.fecha_desde AND d.fecha_hasta
  AND (d.limite_uso IS NULL OR d.veces_usado < d.limite_uso);

COMMIT;


-- #####################################################################
-- ##  MÓDULO ALMACEN
-- #####################################################################
-- =====================================================================
--  NUTRINOR S.A.C. - Módulo de ALMACÉN
--  (Entradas, Salidas, Almacenes, Traslados, Toma de inventario,
--   Solicitud de traslado)
--  Motor: PostgreSQL 15+
--  Reglas: tablas y columnas en español, snake_case, PK = id_<entidad>
--  Orden: modulo_contactos.sql -> modulo_bancos.sql -> modulo_inventario.sql -> este
--    Usa almacen, producto, unidad_medida, producto_lote y kardex de
--    inventario; empleado de contactos; moneda de bancos.
--    El stock NO se toca aquí: cada línea de movimiento inserta en kardex
--    y el trigger de kardex actualiza stock_almacen y el costo promedio.
-- ---------------------------------------------------------------------
--  Resumen de pantallas del sistema anterior (revisadas solo mirando):
--
--  ENTRADAS  Lista: Nro. de movimiento, Fecha, Origen, Destino, Motivo,
--     Estado. Filtro por fechas, ubicación y estado. Exportar.
--     Formulario: Tipo de entrada* (tabla 12 SUNAT), Motivo de la entrada
--     (catálogo con "+"), Ubicación, Moneda, Tasa de cambio, Motivo*
--     (texto), Adjuntar archivo, Cambiar el precio de compra.
--     Productos: Producto, Stock actual, U.M., Vol. (m3), Peso (kg),
--     Cantidad, Precio compra, Vencimiento, Lote, Importe, Nuevo stock.
--     Detalle: Tipo, Nro., Fecha, Encargado, Motivo, Motivo de la
--     entrada, Tipo de entrada, Archivo, Estado, Total de productos;
--     líneas Producto, Destino, Unidad, Cantidad, Precio, Importe,
--     Subtotal, IGV, Total. Botones Cancelar (anular), Exportar, Editar,
--     Clonar.
--  SALIDAS   Igual, con Motivo de la salida (Vencimiento del producto,
--     Pérdida, Deterioro, Recambio, Ajuste de inventario, Uso interno) y
--     Tipo de salida. Productos: Producto, Ubicación, U.M., Volumen,
--     Peso, Lote, Stock actual, Retirar, Restante. Detalle: Stock
--     antiguo, Retirado, Disponibles.
--  ALMACÉN   Lista: Almacén, Ubigeo, Dirección. Formulario: Nombre,
--     Dirección, Ubigeo (buscador), Mostrar en punto de venta.
--     (Tabla almacen ya creada en modulo_inventario.sql.)
--  TRASLADOS Lista: Nro., Fecha, Motivo, Origen, Destino, Estado.
--     Formulario: Número de orden, Tipo de traslado (Por almacenes),
--     Almacén de origen, Almacén destino, Motivo*, Buscar compra.
--     Productos: Producto, Máx. disponible, Cantidad, Lote, Precio de
--     compra, Precio de venta, Destino; cambiar precio de compra/venta.
--  TOMA DE INVENTARIO  Lista: Nro. de comprobante, Fecha, Almacén,
--     Observación, Estado. Asistente: Datos generales (fecha, motivo,
--     permitir ajustar durante el conteo) -> Selección de productos
--     (almacén y productos con control de stock) -> Confirmación.
--     Detalle en 3 pasos: Comienza el conteo, Procesa las diferencias,
--     Realiza el ajuste. Conteo: Código de barras, Descripción, Unidad,
--     Cantidad real, Cantidad en sistema, Diferencia. Historial: Fecha,
--     Hora, Usuario, Descripción.
--  SOLICITUD DE TRASLADO  Formulario: Número de orden, Tipo de
--     solicitud (Por almacenes), Almacén a solicitar, Empleado, Motivo*.
--     Productos: Producto solicitado, Stock, Cantidad, Unidades,
--     Almacén solicitante.
-- =====================================================================

BEGIN;

-- ---------------------------------------------------------------------
-- 1. CATÁLOGOS
-- ---------------------------------------------------------------------

-- Tipo de operación (Tabla 12 SUNAT). Es el "Tipo de entrada" / "Tipo de salida".
CREATE TABLE tipo_operacion (
    id_tipo_operacion  SMALLINT      PRIMARY KEY,
    codigo_sunat       CHAR(2)       NOT NULL,
    descripcion        VARCHAR(80)   NOT NULL UNIQUE,
    es_entrada         BOOLEAN       NOT NULL DEFAULT FALSE,
    es_salida          BOOLEAN       NOT NULL DEFAULT FALSE
);

INSERT INTO tipo_operacion (id_tipo_operacion, codigo_sunat, descripcion, es_entrada, es_salida) VALUES
    (1,  '28', 'AJUSTE POR DIFERENCIA DE INVENTARIO',               TRUE,  TRUE),
    (2,  '07', 'BONIFICACIÓN',                                      TRUE,  TRUE),
    (3,  '03', 'CONSIGNACIÓN RECIBIDA',                             TRUE,  FALSE),
    (4,  '04', 'CONSIGNACIÓN ENTREGADA',                            FALSE, TRUE),
    (5,  '05', 'DEVOLUCIÓN RECIBIDA',                               TRUE,  FALSE),
    (6,  '06', 'DEVOLUCIÓN ENTREGADA',                              FALSE, TRUE),
    (7,  '09', 'DONACIÓN',                                          TRUE,  TRUE),
    (8,  '31', 'ENTRADA DE BIENES EN CUSTODIA',                     TRUE,  FALSE),
    (9,  '29', 'ENTRADA DE BIENES EN PRÉSTAMO',                     TRUE,  FALSE),
    (10, '19', 'ENTRADA DE PRODUCCIÓN',                             TRUE,  FALSE),
    (11, '26', 'ENTRADA PARA SERVICIO DE PRODUCCIÓN',               TRUE,  FALSE),
    (12, '20', 'ENTRADA POR DEVOLUCIÓN DE PRODUCCIÓN',              TRUE,  FALSE),
    (13, '22', 'ENTRADA POR IDENTIFICACIÓN ERRONEA',                TRUE,  FALSE),
    (14, '11', 'ENTRADA POR TRANSFERENCIA ENTRE ALMACENES',         TRUE,  FALSE),
    (15, '18', 'IMPORTACIÓN',                                       TRUE,  FALSE),
    (16, '33', 'MUESTRAS MÉDICAS',                                  TRUE,  FALSE),
    (17, '99', 'REINGRESO DE EXHIBICION',                           TRUE,  FALSE),
    (18, '14', 'DESMEDROS',                                         FALSE, TRUE),
    (19, '15', 'DESTRUCCIÓN',                                       FALSE, TRUE),
    (20, '17', 'EXPORTACIÓN',                                       FALSE, TRUE),
    (21, '35', 'GASTOS DE REPRESENTACIÓN',                          FALSE, TRUE),
    (22, '13', 'MERMAS',                                            FALSE, TRUE),
    (23, '08', 'PREMIO',                                            FALSE, TRUE),
    (24, '34', 'PUBLICIDAD',                                        FALSE, TRUE),
    (25, '12', 'RETIRO',                                            FALSE, TRUE),
    (26, '36', 'RETIRO PARA ENTREGA A TRABAJADORES',                FALSE, TRUE),
    (27, '37', 'RETIRO POR CONVENIO COLECTIVO',                     FALSE, TRUE),
    (28, '38', 'RETIRO POR SUSTITUCIÓN DE BIEN SINIESTRADO',        FALSE, TRUE),
    (29, '10', 'SALIDA A PRODUCCIÓN',                               FALSE, TRUE),
    (30, '32', 'SALIDA DE BIENES EN CUSTODIA',                      FALSE, TRUE),
    (31, '30', 'SALIDA DE BIENES EN PRÉSTAMO',                      FALSE, TRUE),
    (32, '25', 'SALIDA POR DEVOLUCIÓN AL PROVEEDOR',                FALSE, TRUE),
    (33, '99', 'SALIDA POR EXHIBICION',                             FALSE, TRUE),
    (34, '23', 'SALIDA POR IDENTIFICACIÓN ERRONEA',                 FALSE, TRUE),
    (35, '27', 'SALIDA POR SERVICIO DE PRODUCCIÓN',                 FALSE, TRUE),
    (36, '11', 'TRANSFERENCIA ENTRE ALMACENES',                     TRUE,  TRUE);

-- Motivo de la entrada / salida (lista editable con el botón "+").
-- Ids originales de Negosy: 1-6 salidas, 7 entrada.
CREATE TABLE motivo_movimiento (
    id_motivo_movimiento  SERIAL       PRIMARY KEY,
    nombre                VARCHAR(80)  NOT NULL,
    tipo_movimiento       CHAR(1)      NOT NULL CHECK (tipo_movimiento IN ('I','S')),
    activo                BOOLEAN      NOT NULL DEFAULT TRUE,
    CONSTRAINT uq_motivo_movimiento UNIQUE (tipo_movimiento, nombre)
);

INSERT INTO motivo_movimiento (id_motivo_movimiento, nombre, tipo_movimiento) VALUES
    (1, 'Vencimiento del producto', 'S'),
    (2, 'Pérdida',                  'S'),
    (3, 'Deterioro',                'S'),
    (4, 'Recambio',                 'S'),
    (5, 'Ajuste de inventario',     'S'),
    (6, 'Uso interno',              'S'),
    (7, 'Ajuste de inventario',     'I');
SELECT setval('motivo_movimiento_id_motivo_movimiento_seq', 7);

-- ---------------------------------------------------------------------
-- 2. NUMERACIÓN
--   Continúa la numeración de Negosy. Después de migrar, ajustar con
--   setval al número más alto de cada tipo.
-- ---------------------------------------------------------------------
CREATE SEQUENCE seq_numero_ingreso   START 1062;   -- último: 0000001061
CREATE SEQUENCE seq_numero_salida    START 228;    -- último: 0000000227
CREATE SEQUENCE seq_numero_traslado  START 1343;   -- último: 0000001342
CREATE SEQUENCE seq_numero_toma      START 64;     -- último: 001-00000063
CREATE SEQUENCE seq_numero_solicitud START 1;

-- ---------------------------------------------------------------------
-- 3. SOLICITUD DE TRASLADO (pedido de un almacén a otro)
-- ---------------------------------------------------------------------
CREATE TABLE solicitud_traslado (
    id_solicitud_traslado    SERIAL        PRIMARY KEY,
    numero_orden             VARCHAR(20)   NOT NULL UNIQUE
                             DEFAULT lpad(nextval('seq_numero_solicitud')::TEXT, 10, '0'),
    tipo_solicitud           VARCHAR(20)   NOT NULL DEFAULT 'ALMACENES' CHECK (tipo_solicitud IN ('ALMACENES')),
    id_almacen_solicitante   INT           NOT NULL REFERENCES almacen(id_almacen),  -- "Almacén a solicitar"
    id_empleado              INT           REFERENCES empleado(id_empleado),
    motivo                   VARCHAR(255)  NOT NULL,
    fecha                    TIMESTAMP     NOT NULL DEFAULT now(),
    estado                   VARCHAR(10)   NOT NULL DEFAULT 'PENDIENTE' CHECK (estado IN ('PENDIENTE','ATENDIDA','ANULADA'))
);

CREATE TABLE detalle_solicitud_traslado (
    id_detalle_solicitud_traslado  SERIAL        PRIMARY KEY,
    id_solicitud_traslado          INT           NOT NULL REFERENCES solicitud_traslado(id_solicitud_traslado) ON DELETE CASCADE,
    id_producto                    INT           NOT NULL REFERENCES producto(id_producto),
    id_unidad_medida               INT           NOT NULL REFERENCES unidad_medida(id_unidad_medida),
    id_almacen                     INT           NOT NULL REFERENCES almacen(id_almacen),  -- de dónde se pide
    cantidad                       NUMERIC(12,4) NOT NULL CHECK (cantidad > 0),
    CONSTRAINT uq_detalle_solicitud UNIQUE (id_solicitud_traslado, id_producto, id_almacen)
);

-- ---------------------------------------------------------------------
-- 4. TOMA DE INVENTARIO (conteo físico)
-- ---------------------------------------------------------------------
CREATE TABLE toma_inventario (
    id_toma_inventario    SERIAL        PRIMARY KEY,
    numero_comprobante    VARCHAR(15)   NOT NULL UNIQUE
                          DEFAULT '001-' || lpad(nextval('seq_numero_toma')::TEXT, 8, '0'),
    fecha                 DATE          NOT NULL DEFAULT CURRENT_DATE,
    id_almacen            INT           NOT NULL REFERENCES almacen(id_almacen),
    id_usuario            INT,          -- FK a usuario cuando se migre
    estado                VARCHAR(10)   NOT NULL DEFAULT 'CONTEO'
                          CHECK (estado IN ('CONTEO','PROCESADO','AJUSTADO','ANULADO')),
    observacion           VARCHAR(255),                       -- "Motivo de toma de inventario"
    tiene_cierre_parcial  BOOLEAN       NOT NULL DEFAULT FALSE, -- "Permitir procesar y ajustar productos durante el conteo"
    fecha_eliminacion     TIMESTAMP
);

CREATE TABLE detalle_toma_inventario (
    id_detalle_toma_inventario  SERIAL        PRIMARY KEY,
    id_toma_inventario          INT           NOT NULL REFERENCES toma_inventario(id_toma_inventario) ON DELETE CASCADE,
    id_producto                 INT           NOT NULL REFERENCES producto(id_producto),
    cantidad_sistema            NUMERIC(12,4) NOT NULL,           -- stock al iniciar el conteo
    cantidad_real               NUMERIC(12,4),                    -- NULL = aún no contado
    diferencia                  NUMERIC(12,4) GENERATED ALWAYS AS (cantidad_real - cantidad_sistema) STORED,
    ajustado                    BOOLEAN       NOT NULL DEFAULT FALSE,
    fecha_ajuste                TIMESTAMP,
    CONSTRAINT uq_detalle_toma UNIQUE (id_toma_inventario, id_producto)
);

CREATE TABLE historial_toma_inventario (
    id_historial_toma_inventario  SERIAL        PRIMARY KEY,
    id_toma_inventario            INT           NOT NULL REFERENCES toma_inventario(id_toma_inventario) ON DELETE CASCADE,
    fecha_hora                    TIMESTAMP     NOT NULL DEFAULT now(),
    id_usuario                    INT,
    accion                        VARCHAR(20)   NOT NULL CHECK (accion IN ('CREAR','INICIAR','ACTUALIZAR','PROCESAR','AJUSTAR','ANULAR')),
    descripcion                   VARCHAR(255)  NOT NULL
);

-- ---------------------------------------------------------------------
-- 5. MOVIMIENTO DE INVENTARIO (cabecera de entradas, salidas y traslados)
-- ---------------------------------------------------------------------
CREATE TABLE movimiento_inventario (
    id_movimiento           SERIAL        PRIMARY KEY,
    tipo_movimiento         CHAR(1)       NOT NULL CHECK (tipo_movimiento IN ('I','S','T')), -- I ingreso, S salida, T traslado
    numero_movimiento       VARCHAR(10)   NOT NULL,
    fecha                   TIMESTAMP     NOT NULL DEFAULT now(),
    id_tipo_operacion       SMALLINT      REFERENCES tipo_operacion(id_tipo_operacion),       -- "Tipo de entrada/salida"
    id_motivo_movimiento    INT           REFERENCES motivo_movimiento(id_motivo_movimiento), -- "Motivo de la entrada/salida"
    motivo                  VARCHAR(255)  NOT NULL,                                           -- texto libre "Motivo *"
    id_moneda               INT           NOT NULL DEFAULT 1 REFERENCES moneda(id_moneda),
    tipo_cambio             NUMERIC(10,4) NOT NULL DEFAULT 1 CHECK (tipo_cambio > 0),
    id_almacen_origen       INT           REFERENCES almacen(id_almacen),
    id_almacen_destino      INT           REFERENCES almacen(id_almacen),
    id_usuario              INT,                                                              -- "Encargado" (FK a usuario cuando se migre)
    archivo                 VARCHAR(255),                                                     -- "Adjuntar archivo"
    cambiar_precio_compra   BOOLEAN       NOT NULL DEFAULT FALSE,
    cambiar_precio_venta    BOOLEAN       NOT NULL DEFAULT FALSE,
    id_solicitud_traslado   INT           REFERENCES solicitud_traslado(id_solicitud_traslado), -- "Número de orden"
    id_toma_inventario      INT           REFERENCES toma_inventario(id_toma_inventario),
    aceptado                BOOLEAN       NOT NULL DEFAULT TRUE,                              -- FALSE = anulado ("Cancelar")
    fecha_anulacion         TIMESTAMP,
    CONSTRAINT uq_movimiento_tipo_numero UNIQUE (tipo_movimiento, numero_movimiento),
    CONSTRAINT ck_movimiento_almacenes CHECK (
        (tipo_movimiento = 'I' AND id_almacen_destino IS NOT NULL)
     OR (tipo_movimiento = 'S')
     OR (tipo_movimiento = 'T' AND id_almacen_origen IS NOT NULL AND id_almacen_destino IS NOT NULL
         AND id_almacen_origen <> id_almacen_destino)),
    CONSTRAINT ck_movimiento_anulacion CHECK (aceptado OR fecha_anulacion IS NOT NULL)
);

-- Detalle: una línea por producto. Al insertarla se registra en kardex.
CREATE TABLE detalle_movimiento (
    id_detalle_movimiento  SERIAL        PRIMARY KEY,
    id_movimiento          INT           NOT NULL REFERENCES movimiento_inventario(id_movimiento) ON DELETE RESTRICT,
    id_producto            INT           NOT NULL REFERENCES producto(id_producto),
    id_almacen             INT           NOT NULL REFERENCES almacen(id_almacen),  -- I: destino · S: ubicación · T: origen
    id_unidad_medida       INT           NOT NULL REFERENCES unidad_medida(id_unidad_medida),
    cantidad               NUMERIC(12,4) NOT NULL CHECK (cantidad > 0),
    cantidad_base          NUMERIC(12,4) NOT NULL DEFAULT 0,          -- en la unidad del producto (la calcula el trigger)
    precio_compra          NUMERIC(12,4) NOT NULL DEFAULT 0 CHECK (precio_compra >= 0),
    precio_venta           NUMERIC(12,4) CHECK (precio_venta IS NULL OR precio_venta >= 0), -- traslados
    importe                NUMERIC(14,4) GENERATED ALWAYS AS (cantidad * precio_compra) STORED,
    id_producto_lote       INT           REFERENCES producto_lote(id_producto_lote),
    volumen_m3             NUMERIC(10,4),
    peso_kg                NUMERIC(10,4),
    stock_anterior         NUMERIC(12,4),  -- "Stock actual" / "Stock antiguo" (lo llena el trigger)
    stock_nuevo            NUMERIC(12,4)   -- "Nuevo stock" / "Disponibles"   (lo llena el trigger)
);

-- ---------------------------------------------------------------------
-- 6. ÍNDICES
-- ---------------------------------------------------------------------
CREATE INDEX ix_solicitud_almacen        ON solicitud_traslado (id_almacen_solicitante);
CREATE INDEX ix_solicitud_empleado       ON solicitud_traslado (id_empleado);
CREATE INDEX ix_det_solicitud_producto   ON detalle_solicitud_traslado (id_producto);
CREATE INDEX ix_det_solicitud_unidad     ON detalle_solicitud_traslado (id_unidad_medida);
CREATE INDEX ix_det_solicitud_almacen    ON detalle_solicitud_traslado (id_almacen);
CREATE INDEX ix_toma_almacen_fecha       ON toma_inventario (id_almacen, fecha DESC);
CREATE INDEX ix_det_toma_producto        ON detalle_toma_inventario (id_producto);
CREATE INDEX ix_historial_toma           ON historial_toma_inventario (id_toma_inventario, fecha_hora);
CREATE INDEX ix_movimiento_tipo_fecha    ON movimiento_inventario (tipo_movimiento, fecha DESC);
CREATE INDEX ix_movimiento_operacion     ON movimiento_inventario (id_tipo_operacion);
CREATE INDEX ix_movimiento_motivo        ON movimiento_inventario (id_motivo_movimiento);
CREATE INDEX ix_movimiento_moneda        ON movimiento_inventario (id_moneda);
CREATE INDEX ix_movimiento_origen        ON movimiento_inventario (id_almacen_origen);
CREATE INDEX ix_movimiento_destino       ON movimiento_inventario (id_almacen_destino);
CREATE INDEX ix_movimiento_solicitud     ON movimiento_inventario (id_solicitud_traslado);
CREATE INDEX ix_movimiento_toma          ON movimiento_inventario (id_toma_inventario);
CREATE INDEX ix_movimiento_motivo_trgm   ON movimiento_inventario USING gin (motivo gin_trgm_ops);
CREATE INDEX ix_det_mov_movimiento       ON detalle_movimiento (id_movimiento);
CREATE INDEX ix_det_mov_producto         ON detalle_movimiento (id_producto);
CREATE INDEX ix_det_mov_almacen          ON detalle_movimiento (id_almacen);
CREATE INDEX ix_det_mov_unidad           ON detalle_movimiento (id_unidad_medida);
CREATE INDEX ix_det_mov_lote             ON detalle_movimiento (id_producto_lote);

-- ---------------------------------------------------------------------
-- 7. FUNCIONES Y TRIGGERS
-- ---------------------------------------------------------------------

-- Número de movimiento por tipo si no se envía uno.
CREATE OR REPLACE FUNCTION fn_movimiento_numerar()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.numero_movimiento IS NULL OR NEW.numero_movimiento = '' THEN
        NEW.numero_movimiento := lpad(nextval(CASE NEW.tipo_movimiento
            WHEN 'I' THEN 'seq_numero_ingreso'
            WHEN 'S' THEN 'seq_numero_salida'
            ELSE 'seq_numero_traslado' END)::TEXT, 10, '0');
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_movimiento_numerar
BEFORE INSERT ON movimiento_inventario
FOR EACH ROW EXECUTE FUNCTION fn_movimiento_numerar();

-- Factor para pasar una cantidad a la unidad del producto
-- (ej. 2 CAJAS de 100 UND = 200 UND).
CREATE OR REPLACE FUNCTION fn_factor_unidad(p_id_producto INT, p_id_unidad INT)
RETURNS NUMERIC AS $$
    SELECT CASE
             WHEN p.id_unidad_medida = p_id_unidad THEN 1
             WHEN u.id_unidad_padre  = p.id_unidad_medida THEN u.cantidad
             ELSE COALESCE((SELECT ppu.cantidad FROM producto_precio_unidad ppu
                            WHERE ppu.id_producto = p.id_producto AND ppu.id_unidad_medida = p_id_unidad
                              AND ppu.id_almacen IS NULL), 1)
           END
    FROM producto p, unidad_medida u
    WHERE p.id_producto = p_id_producto AND u.id_unidad_medida = p_id_unidad;
$$ LANGUAGE sql STABLE;

-- Al insertar una línea: escribe en kardex (salida y/o entrada) y guarda
-- el stock antes y después. Traslado = salida en origen + entrada en destino.
CREATE OR REPLACE FUNCTION fn_detalle_movimiento_kardex()
RETURNS TRIGGER AS $$
DECLARE
    m          movimiento_inventario%ROWTYPE;
    v_desc     VARCHAR(300);
    v_origen   VARCHAR(20);
    v_saldo    NUMERIC(12,4);
    v_producto VARCHAR(200);
BEGIN
    SELECT * INTO m FROM movimiento_inventario WHERE id_movimiento = NEW.id_movimiento;
    IF NOT m.aceptado THEN
        RAISE EXCEPTION 'El movimiento % está anulado', m.numero_movimiento;
    END IF;

    SELECT descripcion INTO v_producto FROM producto WHERE id_producto = NEW.id_producto;
    NEW.cantidad_base  := NEW.cantidad * fn_factor_unidad(NEW.id_producto, NEW.id_unidad_medida);
    SELECT COALESCE(MAX(cantidad), 0) INTO NEW.stock_anterior
    FROM stock_almacen WHERE id_producto = NEW.id_producto AND id_almacen = NEW.id_almacen;

    IF m.tipo_movimiento = 'I' THEN
        v_origen := 'ENTRADA';
        v_desc   := left('INGRESO ' || m.numero_movimiento || ' DEL PRODUCTO ' || v_producto || ' (' || m.motivo || ')', 300);
        INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, fecha_hora, tipo_movimiento, origen, id_origen, descripcion, cantidad, precio_compra)
        VALUES (NEW.id_producto, NEW.id_almacen, NEW.id_producto_lote, m.fecha, 'E', v_origen, m.id_movimiento, v_desc,
                NEW.cantidad_base, NEW.precio_compra * m.tipo_cambio / fn_factor_unidad(NEW.id_producto, NEW.id_unidad_medida))
        RETURNING existencia INTO v_saldo;
        IF m.cambiar_precio_compra THEN
            UPDATE producto SET precio_compra = NEW.precio_compra * m.tipo_cambio / fn_factor_unidad(NEW.id_producto, NEW.id_unidad_medida)
            WHERE id_producto = NEW.id_producto;
        END IF;

    ELSIF m.tipo_movimiento = 'S' THEN
        v_origen := 'SALIDA';
        v_desc   := left('SALIDA ' || m.numero_movimiento || ' DEL PRODUCTO ' || v_producto || ' (' || m.motivo || ')', 300);
        INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, fecha_hora, tipo_movimiento, origen, id_origen, descripcion, cantidad)
        VALUES (NEW.id_producto, NEW.id_almacen, NEW.id_producto_lote, m.fecha, 'S', v_origen, m.id_movimiento, v_desc, NEW.cantidad_base)
        RETURNING existencia INTO v_saldo;

    ELSE  -- T: traslado
        IF NEW.id_almacen <> m.id_almacen_origen THEN
            RAISE EXCEPTION 'En un traslado la línea debe salir del almacén de origen';
        END IF;
        v_desc := left('TRASLADO ' || m.numero_movimiento || ' DEL PRODUCTO ' || v_producto, 280);
        INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, fecha_hora, tipo_movimiento, origen, id_origen, descripcion, cantidad)
        VALUES (NEW.id_producto, m.id_almacen_origen, NEW.id_producto_lote, m.fecha, 'S', 'TRANSFERENCIA', m.id_movimiento, v_desc || ' (SALIDA)', NEW.cantidad_base)
        RETURNING existencia INTO v_saldo;
        INSERT INTO kardex (id_producto, id_almacen, fecha_hora, tipo_movimiento, origen, id_origen, descripcion, cantidad, precio_compra)
        SELECT NEW.id_producto, m.id_almacen_destino, m.fecha, 'E', 'TRANSFERENCIA', m.id_movimiento, v_desc || ' (ENTRADA)',
               NEW.cantidad_base, p.costo_promedio
        FROM producto p WHERE p.id_producto = NEW.id_producto;
        IF m.cambiar_precio_compra AND NEW.precio_compra > 0 THEN
            UPDATE producto SET precio_compra = NEW.precio_compra WHERE id_producto = NEW.id_producto;
        END IF;
        IF m.cambiar_precio_venta AND NEW.precio_venta IS NOT NULL THEN
            INSERT INTO producto_precio_almacen (id_producto, id_almacen, precio_venta)
            VALUES (NEW.id_producto, m.id_almacen_destino, NEW.precio_venta)
            ON CONFLICT (id_producto, id_almacen) DO UPDATE SET precio_venta = EXCLUDED.precio_venta;
        END IF;
    END IF;

    NEW.stock_nuevo := v_saldo;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_detalle_movimiento_kardex
BEFORE INSERT ON detalle_movimiento
FOR EACH ROW EXECUTE FUNCTION fn_detalle_movimiento_kardex();

-- Las líneas no se editan ni se borran: se anula el movimiento.
CREATE OR REPLACE FUNCTION fn_detalle_movimiento_inmutable()
RETURNS TRIGGER AS $$
BEGIN
    RAISE EXCEPTION 'Las líneas de un movimiento no se modifican. Anule el movimiento y registre uno nuevo.';
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_detalle_movimiento_inmutable
BEFORE UPDATE OR DELETE ON detalle_movimiento
FOR EACH ROW EXECUTE FUNCTION fn_detalle_movimiento_inmutable();

-- Anular ("Cancelar"): revierte en kardex cada línea con el movimiento contrario.
CREATE OR REPLACE FUNCTION fn_movimiento_anular()
RETURNS TRIGGER AS $$
DECLARE
    d detalle_movimiento%ROWTYPE;
BEGIN
    IF OLD.aceptado AND NOT NEW.aceptado THEN
        NEW.fecha_anulacion := COALESCE(NEW.fecha_anulacion, now());
        FOR d IN SELECT * FROM detalle_movimiento WHERE id_movimiento = NEW.id_movimiento LOOP
            IF NEW.tipo_movimiento IN ('S','T') THEN   -- devolver al almacén de donde salió
                INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, tipo_movimiento, origen, id_origen, descripcion, cantidad, precio_compra)
                SELECT d.id_producto, d.id_almacen, d.id_producto_lote, 'E', 'AJUSTE', NEW.id_movimiento,
                       'ANULACIÓN DEL MOVIMIENTO ' || NEW.numero_movimiento, d.cantidad_base, p.costo_promedio
                FROM producto p WHERE p.id_producto = d.id_producto;
            END IF;
            IF NEW.tipo_movimiento IN ('I','T') THEN   -- retirar de donde entró
                INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, tipo_movimiento, origen, id_origen, descripcion, cantidad)
                VALUES (d.id_producto, CASE WHEN NEW.tipo_movimiento = 'I' THEN d.id_almacen ELSE NEW.id_almacen_destino END,
                        CASE WHEN NEW.tipo_movimiento = 'I' THEN d.id_producto_lote END,
                        'S', 'AJUSTE', NEW.id_movimiento, 'ANULACIÓN DEL MOVIMIENTO ' || NEW.numero_movimiento, d.cantidad_base);
            END IF;
        END LOOP;
    ELSIF NOT OLD.aceptado AND NEW.aceptado THEN
        RAISE EXCEPTION 'Un movimiento anulado no se puede reactivar';
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_movimiento_anular
BEFORE UPDATE OF aceptado ON movimiento_inventario
FOR EACH ROW EXECUTE FUNCTION fn_movimiento_anular();

-- "Realiza el ajuste" de una toma: crea un ingreso con los sobrantes y
-- una salida con los faltantes, ambos enlazados a la toma.
CREATE OR REPLACE FUNCTION fn_toma_ajustar(p_id_toma INT, p_id_usuario INT DEFAULT NULL)
RETURNS VOID AS $$
DECLARE
    t      toma_inventario%ROWTYPE;
    v_mov  INT;
BEGIN
    SELECT * INTO t FROM toma_inventario WHERE id_toma_inventario = p_id_toma FOR UPDATE;
    IF t.estado NOT IN ('CONTEO','PROCESADO') THEN
        RAISE EXCEPTION 'La toma % ya está %', t.numero_comprobante, t.estado;
    END IF;

    IF EXISTS (SELECT 1 FROM detalle_toma_inventario WHERE id_toma_inventario = p_id_toma AND NOT ajustado AND diferencia > 0) THEN
        INSERT INTO movimiento_inventario (tipo_movimiento, id_tipo_operacion, id_motivo_movimiento, motivo, id_almacen_destino, id_usuario, id_toma_inventario)
        VALUES ('I', 1, 7, 'INGRESO POR AJUSTE DE TOMA DE INVENTARIO ' || t.numero_comprobante, t.id_almacen, p_id_usuario, p_id_toma)
        RETURNING id_movimiento INTO v_mov;
        INSERT INTO detalle_movimiento (id_movimiento, id_producto, id_almacen, id_unidad_medida, cantidad, precio_compra)
        SELECT v_mov, d.id_producto, t.id_almacen, p.id_unidad_medida, d.diferencia, p.costo_promedio
        FROM detalle_toma_inventario d JOIN producto p USING (id_producto)
        WHERE d.id_toma_inventario = p_id_toma AND NOT d.ajustado AND d.diferencia > 0;
    END IF;

    IF EXISTS (SELECT 1 FROM detalle_toma_inventario WHERE id_toma_inventario = p_id_toma AND NOT ajustado AND diferencia < 0) THEN
        INSERT INTO movimiento_inventario (tipo_movimiento, id_tipo_operacion, id_motivo_movimiento, motivo, id_usuario, id_toma_inventario)
        VALUES ('S', 1, 5, 'SALIDA POR AJUSTE DE TOMA DE INVENTARIO ' || t.numero_comprobante, p_id_usuario, p_id_toma)
        RETURNING id_movimiento INTO v_mov;
        INSERT INTO detalle_movimiento (id_movimiento, id_producto, id_almacen, id_unidad_medida, cantidad)
        SELECT v_mov, d.id_producto, t.id_almacen, p.id_unidad_medida, -d.diferencia
        FROM detalle_toma_inventario d JOIN producto p USING (id_producto)
        WHERE d.id_toma_inventario = p_id_toma AND NOT d.ajustado AND d.diferencia < 0;
    END IF;

    UPDATE detalle_toma_inventario SET ajustado = TRUE, fecha_ajuste = now()
    WHERE id_toma_inventario = p_id_toma AND NOT ajustado AND cantidad_real IS NOT NULL;
    UPDATE toma_inventario SET estado = 'AJUSTADO' WHERE id_toma_inventario = p_id_toma;
    INSERT INTO historial_toma_inventario (id_toma_inventario, id_usuario, accion, descripcion)
    VALUES (p_id_toma, p_id_usuario, 'AJUSTAR', 'Se realizó el ajuste de la toma de inventario ' || t.numero_comprobante);
END;
$$ LANGUAGE plpgsql;

-- ---------------------------------------------------------------------
-- 8. VISTAS
-- ---------------------------------------------------------------------

-- Listas de Entradas, Salidas y Traslados con totales del detalle
CREATE OR REPLACE VIEW v_movimiento_inventario AS
SELECT m.id_movimiento,
       m.tipo_movimiento,
       m.numero_movimiento,
       m.fecha,
       ao.nombre                           AS almacen_origen,
       ad.nombre                           AS almacen_destino,
       m.motivo,
       mm.nombre                           AS motivo_catalogo,
       t.descripcion                       AS tipo_operacion,
       CASE WHEN m.aceptado THEN 'Aceptado' ELSE 'Anulado' END AS estado,
       COALESCE(SUM(d.cantidad), 0)        AS total_productos,
       COALESCE(SUM(d.importe), 0)         AS total_importe
FROM movimiento_inventario m
LEFT JOIN almacen ao            ON ao.id_almacen = m.id_almacen_origen
LEFT JOIN almacen ad            ON ad.id_almacen = m.id_almacen_destino
LEFT JOIN motivo_movimiento mm  ON mm.id_motivo_movimiento = m.id_motivo_movimiento
LEFT JOIN tipo_operacion t      ON t.id_tipo_operacion = m.id_tipo_operacion
LEFT JOIN detalle_movimiento d  ON d.id_movimiento = m.id_movimiento
GROUP BY m.id_movimiento, ao.nombre, ad.nombre, mm.nombre, t.descripcion;

-- Resumen de cada toma: contados, a ingresar y a disminuir
CREATE OR REPLACE VIEW v_toma_inventario AS
SELECT t.id_toma_inventario,
       t.numero_comprobante,
       t.fecha,
       a.nombre                                                   AS almacen,
       t.observacion,
       t.estado,
       COUNT(d.id_detalle_toma_inventario)                        AS productos,
       COUNT(d.cantidad_real)                                     AS contados,
       COUNT(*) FILTER (WHERE d.diferencia > 0)                   AS productos_a_ingresar,
       COUNT(*) FILTER (WHERE d.diferencia < 0)                   AS productos_a_disminuir
FROM toma_inventario t
JOIN almacen a ON a.id_almacen = t.id_almacen
LEFT JOIN detalle_toma_inventario d ON d.id_toma_inventario = t.id_toma_inventario
WHERE t.fecha_eliminacion IS NULL
GROUP BY t.id_toma_inventario, a.nombre;

COMMIT;


-- #####################################################################
-- ##  MÓDULO PRODUCCION
-- #####################################################################
-- =====================================================================
--  NUTRINOR S.A.C. - Módulo de PRODUCCIÓN (lotes de alimento balanceado)
--  Motor: PostgreSQL 15+
--  Reglas: tablas y columnas en español, snake_case, PK = id_<entidad>
--  Orden: contactos -> bancos -> inventario -> almacén -> este
--    Usa producto, almacen, unidad_medida y kardex de inventario y
--    fn_factor_unidad() de almacén. El stock se mueve solo por kardex:
--    al crear el lote salen las materias primas; al finalizar entran
--    los productos procesados al almacén destino.
-- ---------------------------------------------------------------------
--  Resumen de pantallas del sistema anterior (revisadas solo mirando):
--
--  LOTES  Lista: Lote, Fecha, Cantidad, Descripción, F. Término,
--     Estado. Filtro por fechas y estado (Todos, En proceso, Finalizado,
--     Desechado, Eliminados). Búsqueda.
--  NUEVO LOTE  Nro lote*, Cantidad*, Fecha producción*, Descripción.
--     Materia prima: Producto, Ubicación, U.M., Stock actual, Cantidad
--     comprada, Peso planta, Merma.
--  DETALLE  Nro lote, Fecha inicio, Fecha término, Cantidad, Estado,
--     Observación. Botones Imprimir, Editar, Procesar, Finalizar,
--     Desechar, Eliminar. Pestañas Paso 1, 2 y 3, cada una con
--     Descripción y tres listas:
--       Materia prima usada: Producto, Und., Cantidad actual, Usado,
--         Merma, Restante, Almacén destino.
--       Insumos usados (vacía en todos los lotes de NUTRINOR).
--       Productos procesados: Producto, Cantidad producida, Precio de
--         compra, Costo unitario, Costo.
--     Totales: Costo materia prima, Costo total del paso.
--   Paso 1 "Inicio de procesamiento": se sacan las materias primas; la
--     merma se pierde (su costo sale del lote).
--   Paso 2: se usa lo restante y se obtienen los productos procesados.
--     El costo se reparte entre productos según cantidad × precio de
--     compra (lote 90: 560 kg a S/1.355 y 480 kg a S/1.3575 ->
--     S/1.0989 y S/1.1039 por kg).
--   Paso 3 "Término": el producto procesado entra a su almacén destino.
--
--  "str_animal_numbers" del JSON es el número de animales de la
--  plantilla de Negosy para plantas de beneficio (pollos): por eso el
--  formulario tiene "Peso planta". NUTRINOR no lo usa (fábrica de
--  alimento); se conserva como columna opcional numero_animales.
-- =====================================================================

BEGIN;

-- ---------------------------------------------------------------------
-- 1. LOTE
-- ---------------------------------------------------------------------
CREATE TABLE lote_produccion (
    id_lote_produccion  SERIAL        PRIMARY KEY,
    numero_lote         VARCHAR(20)   NOT NULL UNIQUE,                -- "Nro lote"
    cantidad            NUMERIC(12,4) NOT NULL CHECK (cantidad > 0),  -- kg a producir
    fecha_produccion    DATE          NOT NULL DEFAULT CURRENT_DATE,
    fecha_inicio        TIMESTAMP     NOT NULL DEFAULT now(),
    fecha_termino       TIMESTAMP,
    descripcion         VARCHAR(255),                                  -- "Descripción" / "Observación"
    estado              VARCHAR(12)   NOT NULL DEFAULT 'EN PROCESO'
                        CHECK (estado IN ('EN PROCESO','FINALIZADO','DESECHADO')),
    paso_actual         SMALLINT      NOT NULL DEFAULT 1 CHECK (paso_actual BETWEEN 1 AND 3),
    numero_animales     INT,                                           -- str_animal_numbers (no se usa en NUTRINOR)
    id_usuario          INT,                                           -- FK a usuario cuando se migre
    fecha_eliminacion   TIMESTAMP,                                     -- "Eliminados"
    CONSTRAINT ck_lote_termino CHECK (fecha_termino IS NULL OR fecha_termino >= fecha_inicio),
    CONSTRAINT ck_lote_finalizado CHECK (estado <> 'FINALIZADO' OR fecha_termino IS NOT NULL)
);

-- ---------------------------------------------------------------------
-- 2. PASOS
-- ---------------------------------------------------------------------
CREATE TABLE paso_produccion (
    id_paso_produccion  SERIAL        PRIMARY KEY,
    id_lote_produccion  INT           NOT NULL REFERENCES lote_produccion(id_lote_produccion) ON DELETE CASCADE,
    numero_paso         SMALLINT      NOT NULL CHECK (numero_paso BETWEEN 1 AND 3),
    descripcion         VARCHAR(255)  NOT NULL,
    fecha               TIMESTAMP     NOT NULL DEFAULT now(),
    CONSTRAINT uq_paso_produccion UNIQUE (id_lote_produccion, numero_paso)
);

-- Materia prima usada en cada paso.
-- Paso 1: cantidad_actual es lo que sale del almacén ("Cantidad comprada").
-- Pasos 2 y 3: cantidad_actual es lo restante del paso anterior.
-- En el paso 3 la línea es el producto procesado y id_almacen su destino.
CREATE TABLE paso_materia_prima (
    id_paso_materia_prima  SERIAL        PRIMARY KEY,
    id_paso_produccion     INT           NOT NULL REFERENCES paso_produccion(id_paso_produccion) ON DELETE CASCADE,
    id_producto            INT           NOT NULL REFERENCES producto(id_producto),
    id_almacen             INT           REFERENCES almacen(id_almacen),       -- "Ubicación" (paso 1) / "Almacén destino" (paso 3)
    id_unidad_medida       INT           NOT NULL REFERENCES unidad_medida(id_unidad_medida),
    cantidad_actual        NUMERIC(12,4) NOT NULL CHECK (cantidad_actual >= 0),
    cantidad_usada         NUMERIC(12,4) NOT NULL DEFAULT 0 CHECK (cantidad_usada >= 0),  -- "Usado"
    merma                  NUMERIC(12,4) NOT NULL DEFAULT 0 CHECK (merma >= 0),
    cantidad_restante      NUMERIC(12,4) GENERATED ALWAYS AS (cantidad_actual - cantidad_usada - merma) STORED,
    peso_planta            NUMERIC(12,4),                                        -- plantilla de pollos, opcional
    costo_unitario         NUMERIC(14,6) NOT NULL DEFAULT 0,                     -- costo promedio al sacarlo
    costo                  NUMERIC(14,4) GENERATED ALWAYS AS (cantidad_actual * costo_unitario) STORED, -- "Costo materia prima"
    costo_merma            NUMERIC(14,4) GENERATED ALWAYS AS (merma * costo_unitario) STORED,           -- se pierde
    CONSTRAINT ck_paso_mp_cantidades CHECK (cantidad_usada + merma <= cantidad_actual),
    CONSTRAINT uq_paso_materia_prima UNIQUE (id_paso_produccion, id_producto)
);

-- Insumos usados (envases, etiquetas...). Salen del almacén al registrarse.
CREATE TABLE paso_insumo (
    id_paso_insumo      SERIAL        PRIMARY KEY,
    id_paso_produccion  INT           NOT NULL REFERENCES paso_produccion(id_paso_produccion) ON DELETE CASCADE,
    id_producto         INT           NOT NULL REFERENCES producto(id_producto),
    id_almacen          INT           NOT NULL REFERENCES almacen(id_almacen),
    id_unidad_medida    INT           NOT NULL REFERENCES unidad_medida(id_unidad_medida),
    cantidad            NUMERIC(12,4) NOT NULL CHECK (cantidad > 0),
    costo_unitario      NUMERIC(14,6) NOT NULL DEFAULT 0,
    costo               NUMERIC(14,4) GENERATED ALWAYS AS (cantidad * costo_unitario) STORED,
    CONSTRAINT uq_paso_insumo UNIQUE (id_paso_produccion, id_producto)
);

-- Productos procesados que salen de un paso.
CREATE TABLE paso_producto_procesado (
    id_paso_producto_procesado  SERIAL        PRIMARY KEY,
    id_paso_produccion          INT           NOT NULL REFERENCES paso_produccion(id_paso_produccion) ON DELETE CASCADE,
    id_producto                 INT           NOT NULL REFERENCES producto(id_producto),
    id_unidad_medida            INT           NOT NULL REFERENCES unidad_medida(id_unidad_medida),
    cantidad_producida          NUMERIC(12,4) NOT NULL CHECK (cantidad_producida > 0),
    precio_compra               NUMERIC(12,4) NOT NULL DEFAULT 0,  -- referencia para repartir el costo
    costo_unitario              NUMERIC(14,6) NOT NULL DEFAULT 0,  -- lo calcula fn_paso_repartir_costo()
    costo                       NUMERIC(14,4) NOT NULL DEFAULT 0,
    id_almacen_destino          INT           REFERENCES almacen(id_almacen),
    CONSTRAINT uq_paso_producto UNIQUE (id_paso_produccion, id_producto)
);

-- ---------------------------------------------------------------------
-- 3. ÍNDICES
-- ---------------------------------------------------------------------
CREATE INDEX ix_lote_estado_fecha     ON lote_produccion (estado, fecha_produccion DESC) WHERE fecha_eliminacion IS NULL;
CREATE INDEX ix_paso_mp_producto      ON paso_materia_prima (id_producto);
CREATE INDEX ix_paso_mp_almacen       ON paso_materia_prima (id_almacen);
CREATE INDEX ix_paso_mp_unidad        ON paso_materia_prima (id_unidad_medida);
CREATE INDEX ix_paso_insumo_producto  ON paso_insumo (id_producto);
CREATE INDEX ix_paso_insumo_almacen   ON paso_insumo (id_almacen);
CREATE INDEX ix_paso_insumo_unidad    ON paso_insumo (id_unidad_medida);
CREATE INDEX ix_paso_pp_producto      ON paso_producto_procesado (id_producto);
CREATE INDEX ix_paso_pp_unidad        ON paso_producto_procesado (id_unidad_medida);
CREATE INDEX ix_paso_pp_almacen       ON paso_producto_procesado (id_almacen_destino);

-- ---------------------------------------------------------------------
-- 4. FUNCIONES Y TRIGGERS (todo el stock pasa por kardex)
-- ---------------------------------------------------------------------

-- Paso 1: cada materia prima sale de su almacén y guarda su costo promedio.
CREATE OR REPLACE FUNCTION fn_paso_materia_prima_salida()
RETURNS TRIGGER AS $$
DECLARE
    v_paso  paso_produccion%ROWTYPE;
    v_lote  lote_produccion%ROWTYPE;
    v_fac   NUMERIC;
BEGIN
    SELECT * INTO v_paso FROM paso_produccion WHERE id_paso_produccion = NEW.id_paso_produccion;
    SELECT * INTO v_lote FROM lote_produccion WHERE id_lote_produccion = v_paso.id_lote_produccion;
    v_fac := fn_factor_unidad(NEW.id_producto, NEW.id_unidad_medida);

    IF NEW.costo_unitario = 0 THEN
        SELECT costo_promedio * v_fac INTO NEW.costo_unitario FROM producto WHERE id_producto = NEW.id_producto;
    END IF;

    IF v_paso.numero_paso = 1 THEN
        IF NEW.id_almacen IS NULL THEN
            RAISE EXCEPTION 'Indique la ubicación de la materia prima %', NEW.id_producto;
        END IF;
        INSERT INTO kardex (id_producto, id_almacen, fecha_hora, tipo_movimiento, origen, id_origen, descripcion, cantidad)
        SELECT NEW.id_producto, NEW.id_almacen, v_lote.fecha_inicio, 'S', 'PRODUCCION', v_lote.id_lote_produccion,
               'SALIDA A PRODUCCIÓN LOTE ' || v_lote.numero_lote || ' (' || p.descripcion || ')', NEW.cantidad_actual * v_fac
        FROM producto p WHERE p.id_producto = NEW.id_producto;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_paso_materia_prima_salida
BEFORE INSERT ON paso_materia_prima
FOR EACH ROW EXECUTE FUNCTION fn_paso_materia_prima_salida();

-- Insumos: salen del almacén al registrarse.
CREATE OR REPLACE FUNCTION fn_paso_insumo_salida()
RETURNS TRIGGER AS $$
DECLARE
    v_lote  lote_produccion%ROWTYPE;
    v_fac   NUMERIC;
BEGIN
    SELECT l.* INTO v_lote FROM lote_produccion l JOIN paso_produccion p USING (id_lote_produccion)
    WHERE p.id_paso_produccion = NEW.id_paso_produccion;
    v_fac := fn_factor_unidad(NEW.id_producto, NEW.id_unidad_medida);
    IF NEW.costo_unitario = 0 THEN
        SELECT costo_promedio * v_fac INTO NEW.costo_unitario FROM producto WHERE id_producto = NEW.id_producto;
    END IF;
    INSERT INTO kardex (id_producto, id_almacen, tipo_movimiento, origen, id_origen, descripcion, cantidad)
    VALUES (NEW.id_producto, NEW.id_almacen, 'S', 'PRODUCCION', v_lote.id_lote_produccion,
            'INSUMO PARA PRODUCCIÓN LOTE ' || v_lote.numero_lote, NEW.cantidad * v_fac);
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_paso_insumo_salida
BEFORE INSERT ON paso_insumo
FOR EACH ROW EXECUTE FUNCTION fn_paso_insumo_salida();

-- Costo neto de un paso = materia prima - merma + insumos (lo que pasa al producto).
CREATE OR REPLACE FUNCTION fn_paso_costo(p_id_paso INT)
RETURNS NUMERIC AS $$
    SELECT COALESCE((SELECT SUM(costo - costo_merma) FROM paso_materia_prima WHERE id_paso_produccion = p_id_paso), 0)
         + COALESCE((SELECT SUM(costo) FROM paso_insumo        WHERE id_paso_produccion = p_id_paso), 0);
$$ LANGUAGE sql STABLE;

-- "Procesar": reparte el costo del paso entre sus productos procesados
-- según cantidad × precio de compra (si no hay precio, según cantidad).
CREATE OR REPLACE FUNCTION fn_paso_repartir_costo(p_id_paso INT)
RETURNS VOID AS $$
DECLARE
    v_costo  NUMERIC := fn_paso_costo(p_id_paso);
    v_base   NUMERIC;
    v_conpre BOOLEAN;
BEGIN
    SELECT bool_and(precio_compra > 0) INTO v_conpre FROM paso_producto_procesado WHERE id_paso_produccion = p_id_paso;
    SELECT SUM(cantidad_producida * CASE WHEN v_conpre THEN precio_compra ELSE 1 END) INTO v_base
    FROM paso_producto_procesado WHERE id_paso_produccion = p_id_paso;
    IF COALESCE(v_base, 0) = 0 THEN RETURN; END IF;

    UPDATE paso_producto_procesado
    SET costo          = round(v_costo * cantidad_producida * CASE WHEN v_conpre THEN precio_compra ELSE 1 END / v_base, 4),
        costo_unitario = v_costo * CASE WHEN v_conpre THEN precio_compra ELSE 1 END / v_base
    WHERE id_paso_produccion = p_id_paso;
END;
$$ LANGUAGE plpgsql;

-- "Finalizar": los productos procesados entran a su almacén destino con
-- su costo, y el lote queda FINALIZADO.
CREATE OR REPLACE FUNCTION fn_lote_finalizar(p_id_lote INT)
RETURNS VOID AS $$
DECLARE
    v_lote  lote_produccion%ROWTYPE;
    v_paso  INT;
BEGIN
    SELECT * INTO v_lote FROM lote_produccion WHERE id_lote_produccion = p_id_lote FOR UPDATE;
    IF v_lote.estado <> 'EN PROCESO' OR v_lote.fecha_eliminacion IS NOT NULL THEN
        RAISE EXCEPTION 'El lote % está %', v_lote.numero_lote, v_lote.estado;
    END IF;

    SELECT pp.id_paso_produccion INTO v_paso
    FROM paso_produccion pp
    WHERE pp.id_lote_produccion = p_id_lote
      AND EXISTS (SELECT 1 FROM paso_producto_procesado x WHERE x.id_paso_produccion = pp.id_paso_produccion)
    ORDER BY pp.numero_paso DESC LIMIT 1;
    IF v_paso IS NULL THEN
        RAISE EXCEPTION 'El lote % no tiene productos procesados', v_lote.numero_lote;
    END IF;
    IF EXISTS (SELECT 1 FROM paso_producto_procesado WHERE id_paso_produccion = v_paso AND id_almacen_destino IS NULL) THEN
        RAISE EXCEPTION 'Indique el almacén destino de cada producto procesado';
    END IF;

    PERFORM fn_paso_repartir_costo(v_paso);

    INSERT INTO kardex (id_producto, id_almacen, tipo_movimiento, origen, id_origen, descripcion, cantidad, precio_compra)
    SELECT x.id_producto, x.id_almacen_destino, 'E', 'PRODUCCION', p_id_lote,
           'ENTRADA DE PRODUCCIÓN LOTE ' || v_lote.numero_lote || ' (' || p.descripcion || ')',
           x.cantidad_producida * fn_factor_unidad(x.id_producto, x.id_unidad_medida),
           x.costo_unitario / fn_factor_unidad(x.id_producto, x.id_unidad_medida)
    FROM paso_producto_procesado x JOIN producto p USING (id_producto)
    WHERE x.id_paso_produccion = v_paso;

    UPDATE lote_produccion SET estado = 'FINALIZADO', paso_actual = 3, fecha_termino = now()
    WHERE id_lote_produccion = p_id_lote;
END;
$$ LANGUAGE plpgsql;

-- "Desechar": el lote se pierde; lo que salió del almacén no regresa.
CREATE OR REPLACE FUNCTION fn_lote_desechar(p_id_lote INT)
RETURNS VOID AS $$
BEGIN
    UPDATE lote_produccion SET estado = 'DESECHADO', fecha_termino = now()
    WHERE id_lote_produccion = p_id_lote AND estado = 'EN PROCESO';
    IF NOT FOUND THEN RAISE EXCEPTION 'Solo se desecha un lote en proceso'; END IF;
END;
$$ LANGUAGE plpgsql;

-- "Eliminar": revierte en kardex todo lo que hizo el lote y lo marca eliminado.
CREATE OR REPLACE FUNCTION fn_lote_eliminar(p_id_lote INT)
RETURNS VOID AS $$
DECLARE
    v_lote lote_produccion%ROWTYPE;
BEGIN
    SELECT * INTO v_lote FROM lote_produccion WHERE id_lote_produccion = p_id_lote FOR UPDATE;
    IF v_lote.fecha_eliminacion IS NOT NULL THEN RETURN; END IF;

    -- devolver materias primas e insumos
    INSERT INTO kardex (id_producto, id_almacen, tipo_movimiento, origen, id_origen, descripcion, cantidad, precio_compra)
    SELECT k.id_producto, k.id_almacen, 'E', 'AJUSTE', p_id_lote,
           'ANULACIÓN DEL LOTE ' || v_lote.numero_lote, k.cantidad, k.precio_compra
    FROM kardex k
    WHERE k.origen = 'PRODUCCION' AND k.id_origen = p_id_lote AND k.tipo_movimiento = 'S';
    -- retirar productos terminados
    INSERT INTO kardex (id_producto, id_almacen, tipo_movimiento, origen, id_origen, descripcion, cantidad)
    SELECT k.id_producto, k.id_almacen, 'S', 'AJUSTE', p_id_lote,
           'ANULACIÓN DEL LOTE ' || v_lote.numero_lote, k.cantidad
    FROM kardex k
    WHERE k.origen = 'PRODUCCION' AND k.id_origen = p_id_lote AND k.tipo_movimiento = 'E';

    UPDATE lote_produccion SET fecha_eliminacion = now() WHERE id_lote_produccion = p_id_lote;
END;
$$ LANGUAGE plpgsql;

-- Las líneas de un lote cerrado no se tocan.
CREATE OR REPLACE FUNCTION fn_paso_linea_bloqueo()
RETURNS TRIGGER AS $$
DECLARE
    v_estado VARCHAR(12);
BEGIN
    SELECT l.estado INTO v_estado
    FROM lote_produccion l JOIN paso_produccion p USING (id_lote_produccion)
    WHERE p.id_paso_produccion = COALESCE(NEW.id_paso_produccion, OLD.id_paso_produccion);
    IF v_estado <> 'EN PROCESO' THEN
        RAISE EXCEPTION 'El lote ya está % y no se puede modificar', v_estado;
    END IF;
    IF TG_OP = 'DELETE' THEN RETURN OLD; END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_paso_mp_bloqueo BEFORE UPDATE OR DELETE ON paso_materia_prima
FOR EACH ROW EXECUTE FUNCTION fn_paso_linea_bloqueo();
CREATE TRIGGER tg_paso_insumo_bloqueo BEFORE UPDATE OR DELETE ON paso_insumo
FOR EACH ROW EXECUTE FUNCTION fn_paso_linea_bloqueo();

-- ---------------------------------------------------------------------
-- 5. VISTAS
-- ---------------------------------------------------------------------

-- Lista de lotes con costo y producción real
CREATE OR REPLACE VIEW v_lote_produccion AS
SELECT l.id_lote_produccion,
       l.numero_lote,
       l.fecha_produccion,
       l.cantidad,
       l.descripcion,
       l.fecha_termino,
       CASE WHEN l.fecha_eliminacion IS NOT NULL THEN 'ELIMINADO' ELSE l.estado END AS estado,
       l.paso_actual,
       (SELECT COALESCE(SUM(m.costo), 0) FROM paso_materia_prima m JOIN paso_produccion p USING (id_paso_produccion)
         WHERE p.id_lote_produccion = l.id_lote_produccion AND p.numero_paso = 1)          AS costo_materia_prima,
       (SELECT COALESCE(SUM(x.cantidad_producida), 0) FROM paso_producto_procesado x JOIN paso_produccion p USING (id_paso_produccion)
         WHERE p.id_lote_produccion = l.id_lote_produccion)                                AS cantidad_producida,
       (SELECT COALESCE(SUM(x.costo), 0) FROM paso_producto_procesado x JOIN paso_produccion p USING (id_paso_produccion)
         WHERE p.id_lote_produccion = l.id_lote_produccion)                                AS costo_producido
FROM lote_produccion l;

-- Totales de cada paso ("Costo materia prima" y "Costo total del paso")
CREATE OR REPLACE VIEW v_paso_produccion AS
SELECT p.id_paso_produccion,
       p.id_lote_produccion,
       p.numero_paso,
       p.descripcion,
       COALESCE((SELECT SUM(costo) FROM paso_materia_prima m WHERE m.id_paso_produccion = p.id_paso_produccion), 0) AS costo_materia_prima,
       COALESCE((SELECT SUM(costo_merma) FROM paso_materia_prima m WHERE m.id_paso_produccion = p.id_paso_produccion), 0) AS costo_merma,
       COALESCE((SELECT SUM(costo) FROM paso_insumo i        WHERE i.id_paso_produccion = p.id_paso_produccion), 0) AS costo_insumos,
       fn_paso_costo(p.id_paso_produccion)                                                                         AS costo_total
FROM paso_produccion p;

COMMIT;


-- #####################################################################
-- ##  MÓDULO VENTAS
-- #####################################################################
-- =====================================================================
--  NUTRINOR S.A.C. - Módulo de VENTAS
--  Motor: PostgreSQL 15+
--  Reglas: tablas y columnas en español, snake_case, PK = id_<entidad>
--  Orden: contactos -> bancos -> inventario -> almacén -> producción -> este
--    * Cliente y vendedor (empleado) vienen de contactos.
--    * Los cobros son movimientos de bancos (movimiento_financiero con
--      id_venta); este script cierra esa FK que bancos dejó suelta.
--    * El stock sale solo por kardex (origen VENTA, id_origen = id_venta).
-- ---------------------------------------------------------------------
--  Resumen de pantallas del sistema anterior (revisadas solo mirando):
--
--  VENTAS  Lista: Nro. de comprobante, Fecha, Cliente, Vencimiento,
--     Total, Pendiente, Estado. Filtro: Fechas; Estado (Todas, Pendientes,
--     Guardadas, Pagadas, Eliminadas); Despacho (Todos, Sin orden de
--     despacho, Con orden de despacho).
--  NUEVA VENTA  Tipo de documento (Ticket Interno), Moneda + T.C.,
--     Almacén (TIENDA, ALMACEN GENERAL), Tipo de operación (Venta interna /
--     Sujeta a detracción), Vendedor, Nro. Serie (TK01). Cliente,
--     Documento, Dirección, Fecha de emisión*, ¿Es venta al crédito? ->
--     Rango crédito (Días, Fecha, Días de plazo), Descuento global.
--     Más opciones: Observación, Guías de remisión, Guías de remisión
--     transportista, Vincular a comprobante, Agregar productos por
--     Traslado/Ticket. Líneas: Producto, Descripción, Impuesto, Descuento,
--     U.M., Cantidad, Precio, Importe. Retención/Detracción (Ninguno,
--     Retención, Detracción). Pago (si no es crédito): Monto*, Forma de
--     pago*, Cuenta de banco, Fecha de pago*, Adjuntar archivo,
--     Descripción, Glosa. Comentario. Botón "Guardar y emitir venta".
--  DETALLE  Nro., Cliente, Fecha, Estado, Subtotal, Descuento total,
--     IGV (18%), ICBPER, Total, Monto pagado, Monto restante, Comentarios.
--     Pestañas Productos (Producto (almacén), Cantidad, Precio, Descuento
--     x ítem, Importe), Comprobantes (Comprobante, Tipo, Emitido por,
--     Fecha, Total) y Pagos asociados (Nro. de ingreso, Fecha, Glosa,
--     Método, Banco, Archivo, Importe). Botones Enviar comprobante,
--     Eliminar venta, Editar, Pagos (Agregar pago, Pagar con Nota de
--     Crédito, Vincular pagos), Facturar (Tipo de documento, Serie,
--     Cliente, Dni/Ruc, Fecha de emisión, Dirección, ¿A crédito?, Tipo de
--     pago, Observación, Monto a facturar), Más opciones (Ticket de envío,
--     Clonar, Generar orden de despacho).
--  PROFORMA  Lista: Nro, Fecha, Cliente, Teléfono, Observación, Total,
--     Estado (Pendiente, Concretado, Eliminada). Detalle: Fecha emisión,
--     Fecha expiración, Observación, Comprobante asociado, Archivo,
--     Usuario, Impresión (A4/Ticket), IGV incluido; líneas con Producto,
--     UND., Almacén, Cantidad, Precio, Dscto, Importe. Botón Ir a venta.
--  PUNTO DE VENTA  Categorías + Favoritos, búsqueda/código de barras,
--     "Venta en curso" con cliente, Guardar venta / Eliminar venta,
--     Descuento, IGV, ICBPER, TOTAL A PAGAR.
--  ANÁLISIS  Ventas diarias, por empleados, por productos, por
--     categorías, por cliente, por usuario. Totales: ventas, IGV, ISC,
--     descuento, reembolso.
--  GESTOR DE PRECIOS  Stock actual, Precio de compra, Margen deseado,
--     Costo promedio, Precio venta actual, Margen actual, Precio sugerido.
--     Margen sobre precio: Precio = Costo / (1 - %margen); o Markup sobre
--     el coste: Precio = Costo * (1 + %markup).
-- =====================================================================

BEGIN;

-- ---------------------------------------------------------------------
-- 1. CATÁLOGOS
-- ---------------------------------------------------------------------

-- Tipo de comprobante (Catálogo SUNAT N° 01; el ticket interno no va a SUNAT)
CREATE TABLE tipo_comprobante (
    id_tipo_comprobante  SMALLINT     PRIMARY KEY,
    nombre               VARCHAR(40)  NOT NULL UNIQUE,
    codigo_sunat         CHAR(2)      UNIQUE,            -- NULL = interno
    es_electronico       BOOLEAN      NOT NULL DEFAULT FALSE,
    activo               BOOLEAN      NOT NULL DEFAULT TRUE
);

INSERT INTO tipo_comprobante (id_tipo_comprobante, nombre, codigo_sunat, es_electronico) VALUES
    (1, 'TICKET INTERNO',   NULL, FALSE),
    (2, 'BOLETA DE VENTA',  '03', TRUE),
    (3, 'FACTURA',          '01', TRUE),
    (4, 'NOTA DE CRÉDITO',  '07', TRUE),
    (5, 'NOTA DE DÉBITO',   '08', TRUE),
    (6, 'PROFORMA',         NULL, FALSE);

-- Series y correlativos (TK01 llegó a 00032085; proformas 001 a 00000013)
CREATE TABLE serie (
    id_serie             SERIAL       PRIMARY KEY,
    id_tipo_comprobante  SMALLINT     NOT NULL REFERENCES tipo_comprobante(id_tipo_comprobante),
    serie                VARCHAR(4)   NOT NULL,
    correlativo          INT          NOT NULL DEFAULT 0 CHECK (correlativo >= 0),  -- último número usado
    id_almacen           INT          REFERENCES almacen(id_almacen),               -- NULL = todas
    activo               BOOLEAN      NOT NULL DEFAULT TRUE,
    CONSTRAINT uq_serie UNIQUE (id_tipo_comprobante, serie)
);

INSERT INTO serie (id_serie, id_tipo_comprobante, serie, correlativo) VALUES
    (1, 1, 'TK01', 32085),
    (2, 6, '001',  13);
SELECT setval(pg_get_serial_sequence('serie','id_serie'), 2);

-- Tipo de operación de la venta (Catálogo SUNAT N° 51)
CREATE TABLE tipo_operacion_venta (
    id_tipo_operacion_venta  SMALLINT     PRIMARY KEY,
    codigo_sunat             CHAR(4)      NOT NULL UNIQUE,
    nombre                   VARCHAR(80)  NOT NULL
);

INSERT INTO tipo_operacion_venta VALUES
    (1, '0101', 'Venta interna no sujeta a Detracción o Percepción'),
    (2, '1001', 'Operación Sujeta a Detracción');

-- Afectación del IGV por línea (Catálogo SUNAT N° 07). Se apoya en
-- tipo_impuesto de inventario para el porcentaje.
CREATE TABLE afectacion_igv (
    id_afectacion_igv  SMALLINT     PRIMARY KEY,
    nombre             VARCHAR(60)  NOT NULL UNIQUE,
    codigo_sunat       CHAR(2),                         -- NULL = IVA (no SUNAT)
    id_tipo_impuesto   SMALLINT     NOT NULL REFERENCES tipo_impuesto(id_tipo_impuesto),
    es_gratuito        BOOLEAN      NOT NULL DEFAULT FALSE   -- no se cobra
);

INSERT INTO afectacion_igv VALUES
    (1, 'IGV (18%)',                                     '10', 1, FALSE),
    (2, '[Gratuita] Gravado - Retiro (0%)',              '13', 1, TRUE),
    (3, '[Gratuita] Gravado - Bonificaciones (0%)',      '15', 1, TRUE),
    (4, 'Exonerado (0%)',                                '20', 2, FALSE),
    (5, 'Inafecto (0%)',                                 '30', 3, FALSE),
    (6, '[Gratuita] Inafecto - Retiro por bonificacion (0%)', '31', 3, TRUE),
    (7, '[Gratuita] Inafecto - Retiro (0%)',             '32', 3, TRUE),
    (8, 'IVA (19%)',                                     NULL, 4, FALSE);

-- Motivo de nota de crédito (Catálogo SUNAT N° 09)
CREATE TABLE motivo_nota_credito (
    id_motivo_nota_credito  SMALLINT     PRIMARY KEY,
    codigo_sunat            CHAR(2)      NOT NULL UNIQUE,
    nombre                  VARCHAR(80)  NOT NULL,
    devuelve_stock          BOOLEAN      NOT NULL DEFAULT FALSE
);

INSERT INTO motivo_nota_credito VALUES
    (1,  '01', 'Anulación de la operación',              TRUE),
    (2,  '02', 'Anulación por error en el RUC',          FALSE),
    (3,  '03', 'Corrección por error en la descripción', FALSE),
    (4,  '04', 'Descuento global',                       FALSE),
    (5,  '05', 'Descuento por ítem',                     FALSE),
    (6,  '06', 'Devolución total',                       TRUE),
    (7,  '07', 'Devolución por ítem',                    TRUE),
    (8,  '08', 'Bonificación',                           FALSE),
    (9,  '09', 'Disminución en el valor',                FALSE),
    (10, '13', 'Ajustes - montos y/o fechas de pago',    FALSE);

-- Tasa del impuesto a las bolsas plásticas (ICBPER) por año
CREATE TABLE tasa_icbper (
    anio   SMALLINT      PRIMARY KEY,
    monto  NUMERIC(6,2)  NOT NULL CHECK (monto >= 0)
);
INSERT INTO tasa_icbper VALUES (2023, 0.50), (2024, 0.50), (2025, 0.50), (2026, 0.50);

-- Producto afecto a ICBPER (bolsas plásticas)
ALTER TABLE producto ADD COLUMN IF NOT EXISTS afecto_icbper BOOLEAN NOT NULL DEFAULT FALSE;

-- ---------------------------------------------------------------------
-- 2. VENTA (cabecera)
-- ---------------------------------------------------------------------

CREATE TABLE venta (
    id_venta                   SERIAL         PRIMARY KEY,
    id_tipo_comprobante        SMALLINT       NOT NULL DEFAULT 1 REFERENCES tipo_comprobante(id_tipo_comprobante),
    id_serie                   INT            NOT NULL REFERENCES serie(id_serie),
    serie                      VARCHAR(4)     NOT NULL,                -- copia, la llena el trigger
    numero                     INT            NOT NULL,                -- lo llena el trigger
    numero_comprobante         VARCHAR(13)    GENERATED ALWAYS AS (serie || '-' || lpad(numero::text, 8, '0')) STORED,
    id_moneda                  INT            NOT NULL DEFAULT 1 REFERENCES moneda(id_moneda),
    tipo_cambio                NUMERIC(10,4)  NOT NULL DEFAULT 1 CHECK (tipo_cambio > 0),
    id_almacen                 INT            NOT NULL REFERENCES almacen(id_almacen),       -- almacén por defecto de las líneas
    id_tipo_operacion_venta    SMALLINT       NOT NULL DEFAULT 1 REFERENCES tipo_operacion_venta(id_tipo_operacion_venta),
    id_empleado                INT            REFERENCES empleado(id_empleado),              -- "Vendedor"
    -- Cliente (y copia de lo impreso en el comprobante)
    id_cliente                 INT            NOT NULL DEFAULT 1 REFERENCES cliente(id_cliente), -- 1 = "CLIENTE" genérico
    documento_cliente          VARCHAR(15),
    nombre_cliente             VARCHAR(200),
    direccion_cliente          VARCHAR(255),
    fecha_emision              DATE           NOT NULL DEFAULT CURRENT_DATE,
    fecha_hora                 TIMESTAMP      NOT NULL DEFAULT now(),
    -- Crédito
    es_credito                 BOOLEAN        NOT NULL DEFAULT FALSE,
    tipo_credito               VARCHAR(10)    CHECK (tipo_credito IN ('DIAS','FECHA','PLAZO')),  -- "Rango crédito"
    dias_credito               SMALLINT       CHECK (dias_credito IS NULL OR dias_credito > 0),
    fecha_vencimiento          DATE,
    -- Importes (los recalcula fn_venta_recalcular)
    descuento_global           NUMERIC(14,2)  NOT NULL DEFAULT 0 CHECK (descuento_global >= 0),
    subtotal                   NUMERIC(14,2)  NOT NULL DEFAULT 0,      -- valor de venta sin impuestos
    descuento_total            NUMERIC(14,2)  NOT NULL DEFAULT 0,      -- por ítem + global
    igv                        NUMERIC(14,2)  NOT NULL DEFAULT 0,
    isc                        NUMERIC(14,2)  NOT NULL DEFAULT 0,
    icbper                     NUMERIC(14,2)  NOT NULL DEFAULT 0,
    total                      NUMERIC(14,2)  NOT NULL DEFAULT 0,
    monto_pagado               NUMERIC(14,2)  NOT NULL DEFAULT 0,      -- lo mantiene el trigger de pagos
    saldo_pendiente            NUMERIC(14,2)  GENERATED ALWAYS AS (total - monto_pagado) STORED, -- "Pendiente"
    -- Punto de venta (efectivo)
    monto_recibido             NUMERIC(14,2),
    vuelto                     NUMERIC(14,2),
    retencion_detraccion       VARCHAR(10)    NOT NULL DEFAULT 'NINGUNO'
                                              CHECK (retencion_detraccion IN ('NINGUNO','RETENCION','DETRACCION')),
    -- Estado: GUARDADA (venta en curso, sin stock ni pagos), PENDIENTE
    -- (emitida con saldo), PAGADO, ELIMINADA
    estado                     VARCHAR(10)    NOT NULL DEFAULT 'GUARDADA'
                                              CHECK (estado IN ('GUARDADA','PENDIENTE','PAGADO','ELIMINADA')),
    -- Más opciones
    observacion                TEXT,                                   -- uso interno
    comentario                 TEXT,
    guias_remision             VARCHAR(300),                           -- separadas por coma
    guias_remision_transportista VARCHAR(300),
    id_venta_vinculada         INT            REFERENCES venta(id_venta),                    -- "Vincular a comprobante"
    id_movimiento_traslado     INT            REFERENCES movimiento_inventario(id_movimiento), -- "Agregar productos por Traslado"
    -- Nota de crédito / débito
    id_venta_referencia        INT            REFERENCES venta(id_venta),
    id_motivo_nota_credito     SMALLINT       REFERENCES motivo_nota_credito(id_motivo_nota_credito),
    -- Control
    origen_venta               VARCHAR(10)    NOT NULL DEFAULT 'FORMULARIO' CHECK (origen_venta IN ('FORMULARIO','POS','PROFORMA')),
    id_caja                    INT,                                    -- turno de caja (FK cuando se migre Caja)
    id_usuario                 INT,                                    -- FK a usuario cuando se migre
    archivo_adjunto            VARCHAR(255),
    fecha_registro             TIMESTAMP      NOT NULL DEFAULT now(),
    fecha_eliminacion          TIMESTAMP,
    CONSTRAINT uq_venta_numero UNIQUE (id_serie, numero),
    CONSTRAINT ck_venta_credito CHECK (NOT es_credito OR fecha_vencimiento IS NOT NULL OR dias_credito IS NOT NULL OR tipo_credito = 'PLAZO'),
    CONSTRAINT ck_venta_nota CHECK (id_tipo_comprobante NOT IN (4,5) OR id_venta_referencia IS NOT NULL),
    CONSTRAINT ck_venta_eliminada CHECK ((estado = 'ELIMINADA') = (fecha_eliminacion IS NOT NULL))
);

CREATE INDEX ix_venta_fecha   ON venta (fecha_hora DESC);
CREATE INDEX ix_venta_cliente ON venta (id_cliente);
CREATE INDEX ix_venta_estado  ON venta (estado) WHERE estado IN ('PENDIENTE','GUARDADA');

-- Cuotas de una venta al crédito con "Días de plazo"
CREATE TABLE cuota_venta (
    id_cuota_venta     SERIAL         PRIMARY KEY,
    id_venta           INT            NOT NULL REFERENCES venta(id_venta) ON DELETE CASCADE,
    numero_cuota       SMALLINT       NOT NULL CHECK (numero_cuota > 0),
    fecha_vencimiento  DATE           NOT NULL,
    monto              NUMERIC(14,2)  NOT NULL CHECK (monto > 0),
    CONSTRAINT uq_cuota_venta UNIQUE (id_venta, numero_cuota)
);

-- ---------------------------------------------------------------------
-- 3. DETALLE DE VENTA
-- ---------------------------------------------------------------------

CREATE TABLE detalle_venta (
    id_detalle_venta    SERIAL         PRIMARY KEY,
    id_venta            INT            NOT NULL REFERENCES venta(id_venta) ON DELETE CASCADE,
    numero_item         SMALLINT       NOT NULL,
    id_producto         INT            NOT NULL REFERENCES producto(id_producto),
    id_almacen          INT            NOT NULL REFERENCES almacen(id_almacen),     -- "(TIENDA)", "(ALMACEN GENERAL)"
    id_producto_lote    INT            REFERENCES producto_lote(id_producto_lote),
    descripcion         VARCHAR(300),                                               -- texto adicional de la línea
    id_afectacion_igv   SMALLINT       NOT NULL DEFAULT 1 REFERENCES afectacion_igv(id_afectacion_igv), -- "Impuesto"
    id_unidad_medida    INT            NOT NULL REFERENCES unidad_medida(id_unidad_medida),
    cantidad            NUMERIC(12,4)  NOT NULL CHECK (cantidad > 0),
    cantidad_base       NUMERIC(14,4),                                              -- en la unidad del producto (trigger)
    precio_unitario     NUMERIC(14,4)  NOT NULL CHECK (precio_unitario >= 0),      -- con IGV incluido
    tipo_descuento      CHAR(1)        NOT NULL DEFAULT 'M' CHECK (tipo_descuento IN ('M','P')), -- monto / porcentaje
    valor_descuento     NUMERIC(14,4)  NOT NULL DEFAULT 0 CHECK (valor_descuento >= 0),
    descuento           NUMERIC(14,2)  GENERATED ALWAYS AS (
                            round(CASE WHEN tipo_descuento = 'P' THEN cantidad * precio_unitario * valor_descuento / 100
                                       ELSE valor_descuento END, 2)) STORED,          -- "Descuento x ítem"
    importe             NUMERIC(14,2)  GENERATED ALWAYS AS (
                            round(cantidad * precio_unitario
                                  - CASE WHEN tipo_descuento = 'P' THEN cantidad * precio_unitario * valor_descuento / 100
                                         ELSE valor_descuento END, 2)) STORED,
    costo_unitario      NUMERIC(14,6),                                              -- costo promedio al vender (trigger)
    CONSTRAINT uq_detalle_venta_item UNIQUE (id_venta, numero_item),
    CONSTRAINT ck_detalle_venta_desc CHECK (tipo_descuento = 'M' OR valor_descuento <= 100)
);

CREATE INDEX ix_detalle_venta_producto ON detalle_venta (id_producto);

-- ---------------------------------------------------------------------
-- 4. COMPROBANTES, PAGOS CON NOTA DE CRÉDITO Y DESPACHO
-- ---------------------------------------------------------------------

-- Pestaña "Comprobantes": el ticket y lo que se emita con "Facturar"
CREATE TABLE comprobante_venta (
    id_comprobante_venta  SERIAL         PRIMARY KEY,
    id_venta              INT            NOT NULL REFERENCES venta(id_venta) ON DELETE CASCADE,
    id_tipo_comprobante   SMALLINT       NOT NULL REFERENCES tipo_comprobante(id_tipo_comprobante),
    id_serie              INT            REFERENCES serie(id_serie),
    numero_comprobante    VARCHAR(13)    NOT NULL,
    fecha_emision         DATE           NOT NULL,
    id_cliente            INT            REFERENCES cliente(id_cliente),
    documento_cliente     VARCHAR(15),
    nombre_cliente        VARCHAR(200),
    direccion_cliente     VARCHAR(255),
    es_credito            BOOLEAN        NOT NULL DEFAULT FALSE,
    id_metodo_pago        SMALLINT       REFERENCES metodo_pago(id_metodo_pago),   -- "Tipo de pago"
    observacion           TEXT,
    total                 NUMERIC(14,2)  NOT NULL,
    estado_sunat          VARCHAR(10)    NOT NULL DEFAULT 'NO_APLICA'
                                         CHECK (estado_sunat IN ('NO_APLICA','PENDIENTE','ACEPTADO','RECHAZADO','ANULADO')),
    codigo_hash           VARCHAR(100),
    ruta_xml              VARCHAR(255),
    ruta_cdr              VARCHAR(255),
    id_usuario            INT,                                                     -- "Emitido por"
    fecha_registro        TIMESTAMP      NOT NULL DEFAULT now(),
    CONSTRAINT uq_comprobante_venta UNIQUE (id_tipo_comprobante, numero_comprobante)
);

-- "Pagar con Nota de Crédito": usa el saldo de una NC para pagar una venta
CREATE TABLE pago_nota_credito (
    id_pago_nota_credito  SERIAL         PRIMARY KEY,
    id_venta              INT            NOT NULL REFERENCES venta(id_venta),
    id_nota_credito       INT            NOT NULL REFERENCES venta(id_venta),
    monto                 NUMERIC(14,2)  NOT NULL CHECK (monto > 0),
    fecha                 TIMESTAMP      NOT NULL DEFAULT now(),
    id_usuario            INT,
    CONSTRAINT ck_pago_nc_distinto CHECK (id_venta <> id_nota_credito)
);

-- "Generar orden de despacho"
CREATE SEQUENCE seq_numero_despacho START 1;

CREATE TABLE orden_despacho (
    id_orden_despacho  SERIAL        PRIMARY KEY,
    id_venta           INT           NOT NULL REFERENCES venta(id_venta),
    numero             VARCHAR(10)   NOT NULL UNIQUE DEFAULT lpad(nextval('seq_numero_despacho')::text, 10, '0'),
    fecha              TIMESTAMP     NOT NULL DEFAULT now(),
    direccion_entrega  VARCHAR(255),
    observacion        TEXT,
    estado             VARCHAR(10)   NOT NULL DEFAULT 'PENDIENTE' CHECK (estado IN ('PENDIENTE','DESPACHADO','ANULADO')),
    id_usuario         INT
);

CREATE TABLE detalle_orden_despacho (
    id_detalle_orden_despacho  SERIAL         PRIMARY KEY,
    id_orden_despacho          INT            NOT NULL REFERENCES orden_despacho(id_orden_despacho) ON DELETE CASCADE,
    id_detalle_venta           INT            NOT NULL REFERENCES detalle_venta(id_detalle_venta),
    cantidad                   NUMERIC(12,4)  NOT NULL CHECK (cantidad > 0),
    CONSTRAINT uq_detalle_despacho UNIQUE (id_orden_despacho, id_detalle_venta)
);

-- ---------------------------------------------------------------------
-- 5. PROFORMAS
-- ---------------------------------------------------------------------

CREATE TABLE proforma (
    id_proforma         SERIAL         PRIMARY KEY,
    id_serie            INT            NOT NULL DEFAULT 2 REFERENCES serie(id_serie),
    serie               VARCHAR(4)     NOT NULL,
    numero              INT            NOT NULL,
    numero_proforma     VARCHAR(13)    GENERATED ALWAYS AS (serie || '-' || lpad(numero::text, 8, '0')) STORED,
    id_cliente          INT            NOT NULL REFERENCES cliente(id_cliente),
    id_moneda           INT            NOT NULL DEFAULT 1 REFERENCES moneda(id_moneda),
    fecha_emision       DATE           NOT NULL DEFAULT CURRENT_DATE,
    fecha_expiracion    DATE,
    observacion         TEXT,
    igv_incluido        BOOLEAN        NOT NULL DEFAULT TRUE,
    tipo_impresion      VARCHAR(6)     NOT NULL DEFAULT 'A4' CHECK (tipo_impresion IN ('A4','TICKET')),
    subtotal            NUMERIC(14,2)  NOT NULL DEFAULT 0,
    igv                 NUMERIC(14,2)  NOT NULL DEFAULT 0,
    total               NUMERIC(14,2)  NOT NULL DEFAULT 0,
    estado              VARCHAR(10)    NOT NULL DEFAULT 'PENDIENTE' CHECK (estado IN ('PENDIENTE','CONCRETADO','ELIMINADA')),
    id_venta            INT            REFERENCES venta(id_venta),     -- "Comprobante asociado"
    archivo_adjunto     VARCHAR(255),
    id_usuario          INT,
    fecha_registro      TIMESTAMP      NOT NULL DEFAULT now(),
    fecha_eliminacion   TIMESTAMP,
    CONSTRAINT uq_proforma_numero UNIQUE (id_serie, numero),
    CONSTRAINT ck_proforma_fechas CHECK (fecha_expiracion IS NULL OR fecha_expiracion >= fecha_emision),
    CONSTRAINT ck_proforma_concretada CHECK (estado <> 'CONCRETADO' OR id_venta IS NOT NULL)
);

CREATE TABLE detalle_proforma (
    id_detalle_proforma  SERIAL         PRIMARY KEY,
    id_proforma          INT            NOT NULL REFERENCES proforma(id_proforma) ON DELETE CASCADE,
    numero_item          SMALLINT       NOT NULL,
    id_producto          INT            NOT NULL REFERENCES producto(id_producto),
    id_almacen           INT            NOT NULL REFERENCES almacen(id_almacen),
    id_unidad_medida     INT            NOT NULL REFERENCES unidad_medida(id_unidad_medida),
    id_afectacion_igv    SMALLINT       NOT NULL DEFAULT 1 REFERENCES afectacion_igv(id_afectacion_igv),
    cantidad             NUMERIC(12,4)  NOT NULL CHECK (cantidad > 0),
    precio_unitario      NUMERIC(14,4)  NOT NULL CHECK (precio_unitario >= 0),
    descuento            NUMERIC(14,2)  NOT NULL DEFAULT 0 CHECK (descuento >= 0),
    importe              NUMERIC(14,2)  GENERATED ALWAYS AS (round(cantidad * precio_unitario - descuento, 2)) STORED,
    CONSTRAINT uq_detalle_proforma_item UNIQUE (id_proforma, numero_item)
);

-- ---------------------------------------------------------------------
-- 6. VÍNCULO CON BANCOS
-- ---------------------------------------------------------------------

-- Cierra la FK que bancos dejó como entero suelto
ALTER TABLE movimiento_financiero
    ADD CONSTRAINT fk_movimiento_financiero_venta FOREIGN KEY (id_venta) REFERENCES venta(id_venta);
CREATE INDEX ix_mov_venta ON movimiento_financiero (id_venta) WHERE id_venta IS NOT NULL;

-- Numeración de "Recibo de ingreso" (001-00035538 fue el último visto)
CREATE SEQUENCE IF NOT EXISTS seq_numero_recibo_ingreso START 35539;

-- ---------------------------------------------------------------------
-- 7. FUNCIONES Y TRIGGERS
-- ---------------------------------------------------------------------

-- 7.1 Numeración: toma el siguiente correlativo de la serie
CREATE OR REPLACE FUNCTION fn_serie_siguiente(p_id_serie INT, OUT o_serie VARCHAR, OUT o_numero INT)
AS $$
    UPDATE serie SET correlativo = correlativo + 1
    WHERE id_serie = p_id_serie AND activo
    RETURNING serie, correlativo;
$$ LANGUAGE sql;

CREATE OR REPLACE FUNCTION fn_venta_numerar()
RETURNS TRIGGER AS $$
DECLARE
    v_tipo SMALLINT;
BEGIN
    SELECT id_tipo_comprobante INTO v_tipo FROM serie WHERE id_serie = NEW.id_serie;
    IF v_tipo IS DISTINCT FROM NEW.id_tipo_comprobante THEN
        RAISE EXCEPTION 'La serie % no corresponde al tipo de comprobante %', NEW.id_serie, NEW.id_tipo_comprobante;
    END IF;
    IF NEW.numero IS NULL THEN
        SELECT o_serie, o_numero INTO NEW.serie, NEW.numero FROM fn_serie_siguiente(NEW.id_serie);
        IF NEW.numero IS NULL THEN
            RAISE EXCEPTION 'La serie % no existe o está inactiva', NEW.id_serie;
        END IF;
    ELSE
        SELECT serie INTO NEW.serie FROM serie WHERE id_serie = NEW.id_serie;
    END IF;
    IF NEW.es_credito AND NEW.fecha_vencimiento IS NULL AND NEW.dias_credito IS NOT NULL THEN
        NEW.fecha_vencimiento := NEW.fecha_emision + NEW.dias_credito;
    END IF;
    IF NEW.nombre_cliente IS NULL THEN
        SELECT nombre_completo, numero_documento, direccion
          INTO NEW.nombre_cliente, NEW.documento_cliente, NEW.direccion_cliente
        FROM cliente WHERE id_cliente = NEW.id_cliente;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_venta_numerar
BEFORE INSERT ON venta
FOR EACH ROW EXECUTE FUNCTION fn_venta_numerar();

CREATE OR REPLACE FUNCTION fn_proforma_numerar()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.numero IS NULL THEN
        SELECT o_serie, o_numero INTO NEW.serie, NEW.numero FROM fn_serie_siguiente(NEW.id_serie);
    ELSE
        SELECT serie INTO NEW.serie FROM serie WHERE id_serie = NEW.id_serie;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_proforma_numerar
BEFORE INSERT ON proforma
FOR EACH ROW EXECUTE FUNCTION fn_proforma_numerar();

-- 7.2 Línea de venta en kardex. Venta y nota de débito = salida;
--     nota de crédito que devuelve stock = entrada. Servicios no pasan.
CREATE OR REPLACE FUNCTION fn_detalle_venta_kardex(p_id_detalle INT, p_revertir BOOLEAN DEFAULT FALSE)
RETURNS VOID AS $$
DECLARE
    d   detalle_venta%ROWTYPE;
    v   venta%ROWTYPE;
    v_tipo_mov  CHAR(1);
    v_desc      VARCHAR(300);
    v_prod      VARCHAR(200);
    v_tipo_prod SMALLINT;
BEGIN
    SELECT * INTO d FROM detalle_venta WHERE id_detalle_venta = p_id_detalle;
    SELECT * INTO v FROM venta WHERE id_venta = d.id_venta;
    SELECT descripcion, id_tipo_producto INTO v_prod, v_tipo_prod FROM producto WHERE id_producto = d.id_producto;
    IF v_tipo_prod <> 1 THEN RETURN; END IF;                       -- servicios
    IF v.id_tipo_comprobante = 4 AND NOT COALESCE(
           (SELECT devuelve_stock FROM motivo_nota_credito WHERE id_motivo_nota_credito = v.id_motivo_nota_credito), FALSE) THEN
        RETURN;                                                     -- NC sin devolución
    END IF;

    v_tipo_mov := CASE WHEN v.id_tipo_comprobante = 4 THEN 'E' ELSE 'S' END;
    IF p_revertir THEN
        v_tipo_mov := CASE v_tipo_mov WHEN 'E' THEN 'S' ELSE 'E' END;
        v_desc := 'REVERSIÓN DE ' || v.numero_comprobante || ' DEL PRODUCTO ' || v_prod;
    ELSIF v.id_tipo_comprobante = 4 THEN
        v_desc := 'DEVOLUCIÓN POR ' || v.numero_comprobante || ' DEL PRODUCTO ' || v_prod;
    ELSE
        v_desc := 'SALIDA POR VENTA ' || v.numero_comprobante || ' DEL PRODUCTO ' || v_prod;
    END IF;

    INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, fecha_hora, tipo_movimiento,
                        origen, id_origen, descripcion, cantidad, precio_compra)
    VALUES (d.id_producto, d.id_almacen, d.id_producto_lote,
            CASE WHEN p_revertir THEN now() ELSE v.fecha_hora END,
            v_tipo_mov, 'VENTA', v.id_venta, left(v_desc, 300), d.cantidad_base,
            COALESCE(d.costo_unitario, 0));
END;
$$ LANGUAGE plpgsql;

-- 7.3 Antes de insertar una línea: unidad base, costo y número de ítem
CREATE OR REPLACE FUNCTION fn_detalle_venta_preparar()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.numero_item IS NULL THEN
        SELECT COALESCE(MAX(numero_item), 0) + 1 INTO NEW.numero_item
        FROM detalle_venta WHERE id_venta = NEW.id_venta;
    END IF;
    NEW.cantidad_base  := NEW.cantidad * fn_factor_unidad(NEW.id_producto, NEW.id_unidad_medida);
    IF NEW.costo_unitario IS NULL THEN
        SELECT costo_promedio INTO NEW.costo_unitario FROM producto WHERE id_producto = NEW.id_producto;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_detalle_venta_preparar
BEFORE INSERT ON detalle_venta
FOR EACH ROW EXECUTE FUNCTION fn_detalle_venta_preparar();

-- 7.4 Totales de la venta. El precio incluye IGV: base = importe / (1 + %).
--     El descuento global se reparte en proporción a cada línea cobrada.
CREATE OR REPLACE FUNCTION fn_venta_recalcular(p_id_venta INT)
RETURNS VOID AS $$
DECLARE
    v_cobrable   NUMERIC(14,2);
    v_factor     NUMERIC(20,10);
    v_desc_glob  NUMERIC(14,2);
    v_desc_item  NUMERIC(14,2);
    v_base       NUMERIC(14,2);
    v_neto       NUMERIC(14,2);
    v_icbper     NUMERIC(14,2);
BEGIN
    SELECT descuento_global INTO v_desc_glob FROM venta WHERE id_venta = p_id_venta;

    SELECT COALESCE(SUM(d.importe) FILTER (WHERE NOT a.es_gratuito), 0),
           COALESCE(SUM(d.descuento), 0)
      INTO v_cobrable, v_desc_item
    FROM detalle_venta d JOIN afectacion_igv a ON a.id_afectacion_igv = d.id_afectacion_igv
    WHERE d.id_venta = p_id_venta;

    IF v_desc_glob > v_cobrable THEN
        RAISE EXCEPTION 'El descuento global (%) supera el importe de la venta (%)', v_desc_glob, v_cobrable;
    END IF;
    v_factor := CASE WHEN v_cobrable = 0 THEN 1 ELSE (v_cobrable - v_desc_glob) / v_cobrable END;

    SELECT COALESCE(SUM(round(d.importe * v_factor / (1 + ti.porcentaje / 100), 2)), 0),
           COALESCE(SUM(round(d.importe * v_factor, 2)), 0)
      INTO v_base, v_neto
    FROM detalle_venta d
    JOIN afectacion_igv a ON a.id_afectacion_igv = d.id_afectacion_igv
    JOIN tipo_impuesto ti ON ti.id_tipo_impuesto = a.id_tipo_impuesto
    WHERE d.id_venta = p_id_venta AND NOT a.es_gratuito;

    -- Redondeo: el neto se toma del total para que cuadre al céntimo
    v_neto := v_cobrable - v_desc_glob;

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
$$ LANGUAGE plpgsql;

-- 7.5 Después de insertar/borrar líneas: kardex (si ya está emitida) y totales.
--     Borrar una línea de una venta emitida devuelve el stock ("Editar").
CREATE OR REPLACE FUNCTION fn_detalle_venta_despues()
RETURNS TRIGGER AS $$
DECLARE
    v_estado VARCHAR(10);
BEGIN
    IF TG_OP = 'INSERT' THEN
        SELECT estado INTO v_estado FROM venta WHERE id_venta = NEW.id_venta;
        IF v_estado = 'ELIMINADA' THEN
            RAISE EXCEPTION 'La venta % está eliminada', NEW.id_venta;
        END IF;
        IF v_estado IN ('PENDIENTE','PAGADO') THEN
            PERFORM fn_detalle_venta_kardex(NEW.id_detalle_venta);
        END IF;
        PERFORM fn_venta_recalcular(NEW.id_venta);
        RETURN NEW;
    ELSE
        SELECT estado INTO v_estado FROM venta WHERE id_venta = OLD.id_venta;
        IF v_estado IS NULL THEN RETURN OLD; END IF;           -- borrado en cascada de la venta
        IF v_estado = 'ELIMINADA' THEN
            RAISE EXCEPTION 'La venta % está eliminada', OLD.id_venta;
        END IF;
        RETURN OLD;
    END IF;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_detalle_venta_despues
AFTER INSERT OR DELETE ON detalle_venta
FOR EACH ROW EXECUTE FUNCTION fn_detalle_venta_despues();

-- Borrar una línea emitida: primero se revierte su kardex (BEFORE, la fila aún existe)
CREATE OR REPLACE FUNCTION fn_detalle_venta_antes_borrar()
RETURNS TRIGGER AS $$
DECLARE
    v_estado VARCHAR(10);
BEGIN
    SELECT estado INTO v_estado FROM venta WHERE id_venta = OLD.id_venta;
    IF v_estado IN ('PENDIENTE','PAGADO') THEN
        PERFORM fn_detalle_venta_kardex(OLD.id_detalle_venta, TRUE);
    END IF;
    RETURN OLD;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_detalle_venta_antes_borrar
BEFORE DELETE ON detalle_venta
FOR EACH ROW EXECUTE FUNCTION fn_detalle_venta_antes_borrar();

CREATE OR REPLACE FUNCTION fn_detalle_venta_recalcular_borrado()
RETURNS TRIGGER AS $$
BEGIN
    IF EXISTS (SELECT 1 FROM venta WHERE id_venta = OLD.id_venta) THEN
        PERFORM fn_venta_recalcular(OLD.id_venta);
    END IF;
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_detalle_venta_recalcular_borrado
AFTER DELETE ON detalle_venta
FOR EACH ROW EXECUTE FUNCTION fn_detalle_venta_recalcular_borrado();

-- Las líneas no se modifican: se borran y se vuelven a insertar
CREATE OR REPLACE FUNCTION fn_detalle_venta_inmutable()
RETURNS TRIGGER AS $$
BEGIN
    RAISE EXCEPTION 'Las líneas de venta no se modifican: bórrela y agréguela de nuevo';
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_detalle_venta_inmutable
BEFORE UPDATE ON detalle_venta
FOR EACH ROW EXECUTE FUNCTION fn_detalle_venta_inmutable();

-- Una venta emitida no se borra: se elimina con fn_venta_eliminar
CREATE OR REPLACE FUNCTION fn_venta_no_borrar()
RETURNS TRIGGER AS $$
BEGIN
    IF OLD.estado <> 'GUARDADA' THEN
        RAISE EXCEPTION 'La venta % no se puede borrar: use fn_venta_eliminar', OLD.numero_comprobante;
    END IF;
    RETURN OLD;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_venta_no_borrar
BEFORE DELETE ON venta
FOR EACH ROW EXECUTE FUNCTION fn_venta_no_borrar();

-- Recalcular si cambia el descuento global o el ISC
CREATE OR REPLACE FUNCTION fn_venta_descuento_cambio()
RETURNS TRIGGER AS $$
BEGIN
    PERFORM fn_venta_recalcular(NEW.id_venta);
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_venta_descuento_cambio
AFTER UPDATE OF descuento_global, isc ON venta
FOR EACH ROW EXECUTE FUNCTION fn_venta_descuento_cambio();

-- 7.6 Monto pagado y estado: suma de cobros en bancos + notas de crédito aplicadas
CREATE OR REPLACE FUNCTION fn_venta_actualizar_pagado(p_id_venta INT)
RETURNS VOID AS $$
DECLARE
    v_pagado NUMERIC(14,2);
BEGIN
    IF p_id_venta IS NULL THEN RETURN; END IF;
    SELECT COALESCE((SELECT SUM(CASE WHEN m.es_ingreso THEN m.monto ELSE -m.monto END)
                     FROM movimiento_financiero m
                     WHERE m.id_venta = p_id_venta AND NOT m.eliminado), 0)
         + COALESCE((SELECT SUM(monto) FROM pago_nota_credito WHERE id_venta = p_id_venta), 0)
      INTO v_pagado;

    UPDATE venta
       SET monto_pagado = v_pagado,
           estado = CASE WHEN estado IN ('GUARDADA','ELIMINADA') THEN estado
                         WHEN id_tipo_comprobante = 4 THEN 'PAGADO'      -- la NC no se cobra
                         WHEN v_pagado >= total THEN 'PAGADO'
                         ELSE 'PENDIENTE' END
     WHERE id_venta = p_id_venta;

    IF v_pagado > (SELECT total FROM venta WHERE id_venta = p_id_venta)
       AND (SELECT estado FROM venta WHERE id_venta = p_id_venta) <> 'ELIMINADA' THEN
        RAISE EXCEPTION 'Los pagos (%) superan el total de la venta %', v_pagado, p_id_venta;
    END IF;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION fn_movimiento_venta_pagado()
RETURNS TRIGGER AS $$
BEGIN
    IF TG_OP IN ('UPDATE','DELETE') THEN
        PERFORM fn_venta_actualizar_pagado(OLD.id_venta);
    END IF;
    IF TG_OP IN ('INSERT','UPDATE') AND (TG_OP = 'INSERT' OR NEW.id_venta IS DISTINCT FROM OLD.id_venta
                                         OR NEW.eliminado IS DISTINCT FROM OLD.eliminado
                                         OR NEW.monto IS DISTINCT FROM OLD.monto) THEN
        PERFORM fn_venta_actualizar_pagado(NEW.id_venta);
    END IF;
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_movimiento_venta_pagado
AFTER INSERT OR UPDATE OR DELETE ON movimiento_financiero
FOR EACH ROW EXECUTE FUNCTION fn_movimiento_venta_pagado();

CREATE OR REPLACE FUNCTION fn_pago_nota_credito_pagado()
RETURNS TRIGGER AS $$
DECLARE
    v_nc venta%ROWTYPE;
    v_usado NUMERIC(14,2);
BEGIN
    IF TG_OP = 'DELETE' THEN
        PERFORM fn_venta_actualizar_pagado(OLD.id_venta);
        RETURN NULL;
    END IF;
    SELECT * INTO v_nc FROM venta WHERE id_venta = NEW.id_nota_credito;
    IF v_nc.id_tipo_comprobante <> 4 OR v_nc.estado = 'ELIMINADA' THEN
        RAISE EXCEPTION 'El documento % no es una nota de crédito vigente', NEW.id_nota_credito;
    END IF;
    SELECT SUM(monto) INTO v_usado FROM pago_nota_credito WHERE id_nota_credito = NEW.id_nota_credito;
    IF v_usado > v_nc.total THEN
        RAISE EXCEPTION 'La nota de crédito % no tiene saldo suficiente', v_nc.numero_comprobante;
    END IF;
    PERFORM fn_venta_actualizar_pagado(NEW.id_venta);
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_pago_nota_credito_pagado
AFTER INSERT OR DELETE ON pago_nota_credito
FOR EACH ROW EXECUTE FUNCTION fn_pago_nota_credito_pagado();

-- 7.7 "Guardar y emitir venta": saca el stock, crea el comprobante
--     interno y deja la venta PENDIENTE o PAGADO según sus pagos.
CREATE OR REPLACE FUNCTION fn_venta_emitir(p_id_venta INT, p_id_usuario INT DEFAULT NULL)
RETURNS VOID AS $$
DECLARE
    v  venta%ROWTYPE;
    d  RECORD;
BEGIN
    SELECT * INTO v FROM venta WHERE id_venta = p_id_venta FOR UPDATE;
    IF v.estado <> 'GUARDADA' THEN
        RAISE EXCEPTION 'La venta % ya fue emitida o está eliminada (estado %)', v.numero_comprobante, v.estado;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM detalle_venta WHERE id_venta = p_id_venta) THEN
        RAISE EXCEPTION 'La venta % no tiene productos', v.numero_comprobante;
    END IF;

    UPDATE venta SET estado = 'PENDIENTE', fecha_hora = now() WHERE id_venta = p_id_venta;
    FOR d IN SELECT id_detalle_venta FROM detalle_venta WHERE id_venta = p_id_venta ORDER BY numero_item LOOP
        PERFORM fn_detalle_venta_kardex(d.id_detalle_venta);
    END LOOP;

    INSERT INTO comprobante_venta (id_venta, id_tipo_comprobante, id_serie, numero_comprobante, fecha_emision,
                                   id_cliente, documento_cliente, nombre_cliente, direccion_cliente,
                                   es_credito, total, estado_sunat, id_usuario)
    SELECT v.id_venta, v.id_tipo_comprobante, v.id_serie, v.numero_comprobante, v.fecha_emision,
           v.id_cliente, v.documento_cliente, v.nombre_cliente, v.direccion_cliente,
           v.es_credito, total,
           CASE WHEN t.es_electronico THEN 'PENDIENTE' ELSE 'NO_APLICA' END, p_id_usuario
    FROM venta x JOIN tipo_comprobante t ON t.id_tipo_comprobante = x.id_tipo_comprobante
    WHERE x.id_venta = p_id_venta;

    PERFORM fn_venta_actualizar_pagado(p_id_venta);

    -- Si vino de una proforma, la marca como concretada
    UPDATE proforma SET estado = 'CONCRETADO' WHERE id_venta = p_id_venta;
END;
$$ LANGUAGE plpgsql;

-- 7.8 "Agregar pago": crea el ingreso en bancos (Recibo de ingreso, concepto 1 Ventas)
CREATE OR REPLACE FUNCTION fn_venta_registrar_pago(
    p_id_venta        INT,
    p_monto           NUMERIC,
    p_id_metodo_pago  INT,
    p_id_cuenta       INT,
    p_fecha           TIMESTAMPTZ DEFAULT now(),
    p_glosa           TEXT DEFAULT NULL,
    p_descripcion     TEXT DEFAULT NULL,
    p_archivo         VARCHAR DEFAULT NULL,
    p_id_usuario      INT DEFAULT NULL)
RETURNS INT AS $$
DECLARE
    v   venta%ROWTYPE;
    v_id INT;
BEGIN
    SELECT * INTO v FROM venta WHERE id_venta = p_id_venta;
    IF v.estado NOT IN ('PENDIENTE','PAGADO') THEN
        RAISE EXCEPTION 'Solo se cobran ventas emitidas (venta % en estado %)', v.numero_comprobante, v.estado;
    END IF;
    INSERT INTO movimiento_financiero (es_ingreso, id_cuenta, id_concepto, id_metodo_pago, id_moneda, tipo_cambio,
                                       monto, fecha, id_cliente, glosa, descripcion, tipo_recibo, numero_recibo,
                                       id_venta, id_caja, id_usuario, archivo_adjunto)
    VALUES (TRUE, p_id_cuenta, 1, p_id_metodo_pago, v.id_moneda, v.tipo_cambio,
            p_monto, p_fecha::timestamp, v.id_cliente,
            COALESCE(p_glosa, 'Pago por la venta ' || v.numero_comprobante),
            COALESCE(p_descripcion, 'PAGO POR LA VENTA ' || v.numero_comprobante),
            'RECIBO DE INGRESO', '001-' || lpad(nextval('seq_numero_recibo_ingreso')::text, 8, '0'),
            p_id_venta, NULL, p_id_usuario, p_archivo)   -- la caja la pone Caja: la abierta del usuario que cobra
    RETURNING id_movimiento_financiero INTO v_id;
    RETURN v_id;
END;
$$ LANGUAGE plpgsql;

-- 7.9 "Eliminar venta": devuelve el stock, anula los cobros y libera la proforma
CREATE OR REPLACE FUNCTION fn_venta_eliminar(p_id_venta INT)
RETURNS VOID AS $$
DECLARE
    v  venta%ROWTYPE;
    d  RECORD;
BEGIN
    SELECT * INTO v FROM venta WHERE id_venta = p_id_venta FOR UPDATE;
    IF v.estado = 'ELIMINADA' THEN
        RAISE EXCEPTION 'La venta % ya está eliminada', v.numero_comprobante;
    END IF;
    IF v.estado IN ('PENDIENTE','PAGADO') THEN
        FOR d IN SELECT id_detalle_venta FROM detalle_venta WHERE id_venta = p_id_venta ORDER BY numero_item LOOP
            PERFORM fn_detalle_venta_kardex(d.id_detalle_venta, TRUE);
        END LOOP;
    END IF;
    UPDATE venta SET estado = 'ELIMINADA', fecha_eliminacion = now() WHERE id_venta = p_id_venta;
    UPDATE movimiento_financiero SET eliminado = TRUE, fecha_eliminacion = now()
    WHERE id_venta = p_id_venta AND NOT eliminado;
    DELETE FROM pago_nota_credito WHERE id_venta = p_id_venta;
    UPDATE comprobante_venta SET estado_sunat = CASE WHEN estado_sunat = 'NO_APLICA' THEN 'NO_APLICA' ELSE 'ANULADO' END
    WHERE id_venta = p_id_venta;
    UPDATE proforma SET estado = 'PENDIENTE', id_venta = NULL WHERE id_venta = p_id_venta;
END;
$$ LANGUAGE plpgsql;

-- 7.10 "Ir a venta" de una proforma: crea la venta GUARDADA con sus líneas
CREATE OR REPLACE FUNCTION fn_proforma_a_venta(p_id_proforma INT, p_id_serie INT DEFAULT 1, p_id_almacen INT DEFAULT NULL,
                                               p_id_usuario INT DEFAULT NULL)
RETURNS INT AS $$
DECLARE
    p   proforma%ROWTYPE;
    v_id INT;
BEGIN
    SELECT * INTO p FROM proforma WHERE id_proforma = p_id_proforma FOR UPDATE;
    IF p.estado <> 'PENDIENTE' THEN
        RAISE EXCEPTION 'La proforma % no está pendiente', p.numero_proforma;
    END IF;
    INSERT INTO venta (id_serie, id_tipo_comprobante, id_moneda, id_almacen, id_cliente, origen_venta, id_usuario, observacion)
    SELECT p_id_serie, s.id_tipo_comprobante, p.id_moneda,
           COALESCE(p_id_almacen, (SELECT id_almacen FROM detalle_proforma WHERE id_proforma = p.id_proforma ORDER BY numero_item LIMIT 1)),
           p.id_cliente, 'PROFORMA', p_id_usuario, p.observacion
    FROM serie s WHERE s.id_serie = p_id_serie
    RETURNING id_venta INTO v_id;

    INSERT INTO detalle_venta (id_venta, numero_item, id_producto, id_almacen, id_afectacion_igv, id_unidad_medida,
                               cantidad, precio_unitario, tipo_descuento, valor_descuento)
    SELECT v_id, numero_item, id_producto, id_almacen, id_afectacion_igv, id_unidad_medida,
           cantidad, precio_unitario, 'M', descuento
    FROM detalle_proforma WHERE id_proforma = p.id_proforma ORDER BY numero_item;

    UPDATE proforma SET id_venta = v_id WHERE id_proforma = p.id_proforma;  -- pasa a CONCRETADO al emitir
    RETURN v_id;
END;
$$ LANGUAGE plpgsql;

-- Totales de la proforma
CREATE OR REPLACE FUNCTION fn_proforma_recalcular()
RETURNS TRIGGER AS $$
DECLARE
    v_id INT := COALESCE(NEW.id_proforma, OLD.id_proforma);
BEGIN
    UPDATE proforma p SET
        total    = x.total,
        subtotal = x.base,
        igv      = x.total - x.base
    FROM (SELECT COALESCE(SUM(d.importe) FILTER (WHERE NOT a.es_gratuito), 0) AS total,
                 COALESCE(SUM(round(d.importe / (1 + ti.porcentaje / 100), 2)) FILTER (WHERE NOT a.es_gratuito), 0) AS base
          FROM detalle_proforma d
          JOIN afectacion_igv a ON a.id_afectacion_igv = d.id_afectacion_igv
          JOIN tipo_impuesto ti ON ti.id_tipo_impuesto = a.id_tipo_impuesto
          WHERE d.id_proforma = v_id) x
    WHERE p.id_proforma = v_id;
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_proforma_recalcular
AFTER INSERT OR UPDATE OR DELETE ON detalle_proforma
FOR EACH ROW EXECUTE FUNCTION fn_proforma_recalcular();

-- ---------------------------------------------------------------------
-- 8. VISTAS
-- ---------------------------------------------------------------------

-- Lista de ventas (con indicador de despacho para el filtro)
CREATE OR REPLACE VIEW v_venta AS
SELECT v.id_venta,
       v.numero_comprobante,
       tc.nombre                        AS tipo_comprobante,
       v.fecha_hora,
       v.fecha_emision,
       v.id_cliente,
       COALESCE(v.nombre_cliente, c.nombre_completo) AS cliente,
       v.fecha_vencimiento              AS vencimiento,
       v.total,
       CASE WHEN v.estado IN ('ELIMINADA','GUARDADA') OR v.id_tipo_comprobante = 4 THEN 0
            ELSE v.saldo_pendiente END  AS pendiente,
       v.estado,
       e.nombre_completo                AS vendedor,
       a.nombre                         AS almacen,
       EXISTS (SELECT 1 FROM orden_despacho o WHERE o.id_venta = v.id_venta AND o.estado <> 'ANULADO') AS con_orden_despacho
FROM venta v
JOIN tipo_comprobante tc ON tc.id_tipo_comprobante = v.id_tipo_comprobante
JOIN cliente c           ON c.id_cliente = v.id_cliente
JOIN almacen a           ON a.id_almacen = v.id_almacen
LEFT JOIN empleado e     ON e.id_empleado = v.id_empleado;

-- Pestaña "Pagos asociados"
CREATE OR REPLACE VIEW v_venta_pago AS
SELECT m.id_venta,
       m.id_movimiento_financiero,
       m.numero_recibo   AS numero_ingreso,
       m.fecha,
       m.glosa,
       mp.nombre         AS metodo,
       cf.nombre         AS banco,
       m.archivo_adjunto AS archivo,
       m.monto           AS importe
FROM movimiento_financiero m
JOIN metodo_pago mp       ON mp.id_metodo_pago = m.id_metodo_pago
JOIN cuenta_financiera cf ON cf.id_cuenta = m.id_cuenta
WHERE m.id_venta IS NOT NULL AND NOT m.eliminado
UNION ALL
SELECT p.id_venta, NULL, nc.numero_comprobante, p.fecha, 'Pago con nota de crédito', 'NOTA DE CRÉDITO', NULL, NULL, p.monto
FROM pago_nota_credito p JOIN venta nc ON nc.id_venta = p.id_nota_credito;

-- Análisis: una fila por venta emitida, para agrupar por día, empleado,
-- cliente o usuario. Las notas de crédito restan como "reembolso".
CREATE OR REPLACE VIEW v_analisis_venta AS
SELECT v.id_venta,
       v.fecha_emision,
       v.id_moneda,
       v.id_empleado,
       v.id_cliente,
       v.id_usuario,
       CASE WHEN v.id_tipo_comprobante = 4 THEN 0 ELSE v.total END            AS total_venta,
       CASE WHEN v.id_tipo_comprobante = 4 THEN 0 ELSE v.igv END              AS total_igv,
       CASE WHEN v.id_tipo_comprobante = 4 THEN 0 ELSE v.isc END              AS total_isc,
       CASE WHEN v.id_tipo_comprobante = 4 THEN 0 ELSE v.descuento_total END  AS total_descuento,
       CASE WHEN v.id_tipo_comprobante = 4 THEN v.total ELSE 0 END            AS total_reembolso
FROM venta v
WHERE v.estado IN ('PENDIENTE','PAGADO');

CREATE OR REPLACE VIEW v_venta_diaria AS
SELECT fecha_emision, id_moneda,
       SUM(total_venta) AS total_ventas, SUM(total_igv) AS total_igv, SUM(total_isc) AS total_isc,
       SUM(total_descuento) AS total_descuento, SUM(total_reembolso) AS total_reembolso,
       COUNT(*) AS cantidad_ventas
FROM v_analisis_venta GROUP BY fecha_emision, id_moneda;

CREATE OR REPLACE VIEW v_venta_por_empleado AS
SELECT a.fecha_emision, a.id_empleado, COALESCE(e.nombre_completo, 'SIN VENDEDOR') AS empleado,
       SUM(a.total_venta) AS total_ventas, COUNT(*) AS cantidad_ventas
FROM v_analisis_venta a LEFT JOIN empleado e ON e.id_empleado = a.id_empleado
GROUP BY a.fecha_emision, a.id_empleado, e.nombre_completo;

CREATE OR REPLACE VIEW v_venta_por_cliente AS
SELECT a.fecha_emision, a.id_cliente, c.nombre_completo AS cliente,
       SUM(a.total_venta) AS total_ventas, COUNT(*) AS cantidad_ventas
FROM v_analisis_venta a JOIN cliente c ON c.id_cliente = a.id_cliente
GROUP BY a.fecha_emision, a.id_cliente, c.nombre_completo;

CREATE OR REPLACE VIEW v_venta_por_usuario AS
SELECT fecha_emision, id_usuario, SUM(total_venta) AS total_ventas, COUNT(*) AS cantidad_ventas
FROM v_analisis_venta GROUP BY fecha_emision, id_usuario;

CREATE OR REPLACE VIEW v_venta_por_producto AS
SELECT v.fecha_emision, d.id_producto, p.descripcion AS producto, p.id_categoria,
       SUM(d.cantidad_base)                                   AS cantidad,
       SUM(d.importe)                                         AS total_ventas,
       SUM(round(d.cantidad_base * COALESCE(d.costo_unitario, 0), 2)) AS costo,
       SUM(d.importe) - SUM(round(d.cantidad_base * COALESCE(d.costo_unitario, 0), 2)) AS utilidad
FROM detalle_venta d
JOIN venta v    ON v.id_venta = d.id_venta AND v.estado IN ('PENDIENTE','PAGADO') AND v.id_tipo_comprobante <> 4
JOIN producto p ON p.id_producto = d.id_producto
GROUP BY v.fecha_emision, d.id_producto, p.descripcion, p.id_categoria;

CREATE OR REPLACE VIEW v_venta_por_categoria AS
SELECT vp.fecha_emision, vp.id_categoria, COALESCE(c.descripcion, 'SIN CATEGORÍA') AS categoria,
       SUM(vp.cantidad) AS cantidad, SUM(vp.total_ventas) AS total_ventas, SUM(vp.utilidad) AS utilidad
FROM v_venta_por_producto vp LEFT JOIN categoria c ON c.id_categoria = vp.id_categoria
GROUP BY vp.fecha_emision, vp.id_categoria, c.descripcion;

-- Gestor de precios. Margen sobre precio: costo / (1 - m%).
-- Markup sobre el coste: costo * (1 + m%).
CREATE OR REPLACE VIEW v_gestor_precio AS
SELECT p.id_producto,
       p.descripcion                                   AS producto,
       COALESCE(s.stock_total, 0)                      AS stock_actual,
       p.precio_compra,
       p.porcentaje_ganancia                           AS margen_deseado,
       p.costo_promedio,
       p.precio_venta                                  AS precio_venta_actual,
       CASE WHEN p.precio_venta > 0
            THEN round((p.precio_venta - p.costo_promedio) / p.precio_venta * 100, 2) END AS margen_actual,
       CASE WHEN p.porcentaje_ganancia < 100
            THEN round(p.costo_promedio / (1 - p.porcentaje_ganancia / 100), 2) END       AS precio_sugerido_margen,
       round(p.costo_promedio * (1 + p.porcentaje_ganancia / 100), 2)                     AS precio_sugerido_markup
FROM producto p
LEFT JOIN v_producto_stock s ON s.id_producto = p.id_producto
WHERE p.fecha_eliminacion IS NULL;

COMMIT;

-- ---------------------------------------------------------------------
-- NOTAS DE MIGRACIÓN
--  * Requiere antes: contactos, bancos, inventario, almacén (y producción
--    si se usa). Corre en una transacción.
--  * Cliente 1 = "CLIENTE" genérico (ventas de mostrador).
--  * Estados del sistema anterior: Pagado -> PAGADO, Pendiente ->
--    PENDIENTE, Guardada -> GUARDADA, Eliminada -> ELIMINADA (llenar
--    fecha_eliminacion).
--  * Al migrar ventas históricas: insertar la venta con estado
--    'GUARDADA', sus líneas y luego decidir el stock:
--      - si el stock ya se cargó con el inventario actual, NO llamar a
--        fn_venta_emitir; cambiar estado a mano con
--        ALTER TABLE detalle_venta DISABLE TRIGGER USER mientras se carga;
--      - si se reconstruye el kardex desde cero, llamar fn_venta_emitir.
--    Después enlazar los cobros: UPDATE movimiento_financiero SET id_venta
--    = ... usando sales_receipt (TK01-00032085 = venta.numero_comprobante).
--  * Correlativos: serie TK01 = 32085 y proforma 001 = 13 (último visto el
--    12-12-2026). Recibos de ingreso desde 001-00035539. Revisar justo
--    antes del corte.
--  * "Agregar pago" = fn_venta_registrar_pago; "Vincular pagos" = poner
--    id_venta a un ingreso existente; "Pagar con Nota de Crédito" =
--    pago_nota_credito. El trigger mantiene monto_pagado y el estado.
--  * "Editar" una venta emitida: borrar la línea (devuelve el stock) e
--    insertar la nueva (vuelve a sacarlo). Las líneas no se actualizan.
--  * "Facturar" agrega una fila en comprobante_venta (Boleta o Factura).
--    En NUTRINOR no hay series electrónicas configuradas: el selector
--    sale vacío, por eso solo se siembra TK01.
--  * Gestor de precios: porcentaje_ganancia de producto = "Margen deseado".
--  * ICBPER: marcar producto.afecto_icbper en las bolsas plásticas.
-- ---------------------------------------------------------------------


-- #####################################################################
-- ##  MÓDULO CAJA
-- #####################################################################
-- =====================================================================
--  NUTRINOR S.A.C. - Módulo de CAJA (Tesorería)
--  Motor: PostgreSQL 15+
--  Reglas: tablas y columnas en español, snake_case, PK = id_<entidad>
--  Orden: contactos -> bancos -> inventario -> almacén -> producción
--         -> ventas -> este
--    * Una caja es el turno de un usuario: se abre con un monto inicial,
--      registra cobros (ventas), ingresos y gastos, y se cierra contando
--      el efectivo.
--    * Todo el dinero se guarda en movimiento_financiero de bancos con
--      id_caja; este script cierra esa FK y la de venta.id_caja.
-- ---------------------------------------------------------------------
--  Resumen de pantallas del sistema anterior (revisadas solo mirando):
--
--  CAJA CHICA  El efectivo de la caja no está en ninguna cuenta de banco
--     ("Cuenta banco: -" en los gastos; "Al escoger CAJA CHICA, la fecha a
--     utilizar será la fecha de hoy sin excepción"). La caja se abre con
--     un Recibo de ingreso "Caja chica inicial" y al cerrar el efectivo
--     se deposita en CAJA GENERAL (reporte de la caja 918).
--  APERTURA DE CAJA  "Caja del día 08 Dic. 2026 3:06 pm". Botones Editar
--     Caja inicial (Monto original, Nuevo monto; solo si el usuario no
--     hizo movimientos), Cerrar caja, Reporte de caja, Transferir dinero
--     (de caja chica; "No tiene Efectivo para transferir" si no hay).
--     Resumen: Estado de caja, Caja anterior, Caja inicial, Dinero en
--     caja. Ventas por tipo de documento (Ticket Interno, 8, S/ 4,593.50).
--     El total de Efectivo "Incluye el dinero de la caja inicial".
--  REPORTE DE CAJA  Caja a mostrar (usuario: Alejandro ventas, Cristhian
--     Jaico, Cristhian Jaico Cruz, Maricarmen Jaico Cruz), Formato A4 /
--     Ticket Detalle / Ticket Resumen, Solo hoy, Buscar cierre de caja por
--     fecha (lista Caja, Apertura, Cierre, Ver reporte), Más opciones:
--     Reporte productos vendidos hoy / ayer. El reporte trae: detalle
--     (Comprobante, Cliente/Beneficiario, Concepto, Efectivo, Visa,
--     Cheque, Depósito C., Ingreso, Egresos), Otros movimientos (por
--     banco), Nombre de cuenta (Ingreso, Egreso, Total; Total en bancos;
--     Efectivo), Monto de cierre / Monto en efectivo / Diferencia de
--     cierre, y Caja inicial, Contado, Cobranza, Directo, Gastos,
--     Reembolsos, Total.
--     Gastos de dinero. Resumen por formas de pago: Transacciones,
--     Ingreso, Egreso, Total; Total neto; Total en caja (solo efectivo).
--     Al entrar a Ventas con una caja de otro día abierta: "Debe cerrar
--     la caja! ... cierrela y abra una nueva".
--  COBROS  Ventas con saldo: Nro. de comprobante, Fecha, Cliente, Total,
--     Amortizado, Restante, Facturado, Glosa. Filtros Ventas sin
--     facturar, Ventas pagadas, Todas las ventas, Moneda. Acciones con
--     filas marcadas: Amortizar (Tipo de documento Recibo de ingreso,
--     Serie 1, Nombre, Dni/Ruc, Dirección, Tipo de pago, Cuenta de banco,
--     Monto a pagar, Observación, Tasa cambio; Total de venta, Total a
--     pagar, Vuelto) y Facturar. Exportar: Cobros en PDF / Excel. Pie:
--     "Registros: 27 Deuda total: S/20,503.00".
--  INGRESOS  Nro. de ingreso (001-00035538), Fecha, Comprobantes,
--     Cliente, Descripción, Método pago, Monto. Todos / Eliminados.
--     Nuevo ingreso: Cliente, Concepto, Forma de pago*, Cuenta banco,
--     Fecha, Descripción, Glosa, Adjuntar archivo, ¿Vinculado a alguna
--     venta?, Moneda*, Monto*, Tasa*. Detalle: Nro. de ingreso,
--     Beneficiario, Fecha, Concepto, Método, Cuenta banco, Glosa, Archivo,
--     Usuario, Fecha creación; pestañas Descripción y Ventas (Cliente,
--     Documento, Fecha, Monto, Pagado, Restante). Botones Cancelar,
--     Imprimir, Editar.
--  GASTOS  Nro. de gasto (001-00001203), Fecha, Cliente / Proveedor,
--     Descripción, Método pago, Monto. Todos / Eliminados. Nuevo gasto
--     (Beneficiario, Concepto, Forma de pago*, Cuenta de banco* o CAJA
--     CHICA, Fecha, Descripción, Glosa, Adjuntar, ¿Vinculado a compras?,
--     Moneda, Monto, Tasa). Detalle con pestañas Descripción y Compras;
--     botones Cancelar, Imprimir, Vincular a compra, Editar.
-- =====================================================================

BEGIN;

-- ---------------------------------------------------------------------
-- 1. USUARIOS Y CAJA (turno)
-- ---------------------------------------------------------------------

-- Usuarios del sistema (la caja es por usuario). Los demás módulos
-- guardan id_usuario como entero; se pueden enlazar a esta tabla luego.
CREATE TABLE usuario (
    id_usuario      SERIAL        PRIMARY KEY,
    nombre          VARCHAR(120)  NOT NULL,
    nombre_usuario  VARCHAR(40)   NOT NULL UNIQUE,      -- login en Negosy
    id_empleado     INT           REFERENCES empleado(id_empleado),
    activo          BOOLEAN       NOT NULL DEFAULT TRUE
);

INSERT INTO usuario (id_usuario, nombre, nombre_usuario) VALUES
    (1, 'Alejandro ventas',      'Nutrinor2'),
    (2, 'Cristhian Jaico',       'nutrinor'),
    (3, 'Cristhian Jaico Cruz',  'nutrinorproduccion'),
    (4, 'Maricarmen Jaico Cruz', 'nutrinorvent');
SELECT setval(pg_get_serial_sequence('usuario','id_usuario'), 4);

-- Conceptos de sistema de la caja chica
INSERT INTO concepto (id_concepto, nombre, id_tipo_concepto, pide, es_sistema) VALUES
    (900, 'Caja chica inicial',          1, 'GLOSA', TRUE),
    (901, 'Cierre de caja',              2, 'GLOSA', TRUE),
    (902, 'Depósito de cierre de caja',  1, 'GLOSA', TRUE);

-- El efectivo de la caja chica no tiene cuenta: se permite id_cuenta NULL
-- solo para efectivo registrado en una caja.
ALTER TABLE movimiento_financiero ALTER COLUMN id_cuenta DROP NOT NULL;

CREATE TABLE caja (
    id_caja                 SERIAL         PRIMARY KEY,
    id_usuario              INT            NOT NULL REFERENCES usuario(id_usuario), -- dueño del turno ("Caja a mostrar")
    id_empleado             INT            REFERENCES empleado(id_empleado),
    id_cuenta               INT            NOT NULL DEFAULT 1 REFERENCES cuenta_financiera(id_cuenta), -- donde se deposita el efectivo al cerrar (CAJA GENERAL)
    id_caja_anterior        INT            REFERENCES caja(id_caja),
    fecha_apertura          TIMESTAMP      NOT NULL DEFAULT now(),
    fecha_cierre            TIMESTAMP,
    monto_anterior          NUMERIC(14,2)  NOT NULL DEFAULT 0,      -- "Caja anterior" (lo contado al cerrar la anterior)
    monto_inicial           NUMERIC(14,2)  NOT NULL DEFAULT 0 CHECK (monto_inicial >= 0),  -- "Caja inicial"
    monto_sistema           NUMERIC(14,2),                          -- efectivo esperado al cerrar
    monto_contado           NUMERIC(14,2)  CHECK (monto_contado IS NULL OR monto_contado >= 0), -- efectivo contado al cerrar
    diferencia              NUMERIC(14,2)  GENERATED ALWAYS AS (monto_contado - monto_sistema) STORED, -- + sobrante / - faltante
    id_movimiento_apertura  INT            REFERENCES movimiento_financiero(id_movimiento_financiero), -- RI "Caja chica inicial"
    id_movimiento_ajuste    INT            REFERENCES movimiento_financiero(id_movimiento_financiero),
    estado                  VARCHAR(10)    NOT NULL DEFAULT 'ABIERTA' CHECK (estado IN ('ABIERTA','CERRADA')),
    observacion             TEXT,
    CONSTRAINT ck_caja_cierre CHECK ((estado = 'CERRADA') = (fecha_cierre IS NOT NULL)),
    CONSTRAINT ck_caja_fechas CHECK (fecha_cierre IS NULL OR fecha_cierre >= fecha_apertura),
    CONSTRAINT ck_caja_contado CHECK (estado = 'ABIERTA' OR monto_contado IS NOT NULL)
);

-- Un usuario tiene a lo más una caja abierta
CREATE UNIQUE INDEX uq_caja_abierta_usuario ON caja (id_usuario) WHERE estado = 'ABIERTA';
CREATE INDEX ix_caja_fecha ON caja (fecha_apertura DESC);

-- "Editar Caja inicial": historial de cambios del monto de apertura
CREATE TABLE caja_cambio_monto (
    id_caja_cambio_monto  SERIAL         PRIMARY KEY,
    id_caja               INT            NOT NULL REFERENCES caja(id_caja) ON DELETE CASCADE,
    monto_original        NUMERIC(14,2)  NOT NULL,
    nuevo_monto           NUMERIC(14,2)  NOT NULL CHECK (nuevo_monto >= 0),
    id_usuario            INT,
    fecha                 TIMESTAMP      NOT NULL DEFAULT now()
);

-- ---------------------------------------------------------------------
-- 2. VÍNCULOS CON BANCOS Y VENTAS
-- ---------------------------------------------------------------------

-- Cierra las FK que bancos y ventas dejaron como enteros sueltos
ALTER TABLE movimiento_financiero
    ADD CONSTRAINT fk_movimiento_financiero_caja FOREIGN KEY (id_caja) REFERENCES caja(id_caja);
ALTER TABLE venta
    ADD CONSTRAINT fk_venta_caja FOREIGN KEY (id_caja) REFERENCES caja(id_caja);
CREATE INDEX ix_mov_caja   ON movimiento_financiero (id_caja) WHERE id_caja IS NOT NULL;
ALTER TABLE movimiento_financiero
    ADD CONSTRAINT ck_mov_caja_chica CHECK (id_cuenta IS NOT NULL OR (id_caja IS NOT NULL AND id_metodo_pago = 1));
CREATE INDEX ix_venta_caja ON venta (id_caja) WHERE id_caja IS NOT NULL;

-- "Transferir dinero" sale de la caja chica (sin cuenta de origen)
ALTER TABLE transferencia ADD COLUMN IF NOT EXISTS id_caja INT REFERENCES caja(id_caja);
ALTER TABLE transferencia ALTER COLUMN id_cuenta_origen DROP NOT NULL;
ALTER TABLE transferencia
    ADD CONSTRAINT ck_transferencia_caja CHECK (id_cuenta_origen IS NOT NULL OR id_caja IS NOT NULL);

-- Numeración de recibos (ventas ya creó la de ingreso desde 35539)
CREATE SEQUENCE IF NOT EXISTS seq_numero_recibo_ingreso START 35539;
CREATE SEQUENCE IF NOT EXISTS seq_numero_recibo_egreso  START 1204;   -- 001-00001203 fue el último visto

-- ---------------------------------------------------------------------
-- 3. FUNCIONES Y TRIGGERS
-- ---------------------------------------------------------------------

-- 3.1 Efectivo en la caja chica: ingresos - egresos en efectivo de la
--     caja sin cuenta (incluye el RI "Caja chica inicial"; el cierre no
--     cuenta, se calcula antes de registrarlo).
CREATE OR REPLACE FUNCTION fn_caja_efectivo(p_id_caja INT)
RETURNS NUMERIC AS $$
    SELECT COALESCE(SUM(CASE WHEN m.es_ingreso THEN m.monto ELSE -m.monto END), 0)
    FROM movimiento_financiero m
    WHERE m.id_caja = p_id_caja AND m.id_cuenta IS NULL AND NOT m.eliminado
      AND m.id_concepto <> 901;
$$ LANGUAGE sql STABLE;

-- 3.2 Movimiento de dinero: toma la caja abierta del usuario si no se
--     indica, exige que esté abierta y numera el recibo.
CREATE OR REPLACE FUNCTION fn_movimiento_caja()
RETURNS TRIGGER AS $$
DECLARE
    v_estado VARCHAR(10);
BEGIN
    -- La pata de entrada de una transferencia no es de la caja
    IF NEW.id_caja IS NULL AND NEW.id_usuario IS NOT NULL AND NEW.id_transferencia IS NULL THEN
        SELECT id_caja INTO NEW.id_caja FROM caja WHERE id_usuario = NEW.id_usuario AND estado = 'ABIERTA';
    END IF;
    IF NEW.id_caja IS NOT NULL AND TG_OP = 'INSERT' THEN
        SELECT estado INTO v_estado FROM caja WHERE id_caja = NEW.id_caja;
        IF v_estado <> 'ABIERTA' THEN
            RAISE EXCEPTION 'La caja % está cerrada: abra una nueva', NEW.id_caja;
        END IF;
    END IF;
    -- "Al escoger CAJA CHICA, la fecha a utilizar será la fecha de hoy"
    IF NEW.id_cuenta IS NULL AND NEW.fecha::date <> CURRENT_DATE THEN
        NEW.fecha := now();
    END IF;
    IF NEW.numero_recibo IS NULL AND NEW.id_concepto NOT IN (998, 999, 901, 902) AND NEW.id_transferencia IS NULL THEN
        IF NEW.es_ingreso THEN
            NEW.tipo_recibo   := 'RECIBO DE INGRESO';
            NEW.numero_recibo := '001-' || lpad(nextval('seq_numero_recibo_ingreso')::text, 8, '0');
        ELSE
            NEW.tipo_recibo   := 'RECIBO DE EGRESO';
            NEW.numero_recibo := '001-' || lpad(nextval('seq_numero_recibo_egreso')::text, 8, '0');
        END IF;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_movimiento_caja
BEFORE INSERT ON movimiento_financiero
FOR EACH ROW EXECUTE FUNCTION fn_movimiento_caja();

-- Un movimiento de una caja cerrada no cambia de monto, método ni caja,
-- ni se borra. Sí puede marcarse eliminado (anular una venta vieja).
CREATE OR REPLACE FUNCTION fn_movimiento_caja_cerrada()
RETURNS TRIGGER AS $$
BEGIN
    IF OLD.id_caja IS NOT NULL
       AND (SELECT estado FROM caja WHERE id_caja = OLD.id_caja) = 'CERRADA'
       AND (TG_OP = 'DELETE'
            OR NEW.monto IS DISTINCT FROM OLD.monto
            OR NEW.id_metodo_pago IS DISTINCT FROM OLD.id_metodo_pago
            OR NEW.id_caja IS DISTINCT FROM OLD.id_caja) THEN
        RAISE EXCEPTION 'El movimiento % es de la caja cerrada %', OLD.numero_recibo, OLD.id_caja;
    END IF;
    RETURN COALESCE(NEW, OLD);
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_movimiento_caja_cerrada
BEFORE UPDATE OR DELETE ON movimiento_financiero
FOR EACH ROW EXECUTE FUNCTION fn_movimiento_caja_cerrada();

-- La venta también toma la caja abierta de su usuario
CREATE OR REPLACE FUNCTION fn_venta_caja()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.id_caja IS NULL AND NEW.id_usuario IS NOT NULL THEN
        SELECT id_caja INTO NEW.id_caja FROM caja WHERE id_usuario = NEW.id_usuario AND estado = 'ABIERTA';
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_venta_caja
BEFORE INSERT ON venta
FOR EACH ROW EXECUTE FUNCTION fn_venta_caja();

-- 3.3 Abrir caja. Sin monto, arranca con lo contado al cerrar la anterior.
CREATE OR REPLACE FUNCTION fn_caja_abrir(p_id_usuario INT, p_monto_inicial NUMERIC DEFAULT NULL,
                                         p_id_cuenta INT DEFAULT 1, p_id_empleado INT DEFAULT NULL)
RETURNS INT AS $$
DECLARE
    v_ant  caja%ROWTYPE;
    v_id   INT;
BEGIN
    IF EXISTS (SELECT 1 FROM caja WHERE id_usuario = p_id_usuario AND estado = 'ABIERTA') THEN
        RAISE EXCEPTION 'El usuario % ya tiene una caja abierta: ciérrela primero', p_id_usuario;
    END IF;
    SELECT * INTO v_ant FROM caja WHERE id_usuario = p_id_usuario AND estado = 'CERRADA'
    ORDER BY fecha_cierre DESC LIMIT 1;

    INSERT INTO caja (id_usuario, id_empleado, id_cuenta, id_caja_anterior, monto_anterior, monto_inicial)
    VALUES (p_id_usuario, p_id_empleado, p_id_cuenta, v_ant.id_caja,
            COALESCE(v_ant.monto_contado, 0),
            COALESCE(p_monto_inicial, v_ant.monto_contado, 0))
    RETURNING id_caja INTO v_id;

    -- Recibo de ingreso "Caja chica inicial" (como RI 001-00035481 de la caja 918)
    INSERT INTO movimiento_financiero (es_ingreso, id_cuenta, id_concepto, id_metodo_pago, id_moneda, monto, fecha,
                                       glosa, id_caja, id_usuario)
    SELECT TRUE, NULL, 900, 1, 1, monto_inicial, now(), 'Caja chica inicial', v_id, p_id_usuario
    FROM caja WHERE id_caja = v_id AND monto_inicial > 0;
    UPDATE caja SET id_movimiento_apertura = (SELECT id_movimiento_financiero FROM movimiento_financiero
                                              WHERE id_caja = v_id AND id_concepto = 900)
    WHERE id_caja = v_id;
    RETURN v_id;
END;
$$ LANGUAGE plpgsql;

-- 3.4 "Editar Caja inicial": solo si la caja aún no tiene movimientos
CREATE OR REPLACE FUNCTION fn_caja_cambiar_monto_inicial(p_id_caja INT, p_nuevo_monto NUMERIC, p_id_usuario INT DEFAULT NULL)
RETURNS VOID AS $$
DECLARE
    c caja%ROWTYPE;
BEGIN
    SELECT * INTO c FROM caja WHERE id_caja = p_id_caja FOR UPDATE;
    IF c.estado <> 'ABIERTA' THEN
        RAISE EXCEPTION 'La caja % está cerrada', p_id_caja;
    END IF;
    IF EXISTS (SELECT 1 FROM movimiento_financiero WHERE id_caja = p_id_caja AND NOT eliminado AND id_concepto <> 900) THEN
        RAISE EXCEPTION 'La caja % ya tiene movimientos: no se puede cambiar el monto inicial', p_id_caja;
    END IF;
    INSERT INTO caja_cambio_monto (id_caja, monto_original, nuevo_monto, id_usuario)
    VALUES (p_id_caja, c.monto_inicial, p_nuevo_monto, p_id_usuario);
    UPDATE caja SET monto_inicial = p_nuevo_monto WHERE id_caja = p_id_caja;
    IF c.id_movimiento_apertura IS NOT NULL THEN
        IF p_nuevo_monto > 0 THEN
            UPDATE movimiento_financiero SET monto = p_nuevo_monto WHERE id_movimiento_financiero = c.id_movimiento_apertura;
        ELSE
            UPDATE movimiento_financiero SET eliminado = TRUE, fecha_eliminacion = now()
            WHERE id_movimiento_financiero = c.id_movimiento_apertura;
        END IF;
    ELSIF p_nuevo_monto > 0 THEN
        INSERT INTO movimiento_financiero (es_ingreso, id_cuenta, id_concepto, id_metodo_pago, id_moneda, monto, fecha,
                                           glosa, id_caja, id_usuario)
        VALUES (TRUE, NULL, 900, 1, 1, p_nuevo_monto, now(), 'Caja chica inicial', p_id_caja, c.id_usuario);
        UPDATE caja SET id_movimiento_apertura = (SELECT max(id_movimiento_financiero) FROM movimiento_financiero
                                                  WHERE id_caja = p_id_caja AND id_concepto = 900)
        WHERE id_caja = p_id_caja;
    END IF;
END;
$$ LANGUAGE plpgsql;

-- 3.5 "Transferir dinero": saca efectivo de la caja hacia otra cuenta.
--     Usa la tabla transferencia de bancos (egreso 999 + ingreso 998).
CREATE OR REPLACE FUNCTION fn_caja_transferir(p_id_caja INT, p_id_cuenta_destino INT, p_monto NUMERIC,
                                              p_glosa TEXT DEFAULT 'Transferencia de caja')
RETURNS INT AS $$
DECLARE
    c     caja%ROWTYPE;
    v_id  INT;
BEGIN
    SELECT * INTO c FROM caja WHERE id_caja = p_id_caja FOR UPDATE;
    IF c.estado <> 'ABIERTA' THEN
        RAISE EXCEPTION 'La caja % está cerrada', p_id_caja;
    END IF;
    IF p_monto > fn_caja_efectivo(p_id_caja) THEN
        RAISE EXCEPTION 'No tiene Efectivo para transferir (disponible %)', fn_caja_efectivo(p_id_caja);
    END IF;
    INSERT INTO transferencia (id_cuenta_origen, id_cuenta_destino, monto_salida, monto_llegada, fecha, glosa, id_caja)
    VALUES (NULL, p_id_cuenta_destino, p_monto, p_monto, CURRENT_DATE, p_glosa, p_id_caja)
    RETURNING id_transferencia INTO v_id;

    INSERT INTO movimiento_financiero (es_ingreso, id_cuenta, id_concepto, id_metodo_pago, id_moneda, monto, fecha,
                                       glosa, id_caja, id_usuario, id_transferencia)
    VALUES (FALSE, NULL,                 999, 1, 1, p_monto, now(), p_glosa, p_id_caja, c.id_usuario, v_id),
           (TRUE,  p_id_cuenta_destino, 998, 1, 1, p_monto, now(), p_glosa, NULL,      c.id_usuario, v_id);
    RETURN v_id;
END;
$$ LANGUAGE plpgsql;

-- 3.6 "Cerrar caja": guarda el esperado, el contado y la diferencia, y
--     deposita el efectivo de la caja chica en CAJA GENERAL (egreso 901
--     en la caja + ingreso 902 en la cuenta), como en el reporte de la
--     caja 918: "Monto de cierre 1,145.70 · Monto en efectivo 1,127.00 ·
--     Diferencia 18.70".
--     Sobrante -> ingreso en SOBRANTES DE DINERO; faltante -> ingreso en
--     FALTANTES DE DINERO (así suben los saldos de esas cuentas, como en
--     los datos migrados). Ambos quedan con id_caja.
CREATE OR REPLACE FUNCTION fn_caja_cerrar(p_id_caja INT, p_monto_contado NUMERIC, p_observacion TEXT DEFAULT NULL)
RETURNS NUMERIC AS $$
DECLARE
    c        caja%ROWTYPE;
    v_sis    NUMERIC(14,2);
    v_dif    NUMERIC(14,2);
    v_cuenta INT;
    v_mov    INT;
BEGIN
    SELECT * INTO c FROM caja WHERE id_caja = p_id_caja FOR UPDATE;
    IF c.estado <> 'ABIERTA' THEN
        RAISE EXCEPTION 'La caja % ya está cerrada', p_id_caja;
    END IF;
    v_sis := fn_caja_efectivo(p_id_caja);
    v_dif := p_monto_contado - v_sis;

    IF v_dif <> 0 THEN
        SELECT id_cuenta INTO v_cuenta FROM cuenta_financiera
        WHERE id_tipo_cuenta = 4 AND nombre = CASE WHEN v_dif > 0 THEN 'SOBRANTES DE DINERO' ELSE 'FALTANTES DE DINERO' END;
        IF v_cuenta IS NOT NULL THEN
            INSERT INTO movimiento_financiero (es_ingreso, id_cuenta, id_concepto, id_metodo_pago, id_moneda, monto, fecha,
                                               glosa, id_caja, id_usuario)
            VALUES (TRUE, v_cuenta, 3, 1, 1, abs(v_dif), now(),
                    CASE WHEN v_dif > 0 THEN 'SOBRANTE' ELSE 'FALTANTE' END || ' AL CERRAR LA CAJA ' || p_id_caja,
                    p_id_caja, c.id_usuario)
            RETURNING id_movimiento_financiero INTO v_mov;
        END IF;
    END IF;

    IF v_sis > 0 THEN
        INSERT INTO movimiento_financiero (es_ingreso, id_cuenta, id_concepto, id_metodo_pago, id_moneda, monto, fecha,
                                           glosa, id_caja, id_usuario)
        VALUES (FALSE, NULL,        901, 1, 1, v_sis, now(), COALESCE(p_observacion, 'Cierre de caja ' || p_id_caja), p_id_caja, c.id_usuario),
               (TRUE,  c.id_cuenta, 902, 1, 1, v_sis, now(), COALESCE(p_observacion, 'Cierre de caja ' || p_id_caja), p_id_caja, c.id_usuario);
    END IF;

    UPDATE caja SET estado = 'CERRADA', fecha_cierre = now(), monto_sistema = v_sis,
                    monto_contado = p_monto_contado, id_movimiento_ajuste = v_mov,
                    observacion = COALESCE(p_observacion, observacion)
    WHERE id_caja = p_id_caja;
    RETURN v_dif;
END;
$$ LANGUAGE plpgsql;


-- 3.7 "Amortizar" desde Cobros: un monto para una o varias ventas
--     marcadas. Paga primero la más antigua y devuelve el vuelto.
CREATE OR REPLACE FUNCTION fn_cobro_amortizar(
    p_ventas          INT[],
    p_monto           NUMERIC,
    p_id_metodo_pago  INT,
    p_id_cuenta       INT,            -- NULL = caja chica (solo efectivo)
    p_id_usuario      INT,
    p_observacion     TEXT DEFAULT NULL,
    OUT o_pagado NUMERIC, OUT o_vuelto NUMERIC)
AS $$
DECLARE
    v      RECORD;
    v_rest NUMERIC := p_monto;
    v_paga NUMERIC;
BEGIN
    o_pagado := 0;
    FOR v IN SELECT id_venta, numero_comprobante, saldo_pendiente FROM venta
             WHERE id_venta = ANY(p_ventas) AND estado = 'PENDIENTE' AND saldo_pendiente > 0
             ORDER BY fecha_hora LOOP
        EXIT WHEN v_rest <= 0;
        v_paga := LEAST(v_rest, v.saldo_pendiente);
        PERFORM fn_venta_registrar_pago(v.id_venta, v_paga, p_id_metodo_pago, p_id_cuenta, now(),
                                        COALESCE(p_observacion, 'Pago por la venta ' || v.numero_comprobante),
                                        NULL, NULL, p_id_usuario);
        v_rest   := v_rest - v_paga;
        o_pagado := o_pagado + v_paga;
    END LOOP;
    o_vuelto := v_rest;
END;
$$ LANGUAGE plpgsql;

-- ---------------------------------------------------------------------
-- 4. VISTAS
-- ---------------------------------------------------------------------

-- Resumen de caja (tarjeta "Resumen de caja"). debe_cerrarse = caja de
-- un día anterior todavía abierta ("Debe cerrar la caja!").
CREATE OR REPLACE VIEW v_caja_resumen AS
SELECT c.id_caja,
       c.id_usuario,
       c.fecha_apertura,
       c.fecha_cierre,
       c.estado,
       c.monto_anterior                                  AS caja_anterior,
       c.monto_inicial                                   AS caja_inicial,
       COALESCE(c.monto_sistema, fn_caja_efectivo(c.id_caja)) AS dinero_en_caja,
       c.monto_contado,
       c.diferencia,
       (c.estado = 'ABIERTA' AND c.fecha_apertura::date < CURRENT_DATE) AS debe_cerrarse
FROM caja c;

-- "Resumen de ingresos por formas de pago". Transacciones = ventas
-- cobradas con ese método; ingreso/egreso = movimientos de la caja.
CREATE OR REPLACE VIEW v_caja_forma_pago AS
SELECT c.id_caja,
       mp.id_metodo_pago,
       mp.nombre                                                         AS forma_pago,
       COUNT(DISTINCT m.id_venta)                                        AS transacciones,
       COALESCE(SUM(m.monto) FILTER (WHERE m.es_ingreso), 0)             AS ingreso,
       COALESCE(SUM(m.monto) FILTER (WHERE NOT m.es_ingreso), 0)         AS egreso,
       COALESCE(SUM(CASE WHEN m.es_ingreso THEN m.monto ELSE -m.monto END), 0) AS total
FROM caja c
CROSS JOIN metodo_pago mp
LEFT JOIN movimiento_financiero m
       ON m.id_caja = c.id_caja AND m.id_metodo_pago = mp.id_metodo_pago AND NOT m.eliminado
      AND m.id_movimiento_financiero IS DISTINCT FROM c.id_movimiento_ajuste
      AND m.id_concepto NOT IN (901, 902)
WHERE mp.activo
GROUP BY c.id_caja, mp.id_metodo_pago, mp.nombre;

-- "Ventas por tipo de documentos"
CREATE OR REPLACE VIEW v_caja_venta_tipo_documento AS
SELECT v.id_caja, tc.nombre AS tipo_documento, COUNT(*) AS cantidad, SUM(v.total) AS total
FROM venta v
JOIN tipo_comprobante tc ON tc.id_tipo_comprobante = v.id_tipo_comprobante
WHERE v.id_caja IS NOT NULL AND v.estado IN ('PENDIENTE','PAGADO')
GROUP BY v.id_caja, tc.nombre;

-- "Gastos de dinero": egresos de la caja por concepto (sin transferencias)
CREATE OR REPLACE VIEW v_caja_gasto AS
SELECT m.id_caja, co.nombre AS concepto, COUNT(*) AS cantidad, SUM(m.monto) AS total
FROM movimiento_financiero m
JOIN concepto co ON co.id_concepto = m.id_concepto
WHERE m.id_caja IS NOT NULL AND NOT m.es_ingreso AND NOT m.eliminado AND m.id_transferencia IS NULL
GROUP BY m.id_caja, co.nombre;

-- Pestaña COBROS: ventas emitidas con su avance de pago
CREATE OR REPLACE VIEW v_cobro AS
SELECT v.id_venta,
       v.numero_comprobante,
       v.fecha_emision                                  AS fecha,
       v.id_cliente,
       COALESCE(v.nombre_cliente, c.nombre_completo)    AS cliente,
       v.id_moneda,
       v.total,
       v.monto_pagado                                   AS amortizado,
       v.saldo_pendiente                                AS restante,
       COALESCE((SELECT SUM(cv.total) FROM comprobante_venta cv
                 JOIN tipo_comprobante t ON t.id_tipo_comprobante = cv.id_tipo_comprobante
                 WHERE cv.id_venta = v.id_venta AND t.es_electronico AND cv.estado_sunat <> 'ANULADO'), 0) AS facturado,
       v.observacion                                    AS glosa,
       v.estado
FROM venta v
JOIN cliente c ON c.id_cliente = v.id_cliente
WHERE v.estado IN ('PENDIENTE','PAGADO') AND v.id_tipo_comprobante <> 4;

-- Pestañas INGRESOS y GASTOS
CREATE OR REPLACE VIEW v_caja_movimiento AS
SELECT m.id_movimiento_financiero,
       m.es_ingreso,
       m.numero_recibo                                  AS numero,
       m.fecha,
       v.numero_comprobante                             AS comprobante,
       COALESCE(cl.nombre_completo, pr.razon_social)    AS cliente_proveedor,
       COALESCE(m.descripcion, m.glosa)                 AS descripcion,
       mp.nombre                                        AS metodo_pago,
       co.nombre                                        AS concepto,
       COALESCE(cf.nombre, 'CAJA CHICA')                AS cuenta_banco,
       m.glosa,
       m.archivo_adjunto,
       u.nombre                                         AS usuario,
       m.fecha_registro                                 AS fecha_creacion,
       m.monto,
       m.id_caja,
       m.id_compra,
       m.eliminado
FROM movimiento_financiero m
JOIN metodo_pago mp       ON mp.id_metodo_pago = m.id_metodo_pago
JOIN concepto co          ON co.id_concepto = m.id_concepto
LEFT JOIN cuenta_financiera cf ON cf.id_cuenta = m.id_cuenta
LEFT JOIN usuario u       ON u.id_usuario = m.id_usuario
LEFT JOIN venta v         ON v.id_venta = m.id_venta
LEFT JOIN cliente cl      ON cl.id_cliente = m.id_cliente
LEFT JOIN proveedor pr    ON pr.id_proveedor = m.id_proveedor
WHERE m.id_transferencia IS NULL AND m.id_concepto NOT IN (900, 901, 902);

-- "Buscar cierre de caja por fecha": Caja, Apertura, Cierre, Ver reporte
CREATE OR REPLACE VIEW v_caja_historial AS
SELECT c.id_caja, c.id_usuario, u.nombre AS usuario, u.nombre_usuario,
       c.fecha_apertura::date AS fecha, c.fecha_apertura, c.fecha_cierre, c.estado,
       c.monto_inicial, c.monto_sistema, c.monto_contado, c.diferencia
FROM caja c JOIN usuario u ON u.id_usuario = c.id_usuario;

-- REPORTE DE CAJA, detalle: lo que pasó por la caja chica y los cobros
-- con visa/cheque/depósito. Comprobante = venta o "RI [nro]" / "RE [nro]".
CREATE OR REPLACE VIEW v_caja_reporte_detalle AS
SELECT m.id_caja,
       m.fecha,
       COALESCE(v.numero_comprobante,
                CASE WHEN m.es_ingreso THEN 'RI [' ELSE 'RE [' END || COALESCE(m.numero_recibo, '-') || ']') AS comprobante,
       COALESCE(cl.nombre_completo, pr.razon_social)                AS cliente_beneficiario,
       CASE WHEN m.id_venta IS NOT NULL THEN 'VENTA' ELSE co.nombre END AS concepto,
       CASE WHEN m.id_metodo_pago = 1 THEN (CASE WHEN m.es_ingreso THEN m.monto ELSE -m.monto END) END AS efectivo,
       CASE WHEN m.id_metodo_pago = 2 THEN (CASE WHEN m.es_ingreso THEN m.monto ELSE -m.monto END) END AS visa,
       CASE WHEN m.id_metodo_pago = 3 THEN (CASE WHEN m.es_ingreso THEN m.monto ELSE -m.monto END) END AS cheque,
       CASE WHEN m.id_metodo_pago = 4 THEN (CASE WHEN m.es_ingreso THEN m.monto ELSE -m.monto END) END AS deposito_cuenta,
       CASE WHEN m.es_ingreso THEN m.monto ELSE 0 END               AS ingreso,
       CASE WHEN m.es_ingreso THEN 0 ELSE m.monto END               AS egreso,
       m.glosa
FROM movimiento_financiero m
JOIN concepto co       ON co.id_concepto = m.id_concepto
LEFT JOIN venta v      ON v.id_venta = m.id_venta
LEFT JOIN cliente cl   ON cl.id_cliente = m.id_cliente
LEFT JOIN proveedor pr ON pr.id_proveedor = m.id_proveedor
WHERE m.id_caja IS NOT NULL AND NOT m.eliminado
  AND (m.id_cuenta IS NULL OR m.id_metodo_pago IN (2,3,4))
  AND m.id_concepto <> 902;

-- REPORTE DE CAJA, "Otros movimientos": lo que entró a cuentas de banco
CREATE OR REPLACE VIEW v_caja_reporte_otros AS
SELECT m.id_caja,
       COALESCE(v.numero_comprobante, CASE WHEN m.es_ingreso THEN 'RI [' ELSE 'RE [' END || COALESCE(m.numero_recibo, '-') || ']') AS comprobante,
       cf.nombre || ' - ' || mp.nombre                              AS banco,
       COALESCE(cl.nombre_completo, pr.razon_social)                AS cliente_beneficiario,
       co.nombre                                                    AS concepto,
       CASE WHEN m.es_ingreso THEN m.monto ELSE 0 END               AS ingreso,
       CASE WHEN m.es_ingreso THEN 0 ELSE m.monto END               AS egreso
FROM movimiento_financiero m
JOIN cuenta_financiera cf ON cf.id_cuenta = m.id_cuenta
JOIN metodo_pago mp       ON mp.id_metodo_pago = m.id_metodo_pago
JOIN concepto co          ON co.id_concepto = m.id_concepto
LEFT JOIN venta v         ON v.id_venta = m.id_venta
LEFT JOIN cliente cl      ON cl.id_cliente = m.id_cliente
LEFT JOIN proveedor pr    ON pr.id_proveedor = m.id_proveedor
WHERE m.id_caja IS NOT NULL AND NOT m.eliminado AND m.id_metodo_pago NOT IN (2,3,4)
  AND m.id_movimiento_financiero NOT IN (SELECT id_movimiento_ajuste FROM caja WHERE id_movimiento_ajuste IS NOT NULL);

-- REPORTE DE CAJA, "Nombre de cuenta": por cuenta + fila EFECTIVO (caja chica)
CREATE OR REPLACE VIEW v_caja_reporte_cuenta AS
SELECT m.id_caja, cf.nombre AS cuenta,
       SUM(m.monto) FILTER (WHERE m.es_ingreso)       AS ingreso,
       COALESCE(SUM(m.monto) FILTER (WHERE NOT m.es_ingreso), 0) AS egreso,
       SUM(CASE WHEN m.es_ingreso THEN m.monto ELSE -m.monto END) AS total
FROM movimiento_financiero m JOIN cuenta_financiera cf ON cf.id_cuenta = m.id_cuenta
WHERE m.id_caja IS NOT NULL AND NOT m.eliminado AND cf.id_tipo_cuenta <> 4
GROUP BY m.id_caja, cf.nombre
UNION ALL
SELECT m.id_caja, 'EFECTIVO',
       COALESCE(SUM(m.monto) FILTER (WHERE m.es_ingreso), 0),
       COALESCE(SUM(m.monto) FILTER (WHERE NOT m.es_ingreso), 0),
       SUM(CASE WHEN m.es_ingreso THEN m.monto ELSE -m.monto END)
FROM movimiento_financiero m
WHERE m.id_caja IS NOT NULL AND m.id_cuenta IS NULL AND NOT m.eliminado
GROUP BY m.id_caja;

-- REPORTE DE CAJA, resumen final. Contado = cobros de ventas hechas en
-- esta caja; Cobranza = cobros de ventas de otras cajas (crédito);
-- Directo = otros ingresos (incluye el depósito de cierre); Gastos =
-- egresos (incluye el cierre); Reembolsos = egresos ligados a una venta.
CREATE OR REPLACE VIEW v_caja_reporte_resumen AS
SELECT c.id_caja,
       c.monto_inicial                                                         AS caja_inicial,
       COALESCE(SUM(m.monto) FILTER (WHERE m.es_ingreso AND m.id_venta IS NOT NULL AND v.id_caja = c.id_caja), 0) AS contado,
       COALESCE(SUM(m.monto) FILTER (WHERE m.es_ingreso AND m.id_venta IS NOT NULL AND v.id_caja IS DISTINCT FROM c.id_caja), 0) AS cobranza,
       COALESCE(SUM(m.monto) FILTER (WHERE m.es_ingreso AND m.id_venta IS NULL AND m.id_concepto <> 900
                                     AND m.id_movimiento_financiero IS DISTINCT FROM c.id_movimiento_ajuste), 0) AS directo,
       COALESCE(SUM(m.monto) FILTER (WHERE NOT m.es_ingreso AND m.id_venta IS NULL), 0)  AS gastos,
       COALESCE(SUM(m.monto) FILTER (WHERE NOT m.es_ingreso AND m.id_venta IS NOT NULL), 0) AS reembolsos,
       c.monto_contado                                                         AS monto_cierre,
       c.monto_sistema                                                         AS monto_efectivo,
       c.diferencia                                                            AS diferencia_cierre
FROM caja c
LEFT JOIN movimiento_financiero m ON m.id_caja = c.id_caja AND NOT m.eliminado
LEFT JOIN venta v ON v.id_venta = m.id_venta
GROUP BY c.id_caja;

-- "Reporte productos vendidos hoy / ayer" por caja y fecha
CREATE OR REPLACE VIEW v_caja_producto_vendido AS
SELECT v.id_caja, v.fecha_emision AS fecha, d.id_producto, p.descripcion AS producto,
       SUM(d.cantidad_base) AS cantidad, SUM(d.importe) AS total
FROM detalle_venta d
JOIN venta v    ON v.id_venta = d.id_venta AND v.estado IN ('PENDIENTE','PAGADO') AND v.id_tipo_comprobante <> 4
JOIN producto p ON p.id_producto = d.id_producto
GROUP BY v.id_caja, v.fecha_emision, d.id_producto, p.descripcion;

-- Detalle de ingreso, pestaña "Ventas": Cliente, Documento, Fecha, Monto, Pagado, Restante
CREATE OR REPLACE VIEW v_movimiento_venta AS
SELECT m.id_movimiento_financiero, v.id_venta, v.numero_comprobante,
       COALESCE(v.nombre_cliente, cl.nombre_completo) AS cliente, v.documento_cliente AS documento,
       v.fecha_hora AS fecha, v.total AS monto, v.monto_pagado AS pagado, v.saldo_pendiente AS restante
FROM movimiento_financiero m
JOIN venta v ON v.id_venta = m.id_venta
JOIN cliente cl ON cl.id_cliente = v.id_cliente;

COMMIT;

-- ---------------------------------------------------------------------
-- NOTAS DE MIGRACIÓN
--  * Requiere antes: contactos, bancos, inventario, almacén, producción
--    y ventas.
--  * Usuarios: se sembraron los 4 que muestra "Caja a mostrar". Revisar
--    ids antes de migrar cajas (en el sistema anterior la caja 918 es de
--    Alejandro ventas, 11-12-2026 09:57:38 a 10:17:54 pm).
--  * Caja chica: los movimientos en efectivo de la caja sin cuenta
--    ("Cuenta banco: -") van con id_cuenta NULL. Los que traen cuenta
--    (CAJA GENERAL) quedan con su cuenta.
--  * En el sistema anterior la caja es por usuario. La de Cristhian Jaico
--    sigue abierta desde el 08-12-2026 3:06 pm con caja inicial
--    S/ 4,275.00: migrarla como ABIERTA o cerrarla antes del corte.
--  * Movimientos históricos: cargar primero las cajas (abiertas y
--    cerradas) y luego los movimientos con su id_caja. Para insertar
--    movimientos en cajas ya cerradas, desactivar los triggers de
--    movimiento_financiero durante la carga
--    (ALTER TABLE movimiento_financiero DISABLE TRIGGER USER) y activarlos
--    al terminar. Ojo: también apaga los de ventas (monto_pagado);
--    recalcular con fn_venta_actualizar_pagado al final.
--  * Recibos: el último ingreso visto es 001-00035538 y el último gasto
--    001-00001203. Ajustar las secuencias justo antes del corte.
--  * Sobrante/faltante al cerrar: va como ingreso a las cuentas de ajuste
--    6 y 7 de bancos con concepto 3 "Otros ingresos". Es una suposición
--    hecha con sus saldos (ambos positivos); confirmar con contabilidad.
--  * "Reporte de caja" es una descarga: sale de v_caja_resumen,
--    v_caja_forma_pago, v_caja_venta_tipo_documento y v_caja_gasto.
-- ---------------------------------------------------------------------


-- #####################################################################
-- ##  MÓDULO COMPRAS
-- #####################################################################
-- =====================================================================
-- NUTRINOR S.A.C. - Migración desde Negosy
-- MÓDULO COMPRAS  (PostgreSQL 16)
-- Se ejecuta después de: contactos, bancos, inventario, almacen,
-- produccion, ventas y caja.
-- Reglas: tablas y columnas en español, snake_case, PK = id_<entidad>
--
-- Pantallas revisadas en Negosy (solo lectura):
--  COMPRAS  Lista: Filtrar por fechas, búsqueda, estados Todos / Por
--     verificar / Pendiente / Pagado / Eliminado, Exportar (PDF, Excel),
--     Nueva Compra. Columnas Razón Social, Nro. de comprobante, Fecha,
--     Total, Estado. Casillas -> Acciones: Borrar Seleccionados.
--     Detalle: Cancelar, Exportar (PDF/Excel), Editar, Pagar compra,
--     Verificar, Clonar. Datos: Tipo de documento, Proveedor, Documento,
--     Tipo de Compra, Fecha de Compra, Guía de Remisión, Moneda, Tipo de
--     cambio, Total, Estado, Observación, Fecha vencimiento, Archivo,
--     Ubicación. Pestañas Productos (Producto, Lote, Fecha V., Cantidad,
--     Unidad M., Precio, Impuesto, Importe; Subtotal, IGV 18%, Gastos,
--     Total), Pagos (Nro. de gasto, Descripción, Fecha, Método pago,
--     Monto, Documento, imprimir/borrar) y Gastos (Concepto, Descripción,
--     Monto).
--     Pagar compra abre el "Nuevo gasto" de Caja con Beneficiario,
--     Concepto (Costo de la mercancía vendida), Forma de pago*, Cuenta*,
--     Fecha, Descripción, Glosa, Adjuntar, "¿Vinculado a compras?" y la
--     tabla Asociar compra (Proveedor, Fecha, Comprobante, Total,
--     Amortizado, Restante, Monto a pagar), Moneda, Monto, Tasa.
--  NUEVA COMPRA  Proveedor* (+ nuevo), Tipo de Compra* Contado/Crédito
--     ("al contado es obligatorio agregar el pago"), Fecha*, Tipo de
--     documento* (Sin documento, Boleta Electrónica, Factura Electrónica,
--     Recibo de ingreso, Recibo de egreso, Comanda, Proforma, Ticket
--     Interno), Nro. Documento*, Moneda*, Tipo de cambio, Ubicación
--     (TIENDA, INSUMOS, ALMACEN GENERAL), Guías de remisión, Fecha de
--     vencimiento de pago, Más opciones (Observación 400, Adjuntar).
--     Productos: Producto (+ / buscar), equivalencia (SACO 50 KGM, KILOS),
--     Cantidad, U.M., P.U. (doble clic), Importe, Impuesto, IGV/PU (Sin
--     IGV, Adicional, Incluido), Lote/Fecha venc. (Configurar lote),
--     Gasto, Regalo, Precio venta (Precios de venta: Cambiar precio,
--     Precio actual, Incremento %, Calculado, precio por presentación).
--     Más acciones: Importar datos / Exportar datos. Editar subtotal.
--     Gastos asociados (Tipo de gasto = concepto, Monto, Nota): "se
--     distribuirá en el precio unitario del producto".
--  CRÉDITOS  Nuevo crédito: Asignar a (Proveedor / Entidad), Proveedor o
--     Entidad, Comprobantes, Crédito sin comprobante, Monto, Moneda, Tipo
--     cambio, Fecha emisión, Modo pago (Semanal, Quincenal, Mensual),
--     Tipo letra (Letra, Factura), Nro letra, Generar -> Letra, Doc.
--     Referencia, Fecha emisión, Fecha límite, Importe.
--  CUENTA POR PAGAR  Fechas, búsqueda, PENDIENTES / PAGADAS / TODOS,
--     moneda, Exportar. Proveedor, Fecha, Comprobante, Vencimiento,
--     Total, Amortizado, Restante; "Deuda total". Acciones: Amortizar
--     (Información del pago) y Detalles (Productos, Pagos asociados,
--     Gastos).
--  ORDEN DE COMPRA  Activos / Eliminados, Nueva Orden. OC01-00000008...
--     Acciones Editar, Borrar Seleccionados. Detalle: Exportar, Editar,
--     Confirmar; Compra asociada. Nueva orden: Proveedor, Fecha de orden,
--     Moneda, Tipo de cambio, Ubicación, Observación, productos
--     (Cantidad, U.M., P.U., Importe, Impuesto, Vencimiento, Lote).
--  ABASTECIMIENTO  Periodo (Semanal, Quincenal, Mensual, Trimestral) y
--     Días de disponibilidad; filtro Producto/Proveedor, con / sin
--     déficit, Exportar. Columnas Stock, Costo, Total consumo (detalle por
--     periodo), Participación, Inv. mínimo, Consumo diario, Días de
--     cobertura, Periodos óptimos (editable), Inv. óptimo, Déficit, Valor
--     a comprar. Acciones: G. Orden de compra.
-- =====================================================================

BEGIN;

-- ---------------------------------------------------------------------
-- 1. CATÁLOGOS
-- ---------------------------------------------------------------------

CREATE TABLE tipo_documento_compra (
    id_tipo_documento_compra  SMALLINT     PRIMARY KEY,
    nombre                    VARCHAR(40)  NOT NULL UNIQUE,
    codigo_sunat              CHAR(2),
    activo                    BOOLEAN      NOT NULL DEFAULT TRUE
);

INSERT INTO tipo_documento_compra (id_tipo_documento_compra, nombre, codigo_sunat) VALUES
    (1, 'Sin documento',       NULL),
    (2, 'Boleta Electrónica',  '03'),
    (3, 'Factura Electrónica', '01'),
    (4, 'Recibo de ingreso',   NULL),
    (5, 'Recibo de egreso',    NULL),
    (6, 'Comanda',             NULL),
    (7, 'Proforma',            NULL),
    (8, 'Ticket Interno',      NULL);

-- Entidades a las que se les debe (pestaña Créditos, "Asignar a: Entidad")
CREATE TABLE entidad_financiera (
    id_entidad_financiera  SERIAL        PRIMARY KEY,
    nombre                 VARCHAR(120)  NOT NULL UNIQUE,
    ruc                    VARCHAR(11),
    activo                 BOOLEAN       NOT NULL DEFAULT TRUE
);

-- ---------------------------------------------------------------------
-- 2. ORDEN DE COMPRA (va antes que compra: la compra apunta a su orden)
-- ---------------------------------------------------------------------

CREATE SEQUENCE seq_numero_orden_compra START 9;   -- última vista: OC01-00000008

CREATE TABLE orden_compra (
    id_orden_compra     SERIAL         PRIMARY KEY,
    serie               VARCHAR(4)     NOT NULL DEFAULT 'OC01',
    correlativo         INT            NOT NULL DEFAULT nextval('seq_numero_orden_compra'),
    numero_comprobante  VARCHAR(15)    GENERATED ALWAYS AS (serie || '-' || lpad(correlativo::text, 8, '0')) STORED,
    id_proveedor        INT            NOT NULL REFERENCES proveedor(id_proveedor),
    fecha_orden         DATE           NOT NULL DEFAULT CURRENT_DATE,
    id_moneda           INT            NOT NULL DEFAULT 1 REFERENCES moneda(id_moneda),
    tipo_cambio         NUMERIC(10,4)  NOT NULL DEFAULT 1 CHECK (tipo_cambio > 0),
    id_almacen          INT            NOT NULL DEFAULT 1 REFERENCES almacen(id_almacen),   -- Ubicación
    observacion         VARCHAR(400),
    subtotal            NUMERIC(14,2)  NOT NULL DEFAULT 0,
    igv                 NUMERIC(14,2)  NOT NULL DEFAULT 0,
    total               NUMERIC(14,2)  NOT NULL DEFAULT 0,
    estado              VARCHAR(12)    NOT NULL DEFAULT 'PENDIENTE'
                                       CHECK (estado IN ('PENDIENTE','CONCRETADO','ELIMINADO')),
    id_compra           INT,                                  -- "Compra asociada" (FK abajo)
    id_usuario          INT            REFERENCES usuario(id_usuario),
    fecha_registro      TIMESTAMP      NOT NULL DEFAULT now(),
    fecha_eliminacion   TIMESTAMP,
    CONSTRAINT uq_orden_compra_numero UNIQUE (serie, correlativo)
);

CREATE TABLE detalle_orden_compra (
    id_detalle_orden_compra  SERIAL         PRIMARY KEY,
    id_orden_compra          INT            NOT NULL REFERENCES orden_compra(id_orden_compra) ON DELETE CASCADE,
    numero_item              SMALLINT       NOT NULL DEFAULT 1,
    id_producto              INT            NOT NULL REFERENCES producto(id_producto),
    id_unidad_medida         INT            NOT NULL REFERENCES unidad_medida(id_unidad_medida),
    cantidad                 NUMERIC(12,4)  NOT NULL CHECK (cantidad > 0),
    importe                  NUMERIC(14,4)  NOT NULL CHECK (importe >= 0),     -- lo que se digita
    tipo_igv                 VARCHAR(9)     NOT NULL DEFAULT 'SIN_IGV'
                                            CHECK (tipo_igv IN ('SIN_IGV','ADICIONAL','INCLUIDO')),
    valor_compra             NUMERIC(14,4)  NOT NULL DEFAULT 0,               -- importe sin IGV
    impuesto                 NUMERIC(14,4)  NOT NULL DEFAULT 0,
    precio_unitario          NUMERIC(14,6)  NOT NULL DEFAULT 0,               -- P.U. sin IGV
    fecha_vencimiento        DATE,
    codigo_lote              VARCHAR(40)
);

-- ---------------------------------------------------------------------
-- 3. COMPRA
-- ---------------------------------------------------------------------
-- estado: BORRADOR mientras se llenan las líneas (Negosy guarda todo de una
-- vez); PENDIENTE / PAGADO al registrarla; ELIMINADO. "Por verificar" es
-- verificado = FALSE.
CREATE TABLE compra (
    id_compra                 SERIAL         PRIMARY KEY,
    id_proveedor              INT            NOT NULL REFERENCES proveedor(id_proveedor),
    tipo_compra               VARCHAR(7)     NOT NULL DEFAULT 'CONTADO' CHECK (tipo_compra IN ('CONTADO','CREDITO')),
    fecha_compra              DATE           NOT NULL DEFAULT CURRENT_DATE,
    id_tipo_documento_compra  SMALLINT       NOT NULL DEFAULT 1 REFERENCES tipo_documento_compra(id_tipo_documento_compra),
    numero_documento          VARCHAR(30),                        -- B001-0000200 / 051517
    id_moneda                 INT            NOT NULL DEFAULT 1 REFERENCES moneda(id_moneda),
    tipo_cambio               NUMERIC(10,4)  NOT NULL DEFAULT 1 CHECK (tipo_cambio > 0),
    id_almacen                INT            NOT NULL DEFAULT 1 REFERENCES almacen(id_almacen),   -- Ubicación
    guias_remision            VARCHAR(200),                       -- "001-000001, 001-000002"
    fecha_vencimiento         DATE,                               -- de pago
    observacion               VARCHAR(400),
    archivo_adjunto           VARCHAR(255),
    -- Totales
    subtotal                  NUMERIC(14,2)  NOT NULL DEFAULT 0,
    subtotal_manual           NUMERIC(14,2)  CHECK (subtotal_manual IS NULL OR subtotal_manual >= 0), -- "Editar subtotal"
    igv                       NUMERIC(14,2)  NOT NULL DEFAULT 0,
    total_gastos              NUMERIC(14,2)  NOT NULL DEFAULT 0,  -- gastos asociados
    total                     NUMERIC(14,2)  NOT NULL DEFAULT 0,
    monto_pagado              NUMERIC(14,2)  NOT NULL DEFAULT 0,  -- "Amortizado"
    saldo_pendiente           NUMERIC(14,2)  GENERATED ALWAYS AS (total - monto_pagado) STORED, -- "Restante"
    -- Estado
    estado                    VARCHAR(9)     NOT NULL DEFAULT 'BORRADOR'
                                             CHECK (estado IN ('BORRADOR','PENDIENTE','PAGADO','ELIMINADO')),
    stock_aplicado            BOOLEAN        NOT NULL DEFAULT FALSE,  -- las líneas ya están en el kardex
    verificado                BOOLEAN        NOT NULL DEFAULT FALSE,
    fecha_verificacion        TIMESTAMP,
    -- Origen
    id_orden_compra           INT            REFERENCES orden_compra(id_orden_compra),
    id_compra_origen          INT            REFERENCES compra(id_compra),   -- "Clonar"
    id_usuario                INT            REFERENCES usuario(id_usuario),
    fecha_registro            TIMESTAMP      NOT NULL DEFAULT now(),
    fecha_eliminacion         TIMESTAMP
);

ALTER TABLE orden_compra
    ADD CONSTRAINT fk_orden_compra_compra FOREIGN KEY (id_compra) REFERENCES compra(id_compra);

CREATE TABLE detalle_compra (
    id_detalle_compra   SERIAL         PRIMARY KEY,
    id_compra           INT            NOT NULL REFERENCES compra(id_compra) ON DELETE CASCADE,
    numero_item         SMALLINT       NOT NULL DEFAULT 1,
    id_producto         INT            NOT NULL REFERENCES producto(id_producto),
    id_unidad_medida    INT            NOT NULL REFERENCES unidad_medida(id_unidad_medida),  -- equivalencia elegida
    cantidad            NUMERIC(12,4)  NOT NULL CHECK (cantidad > 0),
    cantidad_base       NUMERIC(12,4)  NOT NULL DEFAULT 0,          -- en la unidad del producto
    importe             NUMERIC(14,4)  NOT NULL CHECK (importe >= 0),
    tipo_igv            VARCHAR(9)     NOT NULL DEFAULT 'SIN_IGV'   -- columna "IGV/PU"
                                       CHECK (tipo_igv IN ('SIN_IGV','ADICIONAL','INCLUIDO')),
    valor_compra        NUMERIC(14,4)  NOT NULL DEFAULT 0,          -- importe sin IGV
    impuesto            NUMERIC(14,4)  NOT NULL DEFAULT 0,
    precio_unitario     NUMERIC(14,6)  NOT NULL DEFAULT 0,          -- P.U. sin IGV, por unidad elegida
    gasto               NUMERIC(14,4)  NOT NULL DEFAULT 0,          -- parte de los gastos asociados
    costo_unitario      NUMERIC(14,6)  NOT NULL DEFAULT 0,          -- por unidad base, en soles, con gasto
    es_regalo           BOOLEAN        NOT NULL DEFAULT FALSE,
    codigo_lote         VARCHAR(40),                                -- "Configurar lote"
    fecha_vencimiento   DATE,
    id_producto_lote    INT            REFERENCES producto_lote(id_producto_lote),
    precio_venta        NUMERIC(12,4)  CHECK (precio_venta IS NULL OR precio_venta >= 0), -- "Cambiar precio de venta"
    porcentaje_incremento NUMERIC(8,4),
    CONSTRAINT ck_detalle_compra_regalo CHECK (NOT es_regalo OR importe = 0)
);

-- Precio de venta por presentación cambiado desde la compra (SACO 91)
CREATE TABLE detalle_compra_precio_unidad (
    id_detalle_compra_precio_unidad  SERIAL         PRIMARY KEY,
    id_detalle_compra                INT            NOT NULL REFERENCES detalle_compra(id_detalle_compra) ON DELETE CASCADE,
    id_unidad_medida                 INT            NOT NULL REFERENCES unidad_medida(id_unidad_medida),
    precio_venta                     NUMERIC(12,4)  NOT NULL CHECK (precio_venta >= 0),
    CONSTRAINT uq_detalle_compra_precio_unidad UNIQUE (id_detalle_compra, id_unidad_medida)
);

-- Gastos asociados (flete, estiba...): suben el costo de los productos
CREATE TABLE gasto_compra (
    id_gasto_compra  SERIAL         PRIMARY KEY,
    id_compra        INT            NOT NULL REFERENCES compra(id_compra) ON DELETE CASCADE,
    id_concepto      INT            NOT NULL REFERENCES concepto(id_concepto),   -- "Tipo de gasto"
    monto            NUMERIC(14,2)  NOT NULL CHECK (monto >= 0),
    nota             VARCHAR(200)
);

-- ---------------------------------------------------------------------
-- 4. PAGOS: un gasto (movimiento_financiero egreso) puede pagar varias
--    compras ("Asociar compra" / "Vincular a compra" / Amortizar)
-- ---------------------------------------------------------------------

ALTER TABLE movimiento_financiero
    ADD CONSTRAINT fk_movimiento_financiero_compra FOREIGN KEY (id_compra) REFERENCES compra(id_compra);

CREATE TABLE pago_compra (
    id_pago_compra             SERIAL         PRIMARY KEY,
    id_movimiento_financiero   INT            NOT NULL REFERENCES movimiento_financiero(id_movimiento_financiero) ON DELETE CASCADE,
    id_compra                  INT            NOT NULL REFERENCES compra(id_compra),
    monto                      NUMERIC(14,2)  NOT NULL CHECK (monto > 0),     -- "Monto a pagar"
    CONSTRAINT uq_pago_compra UNIQUE (id_movimiento_financiero, id_compra)
);

-- ---------------------------------------------------------------------
-- 5. CRÉDITOS (letras con proveedores o entidades)
-- ---------------------------------------------------------------------

CREATE TABLE credito_compra (
    id_credito_compra      SERIAL         PRIMARY KEY,
    asignar_a              VARCHAR(9)     NOT NULL DEFAULT 'PROVEEDOR' CHECK (asignar_a IN ('PROVEEDOR','ENTIDAD')),
    id_proveedor           INT            REFERENCES proveedor(id_proveedor),
    id_entidad_financiera  INT            REFERENCES entidad_financiera(id_entidad_financiera),
    sin_comprobante        BOOLEAN        NOT NULL DEFAULT FALSE,         -- "Crédito sin comprobante"
    monto                  NUMERIC(14,2)  NOT NULL DEFAULT 0 CHECK (monto >= 0),
    id_moneda              INT            NOT NULL DEFAULT 1 REFERENCES moneda(id_moneda),
    tipo_cambio            NUMERIC(10,4)  NOT NULL DEFAULT 1,
    fecha_emision          DATE           NOT NULL DEFAULT CURRENT_DATE,
    modo_pago              VARCHAR(9)     NOT NULL DEFAULT 'MENSUAL' CHECK (modo_pago IN ('SEMANAL','QUINCENAL','MENSUAL')),
    tipo_letra             VARCHAR(7)     NOT NULL DEFAULT 'LETRA' CHECK (tipo_letra IN ('LETRA','FACTURA')),
    numero_letras          SMALLINT       NOT NULL DEFAULT 1 CHECK (numero_letras > 0),
    monto_pagado           NUMERIC(14,2)  NOT NULL DEFAULT 0,
    estado                 VARCHAR(9)     NOT NULL DEFAULT 'PENDIENTE' CHECK (estado IN ('PENDIENTE','PAGADO','ELIMINADO')),
    id_usuario             INT            REFERENCES usuario(id_usuario),
    fecha_registro         TIMESTAMP      NOT NULL DEFAULT now(),
    CONSTRAINT ck_credito_asignado CHECK (
        (asignar_a = 'PROVEEDOR' AND id_proveedor IS NOT NULL AND id_entidad_financiera IS NULL) OR
        (asignar_a = 'ENTIDAD'   AND id_entidad_financiera IS NOT NULL AND id_proveedor IS NULL))
);

-- "Comprobantes": compras que entran al crédito
CREATE TABLE credito_compra_comprobante (
    id_credito_compra_comprobante  SERIAL  PRIMARY KEY,
    id_credito_compra              INT     NOT NULL REFERENCES credito_compra(id_credito_compra) ON DELETE CASCADE,
    id_compra                      INT     NOT NULL REFERENCES compra(id_compra),
    CONSTRAINT uq_credito_comprobante UNIQUE (id_credito_compra, id_compra)
);

CREATE TABLE letra_credito (
    id_letra_credito      SERIAL         PRIMARY KEY,
    id_credito_compra     INT            NOT NULL REFERENCES credito_compra(id_credito_compra) ON DELETE CASCADE,
    numero_letra          SMALLINT       NOT NULL,
    documento_referencia  VARCHAR(30),                  -- "Doc. Referencia"
    fecha_emision         DATE           NOT NULL,
    fecha_limite          DATE           NOT NULL,
    importe               NUMERIC(14,2)  NOT NULL CHECK (importe > 0),
    monto_pagado          NUMERIC(14,2)  NOT NULL DEFAULT 0,
    estado                VARCHAR(9)     NOT NULL DEFAULT 'PENDIENTE' CHECK (estado IN ('PENDIENTE','PAGADO')),
    CONSTRAINT uq_letra_credito UNIQUE (id_credito_compra, numero_letra),
    CONSTRAINT ck_letra_pagado CHECK (monto_pagado <= importe)
);

ALTER TABLE movimiento_financiero
    ADD COLUMN id_letra_credito INT REFERENCES letra_credito(id_letra_credito);

-- ---------------------------------------------------------------------
-- 6. ABASTECIMIENTO
-- ---------------------------------------------------------------------

CREATE TABLE configuracion_abastecimiento (
    id_configuracion_abastecimiento  SMALLINT     PRIMARY KEY DEFAULT 1 CHECK (id_configuracion_abastecimiento = 1),
    periodo                          VARCHAR(10)  NOT NULL DEFAULT 'MENSUAL'
                                                  CHECK (periodo IN ('SEMANAL','QUINCENAL','MENSUAL','TRIMESTRAL')),
    dias_disponibles                 SMALLINT     NOT NULL DEFAULT 24 CHECK (dias_disponibles > 0)
);
INSERT INTO configuracion_abastecimiento (periodo, dias_disponibles) VALUES ('MENSUAL', 24);

-- "Periodos óptimos" editable por producto (sin fila = 2)
CREATE TABLE producto_abastecimiento (
    id_producto_abastecimiento  SERIAL        PRIMARY KEY,
    id_producto                 INT           NOT NULL UNIQUE REFERENCES producto(id_producto) ON DELETE CASCADE,
    periodos_optimos            NUMERIC(6,2)  NOT NULL DEFAULT 2 CHECK (periodos_optimos > 0)
);

-- ---------------------------------------------------------------------
-- 7. ÍNDICES
-- ---------------------------------------------------------------------
CREATE INDEX ix_compra_proveedor        ON compra (id_proveedor);
CREATE INDEX ix_compra_fecha            ON compra (fecha_compra DESC);
CREATE INDEX ix_compra_estado           ON compra (estado);
CREATE INDEX ix_compra_almacen          ON compra (id_almacen);
CREATE INDEX ix_compra_orden            ON compra (id_orden_compra);
CREATE INDEX ix_compra_pendiente        ON compra (fecha_vencimiento) WHERE estado = 'PENDIENTE';
CREATE INDEX ix_detalle_compra_compra   ON detalle_compra (id_compra);
CREATE INDEX ix_detalle_compra_producto ON detalle_compra (id_producto);
CREATE INDEX ix_detalle_compra_lote     ON detalle_compra (id_producto_lote);
CREATE INDEX ix_gasto_compra_compra     ON gasto_compra (id_compra);
CREATE INDEX ix_pago_compra_compra      ON pago_compra (id_compra);
CREATE INDEX ix_mov_compra              ON movimiento_financiero (id_compra);
CREATE INDEX ix_mov_letra               ON movimiento_financiero (id_letra_credito);
CREATE INDEX ix_orden_compra_proveedor  ON orden_compra (id_proveedor);
CREATE INDEX ix_orden_compra_fecha      ON orden_compra (fecha_orden DESC);
CREATE INDEX ix_detalle_orden_orden     ON detalle_orden_compra (id_orden_compra);
CREATE INDEX ix_detalle_orden_producto  ON detalle_orden_compra (id_producto);
CREATE INDEX ix_credito_proveedor       ON credito_compra (id_proveedor);
CREATE INDEX ix_credito_comprobante     ON credito_compra_comprobante (id_compra);
CREATE INDEX ix_letra_limite            ON letra_credito (fecha_limite) WHERE estado = 'PENDIENTE';

-- ---------------------------------------------------------------------
-- 8. LÍNEAS: IGV y equivalencias
-- ---------------------------------------------------------------------

-- IGV/PU: Sin IGV (no lleva), Adicional (18% encima), Incluido (dentro)
CREATE OR REPLACE FUNCTION fn_igv_linea(p_importe NUMERIC, p_tipo_igv VARCHAR,
                                        OUT o_valor NUMERIC, OUT o_impuesto NUMERIC) AS $$
BEGIN
    CASE p_tipo_igv
        WHEN 'ADICIONAL' THEN o_valor := p_importe;                      o_impuesto := round(p_importe * 0.18, 4);
        WHEN 'INCLUIDO'  THEN o_valor := round(p_importe / 1.18, 4);     o_impuesto := p_importe - round(p_importe / 1.18, 4);
        ELSE                  o_valor := p_importe;                      o_impuesto := 0;
    END CASE;
END;
$$ LANGUAGE plpgsql IMMUTABLE;

CREATE OR REPLACE FUNCTION fn_detalle_compra_preparar()
RETURNS TRIGGER AS $$
DECLARE
    v_estado VARCHAR(9);
BEGIN
    -- Cambios internos (reparto de gasto, costo, lote asignado) siempre pasan
    IF TG_OP = 'UPDATE' AND (NEW.id_producto, NEW.id_unidad_medida, NEW.cantidad, NEW.importe, NEW.tipo_igv, NEW.es_regalo)
                            IS NOT DISTINCT FROM
                            (OLD.id_producto, OLD.id_unidad_medida, OLD.cantidad, OLD.importe, OLD.tipo_igv, OLD.es_regalo) THEN
        RETURN NEW;
    END IF;
    SELECT estado INTO v_estado FROM compra WHERE id_compra = COALESCE(NEW.id_compra, OLD.id_compra);
    IF v_estado <> 'BORRADOR' THEN
        RAISE EXCEPTION 'La compra % ya está registrada: use Editar para cambiar sus productos',
            COALESCE(NEW.id_compra, OLD.id_compra);
    END IF;
    IF TG_OP = 'DELETE' THEN RETURN OLD; END IF;

    IF NEW.es_regalo THEN NEW.importe := 0; END IF;
    NEW.cantidad_base := NEW.cantidad * fn_factor_unidad(NEW.id_producto, NEW.id_unidad_medida);
    SELECT o_valor, o_impuesto INTO NEW.valor_compra, NEW.impuesto FROM fn_igv_linea(NEW.importe, NEW.tipo_igv);
    NEW.precio_unitario := round(NEW.valor_compra / NEW.cantidad, 6);
    IF TG_OP = 'INSERT' AND NEW.numero_item = 1 THEN
        SELECT COALESCE(MAX(numero_item), 0) + 1 INTO NEW.numero_item FROM detalle_compra WHERE id_compra = NEW.id_compra;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_detalle_compra_preparar
BEFORE INSERT OR UPDATE OR DELETE ON detalle_compra
FOR EACH ROW EXECUTE FUNCTION fn_detalle_compra_preparar();

CREATE OR REPLACE FUNCTION fn_detalle_orden_preparar()
RETURNS TRIGGER AS $$
BEGIN
    IF (SELECT estado FROM orden_compra WHERE id_orden_compra = NEW.id_orden_compra) <> 'PENDIENTE' THEN
        RAISE EXCEPTION 'La orden % ya no se puede editar', NEW.id_orden_compra;
    END IF;
    SELECT o_valor, o_impuesto INTO NEW.valor_compra, NEW.impuesto FROM fn_igv_linea(NEW.importe, NEW.tipo_igv);
    NEW.precio_unitario := round(NEW.valor_compra / NEW.cantidad, 6);
    IF TG_OP = 'INSERT' AND NEW.numero_item = 1 THEN
        SELECT COALESCE(MAX(numero_item), 0) + 1 INTO NEW.numero_item
        FROM detalle_orden_compra WHERE id_orden_compra = NEW.id_orden_compra;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_detalle_orden_preparar
BEFORE INSERT OR UPDATE ON detalle_orden_compra
FOR EACH ROW EXECUTE FUNCTION fn_detalle_orden_preparar();

-- ---------------------------------------------------------------------
-- 9. TOTALES
-- ---------------------------------------------------------------------

-- Suma líneas y gastos; reparte los gastos entre las líneas (por valor,
-- sin regalos) y calcula el costo unitario que irá al kardex.
CREATE OR REPLACE FUNCTION fn_compra_recalcular(p_id_compra INT)
RETURNS VOID AS $$
DECLARE
    c          compra%ROWTYPE;
    v_valor    NUMERIC(14,4);
    v_igv      NUMERIC(14,4);
    v_gastos   NUMERIC(14,2);
    v_ultimo   INT;
BEGIN
    SELECT * INTO c FROM compra WHERE id_compra = p_id_compra;
    SELECT COALESCE(SUM(valor_compra), 0), COALESCE(SUM(impuesto), 0)
      INTO v_valor, v_igv FROM detalle_compra WHERE id_compra = p_id_compra;
    SELECT COALESCE(SUM(monto), 0) INTO v_gastos FROM gasto_compra WHERE id_compra = p_id_compra;

    -- Reparto del gasto (la última línea se queda con el redondeo)
    IF c.estado = 'BORRADOR' THEN
        UPDATE detalle_compra d
           SET gasto = CASE WHEN v_valor > 0 AND NOT d.es_regalo
                            THEN round(v_gastos * d.valor_compra / v_valor, 4) ELSE 0 END
         WHERE d.id_compra = p_id_compra;
        SELECT id_detalle_compra INTO v_ultimo FROM detalle_compra
        WHERE id_compra = p_id_compra AND NOT es_regalo ORDER BY numero_item DESC LIMIT 1;
        UPDATE detalle_compra
           SET gasto = gasto + v_gastos - (SELECT SUM(gasto) FROM detalle_compra WHERE id_compra = p_id_compra)
         WHERE id_detalle_compra = v_ultimo;
        UPDATE detalle_compra d
           SET costo_unitario = round((d.valor_compra + d.gasto) * c.tipo_cambio / d.cantidad_base, 6)
         WHERE d.id_compra = p_id_compra;
    END IF;

    UPDATE compra
       SET subtotal     = COALESCE(subtotal_manual, round(v_valor, 2)),
           igv          = round(v_igv, 2),
           total_gastos = v_gastos,
           total        = COALESCE(subtotal_manual, round(v_valor, 2)) + round(v_igv, 2) + v_gastos
     WHERE id_compra = p_id_compra;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION fn_orden_compra_recalcular()
RETURNS TRIGGER AS $$
DECLARE
    v_id INT := COALESCE(NEW.id_orden_compra, OLD.id_orden_compra);
BEGIN
    UPDATE orden_compra o
       SET subtotal = s.valor, igv = s.igv, total = s.valor + s.igv
      FROM (SELECT round(COALESCE(SUM(valor_compra), 0), 2) AS valor, round(COALESCE(SUM(impuesto), 0), 2) AS igv
            FROM detalle_orden_compra WHERE id_orden_compra = v_id) s
     WHERE o.id_orden_compra = v_id;
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_orden_compra_recalcular
AFTER INSERT OR UPDATE OR DELETE ON detalle_orden_compra
FOR EACH ROW EXECUTE FUNCTION fn_orden_compra_recalcular();

-- Amortizado y estado salen de pago_compra (sin movimientos eliminados)
CREATE OR REPLACE FUNCTION fn_compra_actualizar_pagado(p_id_compra INT)
RETURNS VOID AS $$
DECLARE
    v_pagado NUMERIC(14,2);
    c        compra%ROWTYPE;
BEGIN
    IF p_id_compra IS NULL THEN RETURN; END IF;
    SELECT COALESCE(SUM(pc.monto), 0) INTO v_pagado
    FROM pago_compra pc
    JOIN movimiento_financiero m ON m.id_movimiento_financiero = pc.id_movimiento_financiero
    WHERE pc.id_compra = p_id_compra AND NOT m.eliminado;

    UPDATE compra
       SET monto_pagado = v_pagado,
           estado = CASE WHEN estado IN ('BORRADOR','ELIMINADO') THEN estado
                         WHEN v_pagado >= total THEN 'PAGADO'
                         ELSE 'PENDIENTE' END
     WHERE id_compra = p_id_compra
    RETURNING * INTO c;

    IF c.estado NOT IN ('BORRADOR','ELIMINADO') AND v_pagado > c.total THEN
        RAISE EXCEPTION 'Los pagos (%) superan el total (%) de la compra %', v_pagado, c.total, p_id_compra;
    END IF;
END;
$$ LANGUAGE plpgsql;

-- Valida cada vínculo pago-compra y actualiza la compra
CREATE OR REPLACE FUNCTION fn_pago_compra_validar()
RETURNS TRIGGER AS $$
DECLARE
    m  movimiento_financiero%ROWTYPE;
    c  compra%ROWTYPE;
BEGIN
    IF TG_OP IN ('INSERT','UPDATE') THEN
        SELECT * INTO m FROM movimiento_financiero WHERE id_movimiento_financiero = NEW.id_movimiento_financiero;
        SELECT * INTO c FROM compra WHERE id_compra = NEW.id_compra;
        IF m.es_ingreso THEN
            RAISE EXCEPTION 'Solo un gasto (egreso) puede pagar una compra';
        END IF;
        IF c.estado IN ('BORRADOR','ELIMINADO') THEN
            RAISE EXCEPTION 'La compra % está en estado %: no recibe pagos', c.id_compra, c.estado;
        END IF;
        IF m.id_proveedor IS NOT NULL AND m.id_proveedor <> c.id_proveedor THEN
            RAISE EXCEPTION 'El gasto es de otro proveedor que la compra %', c.id_compra;
        END IF;
        IF (SELECT SUM(monto) FROM pago_compra WHERE id_movimiento_financiero = m.id_movimiento_financiero) > m.monto THEN
            RAISE EXCEPTION 'Lo asociado a compras supera el monto del gasto (%)', m.monto;
        END IF;
        PERFORM fn_compra_actualizar_pagado(NEW.id_compra);
    END IF;
    IF TG_OP IN ('UPDATE','DELETE') THEN
        PERFORM fn_compra_actualizar_pagado(OLD.id_compra);
    END IF;
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_pago_compra_validar
AFTER INSERT OR UPDATE OR DELETE ON pago_compra
FOR EACH ROW EXECUTE FUNCTION fn_pago_compra_validar();

-- Borrar (eliminar) un gasto desde Caja/Bancos o desde la pestaña Pagos
-- devuelve la deuda a la compra.
CREATE OR REPLACE FUNCTION fn_movimiento_compra_pagado()
RETURNS TRIGGER AS $$
DECLARE
    r RECORD;
BEGIN
    IF NEW.eliminado IS DISTINCT FROM OLD.eliminado OR NEW.monto IS DISTINCT FROM OLD.monto THEN
        FOR r IN SELECT id_compra FROM pago_compra WHERE id_movimiento_financiero = NEW.id_movimiento_financiero LOOP
            PERFORM fn_compra_actualizar_pagado(r.id_compra);
        END LOOP;
    END IF;
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER tg_movimiento_compra_pagado
AFTER UPDATE ON movimiento_financiero
FOR EACH ROW EXECUTE FUNCTION fn_movimiento_compra_pagado();

-- ---------------------------------------------------------------------
-- 10. STOCK: líneas al kardex (origen COMPRA) y precios
-- ---------------------------------------------------------------------

-- p_revertir = TRUE hace la salida inversa (Editar / Eliminar compra)
CREATE OR REPLACE FUNCTION fn_compra_kardex(p_id_compra INT, p_revertir BOOLEAN DEFAULT FALSE)
RETURNS VOID AS $$
DECLARE
    c       compra%ROWTYPE;
    d       detalle_compra%ROWTYPE;
    v_prov  VARCHAR(200);
    v_lote  INT;
BEGIN
    SELECT * INTO c FROM compra WHERE id_compra = p_id_compra;
    SELECT razon_social INTO v_prov FROM proveedor WHERE id_proveedor = c.id_proveedor;
    IF c.stock_aplicado = NOT p_revertir THEN RETURN; END IF;   -- ya está así

    FOR d IN SELECT * FROM detalle_compra WHERE id_compra = p_id_compra ORDER BY numero_item LOOP
        v_lote := d.id_producto_lote;
        IF d.codigo_lote IS NOT NULL THEN
            INSERT INTO producto_lote (id_producto, id_almacen, codigo_lote, fecha_vencimiento, cantidad)
            VALUES (d.id_producto, c.id_almacen, d.codigo_lote, d.fecha_vencimiento,
                    CASE WHEN p_revertir THEN -d.cantidad_base ELSE d.cantidad_base END)
            ON CONFLICT (id_producto, id_almacen, codigo_lote) DO UPDATE
               SET cantidad = producto_lote.cantidad + EXCLUDED.cantidad,
                   fecha_vencimiento = COALESCE(EXCLUDED.fecha_vencimiento, producto_lote.fecha_vencimiento)
            RETURNING id_producto_lote INTO v_lote;
        END IF;

        INSERT INTO kardex (id_producto, id_almacen, id_producto_lote, fecha_hora, tipo_movimiento, origen, id_origen,
                            descripcion, cantidad, precio_compra)
        VALUES (d.id_producto, c.id_almacen, v_lote,
                CASE WHEN p_revertir THEN now() ELSE c.fecha_compra + localtime END,
                CASE WHEN p_revertir THEN 'S' ELSE 'E' END, 'COMPRA', p_id_compra,
                CASE WHEN p_revertir THEN 'REVERSIÓN DE COMPRA ' ELSE 'INGRESO POR COMPRA ' END
                    || COALESCE(c.numero_documento, '#' || p_id_compra) || ' - ' || v_prov,
                d.cantidad_base, d.costo_unitario);

        IF NOT p_revertir THEN
            UPDATE detalle_compra SET id_producto_lote = v_lote WHERE id_detalle_compra = d.id_detalle_compra;
        END IF;
    END LOOP;

    UPDATE compra SET stock_aplicado = NOT p_revertir WHERE id_compra = p_id_compra;
END;
$$ LANGUAGE plpgsql;

-- Último precio de compra, historial por proveedor y precios de venta nuevos
CREATE OR REPLACE FUNCTION fn_compra_actualizar_precios(p_id_compra INT)
RETURNS VOID AS $$
DECLARE
    c  compra%ROWTYPE;
    r  RECORD;
BEGIN
    SELECT * INTO c FROM compra WHERE id_compra = p_id_compra;
    FOR r IN SELECT * FROM detalle_compra WHERE id_compra = p_id_compra AND NOT es_regalo LOOP
        INSERT INTO producto_historial_precio (id_producto, id_proveedor, fecha, precio_compra)
        VALUES (r.id_producto, c.id_proveedor, c.fecha_compra,
                round(r.valor_compra * c.tipo_cambio / r.cantidad_base, 4));
        UPDATE producto
           SET precio_compra = round(r.valor_compra * c.tipo_cambio / r.cantidad_base, 4),
               precio_venta  = COALESCE(r.precio_venta, precio_venta)
         WHERE id_producto = r.id_producto;
    END LOOP;
    -- Precios por presentación (SACO 91) cambiados en el modal "Precios de venta"
    INSERT INTO producto_precio_unidad (id_producto, id_unidad_medida, id_almacen, cantidad, precio_venta)
    SELECT d.id_producto, pu.id_unidad_medida, NULL, fn_factor_unidad(d.id_producto, pu.id_unidad_medida), pu.precio_venta
    FROM detalle_compra_precio_unidad pu
    JOIN detalle_compra d ON d.id_detalle_compra = pu.id_detalle_compra
    WHERE d.id_compra = p_id_compra
    ON CONFLICT (id_producto, id_unidad_medida, id_almacen) DO UPDATE SET precio_venta = EXCLUDED.precio_venta;
END;
$$ LANGUAGE plpgsql;

-- ---------------------------------------------------------------------
-- 11. ACCIONES DE COMPRA
-- ---------------------------------------------------------------------

-- "Pagar compra" / "Amortizar" / gasto de Caja con "Asociar compra".
-- p_montos NULL = paga el restante de cada compra. p_id_cuenta NULL = CAJA
-- CHICA (efectivo de la caja abierta del usuario).
CREATE OR REPLACE FUNCTION fn_compra_registrar_pago(
    p_compras         INT[],
    p_montos          NUMERIC[]   DEFAULT NULL,
    p_id_metodo_pago  INT         DEFAULT 1,
    p_id_cuenta       INT         DEFAULT NULL,
    p_fecha           TIMESTAMPTZ DEFAULT now(),
    p_id_concepto     INT         DEFAULT 23,          -- Costo de la mercancía vendida
    p_glosa           TEXT        DEFAULT NULL,
    p_descripcion     TEXT        DEFAULT NULL,
    p_archivo         VARCHAR     DEFAULT NULL,
    p_id_usuario      INT         DEFAULT NULL)
RETURNS INT AS $$
DECLARE
    v_montos   NUMERIC[] := p_montos;
    v_total    NUMERIC(14,2);
    v_id       INT;
    c          compra%ROWTYPE;
    v_prov     INT;
    v_docs     TEXT;
    i          INT;
BEGIN
    IF p_compras IS NULL OR cardinality(p_compras) = 0 THEN
        RAISE EXCEPTION 'Seleccione al menos una compra';
    END IF;
    IF (SELECT COUNT(DISTINCT id_proveedor) FROM compra WHERE id_compra = ANY(p_compras)) > 1 THEN
        RAISE EXCEPTION 'Las compras asociadas deben ser del mismo proveedor';
    END IF;
    IF v_montos IS NULL THEN
        SELECT array_agg(saldo_pendiente ORDER BY ord) INTO v_montos
        FROM unnest(p_compras) WITH ORDINALITY AS u(id, ord) JOIN compra ON id_compra = u.id;
    END IF;
    IF cardinality(v_montos) <> cardinality(p_compras) THEN
        RAISE EXCEPTION 'Indique un monto por cada compra';
    END IF;
    SELECT SUM(x) INTO v_total FROM unnest(v_montos) x;
    IF v_total <= 0 THEN RAISE EXCEPTION 'El monto a pagar debe ser mayor a cero'; END IF;
    IF p_id_cuenta IS NULL AND NOT EXISTS (SELECT 1 FROM caja WHERE id_usuario = p_id_usuario AND estado = 'ABIERTA') THEN
        RAISE EXCEPTION 'Para pagar con CAJA CHICA el usuario debe tener una caja abierta';
    END IF;

    SELECT * INTO c FROM compra WHERE id_compra = p_compras[1];
    v_prov := c.id_proveedor;
    SELECT string_agg(COALESCE(numero_documento, '#' || id_compra), ', ') INTO v_docs
    FROM compra WHERE id_compra = ANY(p_compras);

    INSERT INTO movimiento_financiero (es_ingreso, id_cuenta, id_concepto, id_metodo_pago, id_moneda, tipo_cambio,
                                       monto, fecha, id_proveedor, glosa, descripcion, id_compra, id_usuario,
                                       archivo_adjunto)
    VALUES (FALSE, p_id_cuenta, p_id_concepto, p_id_metodo_pago, c.id_moneda, c.tipo_cambio,
            v_total, p_fecha::timestamp, v_prov, p_glosa,
            COALESCE(p_descripcion, 'Pago al proveedor ' || (SELECT razon_social FROM proveedor WHERE id_proveedor = v_prov)
                                    || ' del comprobante ' || v_docs),
            CASE WHEN cardinality(p_compras) = 1 THEN p_compras[1] END,
            p_id_usuario, p_archivo)          -- el RE y la caja los pone Caja
    RETURNING id_movimiento_financiero INTO v_id;

    FOR i IN 1 .. cardinality(p_compras) LOOP
        IF v_montos[i] > 0 THEN
            IF v_montos[i] > (SELECT saldo_pendiente FROM compra WHERE id_compra = p_compras[i]) THEN
                RAISE EXCEPTION 'El monto % supera el restante de la compra %', v_montos[i], p_compras[i];
            END IF;
            INSERT INTO pago_compra (id_movimiento_financiero, id_compra, monto) VALUES (v_id, p_compras[i], v_montos[i]);
        END IF;
    END LOOP;
    RETURN v_id;
END;
$$ LANGUAGE plpgsql;

-- "Vincular a compra" de un gasto ya registrado en Caja/Bancos
CREATE OR REPLACE FUNCTION fn_compra_vincular_pago(p_id_movimiento INT, p_compras INT[], p_montos NUMERIC[])
RETURNS VOID AS $$
DECLARE
    i INT;
BEGIN
    IF cardinality(p_montos) <> cardinality(p_compras) THEN
        RAISE EXCEPTION 'Indique un monto por cada compra';
    END IF;
    FOR i IN 1 .. cardinality(p_compras) LOOP
        IF p_montos[i] > (SELECT saldo_pendiente FROM compra WHERE id_compra = p_compras[i]) THEN
            RAISE EXCEPTION 'El monto % supera el restante de la compra %', p_montos[i], p_compras[i];
        END IF;
        INSERT INTO pago_compra (id_movimiento_financiero, id_compra, monto) VALUES (p_id_movimiento, p_compras[i], p_montos[i]);
    END LOOP;
    UPDATE movimiento_financiero
       SET id_compra    = CASE WHEN cardinality(p_compras) = 1 THEN p_compras[1] ELSE id_compra END,
           id_proveedor = COALESCE(id_proveedor, (SELECT id_proveedor FROM compra WHERE id_compra = p_compras[1]))
     WHERE id_movimiento_financiero = p_id_movimiento;
END;
$$ LANGUAGE plpgsql;

-- "Guardar": totales, stock al kardex, precios y, si es al contado, el pago.
CREATE OR REPLACE FUNCTION fn_compra_registrar(
    p_id_compra       INT,
    p_id_metodo_pago  INT DEFAULT NULL,
    p_id_cuenta       INT DEFAULT NULL,
    p_id_usuario      INT DEFAULT NULL)
RETURNS VOID AS $$
DECLARE
    c  compra%ROWTYPE;
BEGIN
    SELECT * INTO c FROM compra WHERE id_compra = p_id_compra FOR UPDATE;
    IF c.estado <> 'BORRADOR' THEN
        RAISE EXCEPTION 'La compra % ya está registrada (%)', p_id_compra, c.estado;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM detalle_compra WHERE id_compra = p_id_compra) THEN
        RAISE EXCEPTION 'Agregue al menos un producto a la compra';
    END IF;
    IF c.id_tipo_documento_compra <> 1 AND c.numero_documento IS NULL THEN
        RAISE EXCEPTION 'Ingrese el Nro. Documento';
    END IF;
    IF c.tipo_compra = 'CONTADO' AND c.monto_pagado = 0 AND p_id_metodo_pago IS NULL THEN
        RAISE EXCEPTION 'Cuando se escoge el tipo de compra al contado es obligatorio agregar el pago, de lo contrario escoja a crédito';
    END IF;

    PERFORM fn_compra_recalcular(p_id_compra);
    UPDATE compra SET estado = 'PENDIENTE' WHERE id_compra = p_id_compra;
    PERFORM fn_compra_kardex(p_id_compra);
    PERFORM fn_compra_actualizar_precios(p_id_compra);
    PERFORM fn_compra_actualizar_pagado(p_id_compra);

    IF c.tipo_compra = 'CONTADO' AND p_id_metodo_pago IS NOT NULL
       AND (SELECT saldo_pendiente FROM compra WHERE id_compra = p_id_compra) > 0 THEN
        PERFORM fn_compra_registrar_pago(ARRAY[p_id_compra], NULL, p_id_metodo_pago, p_id_cuenta,
                                         now(), 23, NULL, NULL, NULL, COALESCE(p_id_usuario, c.id_usuario));
    END IF;
END;
$$ LANGUAGE plpgsql;

-- "Editar": saca el stock y vuelve a BORRADOR (los pagos se quedan)
CREATE OR REPLACE FUNCTION fn_compra_editar(p_id_compra INT)
RETURNS VOID AS $$
BEGIN
    IF (SELECT estado FROM compra WHERE id_compra = p_id_compra) NOT IN ('PENDIENTE','PAGADO') THEN
        RAISE EXCEPTION 'Solo se editan compras registradas';
    END IF;
    PERFORM fn_compra_kardex(p_id_compra, TRUE);
    UPDATE compra SET estado = 'BORRADOR', verificado = FALSE, fecha_verificacion = NULL WHERE id_compra = p_id_compra;
END;
$$ LANGUAGE plpgsql;

-- "Verificar"
CREATE OR REPLACE FUNCTION fn_compra_verificar(p_id_compra INT)
RETURNS VOID AS $$
BEGIN
    UPDATE compra SET verificado = TRUE, fecha_verificacion = now()
    WHERE id_compra = p_id_compra AND estado IN ('PENDIENTE','PAGADO');
    IF NOT FOUND THEN RAISE EXCEPTION 'Solo se verifican compras registradas'; END IF;
END;
$$ LANGUAGE plpgsql;

-- "Clonar": nueva compra BORRADOR con los mismos productos y gastos
CREATE OR REPLACE FUNCTION fn_compra_clonar(p_id_compra INT, p_id_usuario INT DEFAULT NULL)
RETURNS INT AS $$
DECLARE
    v_id INT;
BEGIN
    INSERT INTO compra (id_proveedor, tipo_compra, fecha_compra, id_tipo_documento_compra, id_moneda, tipo_cambio,
                        id_almacen, observacion, id_compra_origen, id_usuario)
    SELECT id_proveedor, tipo_compra, CURRENT_DATE, id_tipo_documento_compra, id_moneda, tipo_cambio,
           id_almacen, observacion, id_compra, COALESCE(p_id_usuario, id_usuario)
    FROM compra WHERE id_compra = p_id_compra
    RETURNING id_compra INTO v_id;

    INSERT INTO detalle_compra (id_compra, numero_item, id_producto, id_unidad_medida, cantidad, importe, tipo_igv,
                                es_regalo, precio_venta)
    SELECT v_id, numero_item, id_producto, id_unidad_medida, cantidad, importe, tipo_igv, es_regalo, precio_venta
    FROM detalle_compra WHERE id_compra = p_id_compra ORDER BY numero_item;
    INSERT INTO gasto_compra (id_compra, id_concepto, monto, nota)
    SELECT v_id, id_concepto, monto, nota FROM gasto_compra WHERE id_compra = p_id_compra;
    PERFORM fn_compra_recalcular(v_id);
    RETURN v_id;
END;
$$ LANGUAGE plpgsql;

-- "Cancelar" (anular) / "Borrar Seleccionados": devuelve el stock y anula
-- los pagos que eran solo de esta compra.
CREATE OR REPLACE FUNCTION fn_compra_eliminar(p_id_compra INT)
RETURNS VOID AS $$
DECLARE
    v_movs INT[];
BEGIN
    IF (SELECT estado FROM compra WHERE id_compra = p_id_compra) = 'ELIMINADO' THEN
        RAISE EXCEPTION 'La compra % ya está eliminada', p_id_compra;
    END IF;
    PERFORM fn_compra_kardex(p_id_compra, TRUE);
    UPDATE compra SET estado = 'ELIMINADO', fecha_eliminacion = now() WHERE id_compra = p_id_compra;

    SELECT array_agg(id_movimiento_financiero) INTO v_movs FROM pago_compra WHERE id_compra = p_id_compra;
    DELETE FROM pago_compra WHERE id_compra = p_id_compra;
    UPDATE movimiento_financiero m
       SET eliminado = TRUE, fecha_eliminacion = now()
     WHERE m.id_movimiento_financiero = ANY(v_movs) AND NOT m.eliminado
       AND NOT EXISTS (SELECT 1 FROM pago_compra pc WHERE pc.id_movimiento_financiero = m.id_movimiento_financiero);
    UPDATE orden_compra SET estado = 'PENDIENTE', id_compra = NULL WHERE id_compra = p_id_compra;
    PERFORM fn_compra_actualizar_pagado(p_id_compra);
END;
$$ LANGUAGE plpgsql;

-- ---------------------------------------------------------------------
-- 12. ORDEN DE COMPRA -> COMPRA ("Confirmar")
-- ---------------------------------------------------------------------
CREATE OR REPLACE FUNCTION fn_orden_compra_confirmar(
    p_id_orden                 INT,
    p_tipo_compra              VARCHAR DEFAULT 'CREDITO',
    p_id_tipo_documento_compra INT     DEFAULT 1,
    p_numero_documento         VARCHAR DEFAULT NULL,
    p_id_metodo_pago           INT     DEFAULT NULL,
    p_id_cuenta                INT     DEFAULT NULL,
    p_id_usuario               INT     DEFAULT NULL)
RETURNS INT AS $$
DECLARE
    o     orden_compra%ROWTYPE;
    v_id  INT;
BEGIN
    SELECT * INTO o FROM orden_compra WHERE id_orden_compra = p_id_orden FOR UPDATE;
    IF o.estado <> 'PENDIENTE' THEN
        RAISE EXCEPTION 'La orden % está %', o.numero_comprobante, o.estado;
    END IF;
    INSERT INTO compra (id_proveedor, tipo_compra, fecha_compra, id_tipo_documento_compra, numero_documento, id_moneda,
                        tipo_cambio, id_almacen, observacion, id_orden_compra, id_usuario)
    VALUES (o.id_proveedor, p_tipo_compra, CURRENT_DATE, p_id_tipo_documento_compra, p_numero_documento, o.id_moneda,
            o.tipo_cambio, o.id_almacen, o.observacion, o.id_orden_compra, COALESCE(p_id_usuario, o.id_usuario))
    RETURNING id_compra INTO v_id;

    INSERT INTO detalle_compra (id_compra, numero_item, id_producto, id_unidad_medida, cantidad, importe, tipo_igv,
                                codigo_lote, fecha_vencimiento)
    SELECT v_id, numero_item, id_producto, id_unidad_medida, cantidad, importe, tipo_igv, codigo_lote, fecha_vencimiento
    FROM detalle_orden_compra WHERE id_orden_compra = p_id_orden ORDER BY numero_item;

    PERFORM fn_compra_registrar(v_id, p_id_metodo_pago, p_id_cuenta, p_id_usuario);
    UPDATE orden_compra SET estado = 'CONCRETADO', id_compra = v_id WHERE id_orden_compra = p_id_orden;
    RETURN v_id;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION fn_orden_compra_eliminar(p_id_orden INT)
RETURNS VOID AS $$
BEGIN
    UPDATE orden_compra SET estado = 'ELIMINADO', fecha_eliminacion = now()
    WHERE id_orden_compra = p_id_orden AND estado = 'PENDIENTE';
    IF NOT FOUND THEN RAISE EXCEPTION 'Solo se eliminan órdenes pendientes'; END IF;
END;
$$ LANGUAGE plpgsql;

-- ---------------------------------------------------------------------
-- 13. CRÉDITOS
-- ---------------------------------------------------------------------

-- Monto = restante de los comprobantes (si no es "sin comprobante")
CREATE OR REPLACE FUNCTION fn_credito_compra_recalcular(p_id_credito INT)
RETURNS VOID AS $$
BEGIN
    UPDATE credito_compra cc
       SET monto = (SELECT COALESCE(SUM(c.saldo_pendiente + COALESCE(
                       (SELECT SUM(pc.monto) FROM pago_compra pc
                        JOIN movimiento_financiero m ON m.id_movimiento_financiero = pc.id_movimiento_financiero
                        WHERE pc.id_compra = c.id_compra AND m.id_letra_credito IN
                              (SELECT id_letra_credito FROM letra_credito WHERE id_credito_compra = cc.id_credito_compra)
                          AND NOT m.eliminado), 0)), 0)
                    FROM credito_compra_comprobante x JOIN compra c ON c.id_compra = x.id_compra
                    WHERE x.id_credito_compra = cc.id_credito_compra)
     WHERE cc.id_credito_compra = p_id_credito AND NOT cc.sin_comprobante;
END;
$$ LANGUAGE plpgsql;

-- "Generar": reparte el monto en N letras según el modo de pago
CREATE OR REPLACE FUNCTION fn_credito_generar_letras(p_id_credito INT)
RETURNS VOID AS $$
DECLARE
    cc        credito_compra%ROWTYPE;
    v_cuota   NUMERIC(14,2);
    v_paso    INTERVAL;
    i         INT;
BEGIN
    PERFORM fn_credito_compra_recalcular(p_id_credito);
    SELECT * INTO cc FROM credito_compra WHERE id_credito_compra = p_id_credito;
    IF cc.monto <= 0 THEN RAISE EXCEPTION 'El crédito no tiene monto'; END IF;
    IF EXISTS (SELECT 1 FROM letra_credito WHERE id_credito_compra = p_id_credito AND monto_pagado > 0) THEN
        RAISE EXCEPTION 'El crédito ya tiene letras pagadas';
    END IF;
    DELETE FROM letra_credito WHERE id_credito_compra = p_id_credito;
    v_paso  := CASE cc.modo_pago WHEN 'SEMANAL' THEN INTERVAL '7 days'
                                 WHEN 'QUINCENAL' THEN INTERVAL '15 days' ELSE INTERVAL '1 month' END;
    v_cuota := trunc(cc.monto / cc.numero_letras, 2);
    FOR i IN 1 .. cc.numero_letras LOOP
        INSERT INTO letra_credito (id_credito_compra, numero_letra, fecha_emision, fecha_limite, importe)
        VALUES (p_id_credito, i, cc.fecha_emision, (cc.fecha_emision + v_paso * i)::date,
                CASE WHEN i = cc.numero_letras THEN cc.monto - v_cuota * (cc.numero_letras - 1) ELSE v_cuota END);
    END LOOP;
END;
$$ LANGUAGE plpgsql;

-- Pagar una letra: egreso "Cuentas por pagar - proveedores"; si el crédito
-- tiene comprobantes, amortiza esas compras de la más antigua a la nueva.
CREATE OR REPLACE FUNCTION fn_letra_pagar(
    p_id_letra        INT,
    p_monto           NUMERIC DEFAULT NULL,
    p_id_metodo_pago  INT     DEFAULT 1,
    p_id_cuenta       INT     DEFAULT NULL,
    p_id_usuario      INT     DEFAULT NULL)
RETURNS INT AS $$
DECLARE
    l        letra_credito%ROWTYPE;
    cc       credito_compra%ROWTYPE;
    v_monto  NUMERIC(14,2);
    v_resto  NUMERIC(14,2);
    v_id     INT;
    r        RECORD;
BEGIN
    SELECT * INTO l FROM letra_credito WHERE id_letra_credito = p_id_letra FOR UPDATE;
    SELECT * INTO cc FROM credito_compra WHERE id_credito_compra = l.id_credito_compra;
    v_monto := COALESCE(p_monto, l.importe - l.monto_pagado);
    IF v_monto <= 0 OR v_monto > l.importe - l.monto_pagado THEN
        RAISE EXCEPTION 'Monto inválido para la letra % (restante %)', l.numero_letra, l.importe - l.monto_pagado;
    END IF;

    INSERT INTO movimiento_financiero (es_ingreso, id_cuenta, id_concepto, id_metodo_pago, id_moneda, tipo_cambio, monto,
                                       fecha, id_proveedor, descripcion, id_letra_credito, id_usuario)
    VALUES (FALSE, p_id_cuenta, 42, p_id_metodo_pago, cc.id_moneda, cc.tipo_cambio, v_monto, now(), cc.id_proveedor,
            'Pago de la letra ' || l.numero_letra || ' del crédito ' || cc.id_credito_compra, p_id_letra, p_id_usuario)
    RETURNING id_movimiento_financiero INTO v_id;

    v_resto := v_monto;
    FOR r IN SELECT c.id_compra, c.saldo_pendiente FROM credito_compra_comprobante x
             JOIN compra c ON c.id_compra = x.id_compra
             WHERE x.id_credito_compra = cc.id_credito_compra AND c.saldo_pendiente > 0
             ORDER BY c.fecha_compra, c.id_compra LOOP
        EXIT WHEN v_resto <= 0;
        INSERT INTO pago_compra (id_movimiento_financiero, id_compra, monto)
        VALUES (v_id, r.id_compra, LEAST(v_resto, r.saldo_pendiente));
        v_resto := v_resto - LEAST(v_resto, r.saldo_pendiente);
    END LOOP;

    UPDATE letra_credito SET monto_pagado = monto_pagado + v_monto,
           estado = CASE WHEN monto_pagado + v_monto >= importe THEN 'PAGADO' ELSE 'PENDIENTE' END
     WHERE id_letra_credito = p_id_letra;
    UPDATE credito_compra x
       SET monto_pagado = (SELECT SUM(monto_pagado) FROM letra_credito WHERE id_credito_compra = x.id_credito_compra),
           estado = CASE WHEN NOT EXISTS (SELECT 1 FROM letra_credito WHERE id_credito_compra = x.id_credito_compra
                                          AND estado = 'PENDIENTE') THEN 'PAGADO' ELSE 'PENDIENTE' END
     WHERE x.id_credito_compra = cc.id_credito_compra;
    RETURN v_id;
END;
$$ LANGUAGE plpgsql;

-- ---------------------------------------------------------------------
-- 14. ABASTECIMIENTO
-- ---------------------------------------------------------------------

-- Consumo = salidas del kardex por venta, producción y salidas de almacén.
-- Periodos del rango: meses calendario (mensual/trimestral) o bloques de
-- 7 / 15 días. Ej. MAIZ ENTERO jul-dic: 68,255.48 / 6 = 11,375.91 mínimo,
-- / 24 días = 474.00 diario, óptimo x2 = 22,751.83.
CREATE OR REPLACE FUNCTION fn_abastecimiento_numero_periodos(p_desde DATE, p_hasta DATE, p_periodo VARCHAR)
RETURNS NUMERIC AS $$
    SELECT GREATEST(1, CASE p_periodo
        WHEN 'MENSUAL'    THEN (date_part('year', age(date_trunc('month', p_hasta), date_trunc('month', p_desde))) * 12
                               + date_part('month', age(date_trunc('month', p_hasta), date_trunc('month', p_desde))) + 1)
        WHEN 'TRIMESTRAL' THEN ceil((date_part('year', age(date_trunc('month', p_hasta), date_trunc('month', p_desde))) * 12
                               + date_part('month', age(date_trunc('month', p_hasta), date_trunc('month', p_desde))) + 1) / 3.0)
        WHEN 'QUINCENAL'  THEN ceil((p_hasta - p_desde + 1) / 15.0)
        ELSE                   ceil((p_hasta - p_desde + 1) / 7.0)
    END)::numeric;
$$ LANGUAGE sql IMMUTABLE;

CREATE OR REPLACE FUNCTION fn_abastecimiento(p_desde DATE, p_hasta DATE)
RETURNS TABLE (
    id_producto          INT,
    codigo               VARCHAR,
    producto             VARCHAR,
    unidad               VARCHAR,
    id_proveedor         INT,      -- último proveedor que lo vendió (filtro Proveedor)
    stock                NUMERIC,
    costo_unitario       NUMERIC,
    costo_total          NUMERIC,
    total_consumo        NUMERIC,
    participacion        NUMERIC,
    inventario_minimo    NUMERIC,
    consumo_diario       NUMERIC,
    dias_cobertura       NUMERIC,
    periodos_optimos     NUMERIC,
    inventario_optimo    NUMERIC,
    deficit              NUMERIC,
    valor_a_comprar      NUMERIC) AS $$
    WITH cfg AS (SELECT periodo, dias_disponibles,
                        fn_abastecimiento_numero_periodos(p_desde, p_hasta, periodo) AS n
                 FROM configuracion_abastecimiento),
    consumo AS (SELECT k.id_producto, SUM(k.cantidad) AS cantidad
                FROM kardex k
                WHERE k.tipo_movimiento = 'S' AND k.origen IN ('VENTA','PRODUCCION','SALIDA')
                  AND k.fecha_hora >= p_desde AND k.fecha_hora < p_hasta + 1
                GROUP BY k.id_producto),
    base AS (SELECT p.id_producto, p.codigo_barras, p.descripcion, u.prefijo,
                    (SELECT c.id_proveedor FROM detalle_compra d JOIN compra c ON c.id_compra = d.id_compra
                     WHERE d.id_producto = p.id_producto AND c.estado IN ('PENDIENTE','PAGADO')
                     ORDER BY c.fecha_compra DESC, c.id_compra DESC LIMIT 1)            AS id_proveedor,
                    COALESCE((SELECT SUM(s.cantidad) FROM stock_almacen s WHERE s.id_producto = p.id_producto), 0) AS stock,
                    p.costo_promedio,
                    co.cantidad                                                          AS consumo,
                    COALESCE(pa.periodos_optimos, 2)                                     AS periodos_optimos,
                    co.cantidad / cfg.n                                                  AS minimo,
                    co.cantidad / cfg.n / cfg.dias_disponibles                           AS diario
             FROM producto p
             JOIN consumo co ON co.id_producto = p.id_producto
             JOIN unidad_medida u ON u.id_unidad_medida = p.id_unidad_medida
             LEFT JOIN producto_abastecimiento pa ON pa.id_producto = p.id_producto
             CROSS JOIN cfg
             WHERE p.fecha_eliminacion IS NULL)
    SELECT b.id_producto, b.codigo_barras, b.descripcion, b.prefijo, b.id_proveedor,
           round(b.stock, 2), round(b.costo_promedio, 4), round(b.stock * b.costo_promedio, 2),
           round(b.consumo, 2),
           round(100 * b.consumo / SUM(b.consumo) OVER (), 2),
           round(b.minimo, 2), round(b.diario, 2),
           round(GREATEST(b.stock, 0) / NULLIF(b.diario, 0), 2),
           b.periodos_optimos,
           round(b.minimo * b.periodos_optimos, 2),
           round(LEAST(b.stock - b.minimo * b.periodos_optimos, 0), 2),
           round(-LEAST(b.stock - b.minimo * b.periodos_optimos, 0) * b.costo_promedio, 2)
    FROM base b;
$$ LANGUAGE sql STABLE;

-- Ojo (ver detalle) de "Total consumo": consumo por periodo
CREATE OR REPLACE FUNCTION fn_abastecimiento_periodos(p_id_producto INT, p_desde DATE, p_hasta DATE)
RETURNS TABLE (inicio DATE, periodo TEXT, consumo NUMERIC) AS $$
    SELECT date_trunc(CASE cfg.periodo WHEN 'MENSUAL' THEN 'month' WHEN 'TRIMESTRAL' THEN 'quarter' ELSE 'week' END,
                      k.fecha_hora)::date,
           CASE WHEN cfg.periodo = 'TRIMESTRAL' THEN 'Trimestre ' || extract(quarter FROM k.fecha_hora) || ' ' || extract(year FROM k.fecha_hora)
                WHEN cfg.periodo = 'MENSUAL' THEN (ARRAY['Enero','Febrero','Marzo','Abril','Mayo','Junio','Julio','Agosto',
                     'Septiembre','Octubre','Noviembre','Diciembre'])[extract(month FROM k.fecha_hora)::int] || ' ' || extract(year FROM k.fecha_hora)
                ELSE 'Semana del ' || to_char(date_trunc('week', k.fecha_hora), 'DD-MM-YYYY') END,
           round(SUM(k.cantidad), 2)
    FROM kardex k CROSS JOIN configuracion_abastecimiento cfg
    WHERE k.id_producto = p_id_producto AND k.tipo_movimiento = 'S' AND k.origen IN ('VENTA','PRODUCCION','SALIDA')
      AND k.fecha_hora >= p_desde AND k.fecha_hora < p_hasta + 1
    GROUP BY 1, 2
    ORDER BY 1 DESC;
$$ LANGUAGE sql STABLE;

-- "G. Orden de compra": OC con lo que falta de los productos marcados
CREATE OR REPLACE FUNCTION fn_abastecimiento_generar_orden(
    p_productos     INT[],
    p_id_proveedor  INT,
    p_desde         DATE,
    p_hasta         DATE,
    p_id_almacen    INT DEFAULT 4,
    p_id_usuario    INT DEFAULT NULL)
RETURNS INT AS $$
DECLARE
    v_id INT;
BEGIN
    IF NOT EXISTS (SELECT 1 FROM fn_abastecimiento(p_desde, p_hasta) a
                   WHERE a.id_producto = ANY(p_productos) AND a.deficit < 0) THEN
        RAISE EXCEPTION 'Los productos seleccionados no tienen déficit';
    END IF;
    INSERT INTO orden_compra (id_proveedor, id_almacen, observacion, id_usuario)
    VALUES (p_id_proveedor, p_id_almacen, 'Generada desde Abastecimiento ' || p_desde || ' al ' || p_hasta, p_id_usuario)
    RETURNING id_orden_compra INTO v_id;
    INSERT INTO detalle_orden_compra (id_orden_compra, numero_item, id_producto, id_unidad_medida, cantidad, importe)
    SELECT v_id, row_number() OVER (ORDER BY a.valor_a_comprar DESC), a.id_producto, p.id_unidad_medida,
           -a.deficit, a.valor_a_comprar
    FROM fn_abastecimiento(p_desde, p_hasta) a JOIN producto p ON p.id_producto = a.id_producto
    WHERE a.id_producto = ANY(p_productos) AND a.deficit < 0;
    RETURN v_id;
END;
$$ LANGUAGE plpgsql;

-- ---------------------------------------------------------------------
-- 15. VISTAS
-- ---------------------------------------------------------------------

-- Lista de compras y cabecera del detalle
CREATE OR REPLACE VIEW v_compra AS
SELECT c.id_compra,
       pr.razon_social,
       pr.numero_documento                         AS documento_proveedor,
       td.nombre                                   AS tipo_documento,
       c.numero_documento,
       c.tipo_compra,
       c.fecha_compra,
       c.guias_remision,
       mo.nombre                                   AS moneda,
       c.tipo_cambio,
       c.subtotal, c.igv, c.total_gastos, c.total,
       c.monto_pagado                              AS amortizado,
       c.saldo_pendiente                           AS restante,
       c.estado,
       CASE WHEN c.estado IN ('PENDIENTE','PAGADO') AND NOT c.verificado THEN 'POR VERIFICAR' END AS verificacion,
       c.verificado,
       c.observacion,
       c.fecha_vencimiento,
       c.archivo_adjunto,
       a.nombre                                    AS ubicacion,
       oc.numero_comprobante                       AS orden_compra,
       u.nombre                                    AS usuario,
       c.fecha_registro
FROM compra c
JOIN proveedor pr               ON pr.id_proveedor = c.id_proveedor
JOIN tipo_documento_compra td   ON td.id_tipo_documento_compra = c.id_tipo_documento_compra
JOIN moneda mo                  ON mo.id_moneda = c.id_moneda
JOIN almacen a                  ON a.id_almacen = c.id_almacen
LEFT JOIN orden_compra oc       ON oc.id_orden_compra = c.id_orden_compra
LEFT JOIN usuario u             ON u.id_usuario = c.id_usuario;

-- Pestaña Productos
CREATE OR REPLACE VIEW v_compra_detalle AS
SELECT d.id_compra,
       d.numero_item,
       p.descripcion                     AS producto,
       p.codigo_barras,
       COALESCE(d.codigo_lote, pl.codigo_lote) AS lote,
       d.fecha_vencimiento,
       d.cantidad,
       um.prefijo                        AS unidad,
       d.precio_unitario                 AS precio,
       d.impuesto,
       d.importe,
       d.tipo_igv,
       d.gasto,
       d.costo_unitario,
       d.es_regalo,
       d.precio_venta
FROM detalle_compra d
JOIN producto p          ON p.id_producto = d.id_producto
JOIN unidad_medida um    ON um.id_unidad_medida = d.id_unidad_medida
LEFT JOIN producto_lote pl ON pl.id_producto_lote = d.id_producto_lote;

-- Pestaña Pagos (y "Pagos asociados" de Cuenta por pagar)
CREATE OR REPLACE VIEW v_compra_pago AS
SELECT pc.id_compra,
       m.id_movimiento_financiero,
       m.numero_recibo                    AS numero_gasto,
       m.descripcion,
       m.fecha,
       COALESCE(cf.nombre, 'CAJA CHICA')  AS metodo_pago,     -- Negosy muestra la cuenta (CAJA GENERAL)
       mp.nombre                          AS forma_pago,
       pc.monto,
       m.monto                            AS monto_gasto,
       COALESCE(m.archivo_adjunto, 'No adjuntado') AS documento,
       m.id_caja
FROM pago_compra pc
JOIN movimiento_financiero m   ON m.id_movimiento_financiero = pc.id_movimiento_financiero
JOIN metodo_pago mp            ON mp.id_metodo_pago = m.id_metodo_pago
LEFT JOIN cuenta_financiera cf ON cf.id_cuenta = m.id_cuenta
WHERE NOT m.eliminado;

-- Pestaña Gastos
CREATE OR REPLACE VIEW v_compra_gasto AS
SELECT g.id_compra, co.nombre AS concepto, g.nota AS descripcion, g.monto
FROM gasto_compra g JOIN concepto co ON co.id_concepto = g.id_concepto;

-- Cuenta por pagar (filtros PENDIENTES / PAGADAS / TODOS y moneda)
CREATE OR REPLACE VIEW v_cuenta_por_pagar AS
SELECT c.id_compra,
       c.id_proveedor,
       pr.razon_social                     AS proveedor,
       c.fecha_compra                      AS fecha,
       CASE WHEN c.id_tipo_documento_compra = 1 THEN NULL
            ELSE td.nombre || ' ' || c.numero_documento END AS comprobante,
       c.fecha_vencimiento                 AS vencimiento,
       c.id_moneda,
       mo.nombre                           AS moneda,
       c.total,
       c.monto_pagado                      AS amortizado,
       c.saldo_pendiente                   AS restante,
       CASE WHEN c.saldo_pendiente > 0 THEN 'PENDIENTE' ELSE 'PAGADA' END AS situacion,
       c.fecha_vencimiento < CURRENT_DATE AND c.saldo_pendiente > 0      AS vencida
FROM compra c
JOIN proveedor pr             ON pr.id_proveedor = c.id_proveedor
JOIN tipo_documento_compra td ON td.id_tipo_documento_compra = c.id_tipo_documento_compra
JOIN moneda mo                ON mo.id_moneda = c.id_moneda
WHERE c.estado IN ('PENDIENTE','PAGADO');

-- Pestaña "Compras" del gasto en Caja (lo que pagó cada egreso)
CREATE OR REPLACE VIEW v_movimiento_compra AS
SELECT pc.id_movimiento_financiero,
       c.id_compra,
       pr.razon_social          AS proveedor,
       c.fecha_compra           AS fecha,
       c.numero_documento       AS comprobante,
       c.total,
       c.monto_pagado           AS amortizado,
       c.saldo_pendiente        AS restante,
       pc.monto                 AS monto_pagado
FROM pago_compra pc
JOIN compra c     ON c.id_compra = pc.id_compra
JOIN proveedor pr ON pr.id_proveedor = c.id_proveedor;

-- Órdenes de compra (Activos / Eliminados)
CREATE OR REPLACE VIEW v_orden_compra AS
SELECT o.id_orden_compra,
       o.numero_comprobante,
       pr.razon_social          AS proveedor,
       o.fecha_orden,
       mo.nombre                AS moneda,
       o.tipo_cambio,
       o.subtotal, o.igv, o.total,
       o.estado,
       o.estado <> 'ELIMINADO'  AS activo,
       a.nombre                 AS ubicacion,
       o.observacion,
       c.numero_documento       AS compra_asociada,
       o.id_compra
FROM orden_compra o
JOIN proveedor pr ON pr.id_proveedor = o.id_proveedor
JOIN moneda mo    ON mo.id_moneda = o.id_moneda
JOIN almacen a    ON a.id_almacen = o.id_almacen
LEFT JOIN compra c ON c.id_compra = o.id_compra;

CREATE OR REPLACE VIEW v_credito_compra AS
SELECT cc.id_credito_compra,
       cc.asignar_a,
       COALESCE(pr.razon_social, ef.nombre) AS acreedor,
       cc.sin_comprobante,
       (SELECT string_agg(COALESCE(c.numero_documento, '#' || c.id_compra), ', ')
        FROM credito_compra_comprobante x JOIN compra c ON c.id_compra = x.id_compra
        WHERE x.id_credito_compra = cc.id_credito_compra) AS comprobantes,
       cc.monto, cc.monto_pagado, cc.monto - cc.monto_pagado AS restante,
       cc.fecha_emision, cc.modo_pago, cc.tipo_letra, cc.numero_letras,
       (SELECT MIN(fecha_limite) FROM letra_credito l
        WHERE l.id_credito_compra = cc.id_credito_compra AND l.estado = 'PENDIENTE') AS proxima_fecha_limite,
       cc.estado
FROM credito_compra cc
LEFT JOIN proveedor pr          ON pr.id_proveedor = cc.id_proveedor
LEFT JOIN entidad_financiera ef ON ef.id_entidad_financiera = cc.id_entidad_financiera;

COMMIT;

-- ---------------------------------------------------------------------
-- NOTAS DE MIGRACIÓN
--  * Compras de Negosy: estado Pagado/Pendiente/Eliminado -> PAGADO /
--    PENDIENTE / ELIMINADO, con stock_aplicado = TRUE (su stock ya está en
--    el kardex migrado: no llamar fn_compra_registrar). "Por verificar" ->
--    verificado = FALSE; las demás TRUE.
--  * Cada pago (Nro. de gasto 001-00001202) se migra como movimiento
--    egreso + una fila en pago_compra por cada compra que amortiza.
--  * Órdenes OC01-00000001..8 con estado CONCRETADO e id_compra de la
--    "Compra asociada". La secuencia arranca en 9.
--  * Abastecimiento: costo = producto.costo_promedio; consumo = salidas
--    del kardex por VENTA, PRODUCCION y SALIDA.
-- ---------------------------------------------------------------------
