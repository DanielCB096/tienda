# Manual del Dueño / Administrador

## Acceso

- **PIN**: Ingresar el PIN de 4-6 dígitos que se configuró al instalar.
- **Recuperar PIN**: Si se olvida, el desarrollador puede ayudar mediante validación de identidad (no hay "backdoor" por seguridad y modelo de costo $0).

## App para Windows y Android (base implementada)

1. **Primer arranque**: si la base está vacía, se abre el asistente. Captura nombre de la tienda, giro, impuesto, comisión de tarjeta, fondo de caja, fiado y su límite, días entre respaldos y el PIN del dueño (se pide dos veces).
2. **Inicio de sesión**: escribe tu PIN. Después de 3 intentos incorrectos la app bloquea el acceso hasta cerrarla y abrirla de nuevo.
3. **Pestañas**:
   - **Inicio**: ventas de hoy (incluye anuladas), efectivo esperado del periodo, productos con stock bajo, fecha del último respaldo y aviso si el respaldo está vencido.
   - **Vender**: punto de venta con búsqueda o escaneo, carrito, cobro en efectivo, tarjeta, mixto o fiado, y ticket interno con QR que se puede compartir como texto o copiar.
   - **Inventario**: catálogo con stock bajo y valorizado, búsqueda o escaneo, alta/edición, entradas, mermas, ajustes e historial; el dueño controla costos, precios y ajustes.
   - **Ventas**: lista de ventas del día con folio, total, método, hora y estado; al tocar una venta se abre su detalle con líneas, pagos, comisión y datos de anulación, y se puede reimprimir el ticket o anular la venta con permiso.
   - **Clientes**: directorio con búsqueda, filtros de saldo e inactivos, alta, abonos, edición, estado de cuenta y baja/reactivación lógica (solo dueño). Los abonos siguen permitidos para liquidar una cuenta inactiva.
   - **Proveedores**: directorio con búsqueda, filtros de saldo e inactivos, alta, pagos, edición, estado de cuenta y baja/reactivación lógica (solo dueño). Los pagos siguen permitidos para liquidar una cuenta inactiva.
   - **Gastos**: resumen de lo gastado en total, lo pagado del efectivo de la caja y lo pagado con otra fuente; historial de los últimos 200 gastos y alta de gastos con concepto, monto, método, origen y observaciones (dueño o encargado).
   - **Caja**: periodo abierto (efectivo esperado, fondo, ventas por método, abonos, ingresos/retiros y gastos), cierre de corte con diferencia justificada, conteo por billetes y monedas con desglose guardado, registro de ingresos y retiros, abonos de fiado e historial de los últimos 20 cortes.
   - **Ajustes**: datos de la tienda, reglas configuradas, rutas de la base y de los respaldos, último respaldo, botón para crear un respaldo, edición de la configuración, gestión de usuarios y PIN (solo dueño) y cierre de sesión.
4. **Importante**: desde la app ya se vende, se opera el inventario, se gestionan clientes y proveedores (incluida la baja lógica), se registran gastos, se opera la caja y se anulan ventas desde Ventas. La baja/reactivación de cuentas es exclusiva del dueño; las cuentas inactivas conservan saldo e historial y permiten liquidar lo pendiente. Un cliente inactivo no admite nuevas ventas a fiado. El desglose del conteo se guarda con el corte y se consulta en el historial; el catálogo aún no filtra por categoría.
5. **Dónde están los datos**: en Windows, `%LOCALAPPDATA%\SistemaTienda\com.sistematienda.tienda\Data\tienda.db` y los respaldos en la carpeta `respaldos` junto a ese archivo. En Android están en el almacenamiento privado de la app. Las rutas exactas se muestran en Ajustes.

## Pantallas Principales

### 1. Inicio / Panel de Día

Muestra al abrir la app (después del PIN), en la pestaña **Inicio**:

- **Fecha de hoy** y nombre de la tienda.
- **Ventas de hoy**: cantidad de ventas vigentes, total cobrado y cuántas se anularon.
- **Efectivo esperado**: monto del periodo abierto e inicio del periodo con el fondo incluido.
- **Stock bajo**: cuántos productos necesitan revisión.
- **Último respaldo**: fecha, estado y aviso cuando el intervalo configurado ya venció.

### 2. Catálogo de Productos

Acceso en la app: pestaña **Inventario**.

- Listado de todos los productos con stock, mínimo, categoría y precio; resumen de stock bajo y valorizado.
- **Acciones**: buscar por nombre o escanear el código, dar de alta, editar, importar CSV o Excel (`.xlsx`), registrar entrada, merma o ajuste, y consultar movimientos. El borrado no está implementado.
- **Precios y ajustes**: solo el dueño puede cambiar costo/precio desde el formulario y ajustar el stock; el encargado puede editar los demás datos, registrar entradas o mermas y, al recibir mercancía, actualizar el costo del catálogo desde la entrada (queda en la bitácora). El dueño puede marcar **Actualizar el precio a $X** para conservar el margen en pesos.
- **Stock actual**: se muestra el stock disponible y se actualiza por movimientos; nunca se edita directamente desde el formulario.

#### Importar productos desde CSV o Excel

En **Inventario**, elige **Importar CSV/Excel** y selecciona un archivo `.csv` o `.xlsx`. Solo dueño y encargado tienen acceso. En Windows se abre el explorador de la propia app (Descargas, Escritorio, Documentos o una ruta escrita); en Android se abre el selector del sistema. El botón **Plantilla** descarga un CSV con los encabezados correctos. Ambos formatos usan estos encabezados: `CodigoBarras`, `Nombre`, `Costo`, `Precio`; también pueden incluir `Stock`, `StockMinimo`, `Categoria` e `Impuesto`. En CSV, el archivo debe usar UTF-8, comas como separador y comillas dobles para campos con comas. En Excel se lee la primera hoja y la primera fila no vacía como encabezados. Los importes se expresan en pesos con punto decimal (por ejemplo, `12.50`), igual sin importar la región configurada en Windows.

Antes de guardar se muestra una **vista previa**: filas leídas, cuántas se importarán, cuántas se omitirán y el motivo por número de fila. Si no hay ninguna fila válida, no se guarda nada. Al confirmar, las filas válidas se guardan como un **lote** con número y fecha; si algo salió mal, en **Inventario → Lotes** se puede **revertir** el lote: se devuelve el stock y los productos quedan inactivos, sin borrar el historial. No se revierte un lote que ya tuvo ventas o compras. Los códigos duplicados en el archivo o ya existentes se omiten; no se reemplazan productos. `Stock` es opcional, vale 0 por defecto y se registra como movimiento inicial; `StockMinimo` vale 5 por defecto; `Impuesto` usa la tasa predeterminada de la tienda si se deja vacío. Las fórmulas de Excel no se calculan y las filas que las contienen se omiten; no se admite el formato antiguo `.xls` ni hay plantillas por giro. Si los encabezados o el archivo no se pueden leer, se cancela todo el archivo sin guardar productos. Las demás reglas están en [modulo-inventario.md](../02-modulos/modulo-inventario.md#importar-productos-desde-csv).

### 3. Registrar Venta

Acceso rápido desde el panel principal o menú.

- Escanear código de barras o buscar producto.
- Seleccionar cantidad.
- Elegir método de pago (Efectivo / Tarjeta / Mixto / Fiado).
- Ver total y cambio (si es efectivo).
- Generar y mostrar/compartir ticket.

#### Descuentos

- **Por producto**: en el carrito, el botón **%** abre el descuento del renglón. Se captura como porcentaje o como monto en pesos; el total se recalcula al instante y el ticket muestra el descuento aplicado.
- **A toda la venta**: el botón **Descuento a toda la venta** reparte el mismo porcentaje entre todos los productos, o el monto proporcional. No deja porcentajes de 100 % ni montos mayores al subtotal.
- Solo dueño y encargado con permiso `Aplicar descuento` pueden descontar; el empleado no ve los botones. Cada descuento queda en la bitácora.

#### Tickets en espera

- Si el cliente no puede pagar en ese momento, usa **Guardar en espera** y ponle una nota (por ejemplo, "Cliente vuelve"). El carrito se vacía y el ticket queda en la lista **En espera**.
- Los tickets en espera **no apartan stock**: el producto sigue disponible para otra venta y el stock se valida al cobrar.
- Se conservan aunque cierres la app; el máximo es de 10 tickets. Al retomarlo, la app avisa si algún precio cambió y recalcula.
- Mientras no se cobre, el ticket sigue en la lista con la nota "Retomado por ti (sin cobrar)". Al cobrarlo se cierra y desaparece de la lista.

#### Historial por rango

- En **Ventas** puedes filtrar con **Desde** y **Hasta**, o con los botones **Hoy** y **Este mes**. La lista muestra folio, total, método, hora y estado, con el total cobrado y las anuladas del rango.



- En **Ventas**, toca una venta para abrir el detalle con folio, fecha, cajero, estado, líneas, pagos, comisión y cliente si fue fiado.
- **Ver ticket** reabre el ticket con su QR; si la venta está anulada, muestra el sello con usuario, fecha y motivo.
- **Anular venta** (solo dueño o encargado): escribe el motivo y confirma escribiendo `ANULAR`.
- Se anula la venta completa; el sistema devuelve el stock con el costo congelado, revierte el saldo si fue fiado y deja el registro en la bitácora. La venta original no se edita ni se borra.
- El reembolso se registra en la venta anulada, por método y en partes. El efectivo genera un retiro de caja en el periodo abierto; el fiado no se reembolsa porque la anulación revierte el saldo.
- No se puede anular una venta que ya quedó incluida en un corte cerrado. La misma operación sigue disponible en la consola: Ventas → [3].

### 4. Corte de Caja

Acceso en la app: pestaña **Caja** (requiere PIN de dueño o encargado; el retiro es solo del dueño).

- **Conteo por denominaciones**: anota cuántos billetes y monedas hay de cada valor; el subtotal y el total se calculan solos y el importe pasa a **Efectivo contado** en solo lectura. También puedes capturar el total directamente. **Limpiar conteo** borra las cantidades y devuelve la captura manual.
- **Cierre**: revisa el efectivo esperado contra el contado, justifica cualquier diferencia y confirma; el periodo queda cerrado e inmutable y el siguiente arranca con lo contado.
- **Historial**: consulta los últimos 20 cortes con periodo, esperado, contado, diferencia coloreada, responsable, fecha, desglose de billetes y monedas cuando se capturó y observaciones.

### 5. Reportes y Utilidad

Acceso en la app: pestaña **Reportes** (visible para dueño, encargado y empleado porque todos tienen el permiso `Consultar`).

- **Periodo**: elige **Hoy**, **Este mes** o **Rango** con fecha desde y hasta; **Ver** consulta el rango y **Actualizar** vuelve a leer el periodo seleccionado.
- **Resumen**: utilidad neta del periodo en grande, número de ventas y periodo consultado.
- **Desglose**: ventas cobradas, costo de ventas, comisión de tarjeta, utilidad bruta, mermas, gastos y utilidad neta.
- **Cobros por método**: efectivo, tarjeta y fiado con su número de ventas e importe.
- **Comparar con periodo anterior**: ventas, utilidad neta y gastos contra el bloque previo de la misma duración, con diferencia y porcentaje.
- **Cálculo**: utilidad bruta = ventas − costo de ventas − comisión de tarjeta; utilidad neta = bruta − mermas − gastos. Las ventas anuladas no se incluyen.
- **Color**: la utilidad bruta y neta se ven en verde cuando son positivas o cero y en rojo cuando son negativas.
- **Exportar CSV / Exportar PDF**: generan un archivo con el desglose del periodo y abren el diálogo del sistema para compartirlo, guardarlo o imprimirlo; el CSV se puede abrir en Excel y el PDF se imprime con cualquier lector.
- **Pendiente**: ventas por día y desglose por producto o categoría.

### 6. Configuración

- **Editar configuración**: solo el dueño; nombre, giro, impuesto predeterminado, comisión de tarjeta, fondo de caja, fiado y su límite, días entre respaldos y minutos de inactividad antes de bloquear. Los cambios quedan en la bitácora.
- **Usuarios y PIN**: solo el dueño; alta, nombre, rol (dueño, encargado, empleado) y PIN con bitácora. El permiso **Ver costos** se concede a un encargado en concreto; no se hereda por rol.
- **Auditoría → Ver bitácora**: solo el dueño; últimos 200 movimientos sensibles con usuario, acción, entidad, datos antes/después y motivo; filtros por usuario y acción.
- **Licencia**: muestra si está en prueba o con licencia perpetua, los días restantes y el botón para cargar un archivo `.poslic`. Si la prueba vence o falta la licencia, la app **avisa pero no bloquea las ventas**.
- **Respaldo**: última copia verificada, respaldos recientes, crear respaldo ahora, exportarlo a otro lugar, restaurar desde archivo o desde la lista, activar el cifrado con clave, paquete de soporte, copiar la ruta y abrir la carpeta.
- **Cerrar sesión** y bloqueo automático por inactividad.

Los métodos de pago (efectivo, tarjeta, mixto y fiado) están siempre disponibles; no se activan ni desactivan desde aquí. No hay cargos recurrentes ni tasas de impuesto por producto: el impuesto es un porcentaje predeterminado de la tienda, que cada producto puede ajustar al editarlo.

### 7. Clientes (si fiado activado)

Acceso en la app: pestaña **Clientes**.

- **Directorio**: lista con nombre, teléfono, saldo y estado (“Con saldo pendiente” o “Al día”), más el resumen de clientes, con saldo y total por cobrar.
- **Buscar y filtrar**: busca por nombre o teléfono sin distinguir mayúsculas ni acentos; alterna entre **Todos**, **Con saldo** e **Inactivos**.
- **Nuevo cliente**: pide nombre, teléfono opcional y saldo inicial opcional (solo para deudas que ya existían).
- **Registrar abono**: dueño o encargado; el monto no puede superar el saldo. Elige el método (**Efectivo**, **Tarjeta**, **Transferencia** u **Otro**). El abono reduce el saldo y queda en la bitácora; solo el efectivo entra al corte del periodo.
- **Estado de cuenta**: toca **Estado** en el renglón del cliente. Muestra su teléfono, la fecha en que se registró, el saldo vigente, el total fiado, el total abonado y la lista de ventas a fiado y abonos del más reciente al más antiguo. Las ventas anuladas no aparecen. Desde ahí también puedes abonar.
- **Editar datos**: dueño o encargado, desde el estado de cuenta. Corrige nombre y teléfono; queda en la bitácora con los datos anteriores y nuevos. El saldo no se edita: solo cambia con ventas y abonos.
- **Dar de baja o reactivar**: solo el dueño, desde el renglón del cliente y con confirmación. La cuenta y su saldo se conservan; puedes seguir registrando abonos para liquidarla. Una cuenta inactiva no se puede seleccionar para nuevas ventas a fiado.
- **Exportar CSV / Exportar PDF**: generan el estado de cuenta y abren el diálogo del sistema para compartirlo, guardarlo o imprimirlo.
- **Pendiente**: recordatorio por WhatsApp y envío automático del estado de cuenta.

### 8. Proveedores (pestaña Proveedores)

Acceso en la app: pestaña **Proveedores**.

- **Directorio**: lista con nombre, clave o RFC, teléfono, dirección, saldo y estado (“Saldo pendiente” o “Al día”), más el resumen de proveedores, con saldo y total por pagar.
- **Buscar y filtrar**: busca por nombre, clave o teléfono sin distinguir mayúsculas ni acentos; alterna entre **Todos**, **Con saldo** e **Inactivos**.
- **Nuevo proveedor**: pide nombre; clave o RFC, teléfono, dirección y saldo inicial son opcionales. El saldo inicial solo sirve para deudas que ya existían.
- **Registrar pago**: dueño o encargado; el monto no puede superar el saldo. Elige el método (**Efectivo**, **Tarjeta**, **Transferencia** u **Otro**). El pago reduce el saldo y guarda un movimiento inmutable con fecha, monto, método, usuario y saldo antes/después; si es en efectivo, genera además un retiro de caja por el mismo monto en la misma operación, así que el efectivo esperado del corte baja automáticamente. Los métodos que no son efectivo no tocan la caja.
- **Estado de cuenta**: toca **Estado** en el renglón del proveedor. Muestra clave o RFC, teléfono, dirección, la fecha en que se registró, el saldo pendiente, el total pagado y la lista de pagos del más reciente al más antiguo con el método, el usuario, el saldo antes y después y, si fue en efectivo, el retiro de caja ligado. Los pagos anteriores a esta versión (esquema v8) no se pueden reconstruir y los previos a la v9 no tienen método; la pantalla lo advierte.
- **Editar datos**: dueño o encargado, desde el estado de cuenta. Corrige nombre, clave o RFC, teléfono y dirección; queda en la bitácora con los datos anteriores y nuevos. El saldo solo cambia con pagos.
- **Dar de baja o reactivar**: solo el dueño, desde el renglón del proveedor y con confirmación. La cuenta y su historial se conservan; puedes seguir registrando pagos para liquidar el saldo.
- **Registrar compra** (dueño o encargado): busca productos, captura cantidad y costo, revisa el total y guarda. La compra aumenta el stock, actualiza el costo al último costo y suma al saldo del proveedor; el pago se hace después.
- **Exportar CSV / Exportar PDF**: generan el estado de cuenta y abren el diálogo del sistema para compartirlo, guardarlo o imprimirlo.
- **Pendiente**: catálogo de productos por proveedor y órdenes de compra.

### 9. Gastos (pestaña Gastos)

- **Editar**: toca un gasto del historial para corregir concepto, monto, método, origen u observaciones. La fecha no cambia y no se puede editar si el gasto ya quedó en un corte cerrado.


Acceso en la app: pestaña **Gastos**.

- **Resumen**: total gastado, lo pagado del efectivo de la caja y lo pagado con otra fuente, más el número de gastos registrados.
- **Historial**: los últimos 200 gastos del más reciente al más antiguo, con concepto, fecha, método, origen y observaciones.
- **Nuevo gasto**: solo dueño o encargado. Pide concepto y monto; método de pago (Efectivo, Tarjeta, Transferencia u Otro), el interruptor **Salió del efectivo de la caja** y observaciones opcionales.
- **Efecto en el corte**: si el gasto salió del efectivo de la caja, reduce el efectivo esperado del corte; si es externo, no toca la caja y solo reduce la utilidad.
- **Pendiente**: editar o borrar gastos, capturar una fecha retroactiva y ver el reporte por categoría o periodo en la app (sigue en la consola). La verificación manual de esta pantalla en Windows y Android está pendiente (2026-11-10).

## Ticket interno y QR

### ¿Qué es?

El ticket es un texto interno generado en el momento de la venta; NO tiene validez fiscal. Incluye:

- Nombre de la tienda.
- Folio, fecha y hora, y cajero.
- Lista de productos comprados (cantidad, nombre, precio unitario e importe).
- Total y método de pago (Efectivo/Tarjeta/Mixto/Fiado); en mixto, el desglose de efectivo y tarjeta; en fiado, el cliente.
- En efectivo, el monto recibido y el cambio; se guardan con la venta y la reimpresión también los muestra (esquema v12). Las ventas anteriores solo muestran el total.
- Comisión de tarjeta cuando aplica.
- Un QR informativo offline con folio, fecha, estado, total, método pago y hasta diez productos, con la leyenda “No es un comprobante fiscal”.
- Si está anulada, el sello con usuario, fecha, motivo y la leyenda de que ya no es válido.

### Cómo se comparte

1. Después de finalizar la venta, la app muestra el ticket con el QR.
2. El cajero toca **Compartir** para enviar el texto por el diálogo del sistema (WhatsApp, correo u otra app instalada) o **Copiar** para el portapapeles.
3. El QR se muestra en pantalla y se puede compartir como imagen PNG con el diálogo del sistema o como texto; no es un comprobante fiscal.

### Historial de tickets

- En **Ventas** se listan las ventas del día; al tocar una se abre el detalle y **Ver ticket** reimprime el ticket con el QR.
- La consulta de fechas anteriores y la reventa todavía no están implementadas en la app.

## Respaldos y Recuperación (Guía Rápida para el Dueño)

### Ver el estado de respaldo

1. Ir a Configuración → "Respaldo y Restauración".
2. Ver "Último respaldo: hace X días".
3. Ver intervalo configurado.

### Hacer un respaldo manual

1. En la app, abrir la pestaña **Ajustes**.
2. Tocar **Crear respaldo ahora**.
3. La app crea una copia verificada en la carpeta `respaldos` y muestra la ruta del archivo.
4. En la consola, la misma acción está en Configuración → Respaldo y restauración.

La app también intenta crear un respaldo automático al iniciar y al cerrar sesión, según el intervalo configurado (0 desactiva el respaldo automático).

### ¿Cuándo restaurar?

- Si la tablet falla, se pierde o se roba.
- Si después de una actualización la app se comporta raro.
- Antes de hacer cambios mayores (nueva configuración de impuestos, agregar muchos productos).

### Restaurar en un equipo nuevo o si la app no abre

1. Instala POSale en el equipo nuevo.
2. En la pantalla **Configuración inicial**, toca **Restaurar un respaldo**.
3. En Windows se abre un explorador con Descargas, Escritorio, Documentos y la carpeta de respaldos; toca el archivo. En Android se usa el selector del sistema. Si está cifrado, escribe la clave de 24 caracteres.
4. Confirma. La app vuelve al inicio de sesión y entras con el PIN de ese respaldo.
5. Si la app muestra **No se pudo iniciar**, usa **Restaurar un respaldo** en esa misma pantalla.

### Cómo restaurar

1. Ir a Configuración → "Respaldo y Restauración".
2. Tocar "Restaurar desde respaldo".
3. Elegir qué fecha/archivo restaurar.
4. Confirmar. La app se reiniciará con los datos del respaldo.

### Si una actualización falla

1. La app intenta respaldar y migrar sola; si algo falla, restaura el respaldo y muestra el error.
2. Si la app nueva no abre, pide al desarrollador que ejecute `h5-instalar.ps1 -Revertir`; vuelve a la versión anterior sin tocar los datos.
3. No borres la carpeta de datos ni la de respaldos para "arreglarlo".

### Buenas prácticas

- **Hacer respaldo después de un día intenso** (muchas ventas).
- **Hacer respaldo antes de cualquier actualización de la app**.
- **Guardar un respaldo en USB** cada semana o cada quincena.
- **Verificar el indicador "hace X días"** cada lunes por la mañana.

### Preguntas Frecuentes

- **¿Y si se me llena la memoria de la tablet?**
  - El sistema no borra automáticos los datos viejos. El dueño debe archivar o limpiar historial viejo (consultar con el desarrollador). Recomendación: cada 2-3 años, hacer un "archivo histórico" y empezar con una base limpia.
- **¿Puedo tener la base de datos en dos tablets?**
  - No recomendado para el MVP. Cada tablet tiene su propia base de datos. Si necesitas datos en dos tablets, hacer un respaldo en la original y restaurar en la nueva (o viceversa), pero los cambios hechos en una no se replican automáticamente.
- **¿Pierdo mis datos si la tablet se descarga completamente?**
  - No, si hiciste un respaldo antes. La base de datos SQLite se guarda en el almacenamiento interno y persiste aunque la tablet se apague. El riesgo es si el hardware falla (disco dañado), por eso los respaldos en USB o nube personal son importantes.