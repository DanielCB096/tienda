# Instalación en Android (tablet o celular)

APK: `POSale-1.0.0-android.apk` (versión 1.0.0, código 10000, Android 7 o superior, arm64).

## Requisitos del equipo

- Android 7.0 o superior, arquitectura arm64.
- 200 MB libres.
- Batería o cargador conectado durante el día de mostrador.
- Reloj y zona horaria en automático: los cortes y reportes usan la fecha del equipo.

## Instalar

1. Copia el APK a la tablet: cable USB, memoria, o descárgalo del repositorio.
2. Abre el archivo desde **Archivos / Gestor de archivos**.
3. Si pide permiso para instalar apps desconocidas, acéptalo para la app de archivos.
4. Si Play Protect avisa, elige **Instalar de todos modos** (la app no viene de Play Store).
5. Abre **POSale** y completa el asistente: datos de la tienda, PIN del dueño y
   activación del cifrado de respaldos.

> Si la instalación por USB desde una computadora responde
> `INSTALL_FAILED_USER_RESTRICTED`, el equipo está bloqueando la instalación por
> cable (ajuste de MIUI/HyperOS). Instala tocando el APK desde el propio equipo.

## Actualizar

Instala el APK nuevo encima del anterior. Mientras el APK esté firmado con la misma
llave de POSale, conserva los datos. Antes de actualizar, haz un respaldo manual y
confírmalo en la pantalla de inicio.

## Respaldo y restauración

- El respaldo automático se guarda dentro del dispositivo (carpeta de la app) y se
  verifica al crearse.
- Copia el respaldo a `Descargas` o compártelo (Drive, correo, USB) cada semana.
- Para restaurar: asistente de primera vez → **Restaurar un respaldo**, o
  **Más → Respaldos**.

## Qué funciona en Android

Probado en un celular Android 16 (arm64):

- Asistente de primera vez, PIN del dueño y bloqueo de acceso.
- Inventario: alta de producto, costo, precio, stock, impuesto.
- Venta: búsqueda por nombre o código, carrito, efectivo con cambio.
- Ticket: se comparte como imagen o texto y muestra QR informativo.
- Inicio: ventas del día, efectivo esperado en caja, último respaldo.

## Limitaciones conocidas

- **No imprime en impresora térmica.** En Android el ticket se comparte; la
  impresión está probada solo en Windows.
- **Escáner físico sin probar.** Un lector USB/Bluetooth que escriba como teclado
  funciona en el campo de búsqueda; falta validarlo con hardware real.
- **Sin nube ni multiusuario remoto.** Un dispositivo, datos locales.
- **Licencia en prueba de 30 días.** No bloquea ventas; el aviso aparece en Inicio.
