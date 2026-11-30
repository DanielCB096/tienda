# AGENTS.md — Instrucciones para agentes de IA

Punto de entrada para cualquier IA o persona que trabaje en este repositorio. Léelo completo antes de tocar código. Las reglas del dueño están en [CLAUDE-tienda.md](CLAUDE-tienda.md); este archivo las resume y añade el protocolo para trabajar en paralelo sin pisarse.

## Lectura obligatoria (en orden)

1. [CLAUDE-tienda.md](CLAUDE-tienda.md) — reglas del dueño.
2. [SistemaTienda/docs/README.md](SistemaTienda/docs/README.md) — índice y estado.
3. [SistemaTienda/docs/coordinacion.md](SistemaTienda/docs/coordinacion.md) — tablero: qué está tomado y por quién.
4. [SistemaTienda/docs/roadmap.md](SistemaTienda/docs/roadmap.md) — prioridades.
5. [SistemaTienda/docs/deuda-tecnica.md](SistemaTienda/docs/deuda-tecnica.md) — atajos aceptados.
6. El documento del módulo o proceso que vas a tocar (`SistemaTienda/docs/02-modulos/`, `03-procesos/`).

## Reglas duras (resumen)

- Responde y documenta en **español (México)**. Código en inglés; textos de interfaz en español.
- **Nunca trabajes sobre `main`.** Una rama por tarea: `feat/...`, `fix/...`, `docs/...`, `test/...`.
- Commits pequeños, en español, imperativo y con prefijo: `feat:`, `fix:`, `docs:`, `test:`, `refactor:`, `chore:`.
- No hagas commit de `bin/`, `obj/`, `*.db`, respaldos, secretos ni datos reales. `.gitignore` ya los cubre.
- **El stock es la suma de movimientos.** Nunca edites `Productos.Stock` directamente; usa las operaciones de inventario.
- Ventas, abonos, compras y ajustes son **atómicos**: todo en una transacción o nada.
- **El historial no se edita ni se borra**: se corrige con un movimiento nuevo (motivo, usuario, fecha).
- PIN siempre hasheado (PBKDF2-SHA256); nunca texto plano. Permisos validados en la lógica, no solo ocultando menús.
- **100 % offline.** Sin servicios de pago, nube ni dependencias que requieran servidor.
- Dinero: **siempre centavos enteros** (`long` en C#, `INTEGER` en SQLite). Usa `Core/Dinero.cs` para convertir, multiplicar, calcular porcentajes y formatear; los porcentajes (impuesto, comisión) sí van en `decimal`.
- Si una regla de negocio no está clara, **pregunta**. No inventes reglas ni cálculos fiscales.
- Antes de commit final: `git diff --stat`, build y pruebas en verde.
- Operaciones destructivas (`reset --hard`, `push --force`, `clean -fd`, borrar ramas): pide confirmación.

## Protocolo de coordinación (obligatorio)

Puede haber otra IA trabajando en paralelo. El tablero es [SistemaTienda/docs/coordinacion.md](SistemaTienda/docs/coordinacion.md).

### Antes de empezar

1. `git fetch origin` y `git status`. Si hay cambios sin guardar, no los descartes: avisa.
2. Abre el tablero y verifica que tu tarea no esté tomada.
3. Crea tu rama desde `feat/base-compilable` (o desde `main` cuando el PR esté integrado).
4. Reclama la tarea en el tablero: agente, rama, fecha y archivos que vas a tocar.
5. Haz el reclamo en tu primer commit, junto con el cambio.

### Mientras trabajas

- **No edites archivos reservados por otro agente.** Si los necesitas, acuerda el orden.
- `SistemaTienda.Infrastructure/Database.cs` y `SistemaTienda.Presentation/Program.cs` son puntos calientes: **un solo agente a la vez** en cada uno.
- Sincroniza con la rama base con frecuencia para reducir conflictos.
- No refactorices lo que no se te pidió ni reescribas trabajo ajeno.

### Al terminar

1. `dotnet build` y `dotnet test` en verde.
2. Actualiza el tablero (estado Hecho + hash), `changelog.md`, `roadmap.md` y `deuda-tecnica.md` si aplica.
3. Push de tu rama y abre un PR contra `main`. No hagas merge sin revisión.
4. No borres trabajo de otros ni reescribas commits ajenos.

## Cómo trabajar sin pisarse (misma máquina)

No compartas la misma carpeta de trabajo con otra IA. Usa un clon o un worktree:

```bash
# Opción A: clon independiente
git clone https://github.com/DanielCB096/tienda.git tienda-ia2
cd tienda-ia2
git checkout feat/base-compilable
git checkout -b feat/mi-tarea
```

```bash
# Opción B: worktree desde el repo existente
git worktree add ../tienda-ia2 -b feat/mi-tarea feat/base-compilable
```

Cada agente: su carpeta, su rama y su PR.

## Estado del proyecto (2026-11-21)

- **`main` ya contiene todo el trabajo** (`86cbf67`, 113 commits, 246 pruebas): el 2026-11-12 se fusionaron en orden los PR #4, #5, #7, #8, #9, #10, #11, #13, #14, #15, #16, #17 y #18 con merge commit. Los PR #1, #3 y #6 se cerraron sin fusionar porque su contenido ya estaba en la cadena (eran contra ramas intermedias o duplicaban #5). No queda ningún PR abierto.
- Las ramas `feat/*` se conservan como respaldo, sin borrar: `feat/base-compilable`, `feat/migraciones-respaldo`, `feat/ventas-pos`, `feat/corte-caja`, `feat/centavos-enteros`, `feat/integracion-t4-t9`, `feat/reportes-utilidad`, `feat/respaldo-automatico`, `feat/anulacion-ventas`, `feat/ui-maui` y las de la app MAUI hasta `feat/pago-proveedores-metodo`.
- Trabajo nuevo: rama desde `main` actualizado; ya no hay que partir de `feat/base-compilable`.
- T26 quedó implementada en `feat/duplicados-clientes-proveedores` (`e87ea40`): avisos no bloqueantes de posibles duplicados en altas y ediciones MAUI, y en altas desde la consola. T27 quedó implementada en `feat/baja-clientes-proveedores` (`a8f6876`). Ambas, junto con T28, se verificaron en vivo en Windows el 2026-11-19.
- Build: 0 errores, 0 advertencias. La suite pasa **483 pruebas** en local el 2026-11-25 (incluye `DesgloseCajaTests`, `AbonosMetodoPagoTests`, `ExportadorCsvTests`, `PdfExportTests`, `QrImagenServiceTests`, `EfectivoRecibidoTests`, `ConfiguracionEdicionTests`, `UsuariosPinTests`, `ReportesTests`, `PeriodoReporteTests`, `ComprasProveedorTests`, `FechasLocalesTests`, `SemillaTests`, `SugerenciasProductosTests`, `TicketServiceTests`, `PermisosAccionTests`, `ManifiestoServiciosTests`, `BloqueoAccesoTests`, `CifradoRespaldoTests` y `RespaldoCifradoServiceTests` (incluye el paquete de soporte cifrado) `CaracterizacionInventarioTests` y `CaracterizacionCajaReportesTests`); la app MAUI compila para Windows en local y para Windows y Android en CI. Los CI anteriores de PR #8 a #18 se registran en sus entradas históricas.
- Cierre H2.3b: el asistente inicial ofrece el cifrado con tarjeta y el paquete de soporte se cifra con la misma clave.
- Respaldos cifrados H2.3: AES-256-GCM + PBKDF2-SHA256 (600k), clave de 120 bits en DPAPI/SecureStorage y tarjeta de recuperación; los respaldos nuevos se cifran y la restauración pide la clave. Esquema v16.
- H4.1: gasto de caja solo en efectivo (ADR-006); corte y reportes caracterizados; la venta mixta no se duplica.
- H4.2: bitácora atómica en venta, anulación, abono, gasto, movimiento de caja, corte, compra, pago, inventario (entrada, merma, ajuste), productos, clientes, proveedores, usuarios y configuración (ADR-007). Solo los respaldos, que son archivos fuera de SQLite, se auditan después.
- H6.1: importación con vista previa, lote auditable, plantilla y reversión compensatoria (ADR-009); 3000 filas en una transacción.
- H6.2: tickets en espera persistidos (esquema v19), sin reservar stock, precios recalculados con aviso, máximo 10 y venta atómica que cierra el ticket.
- Descuento por producto (% o monto, distinto por renglón y atajo para toda la venta) con permiso de dueño/encargado, IVA y comisión sobre el neto, bitácora y esquema v20/v21; 513 pruebas; verificado en Windows el 2026-11-26.
- Costo del catálogo en entradas: la entrada actualiza `Productos.Costo` (casilla para conservar) y, si el dueño lo marca, el precio conservando el margen en pesos; bitácora; 525 pruebas; verificado en Windows el 2026-11-27.
- Licencia offline perpetua firmada (RSA-PSS) con prueba de 30 días, avisos sin bloqueo e importación desde Ajustes. `LicenciaFirma` usa `SistemaMaestro.Core` manteniendo el formato histórico; **552 pruebas**.
- `SaludService` escribe `health.json` junto a la base al arrancar, con licencia y último respaldo, y publica una copia en `%ProgramData%\SistemaMaestro\health\posale.json` para el panel del dueño.
- Reembolso de ventas anuladas por método y en partes; el efectivo genera retiro de caja y el fiado no se reembolsa (v22); 534 pruebas; verificado en Windows el 2026-11-27.
- Día completo simulado: `DiaCompletoTests` cubre ventas de todos los tipos, descuentos, anulaciones, reembolsos, abono, gasto, merma y compra, y cuadra reportes y caja; el escenario `demo` incluye esos casos; 535 pruebas; verificado en Windows el 2026-11-27. Migrador de esquema sin pooling para evitar conexiones con esquema viejo en pruebas.
- Reportes por producto/categoría y edición de gastos (bloqueada tras corte cerrado) con 499 pruebas; verificado en Windows el 2026-11-26.
- Ventas por rango: historial con Desde/Hasta, Hoy/Este mes, tarjeta de total cobrado y anuladas marcadas; 492 pruebas; verificado en Windows el 2026-11-26.
- H2 A3: restauración guiada en el asistente y en la pantalla de arranque fallido, con confirmación y clave; 489 pruebas. Verificado en Windows el 2026-11-26 (botón, ruta, confirmación y PIN); en Windows se usa un explorador propio porque los selectores nativos fallan sin empaquetar; Android conserva el selector. Pendiente Android y arranque fallido.
- Marca: nombre visible **POSale**, icono de canasta con etiqueta y peso; los identificadores internos y la ruta de datos siguen como `SistemaTienda` (ADR-010).
- Piloto preparado: plan, instalación/día 0, checklist, capacitación, tarjeta del cajero, guion de 30 días, incidencias, privacidad y criterios de éxito en `SistemaTienda/docs/08-piloto/`; kit con `scripts/piloto-preparar.ps1` (probado con paquete real/simulado). Listo para ejecutar con una tienda.
- H6.3: búsqueda medida con 3000 productos (33.52 ms sugerencias, 28.08 ms nombre, 0.07 ms código en Windows Release), camino rápido ASCII, tope de 200 resultados y pruebas de escáner. Verificado en Android el 2026-11-25 (POCO X6 Pro 5G): búsqueda sin acentos, código completo, tickets persistentes, cobro y descarte; ver `verificacion-h6-android.md`. También verificado en el teléfono: vista previa 3/2/1, importación del lote #2 y reversión con productos inactivos y stock 0. Pendiente medición instrumentada y escáner físico. H6 cerrado.
- H5: manifiesto de versión/esquema, `ActualizadorEsquema` con respaldo, migración, arranque de prueba y restauración automática, y paquete de Windows con instalación por versiones y `-Revertir` (ADR-008). Los CSV neutralizan fórmulas. Verificación en máquina limpia y corte de energía real pendientes.
- H3: el stock se deriva del log de movimientos; `InsertarMovimiento` es el único que actualiza la caché y la migración v17 reconcilia. 6 pruebas de caracterización (430 en total).
- Bloqueo H2.2: 5 intentos fallidos bloquean 3 minutos (estado persistido en `EstadoAcceso`, esquema v15); la inactividad bloquea la pantalla sin cerrar la app y conserva el carrito. Los errores no controlados se registran en `logs/errores.log`.
- Permisos H2.1: `VerCostos` es por usuario; el encargado no ve costos ni utilidad salvo concesión. `ExportarDatos` para dueño y encargado. Las pestañas se arman por permiso.
- Datos de prueba: `SistemaTienda/SistemaTienda.Semilla` genera escenarios `limpio` (base vacía para el asistente), `configurado` (tienda y catálogo) y `demo` (ventas, caja, corte y respaldo). Ver `SistemaTienda/docs/07-pruebas/datos-de-prueba.md`.
- En T26, la solución compiló sin errores ni advertencias, pasaron **248 pruebas** y la app MAUI de Windows compiló sin errores ni advertencias; los avisos de duplicado de cliente y proveedor se verificaron en vivo el 2026-11-19.
- En T27, la solución compiló sin errores ni advertencias y pasaron **252 pruebas**; MAUI Windows también compiló sin errores ni advertencias. La baja, reactivación, filtros de inactivos y distintivo se verificaron en vivo el 2026-11-19.
- Verificación en vivo del 2026-11-19 encontró que el alta de clientes y proveedores guardaba `FechaRegistro` en UTC (`datetime('now')`). Se corrigió para guardar la hora local con la prueba `FechasLocalesTests`; los registros anteriores conservan su valor UTC y no se reescriben.
- Android verificado el 2026-11-19 en un Redmi Note 13 (Android 16 / API 36): instalación por `adb`, asistente, login, inventario, POS en efectivo con cambio y QR, ventas con reimpresión y anulación, caja con conteo y corte, reportes, clientes (duplicado y baja/reactivación), proveedores (duplicado, pago con retiro de caja y estado de cuenta), gastos e importación CSV/XLSX. La prueba encontró que los CSV con MIME genérico no eran seleccionables; se añadieron los MIME habituales en `InventarioPage`.
- Android verificado el 2026-11-21 en el mismo Redmi Note 13 (Android 16 / API 36): edición de configuración con activación del fiado, alta de usuario con PIN y login con ese PIN, abono por transferencia sin afectar el efectivo, corte con desglose persistido y diferencia cero, exportación CSV por el diálogo de compartir, QR del ticket compartido como PNG y reimpresión con recibido/cambio. La app quedó instalada y sin datos de prueba.
- POS verificado manualmente en Windows el 2026-10-25 con datos ficticios: los cuatro métodos de pago, cambio, límite y stock 0, ticket con copiar/cerrar y totales coherentes en Ventas/Caja. Pendientes: botón Compartir y ejecución en Android.
- Caja verificada manualmente en Windows el 2026-10-25: cierre con faltante y observación (corte #1), ingreso, retiro con confirmación, abono de fiado y cierre sin diferencia (corte #2), y en T17 conteo por denominaciones e historial de cortes (corte #3), con el efectivo esperado coincidiendo con la base. Reverificada el 2026-11-19: efectivo esperado $500.00 con venta en efectivo, abono, retiro por pago a proveedor y gasto de caja; conteo de $480.00 por denominaciones, diferencia $0.00 y corte cerrado; el siguiente periodo inicia con fondo de $480.00. Pendientes: desglose persistido, roles distintos al dueño y Android.
- Ventas (T16) verificado manualmente en Windows el 2026-10-25: venta #10 de tres productos, ticket con QR decodificado offline, reimpresión, anulación con motivo y confirmación `ANULAR`, restauración de stock y bitácora; rechazo con motivo vacío, confirmación incorrecta y corte cerrado; encargado ve la acción y empleado no. Reverificado el 2026-11-19: venta en efectivo con cambio y ticket QR, venta a fiado, reimpresión, anulación de la venta en efectivo con devolución de stock, y rechazo de anulación de una venta incluida en un corte cerrado.
- Clientes (T18) verificado en vivo en Windows el 2026-11-19: directorio con búsqueda, filtro de saldo, alta, resumen por cobrar, abono en efectivo y su entrada al corte. Android sigue pendiente.
- Edición y estado de cuenta de clientes (T22) verificado en vivo en Windows el 2026-11-19: botón **Estado** con saldo vigente, total fiado, total abonado e historial de ventas a fiado y abonos (sin anuladas). La edición de nombre y teléfono con permiso `EditarCliente`, bitácora y saldo intacto sigue cubierta por pruebas y conserva la misma pantalla. Android pendiente.
- Proveedores (T19, T23 y T25) verificado en vivo en Windows el 2026-11-19 con datos ficticios: alta, aviso de duplicado, pago con tarjeta (sin caja) y con efectivo (retiro de caja #1), estado de cuenta con saldo, total pagado, método, usuario y retiro ligado, y baja/reactivación. La edición de datos sigue cubierta por pruebas de servicio. Android pendiente.
- Gastos (T21) verificado en vivo en Windows el 2026-11-19: alta de un gasto de caja con método efectivo, resumen por origen, historial y reducción del efectivo esperado del corte. Android pendiente.
- Reportes (T24) verificado en vivo en Windows el 2026-11-19: filtro **Hoy**, ventas cobradas $35.50, costo $18.00, comisión $0.00, utilidad bruta $17.50, gastos $15.00 y utilidad neta $2.50; tras anular la venta en efectivo quedó 1 venta por $15.50 y utilidad neta de -$7.50. Los filtros **Este mes** y **Rango** comparten `PeriodoReporte` con pruebas unitarias. Verificado también en Android 16 el 2026-11-19 (1 venta por $20.00, utilidad neta $10.00).
- Implementado: configuración inicial, usuarios/PIN/roles, edición de la configuración global y gestión de usuarios/PIN desde Ajustes (T34/T35; solo dueño, con bitácora), gastos (consola y app), inventario por movimientos con desactivación de productos, ventas/POS (efectivo, tarjeta, mixto y fiado; costo y precio congelados; comisión; efectivo recibido guardado para reimprimir el cambio; ticket con QR compartible como texto o imagen; anulación completa con reverso), fiado y proveedores con historial, compras con detalle que aumentan stock y saldo al último costo (T39), estados de cuenta con exportación CSV y PDF (T31/T36), duplicados detectados y baja/reactivación lógica (esquema v10; solo dueño; se conservan saldos e historial, se permite liquidarlos y se bloquea nuevo fiado para clientes inactivos), abonos con método de pago (T30; solo efectivo entra al corte), corte de caja, conteo por denominaciones con desglose persistido (esquema v11), bitácora inmutable y permisos en servicios, migraciones con respaldo, respaldo/restauración, dinero en centavos, reportes de utilidad con exportación CSV y PDF y app MAUI para Windows y Android.
- No implementado: baja/eliminación de usuarios, borrado físico de clientes y proveedores, edición/borrado y fecha retroactiva de gastos, filtro por categoría en la app y copia de respaldos a USB/nube.
- Deuda principal: historial de proveedores solo desde el esquema v8 para pagos y v13 para compras (los anteriores no se reconstruyen), merma sin entidad propia, bitácora de respaldos fuera de la transacción, instalación por versiones sin verificar en una máquina limpia, entrada manual de inventario que no actualiza el costo del catálogo, reportes sin ventas por día, descuento por renglón y autorización por PIN, QR limitado a diez productos y app MAUI sin pruebas automatizadas; Android está verificado en un solo fabricante.

## Tareas disponibles

El detalle vive en el tablero. Resumen y criterios de terminado:

### T1 — Migraciones versionadas + respaldo (HECHO)

- Completado en `feat/migraciones-respaldo` (8ead191, 54901bd, 50b35be).
- Runner con `PRAGMA user_version`, respaldo `antes-migrar` verificado, transacción por migración y rollback.
- `RespaldoLocal` + `RespaldoService` con crear/verificar/listar/restaurar; restauración con respaldo `antes-restaurar`.
- Pruebas en `MigracionesRespaldoTests` (9 casos).
- **T2 ya puede usar el esquema v2**: agrega `new Migracion(2, "...", ...)` en `Migraciones.ObtenerTodas()`.

### T2 — Ventas / POS (HECHO)

- Completado en `feat/ventas-pos` (040e77d, d28c223).
- Esquema v2 con `Ventas` y `VentaLineas`; venta atómica multi-línea con movimiento de salida por producto y cargo de fiado en la misma transacción.
- Precio y costo congelados por línea; `ComisionTarjeta` calculada y guardada en la cabecera.
- `VentaService` valida pagos (suma = total), duplicados, cantidades y reglas de fiado (exclusivo, cliente, límite).
- Menú de consola: carrito, cobro, cambio, ticket de texto y ventas del día.
- Pruebas en `VentasTests` (13 casos); total del proyecto: 81 al cerrar T2.
- Pendiente fuera de T2: descuentos (la anulación llegó en T11 y el ticket con QR en T16).

### T8 — Corte de caja (HECHO)

- Completado en `feat/corte-caja` (fc6436b, a172e39, ef96af7, d58f391).
- Esquema v3 con `CortesCaja`, `MovimientosCaja` y `AbonosFiado`; migración con respaldo previo.
- `RegistrarCorteCaja` calcula y guarda en una transacción; periodo desde el `Hasta` anterior (exclusivo), fondo sugerido = contado previo.
- Efectivo esperado = fondo + ventas en efectivo (incluye parte en efectivo de mixtos) + abonos en efectivo + ingresos − retiros − gastos de Caja; diferencia distinta de cero exige motivo.
- Abonos de fiado con historial en la misma transacción que descuenta el saldo.
- Menú [8] Corte de caja: resumen/cierre, ingreso, retiro e historial; Configuración pasa a [9].
- Pruebas en `CorteCajaTests` (13 casos); total: 94.
- El conteo por denominaciones se agregó en T17, solo en la app y sin persistir el desglose.

### T3 — Dinero en centavos enteros (HECHO)

- Completado en `feat/centavos-enteros`.
- `Core/Dinero.cs` centraliza conversión pesos ↔ centavos, multiplicación, porcentaje y formato invariante.
- Entidades y columnas de dinero pasan a `long`/`INTEGER`; los porcentajes siguen en `decimal`.
- Esquema v4 reconstruye las tablas con conversión `CAST(ROUND(col * 100) AS INTEGER)`, conservando Id, FKs e índices.
- Pruebas en `DineroTests` (5 casos) y migración v3 → v4 en `MigracionesRespaldoTests`; total: 114.
- Pendiente fuera de T3: cantidades fraccionarias (kg/litros), que requieren otra unidad mínima.

### T4 — Bitácora y permisos en servicios (HECHO)

- Integrado por Qoder en `feat/integracion-t4-t9` (9d1dc9f, e009af4) sobre el dinero en centavos.
- Esquema v5 con `Bitacora` inmutable (disparadores contra `UPDATE`/`DELETE`), `BitacoraService` y `AutorizacionService`.
- Permisos validados en `ConfiguracionService`, `InventoryService`, `VentaService` y `CorteCajaService`; `SesionActual` se inicia al autenticar.
- Los detalles auditados formatean el dinero con `Dinero.Formatear`.
- Pruebas en `BitacoraPermisosTests` (11 casos).

### T5 — Reportes de utilidad (HECHO)

- Completado en `feat/reportes-utilidad` sobre `feat/integracion-t4-t9`.
- Utilidad bruta = ventas − costo congelado − comisión de tarjeta; utilidad neta = bruta − mermas − gastos.
- Las mermas salen del costo congelado en `MovimientoInventario` (motivo `Merma:%`); los gastos suman ambos orígenes.
- Filtro por día, mes o rango de fechas en la consola; permiso `Consultar` validado en el servicio.
- Pruebas en `ReportesTests` (7 casos); total 157.

### T10 — Respaldo automático (HECHO)

- Completado en `feat/respaldo-automatico` sobre `feat/reportes-utilidad`.
- `RespaldoService.EjecutarAutomaticoSiCorresponde` crea un respaldo verificado cuando venció `RespaldoIntervaloDias` (0 deshabilita); cualquier respaldo previo cuenta para el intervalo.
- La consola revisa al iniciar sesión y al cerrar, avisa cuando crea la copia y advierte si está vencido y no se pudo crear.
- La creación manual y automática se registra en la bitácora (`AccionBitacora.Respaldo`) con ruta, etiqueta y usuario.
- Pruebas en `RespaldoAutomaticoTests` (5 casos); total 162.
- Pendiente fuera de T10: copia a USB/nube y respaldo durante sesiones largas.

### T11 — Anulación de ventas (HECHO)

- Completado en `feat/anulacion-ventas` sobre `feat/respaldo-automatico` (7c5ed91).
- Esquema v6 con `AnulacionesVenta` inmutable (una por venta) e índice por fecha.
- `DatabaseTools.AnularVenta` registra la anulación, devuelve el stock con el costo congelado y revierte el fiado en una transacción; se bloquea si la venta ya está en un corte cerrado.
- Permiso `AnularVenta` para dueño y encargado; motivo obligatorio y acción `AnulacionVenta` en la bitácora.
- Las ventas anuladas se excluyen del corte pendiente y de la utilidad, y se marcan `[ANULADA]` en ventas del día.
- Menú Ventas → [3] Anular venta con confirmación `ANULAR`.
- Pruebas en `AnulacionVentasTests` (8 casos); total 170.
- El reembolso en efectivo se registra por método desde la venta anulada y genera retiro de caja (v22).

### T6 — Importación Excel/CSV

- Completado en `feat/importacion-catalogo-csv` (`03dd398`): importación de productos CSV desde Inventario para dueño/encargado; se guardan las filas válidas y se omiten con reporte por línea las inválidas y duplicadas, sin reemplazar registros existentes.
- Alcance aprobado: importar productos desde CSV; guardar filas válidas y reportar/omitir por fila errores y códigos duplicados, sin reemplazar registros existentes.
- El archivo se valida completo antes de empezar a grabar; los códigos duplicados en la base o el CSV se reportan por línea. El stock inicial se conserva como movimiento de inventario.
- No agregar dependencias sin justificación y ADR; Excel `.xlsx` y plantillas por giro quedan fuera de este alcance.
- Pruebas focalizadas: 6 casos; suite total: 252. Build de la solución y MAUI Windows sin errores ni advertencias; falta verificar el selector y el reporte en Windows y Android.

### T28 — Importación XLSX de productos

- Implementada en `feat/importacion-xlsx-productos` sobre `feat/importacion-catalogo-csv`: el selector de Inventario acepta `.csv` y `.xlsx`; XLSX lee la primera hoja y reutiliza los encabezados, validación, permisos y guardado parcial de T6.
- El reporte usa el número físico de fila de la hoja; las filas con fórmulas o errores Excel se omiten. No se admiten `.xls` ni plantillas por giro.
- Se usa `DocumentFormat.OpenXml` 3.5.1 para lectura offline; la justificación está en [ADR-importacion-xlsx.md](SistemaTienda/docs/05-decisiones/ADR-importacion-xlsx.md).
- Cinco pruebas nuevas cubren importación válida, datos inválidos/duplicados/fórmulas, encabezados, permisos y archivo ilegible; la suite completa tiene 257 pruebas. La solución y MAUI Windows compilan sin errores ni advertencias. Verificado en vivo en Windows el 2026-11-19: un archivo con fila válida, duplicado, nombre vacío, fórmula y costo inválido importó la fila válida y reportó las demás por número físico de fila. En Android se verificó XLSX y CSV; para que un CSV con MIME genérico fuera seleccionable se añadieron sus MIME habituales al selector.

### T12 — App MAUI con login y tablero (HECHO)

- Completado en `feat/ui-maui` sobre `feat/anulacion-ventas`.
- Proyecto `SistemaTienda.Maui` para `net10.0-windows10.0.19041.0` y `net10.0-android`, fuera de la solución para no frenar el job de pruebas.
- Asistente de primera configuración, login con 3 intentos, tablero con Inicio/Ventas/Caja/Ajustes, respaldo automático al iniciar y cerrar sesión, respaldo manual y cierre de sesión.
- `SesionApp` reaplica `SesionActual` en cada evento porque `AsyncLocal` no persiste entre eventos de interfaz.
- Job `app-maui` en CI compila Windows y Android.
- Verificado manualmente en Windows y en Android 16 (Redmi Note 13) el 2026-11-19.
- Detalle en [SistemaTienda/docs/02-modulos/interfaz-maui.md](SistemaTienda/docs/02-modulos/interfaz-maui.md).

### T13 — POS en app MAUI (HECHO)

- Completado en `feat/maui-pos` sobre `feat/ui-maui` (commit `d7c20c3`; push y PR #4 contra `main`).
- Pestaña **Vender**: búsqueda por código o nombre, carrito con cantidades y validación de stock, cobro efectivo con recuadro de cambio/tarjeta/mixto/fiado y ticket interno compartible o copiable; el ticket de efectivo imprime lo recibido y el cambio.
- Usa `VentaService` sin lógica de negocio en la página; aplica `SesionApp.Aplicar()` antes de cada llamada.
- Verificado manualmente en Windows el 2026-10-25 con cinco ventas ficticias: los cuatro métodos de pago, cambio, límite y stock 0, ticket con copiar/cerrar y totales coherentes en Ventas/Caja. Pendientes: botón Compartir (diálogo del sistema) y Android.
- En T13 el ticket no incluía QR y no se podía anular desde la app; el QR y la anulación llegaron en T16. Sin pruebas automatizadas de interfaz.
- Detalle en [SistemaTienda/docs/02-modulos/interfaz-maui.md](SistemaTienda/docs/02-modulos/interfaz-maui.md) y [SistemaTienda/docs/03-procesos/venta.md](SistemaTienda/docs/03-procesos/venta.md).

### T14 — Caja operativa en app MAUI (HECHO)

- Completado en `feat/maui-caja` sobre `feat/maui-pos`.
- Pestaña **Caja**: periodo abierto, efectivo esperado y desglose por método; cierre con diferencia en vivo, observaciones obligatorias y confirmación; ingresos y retiros con monto y motivo; abono de fiado con cliente y saldo; tarjeta del último corte cerrado.
- Reutiliza `CorteCajaService` y `ConfiguracionService` sin lógica de negocio en la página; aplica `SesionApp.Aplicar()` antes de cada llamada.
- Verificado manualmente en Windows el 2026-10-25: corte #1 con faltante de $10.00 y observación, ingreso de $50.00, retiro de $20.00 con confirmación, abono de $10.00 y corte #2 sin diferencia por $790.00.
- En T14 no incluía conteo por denominaciones ni historial de cortes; ambos se completaron en T17. Sin pruebas automatizadas de interfaz.
- Detalle en [SistemaTienda/docs/02-modulos/interfaz-maui.md](SistemaTienda/docs/02-modulos/interfaz-maui.md) y [SistemaTienda/docs/03-procesos/corte-caja.md](SistemaTienda/docs/03-procesos/corte-caja.md).

### T15 — Inventario y catálogo en la app MAUI (HECHO)

- Completado en `feat/maui-inventario` sobre `feat/maui-caja` (commit `735766f`; PR #7 contra `main`).
- Pestaña **Inventario**: catálogo con búsqueda por nombre, escaneo por código, filtro y resumen de stock bajo/valorizado; alta y edición de productos; entradas, mermas, ajustes e historial de los últimos 200 movimientos.
- Permisos aplicados en pantalla y en `InventoryService`: empleado solo consulta; encargado edita y registra entradas/mermas (sin precios ni ajustes); dueño tiene todo.
- Verificado manualmente en Windows el 2026-10-25 con datos ficticios y los tres roles. El escaneo se simuló con teclado y Enter.
- Limitaciones: la entrada no actualiza el costo del catálogo; no hay filtro por categoría, borrado ni desactivación; sin pruebas automatizadas de interfaz.
- Detalle en [SistemaTienda/docs/02-modulos/interfaz-maui.md](SistemaTienda/docs/02-modulos/interfaz-maui.md) y [SistemaTienda/docs/02-modulos/modulo-inventario.md](SistemaTienda/docs/02-modulos/modulo-inventario.md).

### T16 — Anulación y QR en la app MAUI (HECHO)

- Completado en `feat/maui-anulacion-qr` sobre `feat/maui-inventario` (PR #8 contra `main`, CI en verde; sin merge).
- Pestaña **Ventas**: la lista abre el detalle con líneas, pagos, comisión, cliente, estado y datos de anulación; permite reimprimir el ticket y anular la venta completa con motivo obligatorio y confirmación `ANULAR`.
- Solo dueño y encargado ven la acción; `VentaService.AnularVenta` vuelve a validar el permiso `AnularVenta`, el estado de la venta y que no esté en un corte cerrado.
- `TicketService` (capa `Application`) genera el texto y el contenido del QR sin dependencias de MAUI; el QR es informativo, offline, resume hasta diez productos y no es un comprobante fiscal. Se dibuja con `QrTicketView` sobre `GraphicsView`.
- Verificado manualmente en Windows el 2026-10-25: venta #10 de tres productos, QR decodificado offline, reimpresión, rechazo por motivo vacío y confirmación incorrecta, anulación con restauración de stock y bitácora, bloqueo por corte cerrado y visibilidad por rol.
- Pruebas en `TicketServiceTests` (6 casos); total del proyecto: 177.
- Limitaciones: el QR no se comparte como imagen, la reimpresión no incluye el efectivo recibido y el QR no se ha validado en Android. Ver [ADR-qr-ticket.md](SistemaTienda/docs/05-decisiones/ADR-qr-ticket.md) y [deuda-tecnica.md](SistemaTienda/docs/deuda-tecnica.md).
- Detalle en [SistemaTienda/docs/02-modulos/interfaz-maui.md](SistemaTienda/docs/02-modulos/interfaz-maui.md) y [SistemaTienda/docs/03-procesos/venta.md](SistemaTienda/docs/03-procesos/venta.md).

### T17 — Conteo por denominaciones e historial de cortes en Caja (HECHO)

- Completado en `feat/maui-caja-denominaciones` sobre `feat/maui-anulacion-qr` (PR #9 contra `main`, sin merge).
- **Caja**: conteo opcional con los 11 billetes y monedas en pesos, subtotal por fila y total automático en **Efectivo contado** (solo lectura); cantidades inválidas bloquean el cierre; **Limpiar conteo** devuelve la captura manual; borrar la última cantidad también limpia el total derivado.
- **Historial**: últimos 20 cortes cerrados con folio, periodo, esperado, contado, diferencia coloreada, responsable, fecha y observaciones; se recarga después de cada cierre.
- `ConteoEfectivo` vive en `Core` con el catálogo y la suma verificada; 6 pruebas nuevas en `ConteoEfectivoTests`.
- El esquema no cambió: el corte guarda solo esperado, contado y diferencia, y el desglose no se persiste.
- Verificado manualmente en Windows el 2026-10-25: cantidad inválida, conteo de $790.00, limpieza, total manual, corte #3 sin diferencia, historial #3–#1 y corrección del total derivado viejo.
- Detalle en [SistemaTienda/docs/02-modulos/interfaz-maui.md](SistemaTienda/docs/02-modulos/interfaz-maui.md) y [SistemaTienda/docs/03-procesos/corte-caja.md](SistemaTienda/docs/03-procesos/corte-caja.md).

### T18 — Pantalla de Clientes en la app MAUI (HECHO)

- Completado en `feat/maui-clientes` sobre `feat/maui-caja-denominaciones` (PR #10 contra `main`, CI en verde; sin merge).
- Pestaña **Clientes** entre Ventas y Caja: resumen (clientes, con saldo y por cobrar), búsqueda por nombre o teléfono sin distinguir mayúsculas ni acentos, filtros **Todos** / **Con saldo**, alta con teléfono y saldo inicial opcionales, y abono con validación de saldo.
- `ConfiguracionService.BuscarClientes` centraliza la búsqueda; `AgregarClienteFiado` recorta nombre y teléfono y registra `AccionBitacora.Cliente`; el abono reutiliza `RegistrarAbonoCliente` con el permiso `RegistrarAbono` para dueño y encargado.
- 4 pruebas nuevas en `FiadoProveedoresTests` (búsqueda sin filtro, filtro por nombre/teléfono con acentos y mayúsculas, filtro con saldo y alta con bitácora); total del proyecto: 187.
- El abono se registra como efectivo y entra al corte; T18 no incluía edición, borrado, estado de cuenta ni método de abono (la edición y el estado de cuenta llegaron en T22; siguen fuera de alcance la baja y el recordatorio por WhatsApp).
- Verificado en vivo en Windows el 2026-11-19; Android sigue pendiente.
- Detalle en [SistemaTienda/docs/02-modulos/interfaz-maui.md](SistemaTienda/docs/02-modulos/interfaz-maui.md) y [SistemaTienda/docs/03-procesos/cliente-fiado.md](SistemaTienda/docs/03-procesos/cliente-fiado.md).

### T19 — Pantalla de Proveedores en la app MAUI (HECHO)

- Completado en `feat/maui-proveedores` sobre `feat/maui-clientes` (PR #11 contra `main`; sin merge).
- Pestaña **Proveedores** entre Clientes y Caja: resumen (proveedores, con saldo y por pagar), búsqueda por nombre, clave o teléfono sin distinguir mayúsculas ni acentos, filtros **Todos** / **Con saldo**, alta con clave/RFC, teléfono, dirección y saldo inicial opcionales, y pago con validación de saldo.
- `ConfiguracionService.BuscarProveedores` centraliza la búsqueda; `AgregarProveedor` recorta nombre, clave, teléfono y dirección y registra `AccionBitacora.Proveedor`; el pago reutiliza `RegistrarPagoProveedor` con el permiso `PagarProveedor` para dueño y encargado.
- 4 pruebas nuevas en `FiadoProveedoresTests` (búsqueda sin filtro, filtro por nombre/clave/teléfono con acentos y mayúsculas, filtro con saldo y alta con bitácora); total del proyecto: 191.
- El pago reduce el saldo y deja bitácora, pero no entra al corte ni pregunta método; la pantalla recuerda registrarlo también como retiro si es efectivo. T19 no incluía edición, borrado ni estado de cuenta; el historial de pagos, el estado de cuenta y la edición llegaron en T23.
- Verificado en vivo en Windows el 2026-11-19; Android sigue pendiente.
- Detalle en [SistemaTienda/docs/02-modulos/interfaz-maui.md](SistemaTienda/docs/02-modulos/interfaz-maui.md) y [SistemaTienda/docs/03-procesos/proveedores.md](SistemaTienda/docs/03-procesos/proveedores.md).

### T20 — Desactivación de productos (esquema v7) (HECHO)

- Completado en `feat/desactivacion-productos` sobre `feat/maui-proveedores` (PR #13 contra `main`, CI en verde).
- Migración **v7**: `Productos.Activo` (`INTEGER NOT NULL DEFAULT 1`); los productos existentes quedan activos y la desactivación es un estado operativo, no una baja del historial.
- Reglas de negocio definidas con el dueño el 2026-11-06: inactivo oculto de **Vender** (búsqueda y escaneo) y visible en **Inventario**; se puede desactivar con stock y este se conserva; reactivable en cualquier momento; mientras está inactivo se bloquean entradas, mermas y ajustes (editar datos sí); **solo el dueño** desactiva o reactiva.
- `InventoryService.DesactivarProducto`/`ReactivarProducto` con el permiso nuevo `DesactivarProducto` (dueño), bitácora `CambiarEstadoProducto` y bloqueo de movimientos para inactivos; `VentaService` rechaza vender inactivos.
- Inventario en la app: filtros **Todos/Activos/Stock bajo/Inactivos** (también en la búsqueda), distintivo **INACTIVO**, aviso en el detalle y botón desactivar/reactivar con confirmación. El POS muestra solo activos y avisa si se escanea un inactivo. El stock bajo de Inicio y la consola cuenta solo activos; el valorizado los incluye.
- 15 pruebas nuevas en `DesactivacionProductosTests` (migración v6 → v7, estados, permisos, bitácora, venta y movimientos bloqueados, búsquedas); total del proyecto: 206.
- Pendiente: verificación manual de la pantalla en Windows y Android; la consola provisional no tiene la acción (queda anotada en deuda técnica).
- Detalle en [SistemaTienda/docs/02-modulos/modulo-inventario.md](SistemaTienda/docs/02-modulos/modulo-inventario.md), [SistemaTienda/docs/02-modulos/interfaz-maui.md](SistemaTienda/docs/02-modulos/interfaz-maui.md) y [SistemaTienda/docs/03-procesos/venta.md](SistemaTienda/docs/03-procesos/venta.md).

### T21 — Pantalla de gastos en la app MAUI (HECHO)

- Completado en `feat/maui-gastos` sobre `feat/desactivacion-productos` (PR #14 contra `main`, CI en verde con 210 pruebas; sin merge).
- Pestaña **Gastos** entre Proveedores y Caja: resumen del total, lo pagado del efectivo de la caja y lo externo; historial de los últimos 200 gastos con concepto, fecha, método, origen y observaciones.
- **+ Nuevo** solo para dueño y encargado: concepto y monto obligatorios, método, interruptor **Salió del efectivo de la caja** y observaciones; `ConfiguracionService.AgregarGasto` vuelve a validar `RegistrarGasto` y deja la bitácora `Gasto`.
- `ResumenGastos` y `ConfiguracionService.ObtenerResumenGastos` separan los gastos de caja (afectan el efectivo esperado del corte) de los externos (solo la utilidad).
- 4 pruebas nuevas en `GastosTests` (campos persistidos, orden del historial y resumen con y sin gastos); total del proyecto: 210.
- Pendiente: verificación manual en Windows y Android; edición/borrado, fecha retroactiva y reporte por categoría o periodo siguen fuera de la app.
- Detalle en [SistemaTienda/docs/02-modulos/interfaz-maui.md](SistemaTienda/docs/02-modulos/interfaz-maui.md), [SistemaTienda/docs/03-procesos/gasto.md](SistemaTienda/docs/03-procesos/gasto.md) y [SistemaTienda/docs/07-pruebas/plan-de-pruebas.md](SistemaTienda/docs/07-pruebas/plan-de-pruebas.md).

### T22 — Edición y estado de cuenta de clientes (HECHO)

- Completado en `feat/maui-clientes-edicion` sobre `feat/maui-gastos` (PR #15 contra `main`, CI en verde con 218 pruebas; sin merge).
- Reglas del alcance T22 definidas con el dueño el 2026-11-10: editar nombre y teléfono solo dueño y encargado (permiso nuevo `EditarCliente`); la baja no formaba parte de T22 y se agregó después en T27; el saldo nunca se edita a mano.
- `ConfiguracionService.EditarClienteFiado` recorta nombre y teléfono, rechaza el nombre vacío y al cliente inexistente, no toca `SaldoActual` y deja bitácora `EditarCliente` con los datos anteriores y nuevos.
- `ObtenerEstadoCuentaCliente` devuelve datos, saldo vigente, total fiado, total abonado y el historial de ventas a fiado (sin anuladas) y abonos, del más reciente al más antiguo.
- Clientes en la app: botón **Estado** en cada renglón que abre el estado de cuenta; **Editar datos** dentro del estado de cuenta (dueño y encargado), **Abonar** reutiliza el flujo existente y el estado de cuenta se refresca después.
- 8 pruebas nuevas en `EstadoCuentaClientesTests` (edición con permiso y bitácora, rechazo para empleado, saldo intacto, validaciones, totales, exclusión de anuladas y cliente inexistente); total del proyecto: 218.
- Pendiente: verificación manual en Windows y Android y método de abono; la baja lógica se agregó después en T27.
- Detalle en [interfaz-maui.md](SistemaTienda/docs/02-modulos/interfaz-maui.md), [cliente-fiado.md](SistemaTienda/docs/03-procesos/cliente-fiado.md) y [plan-de-pruebas.md](SistemaTienda/docs/07-pruebas/plan-de-pruebas.md).

### T23 — Edición y estado de cuenta de proveedores (HECHO)

- Completado en `feat/maui-proveedores-edicion` sobre `feat/maui-clientes-edicion`.
- Reglas del alcance T23 definidas con el dueño el 2026-11-11: editar nombre, clave/RFC, teléfono y dirección solo dueño y encargado (permiso nuevo `EditarProveedor`); la baja no formaba parte de T23 y se agregó después en T27; el saldo solo cambia con pagos.
- Migración **v8** con `PagosProveedor` inmutable (monto, fecha, usuario y saldo antes/después) e índices por proveedor y fecha; los pagos anteriores a la migración no se pueden reconstruir y la pantalla lo advierte.
- `ConfiguracionService.RegistrarPagoProveedor` guarda el historial y descuenta el saldo en una sola transacción; `EditarProveedor` recorta los datos, exige nombre, no toca el saldo y deja bitácora `EditarProveedor`.
- `ObtenerEstadoCuentaProveedor` devuelve datos, saldo pendiente, total pagado e historial de pagos del más reciente al más antiguo.
- Proveedores en la app: botón **Estado** en cada renglón, **Editar datos** y **Pagar** dentro del estado de cuenta; el estado se refresca al pagar o editar.
- 12 pruebas nuevas en `EstadoCuentaProveedoresTests` (edición con permiso y bitácora, rechazo para empleado, saldo intacto, validaciones, pago atómico con historial, inmutabilidad, totales, sin pagos e inexistente); total del proyecto: 230.
- Pendiente: verificación manual en Windows y Android e impresión/exportación del estado de cuenta; la baja lógica se agregó después en T27 y las compras en T39.
- Detalle en [interfaz-maui.md](SistemaTienda/docs/02-modulos/interfaz-maui.md), [proveedores.md](SistemaTienda/docs/03-procesos/proveedores.md) y [plan-de-pruebas.md](SistemaTienda/docs/07-pruebas/plan-de-pruebas.md).

### T24 — Reportes de utilidad en la app MAUI (HECHO)

- Completado en `feat/maui-reportes` sobre `feat/maui-proveedores-edicion`.
- Reglas definidas con el dueño el 2026-11-12: filtros **Hoy**, **Este mes** y **Rango** de fechas; todos los roles con permiso `Consultar` pueden ver el reporte (la pantalla solo lee).
- Pestaña **Reportes** entre Caja y Ajustes: botón **Actualizar**, selector de periodo y panel de rango con `DatePicker`; muestra ventas cobradas, costo de ventas, comisión de tarjeta, utilidad bruta, mermas, gastos y utilidad neta, con número de ventas y periodo.
- Reutiliza `ReporteUtilidadService` sin tocar el cálculo; las ventas anuladas quedan excluidas y el permiso se valida en el servicio.
- `PeriodoReporte` (Core) centraliza los límites de hoy, mes en curso y rango con fechas sin hora; 4 pruebas nuevas en `PeriodoReporteTests`.
- La utilidad se pinta en verde si es positiva o cero y en rojo si es negativa, tanto en el resumen como en el desglose.
- CI del PR #17 en verde el 2026-11-12: compilación, **234 pruebas** y app MAUI para Windows y Android.
- Pendiente: verificación manual en Windows y Android; exportación/impresión, comparación entre periodos y desglose por método o categoría siguen fuera de alcance.
- Detalle en [interfaz-maui.md](SistemaTienda/docs/02-modulos/interfaz-maui.md), [reportes.md](SistemaTienda/docs/03-procesos/reportes.md) y [plan-de-pruebas.md](SistemaTienda/docs/07-pruebas/plan-de-pruebas.md).

### T25 — Método de pago y retiro automático en proveedores (HECHO)

- Completado en `feat/pago-proveedores-metodo` sobre `feat/maui-reportes`.
- Reglas definidas con el dueño el 2026-11-12: métodos **Efectivo**, **Tarjeta**, **Transferencia** y **Otro**; el efectivo genera un retiro de caja automático en la misma transacción; basta el permiso `PagarProveedor` (dueño y encargado) también para efectivo; los demás métodos no tocan la caja.
- Migración **v9** con `PagosProveedor.MetodoPago` (texto, vacío en los pagos anteriores) y `MovimientoCajaId` (nullable). El retiro se inserta antes del pago porque `PagosProveedor` es inmutable.
- `DatabaseTools.RegistrarPagoProveedor` actualiza saldo, inserta el retiro `Pago a proveedor: <nombre>` cuando aplica y guarda el pago, todo en una transacción; `ConfiguracionService.RegistrarPagoProveedor` valida el método, deja bitácora `PagoProveedor` con `Metodo=` y `RetiroCaja=` y devuelve método y movimiento.
- `MetodoPagoProveedor` (Core) centraliza el catálogo, la validación y el recorte del método; no debe confundirse con `MetodoPagoVenta`.
- Consola y app piden el método; el estado de cuenta muestra método, usuario, saldo antes/después y el retiro ligado, y advierte los pagos anteriores a v9.
- 12 pruebas nuevas en `PagoProveedorMetodoTests` (efectivo y caja, métodos sin efectivo, método inválido, recorte, encargado, empleado, migración v8 → v9); se ajustaron las pruebas de migración v1/v2/v3/v6. Total del proyecto: 246 en verde en local.
- PR #18 contra `main` abierto el 2026-11-12; CI en verde con **246 pruebas** y app MAUI para Windows y Android. Sin merge, pendiente de aprobación del dueño.
- Pendiente: verificación manual en Windows y Android; baja e impresión/exportación del estado de cuenta siguen fuera de alcance; las compras por proveedor llegaron en T39.
- Detalle en [proveedores.md](SistemaTienda/docs/03-procesos/proveedores.md), [interfaz-maui.md](SistemaTienda/docs/02-modulos/interfaz-maui.md), [modelo-de-datos.md](SistemaTienda/docs/01-arquitectura/modelo-de-datos.md) y [plan-de-pruebas.md](SistemaTienda/docs/07-pruebas/plan-de-pruebas.md).

### T26 — Detección de posibles duplicados (HECHO)

- `DetectarDuplicadosCliente`: nombre normalizado (mayúsculas, acentos y espacios) o teléfono normalizado sin formato; `DetectarDuplicadosProveedor`: nombre o clave normalizados.
- En las altas desde consola y MAUI y en las ediciones desde MAUI, la coincidencia se muestra como advertencia y el usuario puede cancelar o confirmar que desea continuar.
- 2 pruebas nuevas en `FiadoProveedoresTests`; 248 pruebas aprobadas, build de solución y MAUI Windows sin advertencias. Falta verificación visual manual. Commit publicado: `e87ea40`.

### T27 — Baja lógica de clientes y proveedores (HECHO)

- Reglas definidas con el dueño: permitir la baja con saldo pendiente; conservar historial y permitir abonos/pagos para liquidar; bloquear nuevas ventas a fiado a clientes inactivos; solo el dueño puede dar de baja o reactivar.
- Esquema v10 agrega `Activo INTEGER NOT NULL DEFAULT 1` a `ClientesFiado` y `Proveedores`; los registros existentes quedan activos.
- `ConfiguracionService` valida permisos, estado y existencia, y registra cambios en la bitácora. La baja no borra el registro ni impide liquidar saldos; `VentaService` y `DatabaseTools.RegistrarVenta` bloquean el fiado a clientes inactivos.
- Clientes y Proveedores en MAUI tienen filtros de inactivos, distintivo de estado y acciones de baja/reactivación solo para el dueño. POS MAUI y selector de consola omiten clientes inactivos.
- 4 pruebas nuevas en `BajaClientesProveedoresTests`; la suite completa pasa 252 pruebas. Se ajustaron pruebas de migración que bajaban `user_version` para eliminar físicamente las columnas de v10.
- Build de solución y MAUI Windows sin errores ni advertencias; la verificación manual de la interfaz queda pendiente. Commit publicado: `a8f6876`.

### T29 — Desglose de caja persistido

- Implementada en `feat/desglose-caja-persistido` sobre `main`: esquema **v11** con `CorteCajaDesglose` (corte, valor en centavos, cantidad), índice por corte, restricción única por denominación y disparadores de inmutabilidad.
- El desglose se guarda en la misma transacción que el corte y su suma debe coincidir con el efectivo contado; solo se conservan cantidades mayores a cero. Los cortes anteriores conservan solo el total.
- `ConteoEfectivo.CrearDesglose` valida el catálogo, cantidades y duplicados; `CorteCajaService.RegistrarCorte` recibe el conteo opcional y `ObtenerDesglose` consulta el detalle.
- La app MAUI guarda el desglose al cerrar desde el conteo y el historial lo muestra; la consola permite contar por denominaciones y muestra el detalle al registrar y en el historial.
- 10 pruebas nuevas en `DesgloseCajaTests`; la suite completa pasa **274 pruebas**. Solución y MAUI Windows compilan sin errores ni advertencias. Verificado en Windows y Android 16 el 2026-11-21.

### T30 — Método de pago en abonos de clientes

- Implementada en `feat/abonos-metodo-pago` sobre `feat/desglose-caja-persistido`: el abono elige **Efectivo**, **Tarjeta**, **Transferencia** u **Otro** desde la consola y las pestañas Caja y Clientes; **Efectivo** es el valor predeterminado.
- `MetodoPagoAbono` (Core) centraliza el catálogo y la validación; `ConfiguracionService.RegistrarAbonoCliente` rechaza métodos inválidos sin descontar el saldo y registra `Metodo=` en la bitácora.
- Solo los abonos en efectivo suman a `AbonosEfectivo` y al efectivo esperado; los demás métodos reducen el saldo y quedan en el historial y el estado de cuenta sin tocar la caja. No requiere migración: `AbonosFiado.MetodoPago` existe desde la v3.
- 10 pruebas nuevas en `AbonosMetodoPagoTests`; la suite completa pasa **284 pruebas**. Solución y MAUI Windows compilan sin errores ni advertencias. Verificado en Windows y Android 16 el 2026-11-21.

### T31 — Exportación CSV de reportes y estados de cuenta

- Implementada en `feat/exportacion-csv-reportes` sobre `main`: `ExportadorCsv` (capa `Application`) genera el reporte de utilidad y los estados de cuenta de cliente y proveedor con coma, punto decimal invariante y escape de comas, comillas y saltos.
- La consola exporta el reporte de utilidad a `exportaciones/` junto a la base, con BOM UTF-8. La app MAUI agrega **Exportar CSV** en Reportes, Clientes y Proveedores; el archivo se comparte o guarda con el diálogo del sistema.
- El estado de cuenta de cliente incluye saldo, totales y movimientos con método; el de proveedor incluye saldo, total pagado y pagos con método, usuario y saldo después.
- 10 pruebas nuevas en `ExportadorCsvTests`; la suite completa pasa **294 pruebas**. Solución y MAUI Windows compilan sin errores ni advertencias. Verificado en Windows y Android 16 el 2026-11-21.

### T32 — QR del ticket compartible como imagen

- Implementada en `feat/qr-imagen-compartir` sobre `main`: `QrImagenService` (capa `Application`) rasteriza el QR a PNG en escala de grises con zona de silencio y módulos de tamaño entero, usando `ZLibStream` y CRC32 propios; no agrega bibliotecas de dibujo.
- `TicketPage` agrega **Compartir QR como imagen**: escribe el PNG en la caché y abre el diálogo del sistema. El compartir texto y el copiar siguen disponibles.
- 8 pruebas nuevas en `QrImagenServiceTests` (firma, dimensiones, chunks, píxeles contra la matriz, zona de silencio, escalado y parámetros inválidos); la suite completa pasa **302 pruebas**. Solución y MAUI Windows compilan sin errores ni advertencias. Verificado en Windows y Android 16 el 2026-11-21.

### T33 — Efectivo recibido guardado para la reimpresión

- Implementada en `feat/efectivo-recibido-reimpresion` sobre `main`: esquema **v12** con `Ventas.EfectivoRecibido` (nullable) y migración idempotente.
- `VentaService` valida que el efectivo recibido cubra el total y lo guarda solo en ventas en efectivo; tarjeta, fiado, mixto y ventas anteriores quedan en `NULL`.
- `TicketService` usa el recibido guardado cuando la interfaz no lo pasa, así que la reimpresión desde Ventas repite **Recibido** y **Cambio**. La consola también lo guarda e imprime.
- 7 pruebas nuevas en `EfectivoRecibidoTests`; la suite completa pasa **309 pruebas**. Solución y MAUI Windows compilan sin errores ni advertencias. Verificado en Windows y Android 16 el 2026-11-21.

### T34 — Editar configuración desde Ajustes

- Implementada en `feat/ajustes-editar-configuracion` sobre `main`: la pestaña **Ajustes** agrega **Editar configuración** solo para el dueño, con nombre, giro, impuesto, comisión, fondo, fiado, límite y días de respaldo.
- Se puede activar o desactivar el fiado después del asistente inicial; al desactivarlo, el límite queda en cero. `ConfiguracionService.ActualizarConfiguracion` valida, conserva Id/versión/fecha y deja bitácora `Configuracion`; el botón y el servicio validan el permiso.
- 6 pruebas nuevas en `ConfiguracionEdicionTests`; la suite completa pasa **315 pruebas**. Solución y MAUI Windows compilan sin errores ni advertencias. Verificado en Windows y Android 16 el 2026-11-21: se abrió el formulario, se activó el fiado y se guardaron nombre, impuesto, comisión, fondo, límite y respaldo.

### T35 — Gestión de usuarios y PIN en Ajustes

- Implementada en `feat/usuarios-pin-ajustes` sobre `main`: **Ajustes → Usuarios y PIN** (solo dueño) lista usuarios y permite agregar, cambiar nombre, rol o PIN en una capa propia de la página.
- `ConfiguracionService` exige nombre y PIN únicos, valida el formato, protege al último dueño y deja bitácora (`Usuario`, `EditarUsuario`, `CambiarPin`) sin guardar el PIN. `DatabaseTools` agrega las actualizaciones de usuario y hash.
- 12 pruebas nuevas en `UsuariosPinTests`; la suite completa pasa **327 pruebas**. Solución y MAUI Windows compilan sin errores ni advertencias. Verificado en Windows y Android 16 el 2026-11-21: se creó “Cajera”/“CajeraAndroid” con PIN 5678 y rol Encargado, se inició sesión con ese PIN y el rol no vio las opciones de dueño.

### T36 — PDF de reportes y estados de cuenta

- Implementada en `feat/pdf-reportes-estados` sobre `main`: `PdfDocumento` (capa `Application`) escribe PDF 1.4 tamaño carta con las fuentes base Helvetica y Helvetica-Bold, texto Latin-1, saltos de página automáticos y sin dependencias externas.
- `ExportadorPdf` arma el reporte de utilidad y los estados de cuenta de cliente y proveedor con los mismos datos y totales que `ExportadorCsv`; incluye encabezado con el nombre de la tienda, pie con fecha y aviso de documento interno.
- La app MAUI agrega **Exportar PDF** en Reportes, Clientes y Proveedores; el archivo se escribe en la caché y se comparte, guarda o imprime con el diálogo del sistema. La consola ofrece PDF además de CSV al terminar el reporte.
- 9 pruebas nuevas en `PdfExportTests` (estructura PDF, datos, acentos Latin-1, escape de paréntesis, varias páginas y parámetros nulos); la suite completa pasa **336 pruebas**. Solución y MAUI Windows compilan sin errores ni advertencias.
- Verificado en Windows el 2026-11-21: el PDF del reporte se generó desde la app, se abrió con `pypdf` y se renderizó en Edge. Los estados de cuenta usan el mismo generador y quedan cubiertos por pruebas.
- Verificado en Android 16 (Redmi Note 13) el 2026-11-21: **Exportar PDF** generó `reporte-utilidad-*.pdf` en la caché y abrió el diálogo de compartir con Quick Share, WhatsApp, Drive e **Imprimir**; el archivo se extrajo del dispositivo, se abrió con `pypdf` y conservó tienda, periodo y desglose.

### T37 — Desglose de cobros por método en reportes

- Implementada en `feat/reportes-desglose-metodo` sobre `main`: `ReporteUtilidad.DesglosePagos` separa Efectivo, Tarjeta y Fiado con número de ventas e importe. Una venta mixta suma su parte en efectivo y su parte con tarjeta; el fiado cuenta como cuenta por cobrar y las anuladas quedan fuera.
- La app MAUI muestra la tarjeta **Cobros por método** en Reportes; la consola imprime las mismas líneas y el CSV y el PDF las incluyen.
- 2 pruebas nuevas en `ReportesTests` (venta mixta y anulada); la suite pasa **338 pruebas**. Solución y MAUI Windows compilan sin errores ni advertencias.
- Verificado en Windows el 2026-11-22: con 4 ventas del día, la tarjeta mostró Efectivo (2 ventas) $30.00, Tarjeta (2 ventas) $60.00 y Fiado (1 venta) $10.00, con una venta mixta repartida entre efectivo y tarjeta. Verificado también en Android 16 (Redmi Note 13) el 2026-11-22 con los mismos importes.

### T38 — Comparación de reportes con el periodo anterior

- Implementada en `feat/reportes-comparacion-periodos` sobre `main`: `PeriodoReporte.Anterior` devuelve el bloque previo de la misma duración y `ComparacionReporte` expone ventas, utilidad neta y gastos del periodo actual y del anterior con diferencia y variación porcentual.
- `ReporteUtilidadService.ObtenerComparacion` valida el permiso `Consultar` y el rango; si el periodo anterior vale cero, la variación porcentual queda nula y la interfaz muestra solo la diferencia.
- La app MAUI agrega **Comparar con periodo anterior** en Reportes con una tabla de actual, anterior y Δ; la consola pregunta al terminar y muestra el mismo comparativo.
- 6 pruebas nuevas en `PeriodoReporteTests` y `ReportesTests`; la suite pasa **344 pruebas**. Solución y MAUI Windows compilan sin errores ni advertencias.
- Verificado en Windows el 2026-11-22: hoy contra ayer mostró ventas $100.00 vs $10.00 (+$90.00, +900.0%), utilidad neta $47.90 vs $3.00 (+$44.90, +1496.7%) y gastos $0.00 vs $2.00 (-$2.00, -100.0%); al cambiar a **Este mes** comparó contra el bloque anterior vacío y mostró solo la diferencia, sin porcentaje. Verificado también en Android 16 (Redmi Note 13) el 2026-11-22.

### T39 — Compras a proveedores con detalle

- Implementada en `feat/compras-proveedor` sobre `main`: esquema **v13** con `ComprasProveedor` y `CompraProveedorLineas` inmutables; el encabezado guarda saldo antes/después y los renglones congelan cantidad, costo e importe.
- `ConfiguracionService.RegistrarCompraProveedor` valida permiso `RegistrarCompra` (dueño y encargado), proveedor activo, productos activos y renglones sin duplicados; registra todo en una transacción: entrada de inventario, costo del catálogo al último costo y aumento del saldo del proveedor. El pago queda para el flujo de pagos.
- La app MAUI agrega **Registrar compra** en el estado de cuenta con búsqueda de productos, renglones, total y observaciones; el estado muestra **Comprado** y mezcla compras y pagos. La consola agrega **[4] Registrar compra** y el CSV y PDF incluyen la sección de compras.
- 10 pruebas nuevas en `ComprasProveedorTests` (stock, costo, saldo, dos productos, inactivos, cantidad inválida, duplicado, permisos, estado de cuenta, bitácora y migración v12 → v13); la suite pasa **354 pruebas**. Solución y MAUI Windows compilan sin errores ni advertencias.
- Verificado en Windows el 2026-11-22: alta de proveedor y producto, **Registrar compra** con 8 unidades a $1,500, total $12,000; el estado mostró saldo y comprado en $12,000 y el movimiento `+$12,000`; la base confirmó stock 13, costo $1,500, movimiento `Compra proveedor #1` y bitácora. Verificado también en Android 16 (Redmi Note 13) el 2026-11-22 con la misma compra y los mismos resultados.

### T40 — Correcciones de validación y búsqueda

- Implementada en `fix/validaciones-busqueda` sobre `main`: `AjustarStock` rechaza productos inexistentes; `AgregarGasto` recorta concepto y observaciones y rechaza nulos; `BuscarPorNombre` ignora acentos mediante `Texto.SinAcentos`, compartido con clientes y proveedores.
- 3 pruebas nuevas; la suite pasa **357 pruebas**. Solución y MAUI Windows compilan sin errores ni advertencias.
- Cierra la deuda de validaciones de borde documentada desde T9.

### T41 — IVA incluido en ticket y reportes

- Implementada en `feat/impuesto-incluido` sobre `main`: los precios incluyen impuesto. La venta congela `ImpuestoPorcentaje` e `ImpuestoImporte` por línea (esquema v14) y el total no cambia.
- `Dinero.ImpuestoIncluido` usa `importe × tasa / (100 + tasa)`; una tasa 0 % queda exenta. El impuesto se muestra en el ticket y el QR, y como dato informativo en Reportes, consola, CSV y PDF; no se resta de la utilidad.
- 10 pruebas nuevas en `DineroTests`, `TicketServiceTests` e `ImpuestoVentasTests`; la suite pasa **367 pruebas**. Solución y MAUI Windows compilan sin errores ni advertencias.
- Verificado en Windows el 2026-11-22: venta de $116.00 al 16 % mostró **IVA incluido $16.00** en el reporte y en el ticket. Verificado también en Android 16 (Redmi Note 13) el 2026-11-22.

### T42 — Consulta de bitácora en Ajustes

- Implementada en `feat/bitacora-ajustes` sobre `main`: **Ajustes → Auditoría → Ver bitácora** (solo dueño) muestra los últimos 200 registros con fecha, usuario, acción, entidad, datos antes/después y motivo.
- Filtros opcionales por usuario y acción con **Filtrar** y actualización por arrastre. `BitacoraService.Consultar` exige el permiso nuevo `ConsultarBitacora`; encargado y empleado reciben error.
- 1 prueba nueva en `BitacoraPermisosTests`; la suite pasa **368 pruebas**. Solución y MAUI Windows compilan sin errores ni advertencias.
- Verificado en Windows el 2026-11-22: el dueño abrió **Ver bitácora** y vio usuario, acción, entidad, antes/después y motivo. Android pendiente.

### T7 — Pantallas de operación en MAUI

- El ADR de UI ya está decidido (MAUI). El punto de venta se entregó en T13, la caja operativa en T14, el inventario en T15, el detalle/anulación de ventas con ticket QR en T16, el conteo con historial de cortes en T17, la pantalla de clientes en T18, la de proveedores en T19, la desactivación de productos en T20, la de gastos en T21, la edición con estado de cuenta de clientes en T22, la edición con estado de cuenta de proveedores en T23, los reportes de utilidad en T24 y la baja lógica de clientes/proveedores en T27. Las pantallas de operación del MVP quedan cubiertas.
- Trabaja una pantalla a la vez, con sus pruebas y documentación, y espera confirmación antes de la siguiente.

## No rehacer

- La reparación de la solución, referencias y capas ya está hecha y probada.
- No reintroduzcas `SistemaTienda.Core/Entities.cs` (se eliminó por duplicar entidades).
- No cambies el formato de hash (`pbkdf2-sha256$iteraciones$salt$hash`) ni bajes las iteraciones.
- No muevas las pruebas a una base compartida: cada prueba usa su archivo temporal (`BaseDatosPrueba`).
- No edites el tablero fuera de tu sección ni borres filas del registro.
- No agregues `SistemaTienda.Maui` a `SistemaTienda.sln`: el job de pruebas no debe cargar las cargas de trabajo MAUI. La app se compila en su propio job de CI.
- No pongas lógica de negocio en las páginas MAUI: usa los servicios de `Application` y reaplica la sesión con `SesionApp.Aplicar()` antes de llamarlos desde eventos.

## Comandos

```bash
# Compilar
dotnet build SistemaTienda/SistemaTienda.sln

# Probar
dotnet test SistemaTienda/SistemaTienda.sln

# Ejecutar la consola
dotnet run --project SistemaTienda/SistemaTienda.Presentation/Presentation.csproj

# Generar datos de prueba (limpio | configurado | demo)
dotnet run --project SistemaTienda/SistemaTienda.Semilla -- --escenario demo --reset
dotnet run --project SistemaTienda/SistemaTienda.Semilla -- --p3 --escenario limpio --reset
# Detalle: SistemaTienda/docs/07-pruebas/datos-de-prueba.md

# Usar otra base de datos
SISTEMATIENDA_DB=/ruta/a/tienda.db dotnet run --project SistemaTienda/SistemaTienda.Presentation/Presentation.csproj

# Compilar y ejecutar la app MAUI en Windows
dotnet build SistemaTienda/SistemaTienda.Maui/SistemaTienda.Maui.csproj -f net10.0-windows10.0.19041.0
dotnet run --project SistemaTienda/SistemaTienda.Maui/SistemaTienda.Maui.csproj -f net10.0-windows10.0.19041.0

# Compilar para Android (requiere Android SDK y JDK 17)
dotnet build SistemaTienda/SistemaTienda.Maui/SistemaTienda.Maui.csproj -f net10.0-android

# Instalar el APK por adb: en Debug hay que embeber los ensamblados
dotnet build SistemaTienda/SistemaTienda.Maui/SistemaTienda.Maui.csproj -f net10.0-android -p:EmbedAssembliesIntoApk=true
adb install -r SistemaTienda/SistemaTienda.Maui/bin/Debug/net10.0-android/<ApplicationId>-Signed.apk
```

Entorno conocido: el equipo tiene runtime **.NET 10** y SDK 10; los proyectos `net8.0` usan `RollForward=Major` para ejecutarse. Si creas un nuevo ejecutable o proyecto de pruebas, agrega la misma propiedad o fallará al arrancar. La app MAUI usa los frameworks `net10.0-android` y `net10.0-windows10.0.19041.0` y requiere las cargas de trabajo `maui-windows` y `maui-android` instaladas.

**Compilación Android local (2026-11-21)**: el instalador MSI de `dotnet workload install maui-android` falla en este equipo con `Object reference not set to an instance of an object`, incluso elevado. Se usó un SDK .NET 10 basado en archivos en `%LOCALAPPDATA%\dotnet10` (instalado con `dotnet-install.ps1`), donde `maui-android` sí se instala. Requiere JDK 17 (`%LOCALAPPDATA%\jdk17`, Temurin 17.0.21.1), `JAVA_HOME`, `ANDROID_HOME=%LOCALAPPDATA%\Android\Sdk`, `cmdline-tools`, `platforms;android-36` y `build-tools;36.0.0`/`36.1.0`. Compilar con ese `dotnet.exe` y `-p:EmbedAssembliesIntoApk=true`; instalar el APK `*-Signed.apk` por `adb`. En una sesión nueva hay que exportar `JAVA_HOME` y `ANDROID_HOME` antes de compilar; sin ellos el build falla con `XA5300`.

**Nota local (2026-11-12)**: el bloqueo `0x800711C7` de Control de aplicaciones es intermitente. Corrió 230 pruebas en verde el 2026-11-11, pero volvió a bloquear el `SistemaTienda.Tests.dll` recién compilado el 2026-11-12 (también al compilar a una carpeta temporal). La compilación de la solución y de la app MAUI funciona. Mientras el bloqueo esté activo, la verificación de pruebas se hace con el CI de GitHub Actions, que es la referencia para cada PR; revisa Seguridad de Windows → Control de aplicaciones y navegador (o Smart App Control) si necesitas correrlas en local.

## Convención de pruebas

- xUnit, proyecto `SistemaTienda.Tests`.
- Cada prueba crea `BaseDatosPrueba` (SQLite temporal) y lo elimina en `Dispose`; no compartas estado entre pruebas.
- Nombra en español: `Metodo_Escenario_ResultadoEsperado`.
- Un bug se corrige primero con la prueba que lo reproduce.
