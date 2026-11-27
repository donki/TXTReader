# TXTReader.UITests: pruebas de interfaz (Appium)

Pruebas E2E que manejan la app Android de verdad (constitución General §8.7): Appium (Apache-2.0)
con el driver UiAutomator2, desde xUnit con `Appium.WebDriver` (Apache-2.0). No se ejecutan con la
compilación normal: necesitan el servidor de Appium y un dispositivo (la tablet de pruebas o MuMu).

## Qué prueba (12 pruebas, en orden sobre la misma sesión)

`AppUiTests`, la tanda mínima de §8.7 para la app entera:

| Prueba | Qué comprueba |
|---|---|
| T01 | Arranca y llega a la pantalla principal (abrir fichero, recientes, Acerca de). |
| T02 | El menú lateral abre Acerca de e Inicio (y se cierra al elegir); la versión sale en su pie. |
| T03 | Atrás (Mobile §7): Acerca de por el menú → Inicio; Acerca de apilada → la desapila; su botón «Volver»; con el menú abierto solo lo cierra; en la principal oculta la app sin cerrarla. |
| T04 | Idioma inglés y castellano desde Acerca de: cambia en el momento Acerca de, el menú y la principal, y se guarda al reabrir. Deja la app en castellano. |
| T05 | Letra al 145 %: ningún texto de la principal, del menú ni de Acerca de se sale de la pantalla ni se ve menos que con la letra al 100 % (los avisos van a `app-05-letra145.txt`). Deja la letra como estaba. |

`MarkdownUiTests`:

| Prueba | Qué comprueba |
|---|---|
| T01 | Un `.md` abierto desde otra app («Abrir con», intent `VIEW` con `text/markdown`) sale **renderizado**: el título se ve sin `#`. El botón de la barra (`MarkdownToggle`) enseña el texto tal cual (`# Prueba de Markdown`) y vuelve a la vista renderizada. |
| T02 | Buscar «nota» en la vista renderizada: el visor baja hasta la primera coincidencia (la nota al pie, al final) y el título deja de verse. |
| T03 | Tocar un enlace del documento lo abre **fuera** de la app (otro paquete en primer plano) y se vuelve al lector. |
| T04 | Con el tema del sistema en oscuro (`cmd uimode night yes`) el fondo del documento pasa de claro a oscuro (luminancia de un píxel de la captura en crudo); lo deja en claro al acabar. |

Los textos del documento se buscan dentro del WebView por su accesibilidad (`@text` o
`@content-desc`). La muestra está en `Muestras/` (`prueba.md` con todos los elementos y `logo.png`)
y se copia a `/sdcard/Android/data/com.socratic.txtreader/files/`, que la app lee sin permisos; al
acabar se borra.

Capturas de cada paso en `artifacts/<fecha-hora>/` (ignorada en git).

`DataUiTests`: un CSV, un JSON y un XML abiertos desde otra app salen con formato y alternan con el
texto tal cual.

## Cómo se lanza

Requisitos (todo en `D:\dev`): Appium en `D:\dev\appium` con el driver `uiautomator2` en
`APPIUM_HOME=D:\dev\appium-home` (ver el README de `TaskManager.UITests`).

1. El dispositivo: la tablet de pruebas (`TXT_UDID=R8YL11Y2GHB`, desbloqueada; cerrojo
   `D:\sOCProjects\.tablet.lock`) o MuMu (`127.0.0.1:16416`, cerrojo `D:\sOCProjects\.mumu.lock`).
2. La app instalada: APK firmado con la clave compartida (`adb -s 127.0.0.1:16416 install -r <apk>`)
   o pásalo en `TXT_APK`.
3. Ejecuta:

```powershell
dotnet build TXTReader.UITests -m:1 -nodeReuse:false
dotnet test TXTReader.UITests --no-build
```

La prueba arranca sola el servidor de Appium si no hay uno escuchando en el 4723, y lo cierra al
acabar (si el PC va cargado y no llega a arrancar en 60 s, arráncalo antes a mano). **Borra los datos
de la app** al empezar (`pm clear`, por `noReset=false`) salvo con `TXT_NORESET=1`, que es lo que se
usa en la tablet (tiene la app instalada con sus datos). Al acabar deja como estaban el tema oscuro y
la letra del sistema; la pantalla queda fija en vertical (la tablet gira sola).

En la tablet (Android 16) la carpeta de las muestras la crea la app con `run-as` (si la crea la
shell, la app no puede entrar), así que hace falta una compilación de pruebas (depurable) de la app.

Tiempo en la tablet: ~2,5 min para las 12 (2026-11-27, 12 de 12).

En MuMu: ~20 s las 4 de Markdown más ~45 s de arranque de Appium y de la sesión (2026-10-22, 4 de 4).

Variables (todas opcionales):

| Variable | Por defecto | Para qué |
|---|---|---|
| `TXT_UDID` | `127.0.0.1:16416` | Serie adb del dispositivo (`R8YL11Y2GHB`, la tablet). |
| `TXT_NORESET` | (ninguna) | `1`: no borrar los datos de la app al empezar. |
| `TXT_APPIUM_URL` | `http://127.0.0.1:4723/` | Servidor ya arrancado. |
| `TXT_APPIUM` | `D:\dev\appium\node_modules\.bin\appium.cmd` | Appium para arrancarlo si no responde. |
| `APPIUM_HOME` | `D:\dev\appium-home` | Donde están los drivers. |
| `ANDROID_HOME` | `D:\dev\android-sdk` | SDK con adb. |
| `TXT_APK` | (ninguna) | APK a instalar antes de empezar. |

## Identificadores

`MarkdownToggle` (botón de la cabecera: llega como `content-desc`), `SearchEntry` y `ContentViewer`
(llegan como `resource-id`). Principal: `SelectFile`, `RecentFilesTitle`, `RecentFiles`, `MainAbout`.
Acerca de: `AboutVersion`, `LanguageTitle`, `LanguageEs`, `LanguageEn`, `AboutBack`. Menú: `MenuHome`,
`MenuAbout` (las filas toman el `AutomationId` de su `FlyoutItem`) y `MenuVersion`.
