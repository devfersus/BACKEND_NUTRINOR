-- ============================================================
-- Fix: Alinear tablas Bancos con el dominio EF Core
-- Basado en columnas existentes detectadas por diagnóstico
-- ============================================================

-- ═══════════════════════════════════════════════════════════
-- 1. moneda → agregar columna activo (faltante)
-- ═══════════════════════════════════════════════════════════
ALTER TABLE moneda ADD COLUMN IF NOT EXISTS activo BOOLEAN NOT NULL DEFAULT TRUE;

-- ═══════════════════════════════════════════════════════════
-- 2. cuenta_financiera → renombrar saldo → saldo_actual
-- ═══════════════════════════════════════════════════════════
DO $$ BEGIN
    ALTER TABLE cuenta_financiera RENAME COLUMN saldo TO saldo_actual;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE 'cuenta_financiera.saldo: ya renombrada o no existe, omitiendo.';
END $$;

-- ═══════════════════════════════════════════════════════════
-- 3. billetera_digital → renombrar PK + agregar columnas
-- ═══════════════════════════════════════════════════════════
-- 3a. id_billetera → id_billetera_digital
DO $$ BEGIN
    ALTER TABLE billetera_digital RENAME COLUMN id_billetera TO id_billetera_digital;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE 'billetera_digital.id_billetera: ya renombrada o no existe, omitiendo.';
END $$;

-- 3b. Columnas faltantes
ALTER TABLE billetera_digital
    ADD COLUMN IF NOT EXISTS numero_celular VARCHAR(15) NOT NULL DEFAULT '',
    ADD COLUMN IF NOT EXISTS titular        VARCHAR(120);

-- ═══════════════════════════════════════════════════════════
-- 4. transferencia → agregar id_usuario
-- ═══════════════════════════════════════════════════════════
ALTER TABLE transferencia ADD COLUMN IF NOT EXISTS id_usuario INT;

-- ═══════════════════════════════════════════════════════════
-- 5. conciliacion → agregar columnas del dominio EF Core
--    La tabla existente tiene estructura diferente;
--    se agregan las columnas necesarias sin borrar las viejas.
-- ═══════════════════════════════════════════════════════════
-- 5a. Columnas nuevas
ALTER TABLE conciliacion
    ADD COLUMN IF NOT EXISTS fecha_inicio   DATE,
    ADD COLUMN IF NOT EXISTS fecha_fin      DATE,
    ADD COLUMN IF NOT EXISTS saldo_banco    NUMERIC(14,2),
    ADD COLUMN IF NOT EXISTS saldo_sistema  NUMERIC(14,2),
    ADD COLUMN IF NOT EXISTS estado         VARCHAR(10) DEFAULT 'PENDIENTE',
    ADD COLUMN IF NOT EXISTS id_usuario     INT;

-- 5b. Backfill desde columnas viejas (si existen)
DO $$ BEGIN
    UPDATE conciliacion
       SET fecha_inicio  = fecha::date,
           fecha_fin     = fecha::date
     WHERE fecha_inicio IS NULL;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE 'conciliacion.fecha no existe, saltando backfill de fechas.';
END $$;

DO $$ BEGIN
    UPDATE conciliacion
       SET saldo_banco   = COALESCE(saldo_final,   0),
           saldo_sistema = COALESCE(saldo_inicial, 0)
     WHERE saldo_banco IS NULL;
EXCEPTION WHEN undefined_column THEN
    RAISE NOTICE 'conciliacion.saldo_final/saldo_inicial no existen, saltando backfill.';
END $$;

-- 5c. SET NOT NULL con manejo de errores
DO $$ BEGIN
    ALTER TABLE conciliacion ALTER COLUMN fecha_inicio  SET NOT NULL;
    ALTER TABLE conciliacion ALTER COLUMN fecha_fin     SET NOT NULL;
    ALTER TABLE conciliacion ALTER COLUMN saldo_banco   SET NOT NULL;
    ALTER TABLE conciliacion ALTER COLUMN saldo_sistema SET NOT NULL;
    ALTER TABLE conciliacion ALTER COLUMN estado        SET NOT NULL;
EXCEPTION WHEN OTHERS THEN
    RAISE NOTICE 'No se pudo SET NOT NULL en conciliacion: %', SQLERRM;
END $$;

-- 5d. CHECK en estado
ALTER TABLE conciliacion DROP CONSTRAINT IF EXISTS ck_conciliacion_estado;
DO $$ BEGIN
    ALTER TABLE conciliacion
        ADD CONSTRAINT ck_conciliacion_estado
            CHECK (estado IN ('PENDIENTE','COMPLETADA'));
EXCEPTION WHEN duplicate_table THEN
    RAISE NOTICE 'ck_conciliacion_estado ya existe, omitiendo.';
END $$;

-- 5e. Recrear diferencia como GENERATED (saldo_banco - saldo_sistema)
--     Primero hay que soltar la columna existente (que era regular, no computed)
ALTER TABLE conciliacion DROP COLUMN IF EXISTS diferencia;
DO $$ BEGIN
    ALTER TABLE conciliacion
        ADD COLUMN diferencia NUMERIC(14,2)
            GENERATED ALWAYS AS (saldo_banco - saldo_sistema) STORED;
EXCEPTION WHEN duplicate_column THEN
    RAISE NOTICE 'conciliacion.diferencia ya existe como GENERATED, omitiendo.';
END $$;

-- ═══════════════════════════════════════════════════════════
-- FIN
-- ═══════════════════════════════════════════════════════════
SELECT 'Fix tablas Bancos completado.' AS resultado;
