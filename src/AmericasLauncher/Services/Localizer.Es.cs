// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

// English text ||| Spanish text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string EsData = """
# ---- sidebar and window
- New Update available ||| - Actualización disponible
Minimize ||| Minimizar
Maximize / Restore ||| Maximizar / Restaurar
Close ||| Cerrar
Github Page ||| Página de GitHub
Home ||| Inicio
Launch ||| Lanzar
Save ||| Partidas
Mods ||| Mods
Port Status ||| Estado del port
Runners ||| Runners
Settings ||| Ajustes
Language ||| Idioma
A new launcher update is available ||| Hay una nueva actualización del launcher
Questions & Requests? ||| ¿Preguntas y sugerencias?
Click here ||| Haz clic aquí
# ---- launch page
Rename this runner ||| Renombrar este runner
Launch options for this runner ||| Opciones de lanzamiento de este runner
Runner Status ||| Estado del runner
Please select a runner ||| Selecciona un runner
Runner Settings ||| Ajustes del runner
GPU: Off ||| GPU: desact.
Console: OFF ||| Consola: NO
Console: N/A ||| Consola: n/d
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Elige tu tarjeta gráfica (AMD, Nvidia o desactivada). Si está desactivada, los ajustes recomendados se desactivan.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Haz clic para alternar entre Xbox Series X, Xbox Series S y NO para este runner.
↻  Update Source ||| ↻  Actualizar código
Download or update the runner's source with git. Nothing is built or run. ||| Descarga o actualiza el código fuente del runner con git. No se compila ni se ejecuta nada.
Install / Update ||| Instalar / Actualizar
⚙  Build ||| ⚙  Compilar
Build the source that is already downloaded. The source is not updated. ||| Compila el código ya descargado. El código no se actualiza.
▶  Launch Game ||| ▶  Iniciar juego
Emulator version: - ||| Versión del emulador: -
Emulator version: not installed ||| Versión del emulador: no instalado
Emulator version: unknown ||| Versión del emulador: desconocida
Emulator version: {0} ||| Versión del emulador: {0}
Source: {0} · not built yet ||| Código: {0} · aún sin compilar
Source: {0} · built: {1} ||| Código: {0} · compilado: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| La carpeta del juego y el exe del juego no están seleccionados. Selecciónalos en Ajustes.
Send ||| Enviar
Git is unavailable ||| Git no está disponible
Downloaded, not built ||| Descargado, sin compilar
Not installed ||| No instalado
Checking for updates... ||| Buscando actualizaciones...
Source newer than build ||| Código más reciente que la compilación
Up to date ||| Al día
New update available ||| Actualización disponible
Could not check for updates ||| No se pudo buscar actualizaciones
Best with Both ||| Mejor con ambas
Best with AMD ||| Mejor con AMD
Best with Nvidia ||| Mejor con Nvidia
Best with Unknown ||| Mejor con desconocida
Custom GitHub Repository ||| Repositorio de GitHub personalizado
Green: Runner is installed and up to date. ||| Verde: el runner está instalado y al día.
Red: Runner repository was deleted or is no longer working. ||| Rojo: el repositorio del runner fue eliminado o ya no funciona.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Amarillo: hay código nuevo en el repositorio (Actualizar código) o está descargado pero sin compilar (Compilar).
Yellow: Runner is installed, but an update is available. ||| Amarillo: el runner está instalado, pero hay una actualización disponible.
Black: Runner is not built yet. ||| Negro: el runner aún no está compilado.
Black: Runner is not installed yet. ||| Negro: el runner aún no está instalado.
# ---- home
Welcome to Americas Launcher ||| Te damos la bienvenida a Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Instala un runner, elige tus ajustes y lanza tu propia copia del juego. El launcher es gratuito y siempre lo será.
Quick Play ||| Juego rápido
Start setup ||| Iniciar configuración
Check Update ||| Buscar actualización
Build ||| Compilar
Play ||| Jugar
Update ||| Actualizar
Quick Play settings ||| Ajustes de juego rápido
Change Settings ||| Cambiar ajustes
New Setup ||| Nueva configuración
Delete Setup ||| Eliminar configuración
Planned / Future Updates ||| Actualizaciones planificadas / futuras
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Se añadirán más idiomas al launcher (ya están disponibles inglés, ruso, español, francés, turco, polaco, portugués y chino simplificado).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Se añadirá el runner Kelvaroq. Su desarrollador todavía lo está creando y se añadirá aquí cuando se publique.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Se admitirán las actualizaciones de los runners, y el launcher se mantendrá al día con ellas.
Release Notes ||| Notas de la versión
Buy me a coffee ||| Invítame a un café
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Buscar actualización, Compilar y luego Jugar.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Configúralo una vez: elige un runner y sus ajustes. Después solo queda Buscar actualización, Compilar y Jugar.
Darner has nothing to build: Update downloads darner.exe. ||| Darner no tiene nada que compilar: Actualizar descarga darner.exe.
Setup saved. Press Check Update. ||| Configuración guardada. Pulsa Buscar actualización.
Checking... ||| Comprobando...
darner.exe is not downloaded yet. Press Update. ||| darner.exe aún no está descargado. Pulsa Actualizar.
A new release is available ({0}). Press Update. ||| Hay una versión nueva ({0}). Pulsa Actualizar.
A new release is available. Press Update. ||| Hay una versión nueva. Pulsa Actualizar.
Up to date. ||| Al día.
Not installed yet. Press Update to download it, then Build. ||| Aún no está instalado. Pulsa Actualizar para descargarlo y luego Compilar.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Este Custom Runner aún no tiene URL de GitHub. Usa el engranaje > Cambiar ajustes.
Could not read the latest release. ||| No se pudo leer la última versión.
Could not check (offline or git missing). ||| No se pudo comprobar (sin conexión o falta git).
Could not check: {0} ||| No se pudo comprobar: {0}
Rename runner ||| Renombrar runner
Name for this Custom Runner: ||| Nombre de este Custom Runner:
OK ||| Aceptar
Cancel ||| Cancelar
Next ||| Siguiente
1. Choose the runner for Quick Play: ||| 1. Elige el runner para el juego rápido:
Darner: DLSS settings ||| Darner: ajustes de DLSS
{0}: Custom Runner settings ||| {0}: ajustes del Custom Runner
{0}: Recommended settings & Launch options ||| {0}: ajustes recomendados y opciones de lanzamiento
Save and finish setup ||| Guardar y terminar la configuración
Save and close ||| Guardar y cerrar
Enter the GitHub URL of this Custom Runner first. ||| Primero introduce la URL de GitHub de este Custom Runner.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| ¿Eliminar la configuración de juego rápido? Los runners instalados y sus ajustes se conservan.
Start a new setup? It replaces the current one. ||| ¿Iniciar una nueva configuración? Reemplazará la actual.
# ---- nvidia page
  by TrustNo1-Coder |||   por TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Antes se llamaba Nvidia - VIctory: ahora se llama Darner, pero funciona igual. Mejor con Nvidia. Instalar descarga el darner.exe más reciente de las versiones de Darner en git.gtahub.st; Jugar con Framegen lo inicia y muestra su registro abajo.
1. Get the runner ||| 1. Obtener el runner
Install ▾ ||| Instalar ▾
Install last ||| Instalar la última
Install old ||| Instalar una antigua
Downloads the newest darner.exe. ||| Descarga el darner.exe más reciente.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| «Instalar la última» descarga el darner.exe más reciente. «Instalar una antigua» te deja elegir una versión anterior. Ambas preguntan dónde guardarlo.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Elige una versión anterior de darner.exe, por si la más reciente falla.
Install an older version ||| Instalar una versión antigua
Choose a release of darner.exe to download: ||| Elige una versión de darner.exe para descargar:
Loading releases... ||| Cargando versiones...
Could not load the releases: {0} ||| No se pudieron cargar las versiones: {0}
No releases with a darner.exe were found. ||| No se encontraron versiones con darner.exe.
{0}  (installed) ||| {0}  (instalada)
Install old ||| Instalar una antigua
Check for updates ||| Buscar actualizaciones
Checks whether the runner has a newer release. ||| Comprueba si el runner tiene una versión más reciente.
2. Play ||| 2. Jugar
Play with Framegen ||| Jugar con Framegen
Starts the downloaded darner.exe. ||| Inicia el darner.exe descargado.
Stop ||| Detener
3. DLSS settings ||| 3. Ajustes de DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Los mismos ajustes que el menú F1 del juego, guardados en darner-settings.txt (solo se cambian estos; el resto del archivo se queda igual). Se aplican en el próximo inicio.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Para cambiar estos ajustes, instala el runner Darner y ejecuta el juego una vez. El archivo de ajustes se crea automáticamente al ejecutarlo.
FRAME GENERATION ||| GENERACIÓN DE FOTOGRAMAS
FRAME GEN TYPE ||| TIPO DE GENERACIÓN DE FOTOGRAMAS
FRAME RATE CAP ||| LÍMITE DE FPS
CONSOLE ||| CONSOLA
SERIES X PICTURE ||| IMAGEN SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| IMAGEN SERIES S (define el modo DLSS)
DLSS MODEL ||| MODELO DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Un mod que no es de este proyecto: generación de fotogramas DLSS en tarjetas RTX 20 y 30.
FPS at the top ||| FPS arriba
Shows the frame rate at the top of the picture. ||| Muestra la tasa de fotogramas en la parte superior de la imagen.
Stats panel (F3) ||| Panel de estadísticas (F3)
The stats panel in the game. ||| El panel de estadísticas del juego.
Fullscreen (no border) ||| Pantalla completa (sin bordes)
Mouse capture ||| Captura del ratón
Mouse and keyboard ||| Ratón y teclado
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Se juega con ratón y teclado (las teclas se cambian en el juego: F1 > KEY BINDINGS).
Keybinds ||| Teclas
Preload shaders (next start only) ||| Precargar shaders (solo en el próximo inicio)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Crea todos los shaders antes de iniciar el juego: tarda un rato, quizá mucho. Se hace una vez, en el próximo Jugar con Framegen.
Other settings ||| Otros ajustes
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| El resto del menú F1 del juego: ajustes de imagen, controles e interruptores de rendimiento. Se guardan con el mismo botón Guardar.
Save settings ||| Guardar ajustes
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Consejo: una vez dentro del juego, pulsa F1 para abrir su propio menú de ajustes (DLSS, generación de fotogramas, límite de FPS y más).
Log ||| Registro
Installed: {0} (release {1}) ||| Instalado: {0} (versión {1})
Installed: {0} ||| Instalado: {0}
Not installed yet. Click Install. ||| Aún no está instalado. Haz clic en Instalar.
Downloading darner.exe... ||| Descargando darner.exe...
Downloading darner.exe... {n0}% ||| Descargando darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Descargando darner.exe... {n0} MB
Install failed: {0} ||| Error al instalar: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Última versión: {0}. La versión instalada se desconoce: haz clic en Instalar para actualizar.
Up to date (release {0}). ||| Al día (versión {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Hay una actualización disponible ({0} -> {1}). Haz clic en Instalar para actualizar.
Could not check (offline?). ||| No se pudo comprobar (¿sin conexión?).
Loaded from {0} ||| Cargado desde {0}
Saved. Applies at the next start of darner.exe. ||| Guardado. Se aplicará en el próximo inicio de darner.exe.
Could not save: {0} ||| No se pudo guardar: {0}
Choose the folder with your game files and exe ||| Elige la carpeta con los archivos y el exe del juego
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe debe descargarse en la carpeta donde están los archivos del juego y su exe (la carpeta que contiene game_scarlett_master.exe).
Next, choose that folder. ||| A continuación, elige esa carpeta.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Valores por defecto de ratón y teclado (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Activa «Ratón y teclado» y guarda. En el juego, pulsa F1 > Key bindings (mouse and keyboard) para cambiar las teclas. Se guardan en bindings.ini en {0}.
Sensitivity ||| Sensibilidad
Move up ||| Avanzar
Move down ||| Retroceder
Move left ||| Mover a la izquierda
Move right ||| Mover a la derecha
Right trigger (RT) ||| Gatillo derecho (RT)
Left trigger (LT) ||| Gatillo izquierdo (LT)
Left bumper (LB) ||| Botón izquierdo (LB)
Right bumper (RB) ||| Botón derecho (RB)
Left stick click (LS) ||| Pulsar stick izquierdo (LS)
Right stick click (RS) ||| Pulsar stick derecho (RS)
Menu ||| Menú
View ||| Vista
D-pad up ||| Cruceta arriba
D-pad down ||| Cruceta abajo
D-pad left ||| Cruceta izquierda
D-pad right ||| Cruceta derecha
# ---- port status
Data is fetched live from  ||| Los datos se obtienen en directo de
Loading... ||| Cargando...
Refresh ||| Actualizar
Overall progress · closest effort to playable ||| Progreso general · el proyecto más cercano a ser jugable
Top 3 avg: --% ||| Media del top 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Media del top 3: {0}% · Alcanzado: {1}
Story progress ||| Progreso de la historia
Rendering ||| Renderizado
Performance ||| Rendimiento
Stability ||| Estabilidad
What changed ||| Qué ha cambiado
Click any runner to open its GitHub repository in your browser. ||| Haz clic en cualquier runner para abrir su repositorio de GitHub en el navegador.
Open GitHub ↗ ||| Abrir GitHub ↗
Standalone program. Opens its GitHub repository. ||| Programa independiente. Abre su repositorio de GitHub.
Report a test ||| Informar de una prueba
Failed to load: {0} ||| Error al cargar: {0}
# ---- save and mods
All Victory-based runners support this page. ||| Todos los runners basados en Victory admiten esta página.
Save folder ||| Carpeta de partidas
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Se encuentra automáticamente: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. El title ID es distinto en cada ordenador, así que el launcher lo busca por ti. La carpeta no se puede cambiar aquí.
Open save folder ||| Abrir carpeta de partidas
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Aún no hay carpeta de partidas. Instala el runner Darner y ejecuta el juego una vez; la carpeta se crea automáticamente.
Only works with the Darner based runner. ||| Solo funciona con el runner basado en Darner.
Mods folder ||| Carpeta de mods
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. El launcher la crea si no existe. El runner carga todos los .dll de ella en el próximo inicio. La carpeta no se puede cambiar aquí.
Open mods folder ||| Abrir carpeta de mods
No mods are installed. ||| No hay mods instalados.
Installed in the mods folder: {0} ||| Instalados en la carpeta de mods: {0}
The mods folder could not be created: {0} ||| No se pudo crear la carpeta de mods: {0}
Open folder ||| Abrir carpeta
Could not open the folder: {0} ||| No se pudo abrir la carpeta: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configura la carpeta del juego, la ruta del ejecutable, el almacenamiento y las actualizaciones del launcher.
Check for Updates ||| Buscar actualizaciones
Auto Update: OFF ||| Actualización automática: NO
Auto Update: ON ||| Actualización automática: SÍ
Current version ||| Versión actual
Current version: v{0} ||| Versión actual: v{0}
Update Now ||| Actualizar ahora
Game Folder ||| Carpeta del juego
Select Game Folder ||| Seleccionar carpeta del juego
Game Executable ||| Ejecutable del juego
Select Game Exe ||| Seleccionar exe del juego
Custom Runners ||| Runners personalizados
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Tres ranuras para tus propios runners. Introduce la URL del repositorio de GitHub sin «.git» al final. Ejemplo: https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Ajustes recomendados y opciones de lanzamiento
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Lo que recomienda el proyecto de cada runner (elige tu GPU en la pantalla de lanzamiento) y tus propios argumentos y variables adicionales. Los tuyos tienen prioridad sobre los recomendados.
Recommended settings ||| Ajustes recomendados
Recommended settings: ON ||| Ajustes recomendados: SÍ
Recommended settings: OFF ||| Ajustes recomendados: NO
Launch options ||| Opciones de lanzamiento
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGUMENTOS ADICIONALES
Added after the runner's own arguments, e.g. --console series-s ||| Se añaden después de los argumentos propios del runner, p. ej. --console series-s
ENVIRONMENT VARIABLES ||| VARIABLES DE ENTORNO
Name ||| Nombre
Value ||| Valor
Remove ||| Quitar
None yet. Add one, or paste a list of NAME=value lines. ||| Aún no hay ninguna. Añade una o pega una lista de líneas NAME=value.
+ Add ||| + Añadir
Add a variable ||| Añadir una variable
Paste list ||| Pegar lista
Add NAME=value lines from the clipboard ||| Añade líneas NAME=value desde el portapapeles
Copy list ||| Copiar lista
Copy these variables as NAME=value lines ||| Copia estas variables como líneas NAME=value
Remove all ||| Quitar todas
Remove every variable for this runner ||| Quita todas las variables de este runner
Storage & Cache ||| Almacenamiento y caché
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Runners instalados, caché de pipelines / shaders y carpetas personalizadas. Cool Start lo restablece todo.
Cool Start (Reset) ||| Cool Start (restablecer)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Elimina todos los runners, la caché y los archivos locales de Americas Launcher para empezar de cero
Refresh Sizes ||| Actualizar tamaños
Custom Directories ||| Carpetas personalizadas
Runners Folder ||| Carpeta de runners
Browse... ||| Examinar...
Reset ||| Restablecer
Pipeline Cache ||| Caché de pipelines
Pipeline / Shader Cache ||| Caché de pipelines / shaders
Delete Cache ||| Eliminar caché
Installed Runners ||| Runners instalados
Delete ||| Eliminar
Review Before Build: OFF ||| Revisar antes de compilar: NO
Review Before Build: ON ||| Revisar antes de compilar: SÍ
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Divide Instalar / Actualizar en Actualizar código (descarga el runner con git, no compila ni ejecuta nada) y Compilar (compila el código descargado sin actualizarlo), para poder revisar el código nuevo de un runner antes de compilarlo.
Select Custom Runners Directory ||| Selecciona la carpeta de runners personalizados
Select Custom Pipeline / Shader Cache Directory ||| Selecciona la carpeta de la caché de pipelines / shaders
Select the game folder ||| Selecciona la carpeta del juego
Select the game exe (Game.exe) ||| Selecciona el exe del juego (Game.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Los ajustes recomendados están desactivados para Darner (el runner gestiona sus propios ajustes).
GPU is set to Off — recommended settings are disabled. ||| La GPU está desactivada: los ajustes recomendados están desactivados.
This runner has no recommended settings. ||| Este runner no tiene ajustes recomendados.
Arguments: {0} ||| Argumentos: {0}
Environment variables: none. ||| Variables de entorno: ninguna.
Environment variables: ||| Variables de entorno:
No runners are installed yet. Install one on the Launch page first. ||| Aún no hay runners instalados. Primero instala uno en la página de lanzamiento.
Nothing to paste: copy lines like NAME=value first. ||| Nada que pegar: primero copia líneas como NAME=value.
Nothing to copy yet. ||| Aún no hay nada que copiar.
Copied {n0} variable(s) to the clipboard. ||| Se copiaron {n0} variable(s) al portapapeles.
Could not copy: {0} ||| No se pudo copiar: {0}
Not saved: {0} ||| No guardado: {0}
Saved. No launch options. It starts normally. ||| Guardado. Sin opciones de lanzamiento. Se inicia con normalidad.
No launch options. It starts normally. ||| Sin opciones de lanzamiento. Se inicia con normalidad.
Saved. {n0} variable(s), arguments: {1}. ||| Guardado. {n0} variable(s), argumentos: {1}.
Saved. {n0} variable(s). ||| Guardado. {n0} variable(s).
{n0} variable(s), arguments: {1}. ||| {n0} variable(s), argumentos: {1}.
{n0} variable(s). ||| {n0} variable(s).
Add a name. ||| Añade un nombre.
A name cannot contain =. ||| Un nombre no puede contener «=».
This name is already in a row above. ||| Este nombre ya está en una fila anterior.
# ---- launcher update
Checking for updates... ||| Buscando actualizaciones...
No releases published yet (current: v{0}). ||| Aún no hay versiones publicadas (actual: v{0}).
Update available: {0} (current: v{1}). ||| Actualización disponible: {0} (actual: v{1}).
You are up to date (v{0}). ||| Estás al día (v{0}).
Latest release: {0} (current: v{1}). ||| Última versión: {0} (actual: v{1}).
Could not check for updates: {0} ||| No se pudo buscar actualizaciones: {0}
Update failed: {0} ||| Error al actualizar: {0}
Update {0} found, but its download is not ready yet. ||| Se encontró la actualización {0}, pero su descarga aún no está lista.
Updating to {0}... the launcher restarts by itself. ||| Actualizando a {0}... el launcher se reinicia solo.
Updating to {0}: {1} ||| Actualizando a {0}: {1}
Auto Update failed: {0} ||| Error en la actualización automática: {0}
Downloading update... ||| Descargando actualización...
Extracting update... ||| Extrayendo actualización...
Restarting launcher... ||| Reiniciando el launcher...
Downloading update... {0}% ||| Descargando actualización... {0}%
Checking the download... ||| Comprobando la descarga...
Installing update... ||| Instalando actualización...
# ---- dialogs
Error ||| Error
Cool Start (Clean Reset) ||| Cool Start (restablecimiento completo)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start eliminará todos los runners instalados (Victory / XCL), la caché de pipelines/shaders y restablecerá los archivos locales de Americas Launcher.
Are you sure you want to start fresh? ||| ¿Seguro que quieres empezar de cero?
Cool Start complete. All runners and local files have been reset. ||| Cool Start completado. Todos los runners y archivos locales se han restablecido.
Cool Start failed: {0} ||| Cool Start falló: {0}
Remove all {n0} environment variable(s) for {1}? ||| ¿Quitar las {n0} variable(s) de entorno de {1}?
Remove all variables ||| Quitar todas las variables
Failed to delete pipeline cache: {0} ||| No se pudo eliminar la caché de pipelines: {0}
Failed to delete {0}: {1} ||| No se pudo eliminar {0}: {1}
No GitHub URL is set for this runner yet. ||| Este runner aún no tiene URL de GitHub.
Could not open browser: {0} ||| No se pudo abrir el navegador: {0}
Before you launch ||| Antes de lanzar
Before the game starts: ||| Antes de iniciar el juego:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • La opción Pipeline ya no existe. El juego recopila su caché mientras juegas. Para la segunda o tercera vez que juegues, los pipelines ya estarán construidos.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • La opción Xbox Series S / X no funciona con algunos runners. Si ves una pantalla negra o se cierra el juego, prueba la otra versión de Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Se aconseja usar los ajustes recomendados de cada runner. Puedes ver cuáles son y qué hacen en Ajustes.
What limits FPS (F2) ||| Qué limita los FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Una línea en la parte superior indica qué frena la tasa de fotogramas (la tarjeta, la CPU, shaders aún en creación) y qué puede ayudar. F2 la activa o desactiva mientras juegas.
Controls ||| Controles
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: indicaciones de mando y, con ratón y teclado activados, las del teclado. Gamepad, DualSense: solo mandos. Keyboard: el juego siempre ve el teclado y el ratón.
Vehicle auto-center ||| Autocentrado en vehículos
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Sí: el juego devuelve la cámara detrás del vehículo que conduces. No: la cámara se queda donde la giraste.
English keyboard ||| Teclado en inglés
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Sí: en la ventana del juego se usa la distribución de teclado en inglés, para que la entrada de otro idioma no capture las teclas.
GPU (part of its name) ||| GPU (parte de su nombre)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Qué tarjeta gráfica ejecuta el juego en un PC con más de una. Auto deja que elijan Windows y el juego.
Frame gen paused in movies ||| Generación de fotogramas en pausa en vídeos
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Sí: la generación de fotogramas se pausa mientras el juego reproduce un vídeo. En el mundo, el juego trabaja con un vídeo casi en cada fotograma, así que «sí» puede dejar la generación de fotogramas apagada todo el tiempo.
Force 3x on RTX 40 (mod) ||| Forzar 3x en RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: generación de fotogramas DLSS 3x mediante MFG Unlocker (un mod). Las RTX 40 no tienen flip metering: el ritmo es menos uniforme que con 2x. Si la tarjeta da menos, se queda en 2x. Se aplica en el próximo inicio.
Light estimate ||| Estimación de luz
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Luz para los lugares que el juego ilumina con su trazado de rayos, creada sin él. Más alto es más brillante en la sombra. Off: ninguna, así que las habitaciones y las sombras son más oscuras.
Gray shadow lift ||| Elevación de sombras grises
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Aclara los píxeles oscuros de la escena antes de la interfaz. 0% es desactivado y 100% es la elevación máxima de grises. Se aplica al instante y se guarda sin reiniciar.
Neutral probe light ||| Luz neutra de sondas
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Sí: luz gris simple donde la estimación de luz no tiene ninguna, en lugar de un tinte de color. No tiene efecto con el trazado de rayos activado o la estimación de luz desactivada.
Reflection estimate ||| Estimación de reflejos
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Sí: los reflejos reciben un sustituto de lo que mostrarían, en lugar del cielo. Puede tomar colores raros: desactívalo si los reflejos se ven mal.
Fog cap ||| Límite de luz de la niebla
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| La máxima luz que pueden tener la niebla y la bruma. Más bajo evita que la niebla brille demasiado. None: tal como la hace el juego.
Ray tracing ||| Trazado de rayos
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| El trazado de rayos del juego: luz, sombras, reflejos. Se ve mejor, pero es más lento y necesita más memoria de la tarjeta. Off: lo sustituye la estimación de luz.
Water light ||| Luz del agua
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Sí: el agua recibe la luz de su propia profundidad. No: el agua es más oscura y azulada, y algo más rápida.
Face relocation and heat haze ||| Reubicación de caras y calima
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: se omiten dos pasos del juego, la reubicación de caras y la calima. Más rápido; en algunas tarjetas estropeaban la imagen. Run: el juego hace ambos.
Repainted textures ||| Texturas repintadas
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Las texturas que el juego repinta sin avisar se revisan con esta frecuencia. Más a menudo muestra los cambios antes, pero cuesta tiempo. Off: las comprobaciones habituales.
Early depth test ||| Prueba de profundidad temprana
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Sí: los píxeles ocultos tras otros se descartan antes de colorearse, como en la consola. Más rápido. No es para pruebas.
Skip big copy-backs ||| Omitir copias de vuelta grandes
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Sí: lo que los shaders escriben en búferes grandes se queda en la tarjeta y no se copia de vuelta al PC en cada fotograma. Más rápido. Desactívalo solo para probar si falta una parte de la imagen.
Soft views (no cut freezes) ||| Vistas suaves (sin congelaciones en cortes)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Sí: la memoria que el juego asigna dos veces se guarda como copias y no como vistas de ventana, que congelaban el juego en los cortes.
Texture no wait ||| Texturas sin espera
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Sí: una textura que aún se carga se muestra con lo que hay, sin esperar. Menos parones, pero una textura borrosa por un momento.
Relay (speed, triangles) ||| Relé (velocidad, triángulos)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Envía el dibujado del juego a la tarjeta desde un hilo nuestro. Los niveles más altos son más rápidos y pueden mostrar triángulos rotos en algunos PC: bájalo si ocurre.
Card steps ||| Pasos en la tarjeta
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Los pasos que esperaban a la tarjeta en la CPU se hacen en la tarjeta, en orden. Los niveles más altos son más rápidos: bájalo si la imagen se rompe.
Constants after placed copies ||| Constantes tras copias colocadas
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Sí: un relleno que lee lo que acaba de escribir una copia lo toma de la tarjeta, sin esperar. Más rápido en algunos PC.
Narrow GPU barriers ||| Barreras de GPU estrechas
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Sí: las esperas entre trabajos de la GPU cubren solo lo que se usa, no todo. Puede ser más rápido. Es una prueba: desactívalo si la imagen se rompe.
Indirect batch ||| Lote indirecto
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Los dibujados que el juego encarga calcular a la tarjeta se envían por lotes. Los niveles más altos agrupan más: más rápido. Bájalo si desaparecen partes de la imagen.
Card compares from (KB) ||| Comparación en la tarjeta desde (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| El búfer de juego más pequeño cuyos cambios se comprueban en la tarjeta en lugar de la CPU. Con 64 se comprueban más: menos tiempo de CPU, más memoria de la tarjeta.
Constants heap in place ||| Montón de constantes en su sitio
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Sí: el pequeño montón gráfico del juego vive en la memoria de la tarjeta, en su sitio, y no como copias. Es una prueba: desactívalo si la imagen se rompe.
Thin lists ||| Listas finas
Video memory limit ||| Límite de memoria de vídeo
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Limita la memoria de vídeo que usa el juego, dejando espacio a otros programas. Un número en MB, mínimo 2048. Vacío: el presupuesto de Windows.
Clear shader cache ||| Borrar caché de shaders
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Sí: borra los shaders traducidos al iniciar, para que se vuelvan a construir. Úsalo si una actualización rompe la imagen.
Preload shaders ||| Precargar shaders
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Sí: construye todos los shaders antes de que empiece el juego. Menos tirones después, pero una espera inicial larga.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Sí: las llamadas de dibujado del juego se graban en nuestros hilos. Suele ser más rápido. La generación de fotogramas lo necesita, o el envío asíncrono.
Join parts ||| Unir partes
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Cuántas partes del trabajo del juego se envían a la tarjeta como una. Con 8 se envían menos porciones, pero más grandes: menos tiempo de CPU.
Async submit (frame gen without thin) ||| Envío asíncrono (generación de fotogramas sin listas finas)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Sí: el trabajo para la tarjeta se envía desde un hilo nuestro, en orden. Permite que la generación de fotogramas funcione con las listas finas desactivadas.
Controls and display ||| Controles y pantalla
Frame generation ||| Generación de fotogramas
Performance (advanced) ||| Rendimiento (avanzado)
Picture ||| Imagen
Hardware ray tracing ||| Trazado de rayos por hardware
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Los rayos del juego en los núcleos de trazado de rayos de la tarjeta. Es un ensayo: en lugar del trazado de rayos de arriba, no junto con él. Los shaders de trazado de rayos se traducen de nuevo.
More options ||| Más opciones
Delete darner.exe in folder ||| Eliminar darner.exe de la carpeta
Deletes the darner.exe in the folder you chose. ||| Elimina el darner.exe de la carpeta que elegiste.
Stop the game before deleting darner.exe. ||| Detén el juego antes de eliminar darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Aún no hay ningún darner.exe que eliminar. Primero instala el runner.
Could not delete darner.exe: {0} ||| No se pudo eliminar darner.exe: {0}
1. Custom Runner 1 ||| 1. Runner personalizado 1
2. Custom Runner 2 ||| 2. Runner personalizado 2
3. Custom Runner 3 ||| 3. Runner personalizado 3
1. Get FoxHound ||| 1. Obtener FoxHound
1080p to 1440p ||| 1080p a 1440p
1113x626 (Balanced) ||| 1113x626 (Equilibrado)
1280x720 (Quality) ||| 1280x720 (Calidad)
2. Game Settings ||| 2. Ajustes del juego
3. Settings ||| 3. Ajustes
30 (the game) ||| 30 (el juego)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra rendimiento, el más rápido)
6x (most) ||| 6x (máximo)
960x540 (Performance) ||| 960x540 (Rendimiento)
Auto ||| Automático
Auto (by mode) ||| Automático (según el modo)
Balanced ||| Equilibrado
DARK AREAS (number, e.g. 0.8) ||| ZONAS OSCURAS (número, p. ej. 0.8)
DISPLAY ||| PANTALLA
DLAA (native) ||| DLAA (nativo)
Default ||| Predeterminado
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Descarga foxhound-windows-x64.zip de la última versión y lo descomprime.
FRAME RATE ||| TASA DE FOTOGRAMAS
FSR 3 (older cards) ||| FSR 3 (tarjetas antiguas)
Full (default) ||| Completa (predeterminada)
GAME EXE (game_scarlett_master.exe) ||| EJECUTABLE DEL JUEGO (game_scarlett_master.exe)
Half ||| Mitad
High ||| Alta
Install ||| Instalar
LOG (e.g. warn) ||| REGISTRO (p. ej. warn)
Launch Game ||| Iniciar juego
Low ||| Baja
Medium ||| Media
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Requiere reiniciar. Las pantallas de carga y el arte de los menús siguen a resolución completa con cualquier ajuste.
None ||| Ninguno
Off ||| Desactivado
Open FoxHound ||| Abrir FoxHound
PROCESS PRIORITY ||| PRIORIDAD DEL PROCESO
PROFILE ||| PERFIL
Quality ||| Calidad
RESOLUTION ||| RESOLUCIÓN
Releases page ||| Página de versiones
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Funciona por sí solo. Instalar descarga el zip de FoxHound y lo descomprime; Abrir FoxHound inicia Foxhound.exe, que tiene su propia ventana de ajustes (pulsa F1 en el juego para sus ajustes).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| CARPETA DE STREAMLINE (para DLSS; bin\x64 del SDK Streamline de NVIDIA)
Series S (faster) ||| Series S (más rápido)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Inicia Foxhound.exe. Sus ajustes (resolución, DLSS, carpetas...) están en su propia ventana.
TEXTURE LOADING ||| CARGA DE TEXTURAS
TEXTURE QUALITY (lower uses less video memory) ||| CALIDAD DE TEXTURAS (las más bajas usan menos memoria de vídeo)
Ultra Performance ||| Ultra rendimiento
VRAM LIMIT (GB, or auto) ||| LÍMITE DE VRAM (GB, o automático)
WATER (value from launcher.ini) ||| AGUA (valor de launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Se escribe tal cual. Usa el valor que ya tiene tu launcher.ini.
Americas Launcher crashed ||| Americas Launcher se ha cerrado inesperadamente
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Activa "Ratón y teclado" y guarda. En el juego, pulsa F1 > Controles (ratón y teclado) para cambiar las teclas.
Could not save: ||| No se pudo guardar:
Downloading FoxHound... ||| Descargando FoxHound...
Game exe (game_scarlett_master.exe) ||| Ejecutable del juego (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Ejecuta Foxhound.exe una vez primero: entonces se crea el archivo de ajustes.
Saved. FoxHound uses them the next time it starts. ||| Guardado. FoxHound los usará la próxima vez que se inicie.
Streamline folder (bin\x64) ||| Carpeta de Streamline (bin\x64)
Unpacking... ||| Descomprimiendo...
The mods folder could not be created: ||| No se pudo crear la carpeta de mods:
Could not check: ||| No se pudo comprobar:
Custom Runner ||| Runner personalizado
Auto Update failed: ||| La actualización automática falló:
Could not check for updates: ||| No se pudo buscar actualizaciones:
Failed to load: ||| No se pudo cargar:
Install failed: ||| La instalación falló:
Loaded from ||| Cargado desde
Update failed: ||| La actualización falló:
Custom Runner 1 ||| Runner personalizado 1
Custom Runner 2 ||| Runner personalizado 2
Custom Runner 3 ||| Runner personalizado 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Archivo ya compilado: «Instalar la última» o «Instalar una antigua» descarga leila.exe. No se compila nada.
Could not load the FoxHound releases: {0} ||| No se pudieron cargar las versiones de FoxHound: {0}
(experimental) ||| (experimental)
(installed) ||| (instalada)
No releases with a foxhound zip were found. ||| No se encontró ninguna versión con el zip de foxhound.
Choose a FoxHound release to download: ||| Elige una versión de FoxHound para descargar:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «Instalar la última» descarga la FoxHound estable más reciente. «Instalar una antigua» te deja elegir cualquier versión, incluidas las experimentales.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Descarga el foxhound-windows-x64.zip estable más reciente. No se usan las versiones experimentales.
Pick any FoxHound release, including experimental ones. ||| Elige cualquier versión de FoxHound, incluidas las experimentales.
Darner Save ||| Partidas de Darner
VIctory Based Runners Save ||| Partidas de runners basados en VIctory
Darner Mods ||| Mods de Darner
VIctory Based Runners Mods ||| Mods de runners basados en VIctory
Works with the Victory based runners. ||| Funciona con los runners basados en Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Aún no hay carpeta de partidas. Ejecuta un runner basado en Victory una vez; la carpeta se crea automáticamente.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Se encuentra automáticamente: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. El title ID es distinto en cada ordenador, así que el launcher lo busca por ti. La carpeta no se puede cambiar aquí.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. El launcher la crea si falta. La carpeta no se puede cambiar aquí.
Recommended Runners for now ||| Runners recomendados por ahora
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Auto Mod Installer ||| Instalador automático de mods
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Check for updates ||| Buscar actualizaciones
Delete ||| Borrar
Clear all mods ||| Borrar todos los mods
Darner Mods Folder ||| Carpeta de mods de Darner
VIctory Based Runners Mods Folder ||| Carpeta de mods de los runners basados en VIctory
Not installed for any runner. ||| No está instalado para ningún runner.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Advertencia: los mods de esta lista son responsabilidad de sus autores. Revisa tú mismo la página de GitHub y asegúrate de confiar en un mod antes de instalarlo o actualizarlo. Este launcher no comprueba su seguridad.
Working... ||| Trabajando...
Check manually added exe ||| Comprobar el exe añadido manualmente
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Elige un darner.exe que hayas colocado tú mismo. Se considera descargado; su versión se muestra como desconocida.
Delete everything about darner ||| Borrar todo lo relacionado con Darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| Elimina darner.exe y la carpeta darner en %LOCALAPPDATA% (ajustes, caché, archivos de NVIDIA, partidas guardadas).
Stop the game before deleting darner. ||| Cierra el juego antes de borrar darner.
There is nothing to delete yet. Install the runner first. ||| Todavía no hay nada que borrar. Instala primero el runner.
Wait until darner has finished. ||| Espera a que darner termine.
Choose the darner.exe you added yourself ||| Elige el darner.exe que añadiste tú
The file must be darner.exe. ||| El archivo debe ser darner.exe.
Checking darner.exe against all releases... ||| Comprobando darner.exe con todas las versiones...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe está configurado. Nota: no se encontró game_scarlett_master.exe en esa carpeta; darner debe estar en la carpeta del juego.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| Activado
On + Boost ||| Activado + Boost
UPSCALE ||| ESCALADO
SERIES X INPUT (sets the DLSS mode) ||| ENTRADA SERIES X (define el modo DLSS)
SERIES S INPUT (sets the DLSS mode) ||| ENTRADA SERIES S (define el modo DLSS)
SERIES X OUTPUT ||| SALIDA SERIES X
SERIES S OUTPUT ||| SALIDA SERIES S
Off (no DLSS) ||| Desactivado (sin DLSS)
Off (no DLSS): 1280x720 ||| Desactivado (sin DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (no compatible con Series S)
Quality: 1280x720 ||| Calidad: 1280x720
Balanced: 1113x626 ||| Equilibrado: 1113x626
Performance: 960x540 ||| Rendimiento: 960x540
Ultra Performance: 640x360 ||| Rendimiento ultra: 640x360
1920x1080 (the game's) ||| 1920x1080 (la del juego)
2560x1440 (experimental) ||| 2560x1440 (experimental)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (experimental, las tarjetas de 8 GB pueden quedarse sin memoria)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Requiere DLSS activado o FSR 4 como tipo de generación de fotogramas.
Get NVIDIA DLSS files ||| Obtener archivos NVIDIA DLSS
Get AMD FSR files ||| Obtener archivos AMD FSR
Open darner-settings.txt ||| Abrir darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| Precarga los shaders una vez, solo para este inicio, y luego abre el juego.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| Descargas: cada botón abre una ventana que ejecuta el comando de Darner (darner get-dlss o darner get-fsr) y permanece abierta hasta que la cierres.
Pipeline / shared cache for Darner ||| Caché de pipeline / compartida para Darner
Storage & Cache ||| Almacenamiento y caché
Auto Save ||| Guardado automático
Re-Save ||| Volver a guardar
Darner Save folder ||| Carpeta de guardado de Darner
VIctory Based Runners Save folder ||| Carpeta de guardado de los runners basados en VIctory
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| Partidas guardadas de la carpeta saves del repositorio de GitHub. Instalar coloca la partida elegida en Darner, en los runners basados en VIctory o en ambos.
Controls and display ||| Controles y pantalla
Performance (advanced) ||| Rendimiento (avanzado)
FPS and stats position ||| Posición de FPS y estadísticas
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| En qué esquina se muestran la línea de FPS y el panel de estadísticas. Elige una que no tape los indicadores del juego, como la salud (arriba a la izquierda) o el dinero y la munición (arriba a la derecha).
Top left ||| Arriba a la izquierda
Top right ||| Arriba a la derecha
Bottom left ||| Abajo a la izquierda
Bottom right ||| Abajo a la derecha
Stats panel transparency ||| Transparencia del panel de estadísticas
How see-through the stats panel is. ||| Cuán transparente es el panel de estadísticas.
HDR (turn on Windows HDR first) ||| HDR (activa primero el HDR de Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Activado: el juego renderiza HDR según el brillo de tu pantalla. Desactivado: SDR, como antes.
Map key speed ||| Velocidad de teclas en el mapa
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Cuánto empujan las teclas el stick en el mapa y los menús, así WASD mueve la selección más despacio. 1 es la velocidad completa del juego. Las teclas al caminar no cambian.
0.5 (default) ||| 0.5 (predeterminado)
1 (full) ||| 1 (completa)
Skip intro videos ||| Omitir vídeos de introducción
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Activado: omite los logotipos y vídeos de introducción al inicio. Los vídeos durante la partida siguen reproduciéndose.
Sharpen amount ||| Cantidad de nitidez
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Afila la imagen que genera DLSS antes de dibujar la interfaz. Más alto es más nítido. Solo con DLSS activado.
Sharpener ||| Sharpener
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS sigue los bordes. CAS también afila las texturas finas. CAS solo funciona con imagen de color de 8 bits; si no, NIS.
Texture LOD bias ||| Sesgo de LOD de texturas
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Un sesgo de nivel de detalle de textura que se suma a los muestreadores del juego. OFF es el valor original del juego.
AUTO (DLSS) ||| AUTO (DLSS)
AUTO SOFT ||| AUTO SUAVE
Card reads game memory ||| La tarjeta lee la memoria del juego
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Activado: la tarjeta lee partes de la memoria del juego donde están, sin copiarlas. Usa menos memoria del PC. Puede ser más lento o no funcionar con todas las tarjetas. Desactivado: copias, como antes.
Off (copies) ||| Desactivado (copias)
Part ||| Parcial
Part and buffers ||| Parcial y búferes
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| Instalar worldsmith.dll en:
Choose at least one runner. ||| Elige al menos un runner.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| ADVERTENCIA: Esta advertencia se aplica a TODOS los mods de esta lista. Los mods son responsabilidad de sus autores. Revisa tú mismo la página de GitHub de cada mod y asegúrate de confiar en él antes de instalarlo.
1. Get ReVIctory ||| 1. Obtener ReVIctory
Launch ReVIctory ||| Iniciar ReVIctory
Running... ||| Ejecutándose...
Choose a ReVIctory release to download: ||| Elige una versión de ReVIctory para descargar:
Install downloads victory.exe into your Game Folder (set in Settings). Launch ReVIctory starts it; Stop ends it. ||| Install descarga victory.exe en tu Carpeta del juego (en Ajustes). Launch ReVIctory lo inicia; Stop lo detiene.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Primero configura la Carpeta del juego en Ajustes. victory.exe se descarga ahí.
Delete victory.exe in folder ||| Borrar victory.exe de la carpeta
Delete everything about ReVIctory ||| Borrar todo sobre ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| RELACIÓN DE ASPECTO (imagen 1440p de Series X)
""";
}
