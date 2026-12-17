-- ============================================================
-- Diagnóstico: estado de tipo_operacion y motivo_movimiento
-- ============================================================

-- ── 1. Ver qué hay en tipo_operacion ─────────────────────────
SELECT id_tipo_operacion, nombre, tipo_movimiento
FROM tipo_operacion
ORDER BY id_tipo_operacion;

-- ── 2. Ver si motivo_movimiento existe y cuántas filas tiene ──
SELECT COUNT(*) AS total_motivos
FROM motivo_movimiento;
