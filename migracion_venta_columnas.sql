-- Migración: Agregar columnas faltantes a las tablas venta y cuota_venta
-- Ejecutar en la base de datos NutriNor antes de reiniciar el backend.

-- 1. Columnas faltantes en venta
ALTER TABLE venta
    ADD COLUMN IF NOT EXISTS igv_incluido  BOOLEAN    NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS tipo_impresion VARCHAR(6) NOT NULL DEFAULT 'A4'
        CHECK (tipo_impresion IN ('A4','TICKET'));

-- 2. Columna faltante en cuota_venta (el backend la requiere para marcar cuotas pagadas)
ALTER TABLE cuota_venta
    ADD COLUMN IF NOT EXISTS pagado BOOLEAN NOT NULL DEFAULT FALSE;
