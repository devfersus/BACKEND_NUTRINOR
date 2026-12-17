-- Ver CHECK constraints en movimiento_inventario y detalle_movimiento
SELECT tc.table_name, tc.constraint_name, cc.check_clause
FROM information_schema.table_constraints tc
JOIN information_schema.check_constraints cc
  ON tc.constraint_name = cc.constraint_name
WHERE tc.table_name IN ('movimiento_inventario', 'detalle_movimiento', 'kardex')
ORDER BY tc.table_name;
