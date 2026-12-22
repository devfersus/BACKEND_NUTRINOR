namespace NutriNor.Api.Actividad_;

/// <summary>Nombres para mostrar de las tablas y columnas auditadas.</summary>
public static class EtiquetasActividad
{
    public record Relacion(string Tabla, string Llave, string Nombre);

    /// <summary>Columnas que guardan un id y de dónde sale el nombre. Las demás columnas "id_" no se muestran.</summary>
    public static readonly Dictionary<string, Relacion> Relaciones = new()
    {
        ["id_almacen"]               = Almacen,
        ["id_almacen_origen"]        = Almacen,
        ["id_almacen_destino"]       = Almacen,
        ["id_categoria"]             = Categoria,
        ["id_categoria_padre"]       = Categoria,
        ["id_categoria_cliente"]     = new("categoria_cliente", "id_categoria_cliente", "nombre"),
        ["id_subcategoria_cliente"]  = new("categoria_cliente", "id_categoria_cliente", "nombre"),
        ["id_categoria_proveedor"]   = new("categoria_proveedor", "id_categoria_proveedor", "nombre"),
        ["id_cliente"]               = new("cliente", "id_cliente", "nombre_completo"),
        ["id_proveedor"]             = new("proveedor", "id_proveedor", "razon_social"),
        ["id_empleado"]              = new("empleado", "id_empleado", "nombre_completo"),
        ["id_producto"]              = Producto,
        ["id_producto_insumo"]       = Producto,
        ["id_producto_bonificacion"] = Producto,
        ["id_unidad_medida"]         = Unidad,
        ["id_unidad_padre"]          = Unidad,
        ["id_moneda"]                = new("moneda", "id_moneda", "nombre"),
        ["id_metodo_pago"]           = new("metodo_pago", "id_metodo_pago", "nombre"),
        ["id_concepto"]              = new("concepto", "id_concepto", "nombre"),
        ["id_tipo_comprobante"]      = new("tipo_comprobante", "id_tipo_comprobante", "nombre"),
        ["id_tipo_documento"]        = new("tipo_documento", "id_tipo_documento", "nombre"),
        ["id_tipo_documento_compra"] = new("tipo_documento_compra", "id_tipo_documento_compra", "nombre"),
        ["id_tipo_impuesto"]         = new("tipo_impuesto", "id_tipo_impuesto", "descripcion"),
        ["id_tipo_producto"]         = new("tipo_producto", "id_tipo_producto", "descripcion"),
        ["id_tipo_cuenta"]           = new("tipo_cuenta", "id_tipo_cuenta", "nombre"),
        ["id_cuenta"]                = Cuenta,
        ["id_cuenta_origen"]         = Cuenta,
        ["id_cuenta_destino"]        = Cuenta,
        ["id_entidad_financiera"]    = new("entidad_financiera", "id_entidad_financiera", "nombre"),
        ["id_motivo_movimiento"]     = new("motivo_movimiento", "id_motivo_movimiento", "nombre"),
        ["id_motivo_nota_credito"]   = new("motivo_nota_credito", "id_motivo_nota_credito", "nombre"),
        ["id_tipo_operacion"]        = new("tipo_operacion", "id_tipo_operacion", "descripcion"),
        ["id_rol"]                   = new("rol", "id_rol", "nombre"),
        ["id_venta"]                 = Venta,
        ["id_venta_referencia"]      = Venta,
        ["id_compra"]                = new("compra", "id_compra", "numero_documento"),
        ["id_usuario"]               = Usuario,
        ["id_usuario_solicita"]      = Usuario,
        ["id_usuario_aprueba"]       = Usuario,
    };

    // Propiedades y no campos: se usan al inicializar el diccionario de arriba
    private static Relacion Almacen   => new("almacen", "id_almacen", "nombre");
    private static Relacion Categoria => new("categoria", "id_categoria", "descripcion");
    private static Relacion Producto  => new("producto", "id_producto", "descripcion");
    private static Relacion Unidad    => new("unidad_medida", "id_unidad_medida", "descripcion");
    private static Relacion Cuenta    => new("cuenta_financiera", "id_cuenta", "nombre");
    private static Relacion Venta     => new("venta", "id_venta", "COALESCE(numero_comprobante, 'Venta ' || id_venta)");
    private static Relacion Usuario   => new("usuario", "id_usuario", "nombre");

    /// <summary>Datos internos que no ayudan a entender qué hizo el usuario.</summary>
    private static readonly HashSet<string> Internos =
    [
        "slug", "fecha_registro", "fecha_creacion", "fecha_actualizacion", "numero_item", "cantidad_base",
        "stock_aplicado", "codigo_hash", "ruta_xml", "ruta_cdr", "tipo_impresion", "id_origen", "correlativo", "eliminado",
    ];

    public static bool SeMuestra(string tabla, string columna) =>
        columna != "id_" + tabla && !(tabla == "cuenta_financiera" && columna == "id_cuenta") &&
        !Internos.Contains(columna) && (!columna.StartsWith("id_") || Relaciones.ContainsKey(columna));

    private static readonly Dictionary<string, string> Tablas = new()
    {
        ["acceso"]                       = "Acceso al sistema",
        ["almacen"]                      = "Almacén",
        ["bonificacion"]                 = "Bonificación",
        ["bonificacion_categoria"]       = "Categoría de la bonificación",
        ["bonificacion_producto"]        = "Producto de la bonificación",
        ["categoria"]                    = "Categoría",
        ["categoria_cliente"]            = "Categoría de cliente",
        ["categoria_proveedor"]          = "Categoría de proveedor",
        ["cliente_correo"]               = "Correo del cliente",
        ["cliente_direccion"]            = "Dirección del cliente",
        ["comprobante_venta"]            = "Comprobante",
        ["conciliacion"]                 = "Conciliación",
        ["credito_compra"]               = "Crédito de compra",
        ["credito_compra_comprobante"]   = "Compra del crédito",
        ["cuota_venta"]                  = "Cuota de venta",
        ["descuento_categoria"]          = "Categoría del descuento",
        ["descuento_producto"]           = "Producto del descuento",
        ["detalle_compra"]               = "Producto de la compra",
        ["detalle_compra_precio_unidad"] = "Precio por unidad de la compra",
        ["detalle_movimiento"]           = "Producto del movimiento",
        ["detalle_orden_compra"]         = "Producto de la orden",
        ["detalle_orden_despacho"]       = "Producto del despacho",
        ["detalle_proforma"]             = "Producto de la proforma",
        ["detalle_solicitud_traslado"]   = "Producto del traslado",
        ["detalle_toma_inventario"]      = "Producto contado",
        ["detalle_venta"]                = "Producto de la venta",
        ["formula_balanceado"]           = "Fórmula",
        ["formula_insumo"]               = "Insumo de la fórmula",
        ["gasto_compra"]                 = "Gasto de la compra",
        ["letra_credito"]                = "Letra",
        ["lote_produccion"]              = "Lote de producción",
        ["metodo_pago"]                  = "Método de pago",
        ["movimiento_financiero"]        = "Movimiento de dinero",
        ["movimiento_inventario"]        = "Movimiento de almacén",
        ["orden_compra"]                 = "Orden de compra",
        ["orden_despacho"]               = "Orden de despacho",
        ["pago_compra"]                  = "Pago de compra",
        ["pago_nota_credito"]            = "Pago con nota de crédito",
        ["paso_insumo"]                  = "Insumo del lote",
        ["paso_materia_prima"]           = "Materia prima del lote",
        ["paso_produccion"]              = "Paso de producción",
        ["paso_producto_procesado"]      = "Producto obtenido",
        ["producto_componente"]          = "Componente del producto",
        ["producto_lote"]                = "Lote del producto",
        ["producto_precio_almacen"]      = "Precio por almacén",
        ["producto_precio_unidad"]       = "Precio por unidad",
        ["producto_variante_valor"]      = "Variante del producto",
        ["solicitud_traslado"]           = "Solicitud de traslado",
        ["toma_inventario"]              = "Toma de inventario",
        ["unidad_medida"]                = "Unidad de medida",
        ["variante_valor"]               = "Valor de la variante",
    };

    private static readonly Dictionary<string, string> Palabras = new()
    {
        ["almacen"] = "almacén", ["anulacion"] = "anulación", ["aprobacion"] = "aprobación", ["categoria"] = "categoría",
        ["codigo"] = "código", ["comision"] = "comisión", ["credito"] = "crédito", ["descripcion"] = "descripción",
        ["dias"] = "días", ["direccion"] = "dirección", ["electronico"] = "electrónico", ["emision"] = "emisión",
        ["eliminacion"] = "eliminación", ["expiracion"] = "expiración", ["igv"] = "IGV", ["isc"] = "ISC", ["icbper"] = "ICBPER",
        ["linea"] = "línea", ["maximo"] = "máximo", ["metodo"] = "método", ["minima"] = "mínima", ["minimo"] = "mínimo",
        ["numero"] = "número", ["observacion"] = "observación", ["operacion"] = "operación", ["produccion"] = "producción",
        ["remision"] = "remisión", ["retencion"] = "retención", ["sku"] = "SKU", ["sunat"] = "SUNAT", ["telefono"] = "teléfono",
        ["termino"] = "término", ["verificacion"] = "verificación",
    };

    public static string Tabla(string tabla) => Tablas.GetValueOrDefault(tabla) ?? Campo(tabla);

    /// <summary>"id_tipo_documento" → "Tipo documento"; "fecha_emision" → "Fecha emisión".</summary>
    public static string Campo(string columna)
    {
        if (columna.StartsWith("id_")) columna = columna[3..];
        var texto = string.Join(' ', columna.Split('_').Select(p => Palabras.GetValueOrDefault(p) ?? p));
        return char.ToUpper(texto[0]) + texto[1..];
    }
}
