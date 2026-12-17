-- Ver columnas reales de movimiento_inventario
SELECT column_name, data_type, is_nullable, column_default
FROM information_schema.columns
WHERE table_name = 'movimiento_inventario'
ORDER BY ordinal_position;

-- Ver columnas reales de detalle_movimiento
SELECT column_name, data_type, is_nullable, column_default
FROM information_schema.columns
WHERE table_name = 'detalle_movimiento'
ORDER BY ordinal_position;
