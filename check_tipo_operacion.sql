-- Columnas reales de tipo_operacion
SELECT column_name, data_type, is_nullable
FROM information_schema.columns
WHERE table_name = 'tipo_operacion'
ORDER BY ordinal_position;

-- Primeras filas para ver datos existentes
SELECT * FROM tipo_operacion LIMIT 5;
