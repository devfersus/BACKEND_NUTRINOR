-- ============================================================
-- Fix: CHECK ck_movimiento_anulacion no permite estado BORRADOR
-- Original: aceptado OR (fecha_anulacion IS NOT NULL)
-- Problema: BORRADOR tiene aceptado=FALSE y fecha_anulacion=NULL
--           → FALSE OR NULL → falla el CHECK
-- ============================================================

-- Reemplazar el constraint para permitir estado BORRADOR
ALTER TABLE movimiento_inventario
    DROP CONSTRAINT ck_movimiento_anulacion;

ALTER TABLE movimiento_inventario
    ADD CONSTRAINT ck_movimiento_anulacion
    CHECK (
        aceptado                       -- APLICADO: aceptado=true
        OR fecha_anulacion IS NOT NULL  -- ANULADO: tiene fecha anulación
        OR estado = 'BORRADOR'          -- BORRADOR: estado explícito
    );

SELECT 'Constraint actualizado. Reinicia el backend.' AS resultado;
