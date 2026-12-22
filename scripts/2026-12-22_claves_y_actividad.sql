-- Contraseñas de usuario y registro de actividad (quién hizo qué, cuándo y qué datos cambiaron).
-- Se puede ejecutar más de una vez. Es compatible con la versión anterior del backend.
--
-- Los usuarios quedan SIN contraseña y el backend nuevo no los deja entrar hasta tener una.
-- Antes de publicarlo hay que dar la primera clave a un administrador (él pone las demás desde
-- Usuarios). La persona elige la clave y el sistema se la hará cambiar al primer ingreso:
--
--   UPDATE usuario SET clave_hash = crypt('ESCRIBIR-CLAVE-AQUI', gen_salt('bf', 11)), clave_temporal = TRUE
--   WHERE nombre_usuario = 'ESCRIBIR-USUARIO-AQUI' AND perfil = 'ADMINISTRADOR';
BEGIN;

CREATE EXTENSION IF NOT EXISTS pgcrypto;  -- solo para la sentencia de arriba

ALTER TABLE public.usuario ADD COLUMN IF NOT EXISTS clave_hash     varchar(100);
ALTER TABLE public.usuario ADD COLUMN IF NOT EXISTS clave_temporal boolean NOT NULL DEFAULT TRUE;

CREATE TABLE IF NOT EXISTS public.auditoria (
    id_auditoria bigserial    PRIMARY KEY,
    fecha        timestamptz  NOT NULL DEFAULT clock_timestamp(),
    peticion     varchar(40)  NOT NULL,   -- agrupa todo lo que cambió una misma acción del usuario
    id_usuario   integer,                 -- sin FK: el historial se conserva siempre
    usuario      varchar(120),
    accion       varchar(20)  NOT NULL CHECK (accion IN
                     ('CREO', 'MODIFICO', 'ELIMINO', 'INGRESO', 'SALIDA', 'INGRESO_FALLIDO')),
    tabla        varchar(63)  NOT NULL,
    nivel        smallint     NOT NULL DEFAULT 1,  -- 1 = documento o ficha, 2 = consecuencia, 3 = detalle
    id_registro  bigint,
    referencia   text,                    -- número de comprobante, nombre, producto…
    antes        jsonb,
    despues      jsonb
);
CREATE INDEX IF NOT EXISTS ix_auditoria_fecha    ON public.auditoria (fecha DESC);
CREATE INDEX IF NOT EXISTS ix_auditoria_peticion ON public.auditoria (peticion);

-- Argumentos del trigger: columna de la llave primaria y nivel.
-- El usuario y la petición los envía el backend en cada transacción (AuditoriaInterceptor).
CREATE OR REPLACE FUNCTION public.fn_auditar() RETURNS trigger LANGUAGE plpgsql AS $$
DECLARE
    -- cambian solas como consecuencia de otra operación
    c_derivadas CONSTANT text[] := ARRAY['fecha_actualizacion', 'saldo_actual', 'costo_promedio', 'veces_usado', 'correlativo'];
    v_antes    jsonb := CASE WHEN TG_OP <> 'INSERT' THEN to_jsonb(OLD) END;
    v_despues  jsonb := CASE WHEN TG_OP <> 'DELETE' THEN to_jsonb(NEW) END;
    v_fila     jsonb := COALESCE(v_despues, v_antes);
    v_accion   text  := CASE TG_OP WHEN 'INSERT' THEN 'CREO' WHEN 'DELETE' THEN 'ELIMINO' ELSE 'MODIFICO' END;
    v_usuario  integer := NULLIF(current_setting('nutrinor.id_usuario', TRUE), '')::integer;
    v_peticion text    := NULLIF(current_setting('nutrinor.peticion', TRUE), '');
    v_ref      text;
BEGIN
    -- La contraseña nunca se copia al historial: solo se anota que cambió
    IF TG_TABLE_NAME = 'usuario' THEN
        -- Al ingresar por primera vez la persona cambia su clave antes de tener sesión: fue ella misma
        IF v_usuario IS NULL AND v_peticion IS NOT NULL THEN v_usuario := NEW.id_usuario; END IF;
        IF TG_OP = 'UPDATE' AND v_antes->'clave_hash' IS DISTINCT FROM v_despues->'clave_hash' THEN
            v_antes   := v_antes   || jsonb_build_object('contraseña', CASE WHEN OLD.clave_hash IS NULL THEN 'Sin contraseña' ELSE 'Anterior' END);
            v_despues := v_despues || jsonb_build_object('contraseña', 'Nueva');
        END IF;
        v_antes   := v_antes   - 'clave_hash';
        v_despues := v_despues - 'clave_hash';
    END IF;

    IF TG_OP = 'UPDATE' THEN
        IF (v_antes->>'fecha_eliminacion' IS NULL AND v_despues->>'fecha_eliminacion' IS NOT NULL)
           OR (v_antes->>'eliminado' = 'false' AND v_despues->>'eliminado' = 'true') THEN
            v_accion := 'ELIMINO';
        END IF;

        SELECT jsonb_object_agg(a.key, a.value), jsonb_object_agg(a.key, v_despues->a.key)
          INTO v_antes, v_despues
          FROM jsonb_each(v_antes) a
         WHERE a.value IS DISTINCT FROM v_despues->a.key AND a.key <> ALL (c_derivadas);

        IF v_antes IS NULL THEN RETURN NULL; END IF;   -- no cambió nada que interese
    ELSE
        v_antes   := jsonb_strip_nulls(v_antes);
        v_despues := jsonb_strip_nulls(v_despues);
    END IF;

    -- Cómo reconocer el registro en el reporte
    v_ref := COALESCE(v_fila->>'numero_comprobante', v_fila->>'numero_proforma', v_fila->>'numero_orden',
                      v_fila->>'nombre_completo', v_fila->>'razon_social', v_fila->>'nombre_usuario',
                      v_fila->>'numero_lote', v_fila->>'numero_recibo');
    IF v_ref IS NULL AND TG_TABLE_NAME <> 'producto' AND v_fila->>'id_producto' IS NOT NULL THEN
        SELECT p.descripcion INTO v_ref FROM producto p WHERE p.id_producto = (v_fila->>'id_producto')::integer;
    END IF;
    v_ref := COALESCE(v_ref, v_fila->>'numero_documento', v_fila->>'nombre', v_fila->>'descripcion', v_fila->>'glosa');

    INSERT INTO auditoria (peticion, id_usuario, usuario, accion, tabla, nivel, id_registro, referencia, antes, despues)
    VALUES (COALESCE(v_peticion, 'tx-' || txid_current()), v_usuario,
            (SELECT u.nombre FROM usuario u WHERE u.id_usuario = v_usuario),
            v_accion, TG_TABLE_NAME, TG_ARGV[1]::smallint, (v_fila->>TG_ARGV[0])::bigint, v_ref, v_antes, v_despues);
    RETURN NULL;
END $$;

-- No se auditan stock_almacen, kardex ni los historiales: los calcula la base a partir de lo auditado.
DO $$
DECLARE
    t record;
    v_pk text;
BEGIN
    FOR t IN
        SELECT 1 AS nivel, unnest(ARRAY[
            'almacen', 'bonificacion', 'caja', 'categoria', 'categoria_cliente', 'categoria_proveedor', 'cliente',
            'compra', 'concepto', 'conciliacion', 'credito_compra', 'cuenta_financiera', 'descuento', 'empleado',
            'entidad_financiera', 'formula_balanceado', 'lote_produccion', 'metodo_pago', 'orden_compra',
            'orden_despacho', 'producto', 'proforma', 'proveedor', 'rol', 'serie', 'solicitud_traslado',
            'toma_inventario', 'transferencia', 'unidad_medida', 'usuario', 'variante', 'venta']) AS tabla
        UNION ALL
        SELECT 2, unnest(ARRAY['movimiento_financiero', 'movimiento_inventario', 'letra_credito', 'paso_produccion'])
        UNION ALL
        SELECT 3, unnest(ARRAY[
            'bonificacion_categoria', 'bonificacion_producto', 'cliente_correo', 'cliente_direccion', 'comprobante_venta',
            'credito_compra_comprobante', 'cuota_venta', 'descuento_categoria', 'descuento_producto', 'detalle_compra',
            'detalle_compra_precio_unidad', 'detalle_movimiento', 'detalle_orden_compra', 'detalle_orden_despacho',
            'detalle_proforma', 'detalle_solicitud_traslado', 'detalle_toma_inventario', 'detalle_venta',
            'formula_insumo', 'gasto_compra', 'pago_compra', 'pago_nota_credito', 'paso_insumo', 'paso_materia_prima',
            'paso_producto_procesado', 'producto_componente', 'producto_lote', 'producto_precio_almacen',
            'producto_precio_unidad', 'producto_variante_valor', 'variante_valor'])
    LOOP
        SELECT a.attname INTO STRICT v_pk
          FROM pg_index i JOIN pg_attribute a ON a.attrelid = i.indrelid AND a.attnum = i.indkey[0]
         WHERE i.indrelid = ('public.' || t.tabla)::regclass AND i.indisprimary;
        EXECUTE format('DROP TRIGGER IF EXISTS tg_auditar ON public.%I', t.tabla);
        EXECUTE format('CREATE TRIGGER tg_auditar AFTER INSERT OR UPDATE OR DELETE ON public.%I
                        FOR EACH ROW EXECUTE FUNCTION public.fn_auditar(%L, %L)', t.tabla, v_pk, t.nivel);
    END LOOP;
END $$;

COMMIT;
