# Manual del Cajero / Encargado

## Acceso

- **PIN rápido**: Cada usuario tiene su propio PIN (4-6 dígitos).
- **Roles y permisos**:
  - **Dueño/Administrador**: Ve todo, configura impuestos, usuarios, cortes, reportes.
  - **Encargado/Cajero**: Vende, cobra, registra compras, mermas, gastos permitidos, hace corte de caja.
  - **Empleado básico**: Solo vende, consulta precios y ventas, y ve el ticket (no puede acceder a configuración, reportes, cortes, mermas, proveedores ni anular ventas).

## Pantallas Principales

### 1. Inicio de Sesión

1. Al abrir la app, se solicita el PIN.
2. El usuario ingresa su PIN.
3. El sistema valida y muestra el tablero (Inicio, Vender, Inventario, Ventas, Clientes, Proveedores, Gastos, Caja, Reportes y Ajustes).
4. Si el PIN está mal tres veces seguidas, la app bloquea el acceso hasta cerrarla y abrirla de nuevo.

> **Estado de la app (versión 1.0.2, diciembre 2026)**: el tablero muestra ventas del día, efectivo esperado del corte, stock bajo y último respaldo. **Vender** registra ventas con carrito, cobros y ticket interno con QR compartible como texto. **Inventario** permite consultar, escanear, dar de alta o editar productos, y registrar entradas, mermas y ajustes según el rol. **Ventas** muestra el detalle de cada venta, permite ver el ticket con su QR y anular la venta completa (solo dueño o encargado). **Clientes** muestra el directorio, permite buscar, dar de alta, abonar al fiado, editar los datos y consultar y exportar el estado de cuenta. **Proveedores** muestra el directorio, permite buscar, dar de alta, pagar el saldo con método e historial (el efectivo genera retiro de caja), editar los datos y consultar y exportar el estado de cuenta. **Gastos** registra el gasto con su origen y resume lo pagado de la caja y lo externo. **Caja** permite cerrar el corte con conteo por billetes y monedas o con el total directo, registrar ingresos y retiros, abonar al fiado y consultar los últimos 20 cortes. **Reportes** muestra la utilidad del periodo con filtros hoy, mes o rango, con ventas, costo, comisión, mermas, gastos y utilidad neta, y permite exportarla a CSV. El desglose del conteo se guarda con el corte y se muestra en el historial. Este manual describe lo que incluye la versión 1.0.2.

### 2. Catálogo / Búsqueda de Producto

Desde esta pantalla el cajero busca qué vender.

- **Buscar por código de barras**: Escanear el código (el lector USB/Bluetooth lo envía como teclado, automáticamente enfoca el campo de búsqueda).
- **Buscar por nombre**: Teclado aparece, se escriben las primeras letras y el sistema sugiere coincidencias.
- **Favoritos**: todavía no existe una sección de rápidos; se busca por nombre o código.
- **Información mostrada**: Nombre, precio, stock actual, código de barras.

### 3. Registrar Venta

Flujo paso a paso:

1. **Añadir producto**: Buscar y tocar el producto. Este se adiciona al carrito.
2. **Cantidad**: Si se vende más de 1, ingresar la cantidad. El sistema multiplica por precio unitario.
3. **Repetir**: Agregar más productos según sea necesario.
4. **Ver carrito**: Tocar el ícono del carrito para ver el resumen:
   - Lista de productos con subtotal cada uno.
   - Subtotal general.
   - Descuentos (si los hay, requieren permiso).
   - Total a pagar.
5. **Método de pago**:
   - **Efectivo**: El sistema calcula el cambio automáticamente. Se registra la venta y se muestra el total en efectivo.
   - **Tarjeta**: Se registra el método. No se procesa el cobro (no hay terminal integrada), solo se anota "Pagó con tarjeta". Se suma la comisión configurada como gasto.
   - **Mixto (parte Efectivo + parte Tarjeta)**: El cajero divide la venta. Ej: $80 en efectivo + $20 en tarjeta. El sistema lleva el control de ambas partes.
   - **Fiado** (solo si está activado y el cliente tiene registro):
     - Seleccionar cliente de la lista o crear uno nuevo.
     - El total se suma al saldo del cliente.
     - El ticket se genera indicando "Venta a Fiado".
6. **Pagar y generar ticket**: Tocar "Finalizar Venta".
   - El sistema registra la venta, actualiza inventario (si es que corresponde) y genera el ticket digital.
   - El ticket muestra un QR informativo (no fiscal) y se puede compartir como texto o como imagen PNG con el sistema, o copiar.

> **No hay impresión.** En esta versión el ticket es digital: se muestra, se comparte o se copia. No se manda a impresora térmica ni a PDF.

**Tickets en espera**

1. Si el cliente no puede pagar en ese momento, toca **Guardar en espera**.
2. Escribe una nota para reconocerlo (por ejemplo, "Cliente vuelve") y confirma.
3. El ticket queda en **En espera**. No aparta stock: el producto sigue a la venta y el stock se valida al cobrar.
4. **Retomar** lo devuelve al carrito y avisa si algún precio cambió. Sigue en la lista, marcado "Retomado por ti (sin cobrar)", hasta que se cobra.
5. El máximo es de 10 tickets y se conservan aunque cierres la app.

**Descuentos**

- El botón **%** en un renglón descuenta ese producto; **Descuento a toda la venta** aplica a todos.
- Se captura como porcentaje o como monto en pesos y el total se recalcula al instante.
- Solo dueño y encargado con permiso pueden descontar. El empleado no ve esos botones.


**Ver el detalle, ver el ticket o anular una venta**

En la pestaña **Ventas**, toca una venta para abrir su detalle con líneas, pagos, comisión y estado:

- **Ver ticket** reabre el ticket con el QR. Si la venta está anulada, muestra el sello, el usuario, la fecha y el motivo.
- **Anular venta** (solo dueño o encargado): escribe el motivo y confirma con la palabra `ANULAR`. El sistema devuelve el stock con el costo original, revierte el saldo si fue fiado y deja el registro en la bitácora.
- El reembolso se registra en la venta anulada, por método y en partes. El efectivo genera un retiro de caja; el fiado no se reembolsa.
- No se puede anular una venta que ya quedó incluida en un corte cerrado.

### 3.1 Clientes y abonos (pestaña Clientes)

El directorio muestra nombre, teléfono, saldo y estado; la búsqueda acepta nombre o teléfono sin distinguir mayúsculas ni acentos, y los filtros **Todos** y **Con saldo** acotan la lista.

- **Nuevo**: cualquier usuario puede dar de alta un cliente con nombre, teléfono opcional y saldo inicial opcional (solo para deudas que ya existían).
- **Abonar** (dueño o encargado): abre el cliente, captura el monto, elige el método y confirma. El abono no puede superar el saldo y queda en el historial con su método; solo el efectivo entra al corte del periodo. El empleado puede consultar el directorio, pero no ve el botón.
- **Estado** (todos los roles): muestra el saldo vigente, el total fiado, el total abonado y la lista de ventas a fiado y abonos del cliente, del más reciente al más antiguo. Las ventas anuladas no aparecen.
- **Editar datos** (dueño o encargado, dentro del estado de cuenta): corrige nombre y teléfono; no cambia el saldo y queda en la bitácora.
- **Exportar CSV / Exportar PDF**: generan el estado de cuenta y abren el diálogo del sistema para compartirlo, guardarlo o imprimirlo.
- **Baja y duplicados**: el dueño puede dar de baja o reactivar al cliente; al darlo de alta se avisa si ya existe un nombre o teléfono parecido. La verificación manual se completó en Windows y Android 16.

### 3.2 Proveedores y pagos (pestaña Proveedores)

El directorio muestra nombre, clave o RFC, teléfono, dirección, saldo y estado; la búsqueda acepta nombre, clave o teléfono sin distinguir mayúsculas ni acentos, y los filtros **Todos** y **Con saldo** acotan la lista.

- **Nuevo**: cualquier usuario puede dar de alta un proveedor con nombre; clave o RFC, teléfono, dirección y saldo inicial son opcionales (el saldo inicial solo para deudas que ya existían).
- **Pagar** (dueño o encargado): abre el proveedor, captura el monto, elige el método (**Efectivo**, **Tarjeta**, **Transferencia** u **Otro**) y confirma. El pago no puede superar el saldo, reduce el saldo pendiente y guarda un movimiento con fecha, monto, método, usuario y saldo antes/después; el empleado puede consultar el directorio, pero no ve el botón.
- **Efectivo**: genera automáticamente un retiro de caja por el mismo monto en la misma operación, con el motivo `Pago a proveedor: <nombre>`, y reduce el efectivo esperado del corte. **Tarjeta**, **Transferencia** y **Otro** no tocan la caja.
- **Estado** (todos los roles): abre el estado de cuenta con los datos del proveedor, el saldo pendiente, el total pagado y el historial de pagos del más reciente al más antiguo con el método, el usuario, el saldo antes y después y el retiro ligado si fue en efectivo. Los pagos anteriores a esta versión (esquema v8) no se pueden reconstruir y los previos a la v9 no tienen método.
- **Editar datos** (dueño o encargado, desde el estado de cuenta): corrige nombre, clave o RFC, teléfono y dirección; queda en la bitácora y no toca el saldo.
- **Importante**: el aviso del formulario cambia según el método; revisa que el efectivo esperado del corte sea el correcto después de un pago en efectivo.
- **Registrar compra** (dueño o encargado): elige proveedor, busca productos activos, captura cantidad y costo unitario, revisa el total y guarda. La compra aumenta el stock, actualiza el costo del catálogo al último costo y suma el total al saldo del proveedor; el pago se registra después con **Pagar**.
- **Estado** (todos los roles): muestra el saldo, lo comprado, lo pagado y el historial combinado de compras y pagos.
- **Exportar CSV / Exportar PDF**: generan el estado de cuenta y abren el diálogo del sistema para compartirlo, guardarlo o imprimirlo.
- **Baja y duplicados**: el dueño puede dar de baja o reactivar al proveedor; al darlo de alta se avisa si ya existe un nombre o clave parecidos. La verificación manual se completó en Windows y Android 16.
- **Pendiente**: catálogo de productos por proveedor y órdenes de compra.

### 4. Inventario (pestaña Inventario)

Muestra el número de productos, los que están en stock bajo y el valorizado. La búsqueda acepta nombre o el código del lector; Enter abre el producto si el código existe. Un código desconocido de al menos ocho dígitos ofrece darlo de alta.

- **Consultar**: Toca **Ver** para abrir el detalle; **Ver movimientos** muestra los últimos 200 con usuario, motivo y cantidad firmada.
- **Alta**: **+ Nuevo** pide código, nombre, categoría, costo, precio, stock inicial, stock mínimo e impuesto. El código ya no se puede cambiar después.
- **Editar**: Cambia nombre, categoría, stock mínimo e impuesto. Solo el dueño puede cambiar costo y precio; el stock no se edita aquí.
- **Entrada**: Recibe unidades con costo unitario y motivo. El costo del movimiento queda en el historial, pero no cambia el costo del catálogo.
- **Merma**: Descuenta unidades por daño, caducidad o robo, con motivo obligatorio.
- **Ajustar stock**: Solo el dueño; fija el stock al conteo físico con motivo. La diferencia queda en el historial.

El encargado puede editar y registrar entradas o mermas, pero no ajustar stock ni cambiar precios. El empleado solo consulta.

### 5. Registrar Merma

Acceso: pestaña **Inventario** → **Ver** → **Registrar merma** (requiere rol Encargado o Dueño).

1. Abrir el producto y tocar **Registrar merma**.
2. Ingresar la cantidad y el motivo (por ejemplo, dañado, caducado o robo).
3. El sistema muestra el costo perdido estimado con el costo actual del producto.
4. Tocar **Registrar merma**.
5. El sistema reduce el stock y registra el movimiento con el usuario de la sesión; no se puede editar ni borrar.
6. Se muestra el mensaje de confirmación y el detalle actualizado.

### 6. Registrar Gasto

Acceso en la app: pestaña **Gastos** (rol Encargado o Dueño); también sigue disponible en la consola.

1. Tocar **+ Nuevo**.
2. Capturar:
   - **Concepto** (ej. "Renta", "Luz", "Sueldo", "Bolsas").
   - **Monto**.
   - **Método de pago** (Efectivo / Tarjeta / Transferencia / Otro).
   - **Salió del efectivo de la caja**: déjalo encendido si el dinero salió de la caja; apágalo si pagaste con tarjeta, transferencia u otra fuente.
   - **Observaciones** (opcional).
3. Tocar **Guardar gasto**.
4. El gasto se registra con la fecha del momento. Si salió de la caja, reduce el efectivo esperado del corte; si es externo, solo afecta la utilidad.
5. El gasto no se puede editar ni borrar desde la app y no admite fecha retroactiva; el reporte por categoría o periodo sigue en la consola.

### 7. Ver Reporte Rápido

Acceso en la app: pestaña **Reportes** (disponible para todos los roles con permiso `Consultar`).

- **Periodo**: **Hoy**, **Este mes** o **Rango** con fecha desde y hasta; **Ver** consulta el rango y **Actualizar** recarga.
- **Resumen**: utilidad neta, número de ventas y periodo.
- **Desglose**: ventas cobradas, costo de ventas, comisión de tarjeta, utilidad bruta, mermas, gastos y utilidad neta.
- **Cobros por método y comparación**: separa efectivo, tarjeta y fiado, y compara contra el bloque anterior de la misma duración.
- **Cálculo**: utilidad bruta = ventas − costo − comisión; utilidad neta = bruta − mermas − gastos. Las ventas anuladas no se incluyen.
- **Color**: verde cuando la utilidad es positiva o cero y rojo cuando es negativa.
- **Exportar CSV / Exportar PDF**: generan el archivo del periodo y abren el diálogo del sistema para compartirlo, guardarlo o imprimirlo.
- **Stock bajo y mermas recientes**: se consultan en **Inicio** e **Inventario**.
- **Pendiente**: comparar periodos entre sí y desglosar por método, producto o categoría.

### 8. Corte de Caja (Parcial o Diario)

Acceso en la app: pestaña **Caja** (requiere sesión de dueño o encargado para operar; el retiro es solo del dueño).

1. El sistema muestra:
   - Fondo inicial del periodo.
   - Ventas en efectivo acumuladas.
   - Ventas en tarjeta acumuladas.
   - Abonos, ingresos, retiros y gastos de caja.
   - **Efectivo esperado** (fórmula: fondo + ventas efectivo + abonos efectivo + ingresos − retiros − gastos de caja).
   - **Efectivo contado**: Cuánto cuenta el cajero al cerrar.
   - **Diferencia**: Contado − Esperado (positiva es sobrante y negativa faltante).

2. **Conteo por denominaciones** (opcional): anota cuántos billetes y monedas hay de cada valor; el sistema suma los subtotales y llena **Efectivo contado**. Si prefieres, captura el total a mano. **Limpiar conteo** borra las cantidades capturadas. Una cantidad con letras o decimales muestra un error y no deja cerrar hasta corregirla.

3. **Acciones**:
   - **Cerrar corte**: Registrar el corte con el resultado y el responsable. Si hay diferencia, hay que explicar el motivo. El siguiente periodo inicia con lo contado.
   - **Salir sin cerrar**: Volver al menú sin guardar el corte (los datos del periodo se mantienen, pero no se considera "oficial" hasta que se cierra).
   - **Historial**: consulta los últimos 20 cortes cerrados con periodo, esperado, contado, diferencia, responsable, fecha, desglose de billetes y monedas cuando se capturó y observaciones. El desglose se guarda con el corte.

## Flujo de Cierre del Día (Resumen para el Cajero)

1. **Ultimar ventas**: Asegurarse de que no queden ventas pendientes o en espera.
2. **Ver reporte rápido**: Revisar ventas del día, mermas, gastos.
3. **Hacer corte de caja**: Menú → Corte de Caja, revisar esperado vs. contado, anotar diferencia.
4. **Reiniciar fondo**: El sistema reinicia el fondo inicial para el siguiente día automáticamente.
5. **Hacer respaldo**: Menú → "Crear respaldo ahora" (recomendado antes de apagar la tablet).
6. **Apagar o dejar encendida**: Decidir si apagar la tablet o dejarla lista para el siguiente día.

## Casos Comunes y Cómo Manejarlos

### "Me equivoqué al poner la cantidad"

- Si la venta aún no se ha finalizado (aún está en el carrito), se puede quitar el producto del carrito y volver a agregar con la cantidad correcta.
- Si la venta ya se registró, no se puede editar. Solicita al dueño o encargado que la **anule** desde Ventas → detalle de la venta → **Anular venta** (o en la consola, Ventas → [3]): se anula la venta completa, se devuelve el stock y, si fue fiado, se revierte el saldo del cliente.
- El reembolso en efectivo se entrega manualmente. La venta anulada ya se excluye del corte; si el reembolso se paga después de cerrar el corte, el dueño lo registra como retiro en el corte siguiente.

### "El cliente no tiene código de barras"

- El cajero puede buscar por nombre del cliente (si está registrado) o simplemente seleccionar "Venta a Fiado" e ingresar el nombre/manual.
- Para productos sin código, se pueden agregar como "Producto varios" o de venta rápida, seleccionando el precio manualmente.

### "Se fue la luz/corte de energía"

- **Si la tablet tiene batería**: Sigue funcionando con la batería. Los datos se guardan automáticamente en SQLite mientras haya energía mínima.
- **Si se apaga de golpe**: Al volver a encender, la app inicia con el último estado guardado. No debería haber ventas a medias si el sistema usó transacciones atómicas.
- **Recomendación**: Mantener la tablet cargada o conectada a un mini UPS barato para tiendas con cortes de energía frecuentes.

### "El lector de código de barras no funciona"

- Verificar que esté conectado (USB) o emparejado (Bluetooth).
- Reiniciar la app (a veces el foco se pierde).
- En la búsqueda manual, teclear el código alfabéticamente.

## Buenas Prácticas del Cajero

1. **Siempre cobrar antes de quitar un producto del carrito** (si ya se avanzó en el proceso).
2. **Verificar el total antes de pedir el pago** (el sistema muestra un resumen final).
3. **Contar el vuelto dos veces** antes de entregarlo al cliente (specially en efectivo).
4. **Registrar mermas al momento** de identificar la pérdida, no al final del día (para tener registro preciso).
5. **Hacer respaldo al menos una vez por día**, preferiblemente al cierre.
6. **Si hay dudas sobre un precio o promoción**, consultar al dueño antes de registrar, no adivinar.
7. **Usar el PIN de cada cajero**, no compartir el PIN del dueño para cada transacción.