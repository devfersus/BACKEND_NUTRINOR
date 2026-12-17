-- Ver columnas reales de motivo_movimiento
SELECT column_name, data_type, is_nullable
FROM information_schema.columns
WHERE table_name = 'motivo_movimiento'
ORDER BY ordinal_position;

-- Ver datos actuales
SELECT * FROM motivo_movimiento LIMIT 10;
