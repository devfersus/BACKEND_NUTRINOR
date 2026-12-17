-- Correcciones 17/12/2026 (parte 2)
BEGIN;
-- N3: columnas que el sistema pedía y la tabla no tenía
ALTER TABLE producto ADD COLUMN IF NOT EXISTS stock_maximo    numeric(12,4);
ALTER TABLE producto ADD COLUMN IF NOT EXISTS id_unidad_sunat varchar(5);
COMMIT;
