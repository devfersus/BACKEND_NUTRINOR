-- ============================================================
-- Fix: CHECK constraint en solicitud_traslado.estado
-- La migración anterior usó 'APROBADA','RECHAZADA','COMPLETADA'
-- pero el dominio C# usa 'APROBADO','RECHAZADO','COMPLETADO'
-- ============================================================

-- 1. Eliminar constraints existentes (cualquier nombre)
ALTER TABLE solicitud_traslado DROP CONSTRAINT IF EXISTS solicitud_traslado_estado_check;
ALTER TABLE solicitud_traslado DROP CONSTRAINT IF EXISTS ck_solicitud_estado;
ALTER TABLE solicitud_traslado DROP CONSTRAINT IF EXISTS solicitud_traslado_estado_check1;

-- 2. Normalizar datos existentes (si ya había filas con forma femenina)
UPDATE solicitud_traslado SET estado = 'APROBADO'   WHERE estado = 'APROBADA';
UPDATE solicitud_traslado SET estado = 'RECHAZADO'  WHERE estado = 'RECHAZADA';
UPDATE solicitud_traslado SET estado = 'COMPLETADO' WHERE estado = 'COMPLETADA';

-- 3. Recrear constraint con los valores que usa el dominio
ALTER TABLE solicitud_traslado
    ADD CONSTRAINT ck_solicitud_estado
        CHECK (estado IN ('PENDIENTE','APROBADO','RECHAZADO','COMPLETADO'));

SELECT 'Fix solicitud_traslado estado CHECK completado.' AS resultado;
