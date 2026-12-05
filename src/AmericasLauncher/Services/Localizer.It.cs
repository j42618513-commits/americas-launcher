// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

// English text ||| Italian text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string ItData = """
# ---- sidebar and window
- New Update available ||| - Nuovo aggiornamento disponibile
Minimize ||| Riduci a icona
Maximize / Restore ||| Ingrandisci / Ripristina
Close ||| Chiudi
Github Page ||| Pagina GitHub
Home ||| Home
Launch ||| Avvio
Save ||| Salvataggi
Mods ||| Mod
Port Status ||| Stato del porting
Runners ||| Runner
Settings ||| Impostazioni
Language ||| Lingua
A new launcher update is available ||| È disponibile un aggiornamento del launcher
Questions & Requests? ||| Domande e richieste?
Click here ||| Fai clic qui
# ---- launch page
Rename this runner ||| Rinomina questo runner
Launch options for this runner ||| Opzioni di avvio di questo runner
Runner Status ||| Stato del runner
Please select a runner ||| Seleziona un runner
Runner Settings ||| Impostazioni del runner
GPU: Off ||| GPU: disattivata
Console: OFF ||| Console: OFF
Console: N/A ||| Console: N/D
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Scegli la scheda grafica (AMD, Nvidia o disattivata). Se disattivata, le impostazioni consigliate non vengono applicate.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Fai clic per alternare Xbox Series X, Xbox Series S e OFF per questo runner.
↻  Update Source ||| ↻  Aggiorna sorgenti
Download or update the runner's source with git. Nothing is built or run. ||| Scarica o aggiorna il codice sorgente del runner con git. Non viene compilato né eseguito nulla.
Install / Update ||| Installa / Aggiorna
⚙  Build ||| ⚙  Compila
Build the source that is already downloaded. The source is not updated. ||| Compila il codice sorgente già scaricato, senza aggiornarlo.
▶  Launch Game ||| ▶  Avvia gioco
Emulator version: - ||| Versione emulatore: -
Emulator version: not installed ||| Versione emulatore: non installato
Emulator version: unknown ||| Versione emulatore: sconosciuta
Emulator version: {0} ||| Versione emulatore: {0}
Source: {0} · not built yet ||| Sorgenti: {0} · non ancora compilati
Source: {0} · built: {1} ||| Sorgenti: {0} · compilati: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| La cartella e l'eseguibile del gioco non sono selezionati. Selezionali nelle Impostazioni.
Send ||| Invia
Git is unavailable ||| Git non è disponibile
Downloaded, not built ||| Scaricato, non compilato
Not installed ||| Non installato
Checking for updates... ||| Ricerca aggiornamenti...
Source newer than build ||| Sorgenti più recenti della compilazione
Up to date ||| Aggiornato
New update available ||| Nuovo aggiornamento disponibile
Could not check for updates ||| Impossibile verificare gli aggiornamenti
Best with Both ||| Ottimale con entrambe
Best with AMD ||| Ottimale con AMD
Best with Nvidia ||| Ottimale con Nvidia
Best with Unknown ||| GPU ottimale sconosciuta
Custom GitHub Repository ||| Repository GitHub personalizzato
Green: Runner is installed and up to date. ||| Verde: il runner è installato e aggiornato.
Red: Runner repository was deleted or is no longer working. ||| Rosso: il repository del runner è stato eliminato o non funziona più.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Giallo: nuovi sorgenti nel repository (Aggiorna sorgenti) oppure scaricati ma non ancora compilati (Compila).
Yellow: Runner is installed, but an update is available. ||| Giallo: il runner è installato, ma è disponibile un aggiornamento.
Black: Runner is not built yet. ||| Nero: il runner non è ancora compilato.
Black: Runner is not installed yet. ||| Nero: il runner non è ancora installato.
# ---- home
Welcome to Americas Launcher ||| Benvenuto in Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Installa un runner, scegli le impostazioni e avvia la tua copia del gioco. Il launcher è gratuito e lo sarà sempre.
Quick Play ||| Avvio rapido
Start setup ||| Avvia configurazione
Check Update ||| Verifica aggiornamenti
Build ||| Compila
Play ||| Gioca
Update ||| Aggiorna
Quick Play settings ||| Impostazioni di avvio rapido
Change Settings ||| Modifica impostazioni
New Setup ||| Nuova configurazione
Delete Setup ||| Elimina configurazione
Planned / Future Updates ||| Aggiornamenti previsti / futuri
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Nel tempo verranno aggiunte altre lingue al launcher (sono già disponibili inglese, russo, spagnolo, francese, turco, polacco, portoghese e cinese semplificato).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Verrà aggiunto il runner Kelvaroq. È ancora in fase di sviluppo e sarà aggiunto non appena verrà pubblicato.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Gli aggiornamenti dei runner saranno supportati e il launcher sarà mantenuto aggiornato di conseguenza.
Release Notes ||| Note di rilascio
Buy me a coffee ||| Offrimi un caffè
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Verifica aggiornamenti, Compila, poi Gioca.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Configura una sola volta: scegli un runner e le relative impostazioni. Poi basta verificare gli aggiornamenti, compilare e giocare.
Darner has nothing to build: Update downloads darner.exe. ||| Darner non richiede compilazione: Aggiorna scarica darner.exe.
Setup saved. Press Check Update. ||| Configurazione salvata. Premi Verifica aggiornamenti.
Checking... ||| Verifica in corso...
darner.exe is not downloaded yet. Press Update. ||| darner.exe non è ancora stato scaricato. Premi Aggiorna.
A new release is available ({0}). Press Update. ||| È disponibile una nuova versione ({0}). Premi Aggiorna.
A new release is available. Press Update. ||| È disponibile una nuova versione. Premi Aggiorna.
Up to date. ||| Aggiornato.
Not installed yet. Press Update to download it, then Build. ||| Non ancora installato. Premi Aggiorna per scaricarlo, poi Compila.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Questo runner personalizzato non ha ancora un URL GitHub. Usa l'ingranaggio > Modifica impostazioni.
Could not read the latest release. ||| Impossibile leggere l'ultima versione.
Could not check (offline or git missing). ||| Verifica non riuscita (offline o git mancante).
Could not check: {0} ||| Verifica non riuscita: {0}
Rename runner ||| Rinomina runner
Name for this Custom Runner: ||| Nome di questo runner personalizzato:
OK ||| OK
Cancel ||| Annulla
Next ||| Avanti
1. Choose the runner for Quick Play: ||| 1. Scegli il runner per l'avvio rapido:
Darner: DLSS settings ||| Darner: impostazioni DLSS
{0}: Custom Runner settings ||| {0}: impostazioni del runner personalizzato
{0}: Recommended settings & Launch options ||| {0}: impostazioni consigliate e opzioni di avvio
Save and finish setup ||| Salva e termina configurazione
Save and close ||| Salva e chiudi
Enter the GitHub URL of this Custom Runner first. ||| Inserisci prima l'URL GitHub di questo runner personalizzato.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Eliminare la configurazione di avvio rapido? I runner installati e le relative impostazioni saranno conservati.
Start a new setup? It replaces the current one. ||| Avviare una nuova configurazione? Sostituirà quella attuale.
# ---- nvidia page
  by TrustNo1-Coder |||   di TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Precedentemente Nvidia - VIctory: ora si chiama Darner, ma funziona allo stesso modo. Ottimale con Nvidia. Installa scarica l'ultimo darner.exe dalle versioni di Darner su git.gtahub.st; Gioca con Framegen lo avvia e mostra il registro qui sotto.
1. Get the runner ||| 1. Scarica il runner
Install ▾ ||| Installa ▾
Install last ||| Installa ultima versione
Install old ||| Installa versione precedente
Downloads the newest darner.exe. ||| Scarica l'ultimo darner.exe.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| Installa ultima versione scarica l'ultimo darner.exe. Installa versione precedente consente di scegliere una versione meno recente. Entrambe chiedono dove salvarlo.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Scegli una versione precedente di darner.exe se quella più recente non funziona.
Install an older version ||| Installa una versione precedente
Choose a release of darner.exe to download: ||| Scegli una versione di darner.exe da scaricare:
Loading releases... ||| Caricamento versioni...
Could not load the releases: {0} ||| Impossibile caricare le versioni: {0}
No releases with a darner.exe were found. ||| Nessuna versione contenente darner.exe trovata.
{0}  (installed) ||| {0}  (installata)
Install old ||| Installa versione precedente
Check for updates ||| Verifica aggiornamenti
Checks whether the runner has a newer release. ||| Verifica se è disponibile una versione più recente del runner.
2. Play ||| 2. Gioca
Play with Framegen ||| Gioca con Framegen
Starts the downloaded darner.exe. ||| Avvia il darner.exe scaricato.
Stop ||| Arresta
3. DLSS settings ||| 3. Impostazioni DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Le stesse impostazioni del menu F1 del gioco, salvate in darner-settings.txt (vengono modificate solo queste; il resto del file rimane invariato). Si applicano al prossimo avvio.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Per modificare queste impostazioni, installa il runner Darner e avvia il gioco una volta. Il file delle impostazioni viene creato automaticamente all'avvio.
FRAME GENERATION ||| GENERAZIONE FOTOGRAMMI
FRAME GEN TYPE ||| TIPO DI GENERAZIONE FOTOGRAMMI
FRAME RATE CAP ||| LIMITE FPS
CONSOLE ||| CONSOLE
SERIES X PICTURE ||| IMMAGINE SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| IMMAGINE SERIES S (imposta la modalità DLSS)
DLSS MODEL ||| MODELLO DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Una mod esterna a questo progetto: generazione fotogrammi DLSS su schede RTX 20 e 30.
FPS at the top ||| FPS in alto
Shows the frame rate at the top of the picture. ||| Mostra gli FPS nella parte superiore dell'immagine.
Stats panel (F3) ||| Pannello statistiche (F3)
The stats panel in the game. ||| Il pannello delle statistiche nel gioco.
Fullscreen (no border) ||| Schermo intero (senza bordi)
Mouse capture ||| Cattura del mouse
Mouse and keyboard ||| Mouse e tastiera
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Consente di giocare con mouse e tastiera (F1 > KEY BINDINGS nel gioco per modificare i tasti).
Keybinds ||| Assegnazione tasti
Preload shaders (next start only) ||| Precarica shader (solo al prossimo avvio)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Compila tutti gli shader prima dell'avvio del gioco: può richiedere molto tempo. Viene eseguito una sola volta, al prossimo avvio con Framegen.
Other settings ||| Altre impostazioni
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| Le altre opzioni del menu F1 del gioco: regolazioni grafiche, comandi e opzioni prestazionali. Si salvano con lo stesso pulsante Salva.
Save settings ||| Salva impostazioni
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Suggerimento: una volta nel gioco, premi F1 per aprire il menu delle impostazioni del gioco (DLSS, generazione fotogrammi, limite FPS e altro).
Log ||| Registro
Installed: {0} (release {1}) ||| Installato: {0} (versione {1})
Installed: {0} ||| Installato: {0}
Not installed yet. Click Install. ||| Non ancora installato. Fai clic su Installa.
Downloading darner.exe... ||| Download di darner.exe...
Downloading darner.exe... {n0}% ||| Download di darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Download di darner.exe... {n0} MB
Install failed: {0} ||| Installazione non riuscita: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Ultima versione: {0}. La versione installata è sconosciuta: fai clic su Installa per aggiornare.
Up to date (release {0}). ||| Aggiornato (versione {0}).
An update is available ({0} -> {1}). Click Install to update. ||| È disponibile un aggiornamento ({0} -> {1}). Fai clic su Installa per aggiornare.
Could not check (offline?). ||| Verifica non riuscita (offline?).
Loaded from {0} ||| Caricato da {0}
Saved. Applies at the next start of darner.exe. ||| Salvato. Si applica al prossimo avvio di darner.exe.
Could not save: {0} ||| Impossibile salvare: {0}
Choose the folder with your game files and exe ||| Scegli la cartella contenente i file e l'eseguibile del gioco
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe deve essere scaricato nella cartella contenente i file e l'eseguibile del gioco (la cartella che contiene game_scarlett_master.exe).
Next, choose that folder. ||| Ora seleziona quella cartella.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Comandi predefiniti di mouse e tastiera (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Attiva "Mouse e tastiera" e salva. Nel gioco, premi F1 > Key bindings (mouse and keyboard) per modificare i tasti. Vengono salvati in bindings.ini in {0}.
Sensitivity ||| Sensibilità
Move up ||| Avanti
Move down ||| Indietro
Move left ||| Sposta a sinistra
Move right ||| Sposta a destra
Right trigger (RT) ||| Grilletto destro (RT)
Left trigger (LT) ||| Grilletto sinistro (LT)
Left bumper (LB) ||| Dorsale sinistro (LB)
Right bumper (RB) ||| Dorsale destro (RB)
Left stick click (LS) ||| Pressione stick sinistro (LS)
Right stick click (RS) ||| Pressione stick destro (RS)
Menu ||| Menu
View ||| Visualizza
D-pad up ||| Croce direzionale su
D-pad down ||| Croce direzionale giù
D-pad left ||| Croce direzionale sinistra
D-pad right ||| Croce direzionale destra
# ---- port status
Data is fetched live from  ||| I dati vengono recuperati in tempo reale da 
Loading... ||| Caricamento...
Refresh ||| Aggiorna
Overall progress · closest effort to playable ||| Avanzamento complessivo · progetto più vicino alla giocabilità
Top 3 avg: --% ||| Media primi 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Media primi 3: {0}% · Raggiunto: {1}
Story progress ||| Avanzamento storia
Rendering ||| Rendering
Performance ||| Prestazioni
Stability ||| Stabilità
What changed ||| Novità
Click any runner to open its GitHub repository in your browser. ||| Fai clic su un runner per aprire il relativo repository GitHub nel browser.
Open GitHub ↗ ||| Apri GitHub ↗
Standalone program. Opens its GitHub repository. ||| Programma autonomo. Apre il relativo repository GitHub.
Report a test ||| Segnala un test
Failed to load: {0} ||| Caricamento non riuscito: {0}
# ---- save and mods
All Victory-based runners support this page. ||| Tutti i runner basati su Victory supportano questa pagina.
Save folder ||| Cartella salvataggi
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Individuata automaticamente: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. L'ID del titolo varia da computer a computer, quindi il launcher lo individua automaticamente. La cartella non può essere modificata qui.
Open save folder ||| Apri cartella salvataggi
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Nessuna cartella salvataggi. Installa il runner Darner e avvia il gioco una volta; la cartella viene creata automaticamente.
Only works with the Darner based runner. ||| Funziona solo con il runner basato su Darner.
Mods folder ||| Cartella mod
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. Il launcher la crea se non esiste. Il runner carica tutti i file .dll presenti al prossimo avvio. La cartella non può essere modificata qui.
Open mods folder ||| Apri cartella mod
No mods are installed. ||| Nessuna mod installata.
Installed in the mods folder: {0} ||| Installati nella cartella mod: {0}
The mods folder could not be created: {0} ||| Impossibile creare la cartella mod: {0}
Open folder ||| Apri cartella
Could not open the folder: {0} ||| Impossibile aprire la cartella: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configura la cartella del gioco, il percorso dell'eseguibile, l'archiviazione e gli aggiornamenti del launcher.
Check for Updates ||| Verifica aggiornamenti
Auto Update: OFF ||| Aggiornamento automatico: OFF
Auto Update: ON ||| Aggiornamento automatico: ON
Current version ||| Versione attuale
Current version: v{0} ||| Versione attuale: v{0}
Update Now ||| Aggiorna ora
Game Folder ||| Cartella del gioco
Select Game Folder ||| Seleziona cartella del gioco
Game Executable ||| Eseguibile del gioco
Select Game Exe ||| Seleziona eseguibile del gioco
Custom Runners ||| Runner personalizzati
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Tre slot per i tuoi runner. Inserisci l'URL del repository GitHub senza .git alla fine. Esempio: https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Impostazioni consigliate e opzioni di avvio
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Le impostazioni consigliate dal progetto di ciascun runner (scegli la GPU nella schermata Avvio) e i tuoi argomenti e variabili aggiuntivi. I tuoi hanno la precedenza.
Recommended settings ||| Impostazioni consigliate
Recommended settings: ON ||| Impostazioni consigliate: ON
Recommended settings: OFF ||| Impostazioni consigliate: OFF
Launch options ||| Opzioni di avvio
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGOMENTI AGGIUNTIVI
Added after the runner's own arguments, e.g. --console series-s ||| Aggiunti dopo gli argomenti del runner, ad es. --console series-s
ENVIRONMENT VARIABLES ||| VARIABILI D'AMBIENTE
Name ||| Nome
Value ||| Valore
Remove ||| Rimuovi
None yet. Add one, or paste a list of NAME=value lines. ||| Nessuna variabile. Aggiungine una o incolla un elenco di righe NAME=value.
+ Add ||| + Aggiungi
Add a variable ||| Aggiungi una variabile
Paste list ||| Incolla elenco
Add NAME=value lines from the clipboard ||| Aggiungi righe NAME=value dagli appunti
Copy list ||| Copia elenco
Copy these variables as NAME=value lines ||| Copia queste variabili come righe NAME=value
Remove all ||| Rimuovi tutte
Remove every variable for this runner ||| Rimuovi tutte le variabili di questo runner
Storage & Cache ||| Archiviazione e cache
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Runner installati, cache di pipeline e shader e cartelle personalizzate. Cool Start ripristina tutto.
Cool Start (Reset) ||| Cool Start (Ripristino)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Elimina tutti i runner, la cache e i file locali di Americas Launcher per ricominciare da zero
Refresh Sizes ||| Aggiorna dimensioni
Custom Directories ||| Cartelle personalizzate
Runners Folder ||| Cartella runner
Browse... ||| Sfoglia...
Reset ||| Ripristina
Pipeline Cache ||| Cache pipeline
Pipeline / Shader Cache ||| Cache pipeline / shader
Delete Cache ||| Elimina cache
Installed Runners ||| Runner installati
Delete ||| Elimina
Review Before Build: OFF ||| Revisione prima della compilazione: OFF
Review Before Build: ON ||| Revisione prima della compilazione: ON
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Divide Installa / Aggiorna in Aggiorna sorgenti (scarica il runner con git, senza compilare o eseguire nulla) e Compila (compila i sorgenti scaricati senza aggiornarli), per consentire la revisione del nuovo codice prima della compilazione.
Select Custom Runners Directory ||| Seleziona cartella dei runner personalizzati
Select Custom Pipeline / Shader Cache Directory ||| Seleziona cartella personalizzata della cache pipeline / shader
Select the game folder ||| Seleziona la cartella del gioco
Select the game exe (Game.exe) ||| Seleziona l'eseguibile del gioco (Game.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Le impostazioni consigliate sono disattivate per Darner (il runner gestisce le proprie impostazioni).
GPU is set to Off — recommended settings are disabled. ||| GPU impostata su Off — impostazioni consigliate disattivate.
This runner has no recommended settings. ||| Questo runner non ha impostazioni consigliate.
Arguments: {0} ||| Argomenti: {0}
Environment variables: none. ||| Variabili d'ambiente: nessuna.
Environment variables: ||| Variabili d'ambiente:
No runners are installed yet. Install one on the Launch page first. ||| Nessun runner installato. Installane uno dalla pagina Avvio.
Nothing to paste: copy lines like NAME=value first. ||| Nulla da incollare: copia prima righe come NAME=value.
Nothing to copy yet. ||| Nulla da copiare.
Copied {n0} variable(s) to the clipboard. ||| Copiate {n0} variabili negli appunti.
Could not copy: {0} ||| Impossibile copiare: {0}
Not saved: {0} ||| Non salvato: {0}
Saved. No launch options. It starts normally. ||| Salvato. Nessuna opzione di avvio. Avvio normale.
No launch options. It starts normally. ||| Nessuna opzione di avvio. Avvio normale.
Saved. {n0} variable(s), arguments: {1}. ||| Salvato. {n0} variabili, argomenti: {1}.
Saved. {n0} variable(s). ||| Salvato. {n0} variabili.
{n0} variable(s), arguments: {1}. ||| {n0} variabili, argomenti: {1}.
{n0} variable(s). ||| {n0} variabili.
Add a name. ||| Aggiungi un nome.
A name cannot contain =. ||| Un nome non può contenere =.
This name is already in a row above. ||| Questo nome è già presente in una riga precedente.
# ---- launcher update
Checking for updates... ||| Ricerca aggiornamenti...
No releases published yet (current: v{0}). ||| Nessuna versione ancora pubblicata (attuale: v{0}).
Update available: {0} (current: v{1}). ||| Aggiornamento disponibile: {0} (attuale: v{1}).
You are up to date (v{0}). ||| Il launcher è aggiornato (v{0}).
Latest release: {0} (current: v{1}). ||| Ultima versione: {0} (attuale: v{1}).
Could not check for updates: {0} ||| Impossibile verificare gli aggiornamenti: {0}
Update failed: {0} ||| Aggiornamento non riuscito: {0}
Update {0} found, but its download is not ready yet. ||| Aggiornamento {0} trovato, ma il download non è ancora disponibile.
Updating to {0}... the launcher restarts by itself. ||| Aggiornamento a {0}... il launcher si riavvia automaticamente.
Updating to {0}: {1} ||| Aggiornamento a {0}: {1}
Auto Update failed: {0} ||| Aggiornamento automatico non riuscito: {0}
Downloading update... ||| Download aggiornamento...
Extracting update... ||| Estrazione aggiornamento...
Restarting launcher... ||| Riavvio del launcher...
Downloading update... {0}% ||| Download aggiornamento... {0}%
Checking the download... ||| Verifica del download...
Installing update... ||| Installazione aggiornamento...
# ---- dialogs
Error ||| Errore
Cool Start (Clean Reset) ||| Cool Start (Ripristino completo)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start eliminerà tutti i runner installati (Victory / XCL), la cache pipeline/shader e ripristinerà i file locali di Americas Launcher.
Are you sure you want to start fresh? ||| Vuoi davvero ricominciare da zero?
Cool Start complete. All runners and local files have been reset. ||| Cool Start completato. Tutti i runner e i file locali sono stati ripristinati.
Cool Start failed: {0} ||| Cool Start non riuscito: {0}
Remove all {n0} environment variable(s) for {1}? ||| Rimuovere tutte le {n0} variabili d'ambiente di {1}?
Remove all variables ||| Rimuovi tutte le variabili
Failed to delete pipeline cache: {0} ||| Impossibile eliminare la cache pipeline: {0}
Failed to delete {0}: {1} ||| Impossibile eliminare {0}: {1}
No GitHub URL is set for this runner yet. ||| Nessun URL GitHub impostato per questo runner.
Could not open browser: {0} ||| Impossibile aprire il browser: {0}
Before you launch ||| Prima di avviare
Before the game starts: ||| Prima dell'avvio del gioco:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • L'opzione Pipeline non esiste più. Il gioco popola la cache mentre giochi. Al secondo o terzo avvio le pipeline saranno compilate.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • L'opzione Xbox Series S / X non funziona con alcuni runner. In caso di schermata nera o arresto anomalo, prova l'altra versione di Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Si consiglia di utilizzare le impostazioni consigliate di ciascun runner. Puoi consultarle e scoprirne la funzione nelle Impostazioni.
What limits FPS (F2) ||| Cosa limita gli FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Una riga in alto indica cosa limita gli FPS (scheda grafica, CPU, shader ancora in compilazione) e cosa può aiutare. F2 la attiva o disattiva durante il gioco.
Controls ||| Comandi
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: indicazioni del controller, o della tastiera quando mouse e tastiera sono attivi. Gamepad, DualSense: solo controller. Keyboard: il gioco rileva sempre tastiera e mouse.
Vehicle auto-center ||| Ricentraggio automatico nei veicoli
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| On: il gioco riporta la telecamera dietro il veicolo che guidi. Off: la telecamera rimane nella posizione scelta.
English keyboard ||| Tastiera inglese
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| On: nella finestra del gioco viene utilizzato il layout di tastiera inglese, per evitare che un altro metodo di input intercetti i tasti.
GPU (part of its name) ||| GPU (parte del nome)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Scheda grafica utilizzata dal gioco su un PC con più GPU. Auto lascia scegliere Windows e il gioco.
Frame gen paused in movies ||| Generazione fotogrammi in pausa nei filmati
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| On: la generazione fotogrammi viene sospesa durante i filmati. Nel mondo di gioco viene elaborato un filmato quasi a ogni fotogramma, quindi On potrebbe lasciare la generazione sempre disattivata.
Force 3x on RTX 40 (mod) ||| Forza 3x su RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: generazione fotogrammi DLSS 3x tramite MFG Unlocker (una mod). Le RTX 40 non hanno flip metering: la cadenza è meno uniforme rispetto a 2x. Se la scheda ne produce meno, rimane 2x. Si applica al prossimo avvio.
Light estimate ||| Stima illuminazione
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Illuminazione approssimata delle zone normalmente illuminate dal ray tracing del gioco, senza utilizzarlo. Valori più alti schiariscono le ombre. Off: nessuna stima, quindi stanze e ombre più scure.
Gray shadow lift ||| Schiarimento grigio delle ombre
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Schiarisce i pixel scuri della scena prima dell'interfaccia. 0% disattiva, 100% applica lo schiarimento massimo. Si applica in tempo reale e si salva senza riavvio.
Neutral probe light ||| Illuminazione neutra delle sonde
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| On: luce grigia neutra dove manca la stima dell'illuminazione, al posto di una dominante cromatica. Nessun effetto con ray tracing attivo o stima disattivata.
Reflection estimate ||| Stima riflessi
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| On: i riflessi utilizzano un'approssimazione di ciò che dovrebbero mostrare, anziché il cielo. Può produrre colori insoliti: disattiva se i riflessi non sono corretti.
Fog cap ||| Limite luminosità nebbia
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| Luminosità massima di nebbia e foschia. Valori inferiori evitano che la nebbia sia troppo luminosa. None: come generata dal gioco.
Ray tracing ||| Ray tracing
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Ray tracing del gioco: illuminazione, ombre e riflessi. Qualità migliore, ma prestazioni inferiori e maggiore uso di memoria video. Off: sostituito dalla stima dell'illuminazione.
Water light ||| Illuminazione acqua
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| On: l'acqua riceve l'illuminazione in base alla propria profondità. Off: acqua più scura e blu, prestazioni leggermente migliori.
Face relocation and heat haze ||| Riposizionamento volti e distorsione termica
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: vengono saltate due fasi del gioco, il riposizionamento dei volti e la distorsione termica. Più veloce; su alcune schede causavano artefatti. Run: il gioco esegue entrambe.
Repainted textures ||| Texture ridisegnate
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Frequenza di controllo delle texture che il gioco ridisegna senza segnalarlo. Controlli più frequenti mostrano prima le modifiche, ma richiedono più tempo. Off: controlli normali.
Early depth test ||| Test di profondità anticipato
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| On: i pixel nascosti dietro altri vengono scartati prima di essere colorati, come su console. Più veloce. Off solo per test.
Skip big copy-backs ||| Salta copie di ritorno di grandi dimensioni
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| On: i dati scritti dagli shader nei buffer di grandi dimensioni restano sulla GPU, senza essere ricopiati sul PC a ogni fotogramma. Più veloce. Off solo per verificare parti mancanti dell'immagine.
Soft views (no cut freezes) ||| Viste software (senza blocchi nei cambi scena)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| On: la memoria mappata due volte dal gioco viene mantenuta come copie, anziché come viste di Windows, che causavano blocchi nei cambi scena.
Texture no wait ||| Texture senza attesa
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| On: una texture ancora in caricamento viene mostrata con i dati disponibili, senza attendere. Meno blocchi, ma texture temporaneamente sfocate.
Relay (speed, triangles) ||| Relay (velocità, triangoli)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Invia il rendering del gioco alla GPU da un thread del runner. Livelli più alti sono più veloci, ma possono mostrare triangoli difettosi su alcuni PC: riduci il livello se accade.
Card steps ||| Operazioni sulla GPU
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Le operazioni che attendevano la GPU sulla CPU vengono eseguite in ordine sulla GPU. Livelli più alti sono più veloci: riducili in caso di artefatti.
Constants after placed copies ||| Costanti dopo copie posizionate
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| On: un riempimento che legge i dati appena scritti da una copia li recupera dalla GPU senza attendere. Più veloce su alcuni PC.
Narrow GPU barriers ||| Barriere GPU mirate
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| On: le attese tra operazioni GPU riguardano solo le risorse utilizzate, non tutte. Può essere più veloce. Sperimentale: disattiva in caso di artefatti.
Indirect batch ||| Batch indiretto
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Le operazioni di disegno calcolate dalla GPU vengono inviate in batch. Livelli più alti raggruppano più operazioni: più veloce. Riduci il livello se scompaiono parti dell'immagine.
Card compares from (KB) ||| Confronti su GPU da (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Dimensione minima del buffer di gioco controllato per modifiche sulla GPU anziché sulla CPU. Con 64 vengono controllati più buffer: meno tempo CPU, più memoria GPU.
Constants heap in place ||| Heap delle costanti in loco
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| On: il piccolo heap grafico del gioco risiede direttamente nella memoria GPU, senza copie. Sperimentale: disattiva in caso di artefatti.
Thin lists ||| Liste leggere
Video memory limit ||| Limite memoria video
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Limita la memoria video utilizzata dal gioco, lasciando spazio ad altri programmi. Valore in MB, minimo 2048. Vuoto: budget di Windows.
Clear shader cache ||| Svuota cache shader
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| On: elimina gli shader tradotti all'avvio, affinché vengano ricompilati. Usa questa opzione se un aggiornamento causa artefatti.
Preload shaders ||| Precarica shader
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| On: compila tutti gli shader prima dell'avvio del gioco. Meno scatti in seguito, ma una lunga attesa iniziale.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| On: le chiamate di disegno del gioco vengono registrate sui thread del runner. Di solito più veloce. La generazione fotogrammi richiede questa opzione o l'invio asincrono.
Join parts ||| Unisci parti
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Numero di parti del lavoro del gioco inviate alla GPU come una sola. Con 8 vengono inviati meno blocchi, più grandi: meno tempo CPU.
Async submit (frame gen without thin) ||| Invio asincrono (generazione fotogrammi senza liste leggere)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| On: il lavoro destinato alla GPU viene inviato in ordine da un thread del runner. Consente la generazione fotogrammi con le liste leggere disattivate.
Controls and display ||| Comandi e schermo
Frame generation ||| Generazione fotogrammi
Performance (advanced) ||| Prestazioni (avanzate)
Picture ||| Immagine
Hardware ray tracing ||| Ray tracing hardware
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| I raggi del gioco vengono elaborati dai core ray tracing della GPU. Sperimentale: sostituisce il ray tracing sopra indicato, non si usa insieme a esso. Gli shader ray tracing vengono tradotti nuovamente.
More options ||| Altre opzioni
Delete darner.exe in folder ||| Elimina darner.exe dalla cartella
Deletes the darner.exe in the folder you chose. ||| Elimina darner.exe dalla cartella selezionata.
Stop the game before deleting darner.exe. ||| Arresta il gioco prima di eliminare darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Nessun darner.exe da eliminare. Installa prima il runner.
Could not delete darner.exe: {0} ||| Impossibile eliminare darner.exe: {0}
1. Custom Runner 1 ||| 1. Runner personalizzato 1
2. Custom Runner 2 ||| 2. Runner personalizzato 2
3. Custom Runner 3 ||| 3. Runner personalizzato 3
1. Get FoxHound ||| 1. Scarica FoxHound
1080p to 1440p ||| Da 1080p a 1440p
1113x626 (Balanced) ||| 1113x626 (Bilanciato)
1280x720 (Quality) ||| 1280x720 (Qualità)
2. Game Settings ||| 2. Impostazioni gioco
3. Settings ||| 3. Impostazioni
30 (the game) ||| 30 (del gioco)
640x360 (Ultra Performance, fastest) ||| 640x360 (Prestazioni ultra, più veloce)
6x (most) ||| 6x (massimo)
960x540 (Performance) ||| 960x540 (Prestazioni)
Auto ||| Automatico
Auto (by mode) ||| Automatico (in base alla modalità)
Balanced ||| Bilanciato
DARK AREAS (number, e.g. 0.8) ||| ZONE SCURE (numero, ad es. 0.8)
DISPLAY ||| SCHERMO
DLAA (native) ||| DLAA (nativo)
Default ||| Predefinito
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Scarica foxhound-windows-x64.zip dall'ultima versione e lo estrae.
FRAME RATE ||| FREQUENZA FOTOGRAMMI
FSR 3 (older cards) ||| FSR 3 (schede meno recenti)
Full (default) ||| Completa (predefinita)
GAME EXE (game_scarlett_master.exe) ||| ESEGUIBILE GIOCO (game_scarlett_master.exe)
Half ||| Metà
High ||| Alta
Install ||| Installa
LOG (e.g. warn) ||| REGISTRO (ad es. warn)
Launch Game ||| Avvia gioco
Low ||| Bassa
Medium ||| Media
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Richiede un riavvio. Le schermate di caricamento e la grafica dei menu rimangono a piena risoluzione con qualsiasi impostazione.
None ||| Nessuno
Off ||| Disattivato
Open FoxHound ||| Apri FoxHound
PROCESS PRIORITY ||| PRIORITÀ PROCESSO
PROFILE ||| PROFILO
Quality ||| Qualità
RESOLUTION ||| RISOLUZIONE
Releases page ||| Pagina delle versioni
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Funziona autonomamente. Installa scarica lo ZIP di FoxHound e lo estrae; Apri FoxHound avvia Foxhound.exe, che dispone di una propria finestra delle impostazioni (premi F1 nel gioco per le relative impostazioni).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| CARTELLA STREAMLINE (per DLSS; bin\x64 dell'SDK Streamline di NVIDIA)
Series S (faster) ||| Series S (più veloce)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Avvia Foxhound.exe. Le relative impostazioni (risoluzione, DLSS, cartelle...) sono nella sua finestra.
TEXTURE LOADING ||| CARICAMENTO TEXTURE
TEXTURE QUALITY (lower uses less video memory) ||| QUALITÀ TEXTURE (valori inferiori usano meno memoria video)
Ultra Performance ||| Prestazioni ultra
VRAM LIMIT (GB, or auto) ||| LIMITE VRAM (GB, o auto)
WATER (value from launcher.ini) ||| ACQUA (valore da launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Scritto così com'è. Usa il valore già presente in launcher.ini.
Americas Launcher crashed ||| Americas Launcher si è arrestato in modo anomalo
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Attiva "Mouse e tastiera" e salva. Nel gioco, premi F1 > Key bindings (mouse and keyboard) per modificare i tasti.
Could not save: ||| Impossibile salvare:
Downloading FoxHound... ||| Download di FoxHound...
Game exe (game_scarlett_master.exe) ||| Eseguibile gioco (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Avvia prima Foxhound.exe una volta: verrà creato il file delle impostazioni.
Saved. FoxHound uses them the next time it starts. ||| Salvato. FoxHound utilizzerà le impostazioni al prossimo avvio.
Streamline folder (bin\x64) ||| Cartella Streamline (bin\x64)
Unpacking... ||| Estrazione...
The mods folder could not be created: ||| Impossibile creare la cartella mod:
Could not check: ||| Verifica non riuscita:
Custom Runner ||| Runner personalizzato
Auto Update failed: ||| Aggiornamento automatico non riuscito:
Could not check for updates: ||| Impossibile verificare gli aggiornamenti:
Failed to load: ||| Caricamento non riuscito:
Install failed: ||| Installazione non riuscita:
Loaded from ||| Caricato da
Update failed: ||| Aggiornamento non riuscito:
Custom Runner 1 ||| Runner personalizzato 1
Custom Runner 2 ||| Runner personalizzato 2
Custom Runner 3 ||| Runner personalizzato 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Precompilato: Installa ultima versione o Installa versione precedente scarica leila.exe. Non viene compilato nulla.
Could not load the FoxHound releases: {0} ||| Impossibile caricare le versioni di FoxHound: {0}
(experimental) ||| (sperimentale)
(installed) ||| (installata)
No releases with a foxhound zip were found. ||| Nessuna versione contenente uno ZIP di FoxHound trovata.
Choose a FoxHound release to download: ||| Scegli una versione di FoxHound da scaricare:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| Installa ultima versione scarica l'ultima versione stabile di FoxHound. Installa versione precedente consente di scegliere qualsiasi versione, incluse quelle sperimentali.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Scarica l'ultimo foxhound-windows-x64.zip stabile. Le versioni sperimentali non vengono utilizzate.
Pick any FoxHound release, including experimental ones. ||| Scegli qualsiasi versione di FoxHound, incluse quelle sperimentali.
Darner Save ||| Salvataggi Darner
VIctory Based Runners Save ||| Salvataggi runner basati su VIctory
Darner Mods ||| Mod Darner
VIctory Based Runners Mods ||| Mod runner basati su VIctory
Works with the Victory based runners. ||| Funziona con i runner basati su Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Nessuna cartella salvataggi. Avvia un runner basato su Victory una volta; la cartella viene creata automaticamente.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Individuata automaticamente: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. L'ID del titolo varia da computer a computer, quindi il launcher lo individua automaticamente. La cartella non può essere modificata qui.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Il launcher la crea se non esiste. La cartella non può essere modificata qui.
Recommended Runners for now ||| Runner consigliati per ora
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Auto Mod Installer ||| Installazione automatica mod
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Check for updates ||| Controlla aggiornamenti
Delete ||| Elimina
Clear all mods ||| Rimuovi tutte le mod
Darner Mods Folder ||| Cartella mod di Darner
VIctory Based Runners Mods Folder ||| Cartella mod dei runner basati su VIctory
Not installed for any runner. ||| Non installato per nessun runner.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Avviso: le mod elencate qui sono di responsabilità dei loro autori. Controlla tu stesso la pagina GitHub e assicurati di fidarti di una mod prima di installarla o aggiornarla. Questo launcher non ne verifica la sicurezza.
Working... ||| In corso...
Check manually added exe ||| Controlla l'exe aggiunto manualmente
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Scegli un darner.exe che hai inserito tu. Viene considerato scaricato; la sua versione è mostrata come sconosciuta.
Delete everything about darner ||| Elimina tutto ciò che riguarda Darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| Elimina darner.exe e la cartella darner in %LOCALAPPDATA% (impostazioni, cache, file NVIDIA, salvataggi).
Stop the game before deleting darner. ||| Chiudi il gioco prima di eliminare darner.
There is nothing to delete yet. Install the runner first. ||| Non c'è ancora nulla da eliminare. Installa prima il runner.
Wait until darner has finished. ||| Attendi che darner finisca.
Choose the darner.exe you added yourself ||| Scegli il darner.exe che hai aggiunto tu
The file must be darner.exe. ||| Il file deve essere darner.exe.
Checking darner.exe against all releases... ||| Controllo di darner.exe con tutte le versioni...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe è impostato. Nota: game_scarlett_master.exe non è stato trovato in quella cartella; darner deve trovarsi nella cartella del gioco.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| Attivo
On + Boost ||| Attivo + Boost
UPSCALE ||| UPSCALE
SERIES X INPUT (sets the DLSS mode) ||| INGRESSO SERIES X (imposta la modalità DLSS)
SERIES S INPUT (sets the DLSS mode) ||| INGRESSO SERIES S (imposta la modalità DLSS)
SERIES X OUTPUT ||| USCITA SERIES X
SERIES S OUTPUT ||| USCITA SERIES S
Off (no DLSS) ||| Disattivato (senza DLSS)
Off (no DLSS): 1280x720 ||| Disattivato (senza DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (non supportato su Series S)
Quality: 1280x720 ||| Qualità: 1280x720
Balanced: 1113x626 ||| Bilanciato: 1113x626
Performance: 960x540 ||| Prestazioni: 960x540
Ultra Performance: 640x360 ||| Ultra prestazioni: 640x360
1920x1080 (the game's) ||| 1920x1080 (quella del gioco)
2560x1440 (experimental) ||| 2560x1440 (sperimentale)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (sperimentale, le schede da 8 GB potrebbero esaurire la memoria)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Richiede DLSS attivo o FSR 4 come tipo di generazione fotogrammi.
Get NVIDIA DLSS files ||| Scarica i file NVIDIA DLSS
Get AMD FSR files ||| Scarica i file AMD FSR
Open darner-settings.txt ||| Apri darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| Precarica gli shader una sola volta, solo per questo avvio, poi avvia il gioco.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| Download: ogni pulsante apre una finestra che esegue il comando di Darner (darner get-dlss o darner get-fsr) e resta aperta finché non la chiudi.
Pipeline / shared cache for Darner ||| Cache pipeline / condivisa per Darner
Storage & Cache ||| Archiviazione e cache
Auto Save ||| Salvataggio automatico
Re-Save ||| Ripristina salvataggio
Darner Save folder ||| Cartella salvataggi di Darner
VIctory Based Runners Save folder ||| Cartella salvataggi dei runner basati su VIctory
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| Salvataggi dalla cartella saves del repository GitHub. Installa mette il salvataggio scelto in Darner, nei runner basati su VIctory o in entrambi.
Controls and display ||| Comandi e schermo
Performance (advanced) ||| Prestazioni (avanzate)
FPS and stats position ||| Posizione di FPS e statistiche
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| L'angolo in cui si trovano la riga degli FPS e il pannello statistiche. Scegline uno che non copra gli indicatori del gioco, come la salute (in alto a sinistra) o soldi e munizioni (in alto a destra).
Top left ||| In alto a sinistra
Top right ||| In alto a destra
Bottom left ||| In basso a sinistra
Bottom right ||| In basso a destra
Stats panel transparency ||| Trasparenza del pannello statistiche
How see-through the stats panel is. ||| Quanto è trasparente il pannello statistiche.
HDR (turn on Windows HDR first) ||| HDR (attiva prima l'HDR di Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Attivo: il gioco visualizza HDR in base alla luminosità dello schermo. Disattivo: SDR, come prima.
Map key speed ||| Velocità tasti nella mappa
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Quanto i tasti spingono lo stick nella mappa e nei menu, così WASD sposta la selezione più lentamente. 1 è la velocità piena del gioco. I tasti a piedi non cambiano.
0.5 (default) ||| 0,5 (predefinito)
1 (full) ||| 1 (piena)
Skip intro videos ||| Salta i video introduttivi
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Attivo: salta loghi e video introduttivi all'avvio. I video durante il gioco vengono comunque riprodotti.
Sharpen amount ||| Quantità di nitidezza
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Rende più nitida l'immagine prodotta da DLSS prima di disegnare l'interfaccia. Valori più alti = più nitido. Solo con DLSS attivo.
Sharpener ||| Sharpener
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS segue i contorni. CAS rende nitide anche le texture fini. CAS funziona solo con immagini a colori a 8 bit; altrimenti NIS.
Texture LOD bias ||| Bias LOD delle texture
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Un bias del livello di dettaglio delle texture aggiunto ai campionatori del gioco. OFF è il valore originale del gioco.
AUTO (DLSS) ||| AUTO (DLSS)
AUTO SOFT ||| AUTO MORBIDO
Card reads game memory ||| La scheda legge la memoria del gioco
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Attivo: la scheda legge parti della memoria del gioco dove si trovano, senza copiarle. Meno memoria del PC. Può essere più lento o non funzionare con tutte le schede. Disattivo: copie, come prima.
Off (copies) ||| Disattivato (copie)
Part ||| Parziale
Part and buffers ||| Parziale e buffer
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| Installa worldsmith.dll in:
Choose at least one runner. ||| Scegli almeno un runner.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| AVVISO: questo avviso vale per TUTTE le mod in questa lista. Le mod sono di responsabilità dei loro autori. Controlla tu stesso la pagina GitHub di ogni mod e assicurati di fidarti prima di installarla.
1. Get ReVIctory ||| 1. Ottieni ReVIctory
Launch ReVIctory ||| Avvia ReVIctory
Running... ||| In esecuzione...
Choose a ReVIctory release to download: ||| Scegli una versione di ReVIctory da scaricare:
Install downloads victory.exe into your Game Folder (set in Settings). Launch ReVIctory starts it; Stop ends it. ||| Install scarica victory.exe nella tua Cartella di gioco (in Impostazioni). Launch ReVIctory lo avvia; Stop lo ferma.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Imposta prima la Cartella di gioco in Impostazioni. victory.exe vi verrà scaricato.
Delete victory.exe in folder ||| Elimina victory.exe nella cartella
Delete everything about ReVIctory ||| Elimina tutto su ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| PROPORZIONI (immagine 1440p Series X)
""";
}