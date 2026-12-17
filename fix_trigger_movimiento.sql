-- Ver los triggers actuales en movimiento_inventario
SELECT trigger_name, event_manipulation, action_statement
FROM information_schema.triggers
WHERE event_object_table = 'movimiento_inventario';

-- Ver el código fuente de las funciones de trigger relacionadas
SELECT p.proname, pg_get_functiondef(p.oid)
FROM pg_proc p
WHERE p.proname ILIKE '%movimiento%'
  AND p.prokind = 'f';
