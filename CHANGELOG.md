# Changelog

Todos los cambios relevantes de TXT Reader se documentan en este archivo.

El formato sigue las pautas de la constitucion del proyecto (versionado
sincronizado entre `ApplicationDisplayVersion` y `ApplicationVersion`).

## [2026.12.17.02] (versionCode 2026121702)

### Cambiado
- **Pantalla principal con el estilo de PDF Reader**: tarjeta de cabecera con logo, nombre y lema
  («Tus textos, solo en tu dispositivo») y botón de información con icono; los recientes, cada uno
  en su tarjeta con el tamaño y cuándo se abrió («Hoy 10:30», «Ayer…» o la fecha), bajo el rótulo
  «ARCHIVOS RECIENTES»; y el botón de abrir abajo, siempre a mano. La lista ya no tiene altura fija.

### Añadido
- Botón para **quitar un archivo de recientes** (el fichero no se toca) y aviso con pista cuando la
  lista está vacía.
- En el tema oscuro, los iconos de información y de archivo de la principal van en morado claro
  (en el morado de marca apenas se veían).

## [2026.12.13.0] (versionCode 2026121300)

### Cambiado
- **Código DEX reducido con R8** (aviso de Google Play del 2026-12-10: más de 10 MB de DEX sin
  optimizar, plazo 15-2-2027): `AndroidLinkTool=r8` en Release y reglas propias en
  `Platforms/Android/proguard.cfg`. El DEX pasa de 14,8 MB a 6,7 MB. Probada en un móvil real con
  Android 16 (abrir un Markdown, vista renderizada y de texto, búsqueda, giro, menú): sin cierres.

## [2026.12.06.0] (versionCode 2026120600)

Es la 2026.11.27.1 (que no llegó a publicarse) con versión nueva para los paquetes, más:

### Cambiado
- **También para móviles con Android de 32 bits**: el paquete de Google Play lleva ahora las
  arquitecturas `armeabi-v7a`, `arm64-v8a` y `x86_64` (.NET 10 solo compilaba las de 64 bits y
  móviles como el Galaxy A20e no podían descargarla).

*English:* The Google Play package now also includes 32-bit Android (armeabi-v7a), so older
32-bit phones can download it.

## [2026.11.27.1] (versionCode 2026112701)

No llegó a publicarse: va dentro de la 2026.12.06.0. Incluye lo que se preparó como 2026.11.26.0.

### Corregido
- **Un fichero abierto desde otra app con una URI sin nombre** (por ejemplo
  `content://media/external/file/1000070244`) enseñaba el número de título y un `.md` no pasaba a
  la vista de Markdown. Ahora el título es el nombre visible que da la otra app y, si no lo da o no
  tiene extensión, se deduce del tipo MIME (`text/markdown` → `.md`; también JSON, CSV, XML y GPX).
  Visto el fallo en el Xiaomi el 2026-11-16; el arreglo, comprobado en el Xiaomi el 2026-11-26 con
  el APK Release (con y sin tipo MIME).
- **Atrás en Acerca de cerraba la app** si antes se había abierto un fichero desde otra app y no
  se había vuelto con atrás desde el lector (por ejemplo, si el fichero no llegó a abrirse o se fue
  a Acerca de por el menú). Ahora volver a la otra app solo pasa desde el lector; en las demás
  pantallas atrás va a Inicio (Mobile §7). Lo encontraron las pruebas de interfaz nuevas en la
  tablet de pruebas (Android 16).

### Pruebas
- 274 pruebas; la cobertura de toda la app se mide con el script común y cuenta solo código
  ejecutable (General §8.6): 93,6 %.
- **Tanda mínima de pruebas de interfaz (General §8.7)**: arranque y pantalla principal, cada
  entrada del menú, atrás según Mobile §7, cambio de idioma es/en desde Acerca de (y que se guarda)
  y la letra al 145 % sin textos que se salgan o se recorten; `AutomationId` en la principal,
  Acerca de y las filas del menú. 12 de 12 en la Galaxy Tab A11 (Android 16) el 2026-11-27, junto
  con las E2E de Markdown y de datos, que ahora también pasan en ella (muestras en una carpeta
  creada por la app, comprobación por contenido en JSON y XML, pantalla fija en vertical).

*English:* Files opened from another app through a nameless link (such as a gallery
`content://media/...` address) now show the file name as the title and open Markdown files in the
Markdown view, instead of showing a number. Back in About no longer closes the app after a file
was opened from another app.

## [2026.10.31.0] (versionCode 2026103100)

### Cambiado
- **Atrás vuelve a la app que mandó el fichero**: si el texto se abrió desde otra app («Abrir con»,
  el gestor de archivos, el correo…), el botón de atrás cierra el lector y vuelve a esa app en lugar
  de mandar toda su tarea al fondo y dejar ver el escritorio.

*English:* Back now returns to the app that sent the file (Open with, file manager, mail…) instead
of sending its whole task to the background.

## [2026.10.23.0] (versionCode 2026102300)

### Añadido
- **Vista de datos para CSV, JSON y XML**: se abren con formato, igual que el Markdown.
  - **CSV**: como **tabla**, con la primera fila de cabecera y una columna que numera las filas.
    Reconoce el separador solo (coma, punto y coma, tabulador o barra) y respeta las comillas (comas,
    comillas dobladas y saltos de línea dentro de un campo).
  - **JSON**: **indentado** y **coloreado** (claves, cadenas, números, `true`/`false`/`null` y signos),
    dos espacios por nivel.
  - **XML** (y `.gpx`): **indentado** y **coloreado** (etiquetas, atributos, valores, comentarios y
    texto), conservando la declaración `<?xml …?>`.
  - Los colores siguen el tema claro u oscuro de la app. Si el contenido está mal formado, se enseña
    tal cual (escapado) en lugar de dar error. El botón de la barra superior alterna con el texto tal
    cual, como en el Markdown, y la búsqueda y el zoom también valen en la vista con formato. Todo en
    el dispositivo, sin red.

## [2026.10.22.0] (versionCode 2026102200)

### Añadido
- **Vista de Markdown**: los `.md` y `.markdown` se abren renderizados —títulos, negrita,
  cursiva y tachado, listas numeradas, anidadas y de tareas, citas, código en línea y en bloque,
  tablas (con su alineación), reglas, notas al pie y listas de definiciones—, con los colores del
  tema claro u oscuro de la app (y cambian al momento si cambia el del sistema). Un botón con icono
  en la barra superior alterna con el texto tal cual (`</>`) y vuelve a la vista renderizada (ojo);
  sirve también para ver como Markdown cualquier otro fichero.
- **Enlaces**: los de internet, correo o teléfono se abren con la app que toque del dispositivo;
  los del propio documento (índice, notas al pie) saltan dentro de él. El visor nunca navega fuera.
- **Imágenes**: las de la carpeta del documento se ven (se incrustan, hasta 5 MB cada una); las de
  internet **no se descargan** —todo se pinta en el dispositivo, sin red— y quedan como un enlace
  con su texto. Con un fichero abierto desde la nube (`content://`) no hay carpeta y las relativas
  se quedan en su texto alternativo.
- La búsqueda (resaltado y salto a la primera coincidencia) y el zoom funcionan también en la vista
  renderizada. Al buscar, el visor baja ahora hasta la primera coincidencia también en el texto.
- Markdown con **Markdig 1.4.0** (BSD-2-Clause, sin dependencias; apuntado en
  `THIRD-PARTY-NOTICES.md` y en Acerca de). Una política de contenido (CSP) impide que el
  documento pida nada a la red o ejecute scripts propios.

### Cambiado
- El fondo y el color del texto del visor salen ahora de los tokens del tema que se ve (claro u
  oscuro), también en el texto tal cual, y se vuelven a aplicar al cambiar el tema del sistema.
  Colores nuevos en `Colors.xaml`: `CodeBackground*` y `Link*`.
- `.markdown` se acepta también al abrir desde otras apps.

### Pruebas
- Banco (§8.6): de 166 a **227 pruebas**; cobertura sobre toda la app del 92,6 % al **94,1 %**
  (98,1 % de lo instrumentado).
- Nuevo `TXTReader.UITests` (§8.7, Appium en MuMu): 4 pruebas E2E de la vista de Markdown (abrir
  un `.md` desde otra app, alternar con el texto, buscar, abrir un enlace fuera y el tema oscuro).
  La tanda mínima del resto de la app queda pendiente.
- Lo que no se ha podido ver en el emulador: la letra grande del Xiaomi (queda en el pendiente de
  Josep).

*English:* New Markdown view: `.md`/`.markdown` files open rendered (headings, emphasis and
strikethrough, numbered, nested and task lists, quotes, inline and block code, tables, rules,
footnotes, definition lists) in the app's light or dark colours; a toolbar icon switches to the
plain text and back, for any file. Links open in the right app (in-document anchors jump inside the
page); local images next to the document are shown, remote ones are never downloaded (everything is
rendered on the device) and become a link. Search and zoom work in both views. Uses Markdig 1.4.0
(BSD-2-Clause). The viewer background and text colour come from the current theme. Tests: 227 (94.1 % of the whole app),
plus 4 Appium E2E tests of the Markdown view.

## [2026.10.02.0] (versionCode 2026100200)

### Cambiado
- **Android 7.0 (API 24) como mínimo** (antes 5.0): Google Play ya no acepta paquetes con un
  mínimo inferior a 24 (protección automática de Play). Es la misma 2026.10.01.0 con ese único
  cambio; la 2026.10.01.0 solo llegó a las releases de GitHub.

*English:* Minimum Android version raised to 7.0 (API 24), required by Google Play's automatic
protection. Otherwise identical to 2026.10.01.0.

## [2026.10.01.0] (versionCode 2026100100)

### Corregido
- **Zoom y espaciado del texto con la app en castellano**: el visor escribía los tamaños para el
  navegador con coma decimal («15,5px», «1,4») y el navegador los descartaba: mover la barra de
  zoom no cambiaba la letra y se perdía el interlineado. Ahora van siempre con punto.
- **Avisos al abrir desde otra app que no se veían nunca**: el de fichero no disponible y el
  consejo de la nube se ponían sobre el menú (Shell) de la ventana, donde el diálogo no se puede
  mostrar. Ahora salen sobre la pantalla que está a la vista.
- **Avisos que salían en castellano con la app en inglés**: el de fichero no disponible al abrirlo
  desde otra app, el de versión nueva disponible y los de Acerca de (correo copiado, error). Ya
  salen en el idioma de la app.

### Cambiado
- Código muerto fuera: el control `HighlightedTextView` (no se usaba; el lector usa
  `SelectableHighlightedTextView`), las pantallas `SplashPage` y `LogViewerPage`, a las que no se
  llegaba desde ningún sitio, y la lectura y el borrado del registro de depuración que solo usaban
  ellas.
- La lógica de abrir ficheros desde otras apps sale de `MainActivity` a `Services/IntentFileHandler.cs`
  y lo que depende del dispositivo (selector, correo, navegador, portapapeles, diálogos, lectura de
  `content://`) pasa por `Services/AppPlatform.cs`, para poder probarlo. La app hace lo mismo.

### Pruebas
- El banco (General §8.6) pasa de 68 a 165 pruebas y ahora recorre también las pantallas con su
  XAML real (principal, lector, Acerca de, menú y botón de atrás), la apertura desde otras apps, la
  comprobación de versión y el visor. Cobertura sobre toda la app: **92,6 %** (antes 10,1 % con el
  recuento anterior, 17,8 % con el nuevo, que ya no cuenta llaves ni `using` como líneas de la app).

*English:* Zoom and line spacing now work with the app in Spanish (the viewer wrote CSS numbers with
a decimal comma); the notices when opening a file from another app are shown again (they were put
on the window's Shell, where the dialog cannot appear), and they, the "update available" notice and
the About notices now follow the app language instead of always being in Spanish. Dead code removed (unused viewer control, splash
and log viewer pages). Tests: 165, 92.6 % line coverage of the whole app.

## [2026.09.30.0] (versionCode 2026093000)

### Corregido
- **Ficheros ANSI de Windows (Windows-1252 / Latin-1)**: un «canción» guardado sin UTF-8 se veía
  como «canci�n», y si el fichero tenía el símbolo € (u otros bytes 0x80-0x9F) pedir esa
  codificación fallaba —.NET no la trae sin registrar su proveedor— y el fichero no se abría desde
  otras apps. Ahora todo lo que no es UTF-8 válido se lee como Windows-1252.
- **Ficheros UTF-32 con marca (BOM)** se leían como UTF-16 y salían ilegibles: la marca de UTF-32 LE
  empieza igual que la de UTF-16 LE y se miraba después.
- **Buscar «&», «<» o comillas** no resaltaba nada, y buscar «amp» o «lt» rompía el texto (se veía
  «&amp;» en vez de «&»): se buscaba en el texto ya convertido a HTML. Ahora se busca en el texto
  original (`Services/TextHighlighter.cs`).
- **Acerca de**: en un móvil en castellano sin idioma elegido, el botón marcado era «English» aunque
  la app se veía en castellano. Y «idioma del sistema» ya no se queda en el último idioma elegido.

### Añadido
- **Pruebas automatizadas** (General §8.6): proyecto `TXTReader.Tests` (xUnit) con la detección de
  codificación, los recientes, el resaltado de la búsqueda y los idiomas. Se ejecutan con
  `dotnet test TXTReader.Tests`.

*English:* ANSI (Windows-1252/Latin-1) files now open with their accents and € sign; UTF-32 files
with a BOM are read correctly; searching for "&", "<" or quotes highlights them and no longer breaks
the text; the About page marks the language actually on screen. Automated tests added
(`dotnet test TXTReader.Tests`).

## [2026.09.29.0] (versionCode 2026092900)

### Cambiado
- **El aviso de «no se puede abrir el fichero» ya no nombra servicios ajenos** (constitución Web §4,
  aplicada también dentro de las apps): el diálogo «Dropbox - Error de acceso» pasa a ser «No se
  puede abrir el fichero» / «El servicio de almacenamiento no ha dado acceso al fichero…».
- **Esos avisos salen en el idioma de la aplicación**: estaban escritos a mano en castellano y ahora
  vienen de los recursos es/en (también los de OneDrive y Google Drive).
- El README tampoco nombra ese servicio.

*English:* the "cannot open the file" dialog no longer names third-party storage services ("The
file cannot be opened" / "The storage service did not grant access to the file…"), and all the
cloud-access dialogs now follow the app language (es/en) instead of being hard-coded in Spanish.

## [2026.09.27.0] (versionCode 2026092700)

### Añadido
- **Un error inesperado ya no cierra la aplicación** (constitución General §6.12): se registra con
  su traza en `crash.log` (carpeta de datos de la app, con tamaño acotado), se avisa en el idioma
  de la aplicación y se sigue. Usa la pieza común `Shared/CrashGuard.cs`.

### Corregido
- **Botón de atrás** (Mobile §7): en Android 16 el «atrás predictivo» hacía que no llegase a la
  aplicación (`enableOnBackInvokedCallback="false"`). Ahora, desde el lector vuelve a la pantalla
  principal; desde «Acerca de» abierta en el menú, a Inicio; con el menú lateral abierto, lo
  cierra; y en la pantalla principal la aplicación se oculta sin cerrarse.

## [2026.09.14.0] (versionCode 2026091400)

Versión que se subió a Play tras la 2026.09.12.0 (pista alpha), sin cambios de funciones.

### Cambiado
- **«Acerca de» sin la tarjeta de Ko-fi**: la constitución prohíbe las secciones de donación en las
  aplicaciones (se quitaron la tarjeta, su manejador y sus textos).

### Interno
- La firma sale solo de `..\Shared\signing.props`: el csproj ya no apunta a un keystore propio que
  podía pisarla.
- El README dice dónde conseguirla (Google Play y releases de GitHub), y ya no promete 10 archivos
  recientes ni un límite de 50 MB: la aplicación guarda 5 y no tiene límite de tamaño.

## [2026.08.01.0] (versionCode 202608010)

### Añadido
- **Se pueden abrir ficheros `.xml` y `.gpx`** (nota de autor del 2026-08-01). Los `.gpx` obligaban
  a añadir `application/octet-stream` al filtro del selector: Android no conoce esa extensión y los
  expone con ese tipo, así que salían en gris. El filtro sigue dejando fuera PDF, imágenes y vídeo,
  que sí tienen MIME propio. También se acepta el intent `application/gpx+xml`.

### Cambiado
- **Pantalla principal sin texto repetido** (nota de autor del 2026-08-01): se quita la cabecera
  «TXT Reader / Lector de archivos de texto» y el rótulo «Abrir archivo». El título de la barra de
  navegación ya identifica la app; eran tres veces lo mismo en la misma pantalla.

### Corregido
- `Resources\AppIcon\play_store_icon.png` regenerado desde los SVG actuales: seguía siendo el
  icono anterior al rediseño índigo del 28-jul.

## [2026.06.26.0] (versionCode 202606260)

### Correcciones
- Selector de idioma en "Acerca de": corregida la reentrancia que podia impedir
  aplicar el cambio de idioma (guarda anti-reentrada y no-op si el idioma no cambia).

### Mejora tecnica
- Constitucion del proyecto añadida como submodulo (`constitution/`) y ampliada:
  despliegue con ensamblados embebidos, versionado por fecha, base es/en y aviso legal.
- Registro de servicios en el contenedor de inyeccion de dependencias.
- Documentacion de justificacion de permisos (`docs/PERMISSIONS.md`).
- Politica de privacidad en ingles (`store-listing/privacy-policy-en.md`).

## [2026.05.17.0] (versionCode 202605170)

### Cambios
- Refactorizacion del manejo de archivos en Android para soporte robusto de
  Content URIs mediante ContentResolver (Scoped Storage).
- Soporte de localizacion (i18n): espanol e ingles con deteccion del idioma del
  sistema y seleccion manual persistida.
- Rediseno del icono de la aplicacion para mayor claridad y estetica moderna.
- Visor de logs de depuracion integrado y mejoras en el manejo de archivos.

### Mejora tecnica
- Adicion de la constitucion del proyecto como submodulo (`constitution/`).
- Documentacion de justificacion de permisos (`docs/PERMISSIONS.md`).
- Politica de privacidad en ingles (`store-listing/privacy-policy-en.md`).
- Registro de servicios en el contenedor de inyeccion de dependencias.

## [2025.10.16.7]

### Cambios
- Controles de resaltado de texto en el lector.
- Mejoras de UX en la pagina del lector de texto.
- Colores principales embebidos directamente en `App.xaml`.
- Filtros de intents de Android migrados a atributos en C#.
- Mejoras en el soporte de formatos de archivo y manejo de intents.

## [Inicial]

### Cambios
- Configuracion inicial del proyecto TXT Reader en .NET MAUI (Android).
- Lectura de archivos de texto con deteccion automatica de codificacion.
- Busqueda en tiempo real con resaltado, control de zoom y archivos recientes.
