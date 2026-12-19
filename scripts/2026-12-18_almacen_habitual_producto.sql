-- Almacén habitual del producto (opcional).
-- Solo sirve para que salga ya elegido al vender, comprar o producir: no limita dónde puede haber
-- stock, que se sigue guardando por producto y almacén en stock_almacen.
-- Ejecutar ANTES de publicar el backend. Se puede ejecutar más de una vez.
BEGIN;

ALTER TABLE public.producto
    ADD COLUMN IF NOT EXISTS id_almacen integer REFERENCES public.almacen (id_almacen);
CREATE INDEX IF NOT EXISTS ix_producto_almacen ON public.producto (id_almacen);
COMMENT ON COLUMN public.producto.id_almacen IS 'Almacén habitual: se propone en las operaciones, no limita el stock';

COMMIT;
