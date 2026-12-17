# NutriNor API — Nuevas Funcionalidades
> Especificación para consumo desde frontend
> Todos los endpoints requieren `Authorization: Bearer <token>`

---

## Índice
1. [Configuración previa (SQL)](#0-configuración-previa-sql)
2. [Bonificaciones](#1-bonificaciones)
3. [Fórmulas de Alimento Balanceado](#2-fórmulas-de-alimento-balanceado)
4. [Lotes de Producción — campo nuevo](#3-lotes-de-producción--campo-nuevo)
5. [Ticket ESC/POS (Impresora Térmica)](#4-ticket-escpos-impresora-térmica)
6. [Créditos de Compra — endpoint nuevo](#5-créditos-de-compra--endpoint-nuevo)
7. [Compras — DELETE borradores](#6-compras--delete-borradores)

---

## 0. Configuración previa (SQL)

Ejecutar los dos scripts en orden antes de usar las nuevas funciones:

```
scripts/migration_nuevas_tablas.sql   ← crea las 5 tablas nuevas
scripts/seed_ticket_interno.sql       ← agrega "Ticket Interno" en catálogos
```

---

## 1. Bonificaciones

**Base URL:** `/api/inventario/bonificaciones`

### Tipos de bonificación
| `tipoBonificacion` | Descripción |
|---|---|
| `"P"` | Producto extra gratis (ej: compra 10 sacos, recibe 1 gratis) |
| `"M"` | Rebate monetario: descuento fijo o porcentaje sobre la operación |

| `aplicarA` | Descripción |
|---|---|
| `"P"` | Aplica a productos específicos (lista `idProductos`) |
| `"C"` | Aplica a categorías específicas (lista `idCategorias`) |

---

### GET /api/inventario/bonificaciones
Listado paginado de todas las bonificaciones.

**Query params:**
```
?pagina=1&tamanoPagina=20&busqueda=texto
```

**Response 200:**
```json
{
  "items": [
    {
      "id": 1,
      "nombre": "Promo Inicio 10 sacos",
      "tipoBonificacion": "P",
      "cantidadMinima": 10.0,
      "idUnidadMedida": 3,
      "fechaDesde": "2026-12-01",
      "fechaHasta": "2026-12-31",
      "limiteUso": null,
      "vecesUsado": 0,
      "aplicarA": "P",
      "activo": true,
      "fechaCreacion": "2026-12-16T10:00:00"
    }
  ],
  "total": 1,
  "pagina": 1,
  "tamanoPagina": 20,
  "totalPaginas": 1
}
```

---

### GET /api/inventario/bonificaciones/vigentes
Bonificaciones activas cuya fecha está vigente hoy.

**Response 200:** `BonificacionListadoDTO[]` (mismo esquema que el item de arriba)

---

### GET /api/inventario/bonificaciones/producto/{idProducto}
Bonificaciones activas vigentes que aplican a un producto o a su categoría.
**Usar en el flujo de venta** para sugerir bonificaciones al seleccionar un producto.

**Response 200:** `BonificacionDetalleDTO[]`
```json
[
  {
    "id": 1,
    "nombre": "Promo Inicio 10 sacos",
    "tipoBonificacion": "P",
    "idProductoBonificacion": 5,
    "cantidadBonificacion": 1.0,
    "valorBonificacion": null,
    "esPorcentaje": false,
    "cantidadMinima": 10.0,
    "idUnidadMedida": 3,
    "fechaDesde": "2026-12-01",
    "fechaHasta": "2026-12-31",
    "limiteUso": null,
    "vecesUsado": 2,
    "aplicarA": "P",
    "activo": true,
    "fechaCreacion": "2026-12-16T10:00:00",
    "idProductos": [12, 15],
    "idCategorias": []
  }
]
```

---

### GET /api/inventario/bonificaciones/{id}
Detalle completo de una bonificación.

**Response 200:** `BonificacionDetalleDTO` (mismo esquema del bloque anterior)

---

### POST /api/inventario/bonificaciones
Crear nueva bonificación.

**Request body — Tipo P (producto gratis):**
```json
{
  "nombre": "Promo Inicio 10 sacos",
  "tipoBonificacion": "P",
  "idProductoBonificacion": 5,
  "cantidadBonificacion": 1.0,
  "valorBonificacion": null,
  "esPorcentaje": false,
  "cantidadMinima": 10.0,
  "idUnidadMedida": 3,
  "fechaDesde": "2026-12-01",
  "fechaHasta": "2026-12-31",
  "limiteUso": null,
  "aplicarA": "P",
  "idProductos": [12, 15],
  "idCategorias": []
}
```

**Request body — Tipo M (descuento monetario):**
```json
{
  "nombre": "Descuento 5% categoría aves",
  "tipoBonificacion": "M",
  "idProductoBonificacion": null,
  "cantidadBonificacion": null,
  "valorBonificacion": 5.0,
  "esPorcentaje": true,
  "cantidadMinima": 100.0,
  "idUnidadMedida": 1,
  "fechaDesde": "2026-12-01",
  "fechaHasta": "2026-12-31",
  "limiteUso": 50,
  "aplicarA": "C",
  "idProductos": [],
  "idCategorias": [2, 3]
}
```

**Reglas de validación:**
- Si `tipoBonificacion = "P"`: `idProductoBonificacion` y `cantidadBonificacion` son obligatorios
- Si `tipoBonificacion = "M"`: `valorBonificacion` es obligatorio; si `esPorcentaje = true`, no puede superar 100
- `fechaHasta` no puede ser anterior a `fechaDesde`
- `cantidadMinima` > 0

**Response 201:**
```json
{ "id": 7 }
```

---

### PUT /api/inventario/bonificaciones/{id}
Actualizar bonificación existente.
**Nota:** solo se pueden modificar nombre, valores, fechas y listas de productos/categorías.
No se puede cambiar `tipoBonificacion` ni `aplicarA` después de creada.

**Request body:**
```json
{
  "nombre": "Promo Inicio actualizada",
  "valorBonificacion": null,
  "cantidadBonificacion": 2.0,
  "cantidadMinima": 15.0,
  "fechaDesde": "2026-12-01",
  "fechaHasta": "2027-01-31",
  "limiteUso": 100,
  "idProductos": [12, 15, 18],
  "idCategorias": []
}
```

**Response 204** (sin cuerpo)

---

### PATCH /api/inventario/bonificaciones/{id}/desactivar
**Response 204**

### PATCH /api/inventario/bonificaciones/{id}/activar
**Response 204**

---

## 2. Fórmulas de Alimento Balanceado

**Base URL:** `/api/produccion/formulas`

Una fórmula es una receta predefinida. Al crear un lote de producción con `idFormula`, los insumos se cargan automáticamente.

---

### GET /api/produccion/formulas
Listado paginado.

**Query params:** `?pagina=1&tamanoPagina=20&busqueda=texto`

**Response 200:**
```json
{
  "items": [
    {
      "id": 1,
      "nombre": "Alimento Inicio 21%",
      "descripcion": "Fórmula estándar para pollitos",
      "idProducto": 8,
      "totalInsumos": 5,
      "activo": true,
      "fechaRegistro": "2026-12-16T10:00:00"
    }
  ],
  "total": 1,
  "pagina": 1,
  "tamanoPagina": 20,
  "totalPaginas": 1
}
```

---

### GET /api/produccion/formulas/activas
Lista simple sin paginación, solo fórmulas activas.
**Usar en el selector al crear un lote.**

**Response 200:** `FormulaBalanceadoListadoDTO[]`

---

### GET /api/produccion/formulas/{id}
Detalle completo con lista de insumos.

**Response 200:**
```json
{
  "id": 1,
  "nombre": "Alimento Inicio 21%",
  "descripcion": "Fórmula estándar para pollitos",
  "idProducto": 8,
  "activo": true,
  "fechaRegistro": "2026-12-16T10:00:00",
  "insumos": [
    {
      "idFormulaInsumo": 1,
      "idProducto": 3,
      "idAlmacen": 1,
      "idUnidadMedida": 2,
      "cantidad": 500.0,
      "descripcion": "Maíz amarillo molido"
    },
    {
      "idFormulaInsumo": 2,
      "idProducto": 7,
      "idAlmacen": 1,
      "idUnidadMedida": 2,
      "cantidad": 120.0,
      "descripcion": null
    }
  ]
}
```

---

### POST /api/produccion/formulas

**Request body:**
```json
{
  "nombre": "Alimento Inicio 21%",
  "descripcion": "Fórmula estándar para pollitos de 1 a 21 días",
  "idProducto": 8,
  "insumos": [
    {
      "idProducto": 3,
      "idAlmacen": 1,
      "idUnidadMedida": 2,
      "cantidad": 500.0,
      "descripcion": "Maíz amarillo molido"
    },
    {
      "idProducto": 7,
      "idAlmacen": 1,
      "idUnidadMedida": 2,
      "cantidad": 120.0,
      "descripcion": null
    }
  ]
}
```

**Response 201:**
```json
{ "id": 3 }
```

---

### PUT /api/produccion/formulas/{id}
Reemplaza los datos y la lista completa de insumos.

**Request body:** misma estructura que POST

**Response 204**

---

### PATCH /api/produccion/formulas/{id}/desactivar
**Response 204**

### PATCH /api/produccion/formulas/{id}/activar
**Response 204**

---

## 3. Lotes de Producción — campo nuevo

**Endpoint existente:** `POST /api/produccion/lotes`

Se agregó el campo opcional `idFormula`. Si se envía:
- Se crea automáticamente un paso llamado `"Preparación — {nombre fórmula}"` con todas las materias primas de la fórmula
- Al ejecutar `PATCH /api/produccion/lotes/{id}/iniciar`, el stock de esos insumos se descuenta automáticamente del almacén de origen

**Request body (nuevo campo):**
```json
{
  "numeroLote": "LOTE-2026-001",
  "idProducto": 8,
  "idAlmacen": 1,
  "cantidadPlanificada": 1000.0,
  "fechaInicio": "2026-12-16",
  "observacion": "Primer lote del mes",
  "idUsuario": 1,
  "idFormula": 2,
  "pasos": []
}
```

> `idFormula` es **opcional**. Si se omite o es `null`, el lote se crea sin pasos predefinidos.

**Comportamiento de `PATCH /api/produccion/lotes/{id}/iniciar` (sin cambios en request):**
- Cambia estado a `EN_PROCESO`
- **Nuevo:** genera un `MovimientoInventario` de SALIDA por cada almacén de origen de los insumos
- El stock se descuenta automáticamente en la tabla `stock_almacen`
- Se registra en el Kardex con `origen = "PRODUCCION"`

---

## 4. Ticket ESC/POS (Impresora Térmica)

**Base URL:** `/api/ventas/{id}/ticket`

Genera bytes ESC/POS para **EPSON TM-T20III** (80mm, 42 chars/línea).
El frontend recibe los bytes y los envía al driver de la impresora.

---

### GET /api/ventas/{id}/ticket/escpos
Devuelve los bytes binarios para imprimir directamente.

**Response 200:**
- `Content-Type: application/octet-stream`
- `Content-Disposition: attachment; filename="ticket-{id}.bin"`
- Cuerpo: bytes ESC/POS listos para enviar al puerto USB/RAW printer

**Uso en JavaScript (Web USB API o envío por socket):**
```javascript
const response = await fetch(`/api/ventas/${idVenta}/ticket/escpos`, {
  headers: { Authorization: `Bearer ${token}` }
});
const bytes = await response.arrayBuffer();
// Enviar `bytes` al driver de impresora (RAW printing / Web USB)
```

---

### GET /api/ventas/{id}/ticket/preview
Devuelve el ticket como texto plano para previsualizar en pantalla.

**Response 200:**
```json
{
  "preview": "         NUTRINOR SAC\n   RUC: 20XXXXXXXXX\n   Av. Principal 123...\n========================================\n..."
}
```

**Formato del ticket impreso:**
```
        NUTRINOR SAC
   RUC: 20XXXXXXXXX
   Av. Principal 123 - Lima

==========================================
TICKET INTERNO
TI-00000001
==========================================
Fecha : 16/12/2026  10:35
Cliente: CONSUMIDOR FINAL
==========================================
Cant  Descripcion            P.U.    Total
==========================================
10    Alimento Inicio 21%   85.00  850.00
      [SAC]
==========================================
Subtotal S/.                       850.00
IGV (18%) S/.                      153.00
TOTAL S/.                         1003.00
==========================================

   Gracias por su compra
```

**Mapeo de IdTipoComprobante → etiqueta en ticket:**
| Id | Etiqueta |
|---|---|
| 1 | FACTURA |
| 3 | BOLETA DE VENTA |
| 5 | TICKET INTERNO |
| 7 | NOTA DE CREDITO |
| 8 | NOTA DE DEBITO |
| otro | COMPROBANTE |

---

## 5. Créditos de Compra — endpoint nuevo

### GET /api/compras/creditos/pagados
Lista todos los créditos con estado `PAGADO`, ordenados por fecha de registro descendente.

**Response 200:** `CreditoCompraListadoDTO[]`
```json
[
  {
    "id": 5,
    "asignarA": "EMPRESA",
    "idProveedor": 2,
    "idEntidadFinanciera": null,
    "monto": 5000.00,
    "montoPagado": 5000.00,
    "fechaEmision": "2026-11-01",
    "modoPago": "LETRAS",
    "tipoLetra": "A",
    "numeroLetras": 3,
    "estado": "PAGADO",
    "fechaRegistro": "2026-11-01T08:00:00"
  }
]
```

**Endpoints existentes relacionados (referencia):**
- `GET /api/compras/creditos/pendientes` → créditos con estado `PENDIENTE`
- `GET /api/compras/creditos?pagina=1&tamanoPagina=20` → todos (excluyendo eliminados)

---

## 6. Compras — DELETE borradores

### DELETE /api/compras/{id}
Elimina una compra en estado `BORRADOR` (soft delete, cambia estado a `ELIMINADO`).

**Regla:** solo se puede eliminar si el stock **no ha sido aplicado** aún (antes de verificar).
Si ya se aplicó stock, el servidor devuelve `400 Bad Request` con mensaje de error.

**Response 204** (éxito)

**Response 400:**
```json
{
  "type": "...",
  "title": "Bad Request",
  "status": 400,
  "detail": "No se puede eliminar una compra con stock ya aplicado."
}
```

---

## Notas generales

### Paginación
Todos los endpoints de listado paginado usan los mismos query params:
```
?pagina=1&tamanoPagina=20&busqueda=texto_opcional
```

Respuesta siempre con este wrapper:
```json
{
  "items": [...],
  "total": 100,
  "pagina": 1,
  "tamanoPagina": 20,
  "totalPaginas": 5
}
```

### Formato de fechas
- `DateOnly` → `"2026-12-16"` (ISO 8601, solo fecha)
- `DateTime` → `"2026-12-16T10:30:00"` (ISO 8601)

### Tipos `char` en JSON
Los campos de un solo carácter (`tipoBonificacion`, `aplicarA`) se envían y reciben como **string de un carácter**:
```json
"tipoBonificacion": "P"
"aplicarA": "C"
```

### Errores estándar
Todos los errores siguen el formato `ProblemDetails` (RFC 7807):
```json
{
  "type": "https://...",
  "title": "Not Found",
  "status": 404,
  "detail": "No se encontró la bonificación con ID 99."
}
```
