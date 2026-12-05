// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

// English text ||| French text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string FrData = """
# ---- sidebar and window
- New Update available ||| - Mise à jour disponible
Minimize ||| Réduire
Maximize / Restore ||| Agrandir / Restaurer
Close ||| Fermer
Github Page ||| Page GitHub
Home ||| Accueil
Launch ||| Lancer
Save ||| Sauvegardes
Mods ||| Mods
Port Status ||| État du port
Runners ||| Runners
Settings ||| Paramètres
Language ||| Langue
A new launcher update is available ||| Une nouvelle mise à jour du launcher est disponible
Questions & Requests? ||| Questions et suggestions ?
Click here ||| Cliquez ici
# ---- launch page
Rename this runner ||| Renommer ce runner
Launch options for this runner ||| Options de lancement de ce runner
Runner Status ||| État du runner
Please select a runner ||| Sélectionnez un runner
Runner Settings ||| Paramètres du runner
GPU: Off ||| GPU : désact.
Console: OFF ||| Console : NON
Console: N/A ||| Console : n/d
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Choisissez votre carte graphique (AMD, Nvidia ou désactivée). Si elle est désactivée, les réglages recommandés sont désactivés.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Cliquez pour passer entre Xbox Series X, Xbox Series S et NON pour ce runner.
↻  Update Source ||| ↻  Mettre à jour le code
Download or update the runner's source with git. Nothing is built or run. ||| Télécharge ou met à jour le code source du runner avec git. Rien n'est compilé ni lancé.
Install / Update ||| Installer / Mettre à jour
⚙  Build ||| ⚙  Compiler
Build the source that is already downloaded. The source is not updated. ||| Compile le code déjà téléchargé. Le code n'est pas mis à jour.
▶  Launch Game ||| ▶  Lancer le jeu
Emulator version: - ||| Version de l'émulateur : -
Emulator version: not installed ||| Version de l'émulateur : non installée
Emulator version: unknown ||| Version de l'émulateur : inconnue
Emulator version: {0} ||| Version de l'émulateur : {0}
Source: {0} · not built yet ||| Code : {0} · pas encore compilé
Source: {0} · built: {1} ||| Code : {0} · compilé : {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Le dossier du jeu et l'exe du jeu ne sont pas sélectionnés. Sélectionnez-les dans les paramètres.
Send ||| Envoyer
Git is unavailable ||| Git est indisponible
Downloaded, not built ||| Téléchargé, non compilé
Not installed ||| Non installé
Checking for updates... ||| Recherche de mises à jour...
Source newer than build ||| Code plus récent que la compilation
Up to date ||| À jour
New update available ||| Mise à jour disponible
Could not check for updates ||| Impossible de rechercher les mises à jour
Best with Both ||| Idéal avec les deux
Best with AMD ||| Idéal avec AMD
Best with Nvidia ||| Idéal avec Nvidia
Best with Unknown ||| Idéal avec inconnu
Custom GitHub Repository ||| Dépôt GitHub personnalisé
Green: Runner is installed and up to date. ||| Vert : le runner est installé et à jour.
Red: Runner repository was deleted or is no longer working. ||| Rouge : le dépôt du runner a été supprimé ou ne fonctionne plus.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Jaune : nouveau code disponible sur le dépôt (Mettre à jour le code) ou téléchargé mais pas encore compilé (Compiler).
Yellow: Runner is installed, but an update is available. ||| Jaune : le runner est installé, mais une mise à jour est disponible.
Black: Runner is not built yet. ||| Noir : le runner n'est pas encore compilé.
Black: Runner is not installed yet. ||| Noir : le runner n'est pas encore installé.
# ---- home
Welcome to Americas Launcher ||| Bienvenue dans Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Installez un runner, choisissez vos réglages et lancez votre propre copie du jeu. Le launcher est gratuit et le restera toujours.
Quick Play ||| Jeu rapide
Start setup ||| Démarrer la configuration
Check Update ||| Vérifier les mises à jour
Build ||| Compiler
Play ||| Jouer
Update ||| Mettre à jour
Quick Play settings ||| Réglages du jeu rapide
Change Settings ||| Modifier les réglages
New Setup ||| Nouvelle configuration
Delete Setup ||| Supprimer la configuration
Planned / Future Updates ||| Mises à jour prévues / à venir
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  D'autres langues seront ajoutées au lanceur (anglais, russe, espagnol, français, turc, polonais, portugais et chinois simplifié sont déjà disponibles).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Le runner Kelvaroq sera ajouté. Son développeur travaille encore dessus, il sera ajouté ici une fois publié.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Les mises à jour des runners seront prises en charge, et le lanceur sera maintenu à jour en conséquence.
Release Notes ||| Notes de version
Buy me a coffee ||| Offrez-moi un café
Runner: {0}. Check Update, Build, then Play. ||| Runner : {0}. Vérifier les mises à jour, Compiler, puis Jouer.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Configurez une fois : choisissez un runner et ses réglages. Ensuite, il ne reste que Vérifier les mises à jour, Compiler et Jouer.
Darner has nothing to build: Update downloads darner.exe. ||| Darner n'a rien à compiler : Mettre à jour télécharge darner.exe.
Setup saved. Press Check Update. ||| Configuration enregistrée. Appuyez sur Vérifier les mises à jour.
Checking... ||| Vérification...
darner.exe is not downloaded yet. Press Update. ||| darner.exe n'est pas encore téléchargé. Appuyez sur Mettre à jour.
A new release is available ({0}). Press Update. ||| Une nouvelle version est disponible ({0}). Appuyez sur Mettre à jour.
A new release is available. Press Update. ||| Une nouvelle version est disponible. Appuyez sur Mettre à jour.
Up to date. ||| À jour.
Not installed yet. Press Update to download it, then Build. ||| Pas encore installé. Appuyez sur Mettre à jour pour le télécharger, puis sur Compiler.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Ce Custom Runner n'a pas encore d'URL GitHub. Utilisez l'engrenage > Modifier les réglages.
Could not read the latest release. ||| Impossible de lire la dernière version.
Could not check (offline or git missing). ||| Impossible de vérifier (hors ligne ou git absent).
Could not check: {0} ||| Impossible de vérifier : {0}
Rename runner ||| Renommer le runner
Name for this Custom Runner: ||| Nom de ce Custom Runner :
OK ||| OK
Cancel ||| Annuler
Next ||| Suivant
1. Choose the runner for Quick Play: ||| 1. Choisissez le runner pour le jeu rapide :
Darner: DLSS settings ||| Darner : réglages DLSS
{0}: Custom Runner settings ||| {0} : réglages du Custom Runner
{0}: Recommended settings & Launch options ||| {0} : réglages recommandés et options de lancement
Save and finish setup ||| Enregistrer et terminer la configuration
Save and close ||| Enregistrer et fermer
Enter the GitHub URL of this Custom Runner first. ||| Saisissez d'abord l'URL GitHub de ce Custom Runner.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Supprimer la configuration du jeu rapide ? Les runners installés et leurs réglages sont conservés.
Start a new setup? It replaces the current one. ||| Démarrer une nouvelle configuration ? Elle remplacera la configuration actuelle.
# ---- nvidia page
  by TrustNo1-Coder |||   par TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Anciennement Nvidia - VIctory : renommé Darner, mais il fonctionne de la même façon. Idéal avec Nvidia. Installer télécharge le darner.exe le plus récent depuis les versions de Darner sur git.gtahub.st ; Jouer avec Framegen le lance et affiche son journal ci-dessous.
1. Get the runner ||| 1. Obtenir le runner
Install ▾ ||| Installer ▾
Install last ||| Installer la dernière
Install old ||| Installer une ancienne
Downloads the newest darner.exe. ||| Télécharge le darner.exe le plus récent.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| « Installer la dernière » télécharge le darner.exe le plus récent. « Installer une ancienne » vous laisse choisir une version antérieure. Les deux demandent où l'enregistrer.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Choisissez une version antérieure de darner.exe, au cas où la plus récente ne fonctionne pas.
Install an older version ||| Installer une version antérieure
Choose a release of darner.exe to download: ||| Choisissez une version de darner.exe à télécharger :
Loading releases... ||| Chargement des versions...
Could not load the releases: {0} ||| Impossible de charger les versions : {0}
No releases with a darner.exe were found. ||| Aucune version avec un darner.exe n'a été trouvée.
{0}  (installed) ||| {0}  (installée)
Install old ||| Installer une ancienne
Check for updates ||| Vérifier les mises à jour
Checks whether the runner has a newer release. ||| Vérifie si le runner a une version plus récente.
2. Play ||| 2. Jouer
Play with Framegen ||| Jouer avec Framegen
Starts the downloaded darner.exe. ||| Lance le darner.exe téléchargé.
Stop ||| Arrêter
3. DLSS settings ||| 3. Réglages DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Les mêmes réglages que le menu F1 du jeu, enregistrés dans darner-settings.txt (seuls ceux-ci sont modifiés ; le reste du fichier reste tel quel). Ils s'appliquent au prochain démarrage.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Pour modifier ces réglages, installez le runner Darner et lancez le jeu une fois. Le fichier de réglages est créé automatiquement au lancement.
FRAME GENERATION ||| GÉNÉRATION D'IMAGES
FRAME GEN TYPE ||| TYPE DE GÉNÉRATION D'IMAGES
FRAME RATE CAP ||| LIMITE DE FPS
CONSOLE ||| CONSOLE
SERIES X PICTURE ||| IMAGE SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| IMAGE SERIES S (définit le mode DLSS)
DLSS MODEL ||| MODÈLE DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Un mod qui ne vient pas de ce projet : génération d'images DLSS sur les cartes RTX 20 et 30.
FPS at the top ||| FPS en haut
Shows the frame rate at the top of the picture. ||| Affiche la fréquence d'images en haut de l'image.
Stats panel (F3) ||| Panneau de statistiques (F3)
The stats panel in the game. ||| Le panneau de statistiques du jeu.
Fullscreen (no border) ||| Plein écran (sans bordure)
Mouse capture ||| Capture de la souris
Mouse and keyboard ||| Souris et clavier
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Jouer à la souris et au clavier (les touches se modifient dans le jeu : F1 > KEY BINDINGS).
Keybinds ||| Touches
Preload shaders (next start only) ||| Précharger les shaders (au prochain démarrage uniquement)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Crée tous les shaders avant le lancement du jeu : cela prend un moment, peut-être longtemps. Fait une seule fois, au prochain Jouer avec Framegen.
Other settings ||| Autres réglages
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| Le reste du menu F1 du jeu : réglages d'image, commandes et interrupteurs de performance. Enregistrés avec le même bouton Enregistrer.
Save settings ||| Enregistrer les réglages
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Astuce : une fois dans le jeu, appuyez sur F1 pour ouvrir son propre menu de réglages (DLSS, génération d'images, limite de FPS et plus).
Log ||| Journal
Installed: {0} (release {1}) ||| Installée : {0} (version {1})
Installed: {0} ||| Installée : {0}
Not installed yet. Click Install. ||| Pas encore installé. Cliquez sur Installer.
Downloading darner.exe... ||| Téléchargement de darner.exe...
Downloading darner.exe... {n0}% ||| Téléchargement de darner.exe... {n0} %
Downloading darner.exe... {n0} MB ||| Téléchargement de darner.exe... {n0} Mo
Install failed: {0} ||| Échec de l'installation : {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Dernière version : {0}. La version installée est inconnue : cliquez sur Installer pour mettre à jour.
Up to date (release {0}). ||| À jour (version {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Une mise à jour est disponible ({0} -> {1}). Cliquez sur Installer pour mettre à jour.
Could not check (offline?). ||| Impossible de vérifier (hors ligne ?).
Loaded from {0} ||| Chargé depuis {0}
Saved. Applies at the next start of darner.exe. ||| Enregistré. S'appliquera au prochain lancement de darner.exe.
Could not save: {0} ||| Impossible d'enregistrer : {0}
Choose the folder with your game files and exe ||| Choisissez le dossier contenant les fichiers et l'exe du jeu
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe doit être téléchargé dans le dossier où se trouvent les fichiers et l'exe du jeu (le dossier qui contient game_scarlett_master.exe).
Next, choose that folder. ||| Ensuite, choisissez ce dossier.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Touches souris et clavier par défaut (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Activez « Souris et clavier » et enregistrez. Dans le jeu, appuyez sur F1 > Key bindings (mouse and keyboard) pour modifier les touches. Elles sont enregistrées dans bindings.ini dans {0}.
Sensitivity ||| Sensibilité
Move up ||| Avancer
Move down ||| Reculer
Move left ||| Aller à gauche
Move right ||| Aller à droite
Right trigger (RT) ||| Gâchette droite (RT)
Left trigger (LT) ||| Gâchette gauche (LT)
Left bumper (LB) ||| Bouton gauche (LB)
Right bumper (RB) ||| Bouton droit (RB)
Left stick click (LS) ||| Clic du stick gauche (LS)
Right stick click (RS) ||| Clic du stick droit (RS)
Menu ||| Menu
View ||| Vue
D-pad up ||| Croix directionnelle haut
D-pad down ||| Croix directionnelle bas
D-pad left ||| Croix directionnelle gauche
D-pad right ||| Croix directionnelle droite
# ---- port status
Data is fetched live from  ||| Les données sont récupérées en direct depuis
Loading... ||| Chargement...
Refresh ||| Actualiser
Overall progress · closest effort to playable ||| Progression globale · le projet le plus proche d'être jouable
Top 3 avg: --% ||| Moyenne du top 3 : --%
Top 3 avg: {0}% · Reached: {1} ||| Moyenne du top 3 : {0} % · Atteint : {1}
Story progress ||| Progression de l'histoire
Rendering ||| Rendu
Performance ||| Performance
Stability ||| Stabilité
What changed ||| Ce qui a changé
Click any runner to open its GitHub repository in your browser. ||| Cliquez sur un runner pour ouvrir son dépôt GitHub dans le navigateur.
Open GitHub ↗ ||| Ouvrir GitHub ↗
Standalone program. Opens its GitHub repository. ||| Programme autonome. Ouvre son dépôt GitHub.
Report a test ||| Signaler un test
Failed to load: {0} ||| Échec du chargement : {0}
# ---- save and mods
All Victory-based runners support this page. ||| Tous les runners basés sur Victory prennent en charge cette page.
Save folder ||| Dossier des sauvegardes
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement : %LOCALAPPDATA%\\darner\\data\\<TITLE_ID>\\saves. L'ID du titre est différent sur chaque ordinateur, le launcher le recherche donc pour vous. Le dossier ne peut pas être modifié ici.
Open save folder ||| Ouvrir le dossier des sauvegardes
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Pas encore de dossier de sauvegardes. Installez le runner Darner et lancez le jeu une fois ; le dossier est créé automatiquement.
Only works with the Darner based runner. ||| Ne fonctionne qu'avec le runner basé sur Darner.
Mods folder ||| Dossier des mods
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\\darner\\mods. Le launcher le crée s'il est absent. Le runner charge tous les .dll qu'il contient au prochain démarrage. Le dossier ne peut pas être modifié ici.
Open mods folder ||| Ouvrir le dossier des mods
No mods are installed. ||| Aucun mod n'est installé.
Installed in the mods folder: {0} ||| Installés dans le dossier des mods : {0}
The mods folder could not be created: {0} ||| Impossible de créer le dossier des mods : {0}
Open folder ||| Ouvrir le dossier
Could not open the folder: {0} ||| Impossible d'ouvrir le dossier : {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configurez le dossier du jeu, le chemin de l'exécutable, le stockage et les mises à jour du launcher.
Check for Updates ||| Vérifier les mises à jour
Auto Update: OFF ||| Mise à jour automatique : NON
Auto Update: ON ||| Mise à jour automatique : OUI
Current version ||| Version actuelle
Current version: v{0} ||| Version actuelle : v{0}
Update Now ||| Mettre à jour maintenant
Game Folder ||| Dossier du jeu
Select Game Folder ||| Choisir le dossier du jeu
Game Executable ||| Exécutable du jeu
Select Game Exe ||| Choisir l'exe du jeu
Custom Runners ||| Runners personnalisés
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Trois emplacements pour vos propres runners. Saisissez l'URL du dépôt GitHub sans « .git » à la fin. Exemple : https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Réglages recommandés et options de lancement
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Ce que recommande le projet de chaque runner (choisissez votre GPU sur l'écran de lancement), ainsi que vos propres arguments et variables supplémentaires. Les vôtres ont la priorité sur les réglages recommandés.
Recommended settings ||| Réglages recommandés
Recommended settings: ON ||| Réglages recommandés : OUI
Recommended settings: OFF ||| Réglages recommandés : NON
Launch options ||| Options de lancement
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGUMENTS SUPPLÉMENTAIRES
Added after the runner's own arguments, e.g. --console series-s ||| Ajoutés après les arguments propres du runner, p. ex. --console series-s
ENVIRONMENT VARIABLES ||| VARIABLES D'ENVIRONNEMENT
Name ||| Nom
Value ||| Valeur
Remove ||| Retirer
None yet. Add one, or paste a list of NAME=value lines. ||| Aucune pour l'instant. Ajoutez-en une, ou collez une liste de lignes NAME=value.
+ Add ||| + Ajouter
Add a variable ||| Ajouter une variable
Paste list ||| Coller la liste
Add NAME=value lines from the clipboard ||| Ajoute des lignes NAME=value depuis le presse-papiers
Copy list ||| Copier la liste
Copy these variables as NAME=value lines ||| Copie ces variables sous forme de lignes NAME=value
Remove all ||| Tout retirer
Remove every variable for this runner ||| Retire toutes les variables de ce runner
Storage & Cache ||| Stockage et cache
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Runners installés, cache des pipelines / shaders et dossiers personnalisés. Cool Start réinitialise tout.
Cool Start (Reset) ||| Cool Start (réinitialiser)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Supprime tous les runners, le cache et les fichiers locaux d'Americas Launcher pour repartir de zéro
Refresh Sizes ||| Actualiser les tailles
Custom Directories ||| Dossiers personnalisés
Runners Folder ||| Dossier des runners
Browse... ||| Parcourir...
Reset ||| Réinitialiser
Pipeline Cache ||| Cache des pipelines
Pipeline / Shader Cache ||| Cache des pipelines / shaders
Delete Cache ||| Supprimer le cache
Installed Runners ||| Runners installés
Delete ||| Supprimer
Review Before Build: OFF ||| Vérifier avant compilation : NON
Review Before Build: ON ||| Vérifier avant compilation : OUI
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Sépare Installer / Mettre à jour en Mettre à jour le code (télécharge le runner avec git, ne compile ni ne lance rien) et Compiler (compile le code téléchargé sans le mettre à jour), afin de pouvoir vérifier le nouveau code d'un runner avant de le compiler.
Select Custom Runners Directory ||| Sélectionnez le dossier des runners personnalisés
Select Custom Pipeline / Shader Cache Directory ||| Sélectionnez le dossier du cache des pipelines / shaders
Select the game folder ||| Sélectionnez le dossier du jeu
Select the game exe (Game.exe) ||| Sélectionnez l'exe du jeu (Game.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Les réglages recommandés sont désactivés pour Darner (le runner gère ses propres réglages).
GPU is set to Off — recommended settings are disabled. ||| Le GPU est désactivé : les réglages recommandés sont désactivés.
This runner has no recommended settings. ||| Ce runner n'a pas de réglages recommandés.
Arguments: {0} ||| Arguments : {0}
Environment variables: none. ||| Variables d'environnement : aucune.
Environment variables: ||| Variables d'environnement :
No runners are installed yet. Install one on the Launch page first. ||| Aucun runner n'est encore installé. Installez-en un d'abord sur la page de lancement.
Nothing to paste: copy lines like NAME=value first. ||| Rien à coller : copiez d'abord des lignes comme NAME=value.
Nothing to copy yet. ||| Rien à copier pour l'instant.
Copied {n0} variable(s) to the clipboard. ||| {n0} variable(s) copiée(s) dans le presse-papiers.
Could not copy: {0} ||| Impossible de copier : {0}
Not saved: {0} ||| Non enregistré : {0}
Saved. No launch options. It starts normally. ||| Enregistré. Aucune option de lancement. Il démarre normalement.
No launch options. It starts normally. ||| Aucune option de lancement. Il démarre normalement.
Saved. {n0} variable(s), arguments: {1}. ||| Enregistré. {n0} variable(s), arguments : {1}.
Saved. {n0} variable(s). ||| Enregistré. {n0} variable(s).
{n0} variable(s), arguments: {1}. ||| {n0} variable(s), arguments : {1}.
{n0} variable(s). ||| {n0} variable(s).
Add a name. ||| Ajoutez un nom.
A name cannot contain =. ||| Un nom ne peut pas contenir « = ».
This name is already in a row above. ||| Ce nom est déjà présent dans une ligne au-dessus.
# ---- launcher update
Checking for updates... ||| Recherche de mises à jour...
No releases published yet (current: v{0}). ||| Aucune version publiée pour l'instant (actuelle : v{0}).
Update available: {0} (current: v{1}). ||| Mise à jour disponible : {0} (actuelle : v{1}).
You are up to date (v{0}). ||| Vous êtes à jour (v{0}).
Latest release: {0} (current: v{1}). ||| Dernière version : {0} (actuelle : v{1}).
Could not check for updates: {0} ||| Impossible de rechercher les mises à jour : {0}
Update failed: {0} ||| Échec de la mise à jour : {0}
Update {0} found, but its download is not ready yet. ||| La mise à jour {0} a été trouvée, mais son téléchargement n'est pas encore prêt.
Updating to {0}... the launcher restarts by itself. ||| Mise à jour vers {0}... le launcher redémarre tout seul.
Updating to {0}: {1} ||| Mise à jour vers {0} : {1}
Auto Update failed: {0} ||| Échec de la mise à jour automatique : {0}
Downloading update... ||| Téléchargement de la mise à jour...
Extracting update... ||| Extraction de la mise à jour...
Restarting launcher... ||| Redémarrage du launcher...
Downloading update... {0}% ||| Téléchargement de la mise à jour... {0} %
Checking the download... ||| Vérification du téléchargement...
Installing update... ||| Installation de la mise à jour...
# ---- dialogs
Error ||| Erreur
Cool Start (Clean Reset) ||| Cool Start (réinitialisation complète)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start supprimera tous les runners installés (Victory / XCL), le cache des pipelines/shaders et réinitialisera les fichiers locaux d'Americas Launcher.
Are you sure you want to start fresh? ||| Voulez-vous vraiment repartir de zéro ?
Cool Start complete. All runners and local files have been reset. ||| Cool Start terminé. Tous les runners et fichiers locaux ont été réinitialisés.
Cool Start failed: {0} ||| Échec de Cool Start : {0}
Remove all {n0} environment variable(s) for {1}? ||| Retirer les {n0} variable(s) d'environnement de {1} ?
Remove all variables ||| Retirer toutes les variables
Failed to delete pipeline cache: {0} ||| Impossible de supprimer le cache des pipelines : {0}
Failed to delete {0}: {1} ||| Impossible de supprimer {0} : {1}
No GitHub URL is set for this runner yet. ||| Aucune URL GitHub n'est encore définie pour ce runner.
Could not open browser: {0} ||| Impossible d'ouvrir le navigateur : {0}
Before you launch ||| Avant de lancer
Before the game starts: ||| Avant le lancement du jeu :
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • L'option Pipeline n'existe plus. Le jeu collecte déjà son cache pendant que vous jouez. À la deuxième ou troisième partie, les pipelines sont construits.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • L'option Xbox Series S / X ne fonctionne pas avec certains runners. Si vous avez un écran noir ou un plantage, essayez l'autre version de Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Il est conseillé d'utiliser les réglages recommandés de chaque runner. Vous pouvez voir lesquels sont recommandés et ce qu'ils font dans les paramètres.
What limits FPS (F2) ||| Ce qui limite les FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Une ligne en haut indique ce qui freine la fréquence d'images (la carte, le processeur, les shaders encore en création) et ce qui peut aider. F2 l'active ou la désactive pendant le jeu.
Controls ||| Commandes
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto : indications de manette et, avec souris et clavier activés, celles du clavier. Gamepad, DualSense : manettes uniquement. Keyboard : le jeu voit toujours le clavier et la souris.
Vehicle auto-center ||| Centrage automatique des véhicules
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Oui : le jeu replace la caméra derrière le véhicule que vous conduisez. Non : la caméra reste là où vous l'avez tournée.
English keyboard ||| Clavier anglais
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Oui : une disposition de clavier anglaise est utilisée dans la fenêtre du jeu, pour qu'une autre langue de saisie ne capte pas les touches.
GPU (part of its name) ||| GPU (partie de son nom)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Quelle carte graphique fait tourner le jeu, sur un PC qui en a plusieurs. Auto laisse Windows et le jeu choisir.
Frame gen paused in movies ||| Génération d'images suspendue dans les vidéos
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Oui : la génération d'images se met en pause pendant la lecture d'une vidéo. Dans le monde du jeu, le jeu travaille avec une vidéo presque à chaque image, donc « oui » peut laisser la génération d'images désactivée en permanence.
Force 3x on RTX 40 (mod) ||| Forcer 3x sur RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40 : génération d'images DLSS 3x via MFG Unlocker (un mod). Pas de flip metering sur RTX 40 : le rythme est moins régulier qu'en 2x. Si la carte en donne moins, on reste en 2x. S'applique au prochain démarrage.
Light estimate ||| Estimation de la lumière
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Lumière pour les endroits que le jeu éclaire avec son ray tracing, créée sans lui. Plus haut, plus lumineux à l'ombre. Off : aucune, donc les pièces et les ombres sont plus sombres.
Gray shadow lift ||| Éclaircissement des ombres grises
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Éclaircit les pixels sombres de la scène avant l'interface. 0 % est désactivé, 100 % est l'éclaircissement maximal. S'applique immédiatement et s'enregistre sans redémarrer.
Neutral probe light ||| Lumière neutre des sondes
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Oui : lumière grise neutre là où l'estimation de la lumière n'en a pas, à la place d'une dominante colorée. Sans effet avec le ray tracing activé ou l'estimation désactivée.
Reflection estimate ||| Estimation des reflets
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Oui : les reflets reçoivent un substitut de ce qu'ils devraient montrer, à la place du ciel. Les couleurs peuvent être bizarres : désactivez si les reflets semblent faux.
Fog cap ||| Plafond de lumière du brouillard
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| La lumière maximale que peuvent avoir le brouillard et la brume. Plus bas, le brouillard ne brille pas trop. None : tel que le fait le jeu.
Ray tracing ||| Ray tracing
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Le ray tracing du jeu : lumière, ombres, reflets. C'est le plus beau, mais plus lent, et il demande plus de mémoire graphique. Off : l'estimation de la lumière le remplace.
Water light ||| Lumière de l'eau
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Oui : l'eau reçoit la lumière de sa propre profondeur. Non : l'eau est plus sombre et plus bleue, et un peu plus rapide.
Face relocation and heat haze ||| Relocalisation des visages et brume de chaleur
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out : deux étapes du jeu sont sautées, la relocalisation des visages et la brume de chaleur. Plus rapide ; sur certaines cartes, elles abîmaient l'image. Run : le jeu fait les deux.
Repainted textures ||| Textures repeintes
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Les textures que le jeu repeint sans le signaler sont contrôlées à cette fréquence. Plus souvent, les changements apparaissent plus tôt, mais cela coûte du temps. Off : les contrôles habituels.
Early depth test ||| Test de profondeur précoce
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Oui : les pixels cachés derrière d'autres sont supprimés avant d'être colorés, comme sur la console. Plus rapide. Non sert aux tests.
Skip big copy-backs ||| Ignorer les grandes copies retour
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Oui : ce que les shaders écrivent dans de grands tampons reste sur la carte, et n'est pas recopié vers le PC à chaque image. Plus rapide. Non seulement pour tester une partie manquante de l'image.
Soft views (no cut freezes) ||| Vues souples (sans gel aux coupures)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Oui : la mémoire que le jeu mappe deux fois est conservée sous forme de copies, et non de vues de fenêtre, qui gelaient le jeu aux coupures.
Texture no wait ||| Textures sans attente
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Oui : une texture encore en chargement est affichée avec ce qui est disponible, sans attendre. Moins de saccades, mais une texture floue un instant.
Relay (speed, triangles) ||| Relais (vitesse, triangles)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Envoie le dessin du jeu à la carte depuis un de nos threads. Les niveaux plus élevés sont plus rapides, mais peuvent afficher des triangles cassés sur certains PC : baissez-le si c'est le cas.
Card steps ||| Étapes sur la carte
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Les étapes qui attendaient la carte sur le processeur sont faites sur la carte, dans l'ordre. Les niveaux plus élevés sont plus rapides : baissez-le si l'image se casse.
Constants after placed copies ||| Constantes après les copies placées
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Oui : un remplissage qui lit ce qu'une copie vient d'écrire le prend sur la carte, sans attendre. Plus rapide sur certains PC.
Narrow GPU barriers ||| Barrières GPU étroites
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Oui : les attentes entre les travaux GPU ne couvrent que ce qui est utilisé, et non tout. Peut être plus rapide. Un test : désactivez si l'image se casse.
Indirect batch ||| Lot indirect
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Les dessins que le jeu confie à la carte sont envoyés par lots. Les niveaux plus élevés regroupent davantage : plus rapide. Baissez-le si des parties de l'image disparaissent.
Card compares from (KB) ||| Comparaison sur la carte à partir de (Ko)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Le plus petit tampon du jeu dont les changements sont vérifiés sur la carte au lieu du processeur. Avec 64, davantage de tampons sont vérifiés : moins de temps processeur, plus de mémoire graphique.
Constants heap in place ||| Tas de constantes en place
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Oui : le petit tas graphique du jeu vit dans la mémoire de la carte, sur place, et non sous forme de copies. Un test : désactivez si l'image se casse.
Thin lists ||| Listes fines
Video memory limit ||| Limite de mémoire vidéo
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Limite la mémoire vidéo utilisée par le jeu, pour laisser de la place aux autres programmes. Un nombre en Mo, au moins 2048. Vide : le budget de Windows.
Clear shader cache ||| Vider le cache des shaders
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Oui : supprime les shaders traduits au démarrage pour qu'ils soient reconstruits. À utiliser si une mise à jour casse l'image.
Preload shaders ||| Précharger les shaders
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Oui : construit tous les shaders avant le lancement du jeu. Moins de saccades ensuite, mais une longue attente au départ.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Oui : les appels de dessin du jeu sont enregistrés sur nos threads. Généralement plus rapide. La génération d'images en a besoin, ou l'envoi asynchrone.
Join parts ||| Regrouper les parties
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Combien de parties du travail du jeu sont envoyées à la carte d'un seul coup. 8 envoie moins de morceaux, plus gros : moins de temps processeur.
Async submit (frame gen without thin) ||| Envoi asynchrone (génération d'images sans listes fines)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Oui : le travail pour la carte est envoyé depuis un de nos threads, dans l'ordre. Permet à la génération d'images de fonctionner avec les listes fines désactivées.
Controls and display ||| Commandes et affichage
Frame generation ||| Génération d'images
Performance (advanced) ||| Performance (avancé)
Picture ||| Image
Hardware ray tracing ||| Ray tracing matériel
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Les rayons du jeu sur les cœurs de ray tracing de la carte. Un essai : à la place du ray tracing ci-dessus, et non avec lui. Les shaders de ray tracing sont de nouveau traduits.
More options ||| Plus d'options
Delete darner.exe in folder ||| Supprimer darner.exe du dossier
Deletes the darner.exe in the folder you chose. ||| Supprime le darner.exe du dossier que vous avez choisi.
Stop the game before deleting darner.exe. ||| Arrêtez le jeu avant de supprimer darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Il n'y a pas encore de darner.exe à supprimer. Installez d'abord le runner.
Could not delete darner.exe: {0} ||| Impossible de supprimer darner.exe : {0}
1. Custom Runner 1 ||| 1. Runner personnalisé 1
2. Custom Runner 2 ||| 2. Runner personnalisé 2
3. Custom Runner 3 ||| 3. Runner personnalisé 3
1. Get FoxHound ||| 1. Obtenir FoxHound
1080p to 1440p ||| 1080p vers 1440p
1113x626 (Balanced) ||| 1113x626 (Équilibré)
1280x720 (Quality) ||| 1280x720 (Qualité)
2. Game Settings ||| 2. Réglages du jeu
3. Settings ||| 3. Paramètres
30 (the game) ||| 30 (le jeu)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra performance, le plus rapide)
6x (most) ||| 6x (maximum)
960x540 (Performance) ||| 960x540 (Performance)
Auto ||| Automatique
Auto (by mode) ||| Automatique (selon le mode)
Balanced ||| Équilibré
DARK AREAS (number, e.g. 0.8) ||| ZONES SOMBRES (nombre, p. ex. 0.8)
DISPLAY ||| AFFICHAGE
DLAA (native) ||| DLAA (natif)
Default ||| Par défaut
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Télécharge foxhound-windows-x64.zip depuis la dernière version et le décompresse.
FRAME RATE ||| FRÉQUENCE D'IMAGES
FSR 3 (older cards) ||| FSR 3 (cartes anciennes)
Full (default) ||| Complète (par défaut)
GAME EXE (game_scarlett_master.exe) ||| EXE DU JEU (game_scarlett_master.exe)
Half ||| Moitié
High ||| Élevée
Install ||| Installer
LOG (e.g. warn) ||| JOURNAL (p. ex. warn)
Launch Game ||| Lancer le jeu
Low ||| Basse
Medium ||| Moyenne
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Nécessite un redémarrage. Les écrans de chargement et les illustrations des menus restent en pleine résolution à chaque réglage.
None ||| Aucune
Off ||| Désactivé
Open FoxHound ||| Ouvrir FoxHound
PROCESS PRIORITY ||| PRIORITÉ DU PROCESSUS
PROFILE ||| PROFIL
Quality ||| Qualité
RESOLUTION ||| RÉSOLUTION
Releases page ||| Page des versions
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Fonctionne en autonome. Installer télécharge le zip de FoxHound et le décompresse ; Ouvrir FoxHound lance Foxhound.exe, qui a sa propre fenêtre de réglages (appuyez sur F1 dans le jeu pour ses réglages).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| DOSSIER STREAMLINE (pour DLSS ; bin\\x64 du SDK Streamline de NVIDIA)
Series S (faster) ||| Series S (plus rapide)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Lance Foxhound.exe. Ses réglages (résolution, DLSS, dossiers...) sont dans sa propre fenêtre.
TEXTURE LOADING ||| CHARGEMENT DES TEXTURES
TEXTURE QUALITY (lower uses less video memory) ||| QUALITÉ DES TEXTURES (les plus basses utilisent moins de mémoire vidéo)
Ultra Performance ||| Ultra performance
VRAM LIMIT (GB, or auto) ||| LIMITE DE VRAM (Go, ou automatique)
WATER (value from launcher.ini) ||| EAU (valeur de launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Écrit tel quel. Utilisez la valeur que votre launcher.ini contient déjà.
Americas Launcher crashed ||| Americas Launcher s'est fermé de façon inattendue
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Activez « Souris et clavier » et enregistrez. Dans le jeu, appuyez sur F1 > Commandes (souris et clavier) pour modifier les touches.
Could not save: ||| Impossible d'enregistrer :
Downloading FoxHound... ||| Téléchargement de FoxHound...
Game exe (game_scarlett_master.exe) ||| Exe du jeu (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Lancez d'abord Foxhound.exe une fois : le fichier de réglages est alors créé.
Saved. FoxHound uses them the next time it starts. ||| Enregistré. FoxHound les utilisera au prochain démarrage.
Streamline folder (bin\x64) ||| Dossier Streamline (bin\\x64)
Unpacking... ||| Décompression...
The mods folder could not be created: ||| Impossible de créer le dossier des mods :
Could not check: ||| Impossible de vérifier :
Custom Runner ||| Runner personnalisé
Auto Update failed: ||| Échec de la mise à jour automatique :
Could not check for updates: ||| Impossible de rechercher les mises à jour :
Failed to load: ||| Échec du chargement :
Install failed: ||| Échec de l'installation :
Loaded from ||| Chargé depuis
Update failed: ||| Échec de la mise à jour :
Custom Runner 1 ||| Runner personnalisé 1
Custom Runner 2 ||| Runner personnalisé 2
Custom Runner 3 ||| Runner personnalisé 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Fichier prêt à l'emploi : « Installer la dernière » ou « Installer une ancienne » télécharge leila.exe. Rien n'est compilé.
Could not load the FoxHound releases: {0} ||| Impossible de charger les versions de FoxHound : {0}
(experimental) ||| (expérimentale)
(installed) ||| (installée)
No releases with a foxhound zip were found. ||| Aucune version avec le zip de foxhound n'a été trouvée.
Choose a FoxHound release to download: ||| Choisissez une version de FoxHound à télécharger :
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| « Installer la dernière » télécharge la dernière version stable de FoxHound. « Installer une ancienne » vous laisse choisir n'importe quelle version, expérimentales comprises.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Télécharge le foxhound-windows-x64.zip stable le plus récent. Les versions expérimentales ne sont pas utilisées.
Pick any FoxHound release, including experimental ones. ||| Choisissez n'importe quelle version de FoxHound, expérimentales comprises.
Darner Save ||| Sauvegardes Darner
VIctory Based Runners Save ||| Sauvegardes des runners basés sur VIctory
Darner Mods ||| Mods Darner
VIctory Based Runners Mods ||| Mods des runners basés sur VIctory
Works with the Victory based runners. ||| Fonctionne avec les runners basés sur Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Pas encore de dossier de sauvegarde. Lancez un runner basé sur Victory une fois ; le dossier est créé automatiquement.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement : %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. Le title ID est différent sur chaque ordinateur, le launcher le recherche donc pour vous. Le dossier ne peut pas être modifié ici.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Le launcher le crée s'il manque. Le dossier ne peut pas être modifié ici.
Recommended Runners for now ||| Runners recommandés pour le moment
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Auto Mod Installer ||| Installateur automatique de mods
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Check for updates ||| Rechercher des mises à jour
Delete ||| Supprimer
Clear all mods ||| Supprimer tous les mods
Darner Mods Folder ||| Dossier des mods de Darner
VIctory Based Runners Mods Folder ||| Dossier des mods des runners basés sur VIctory
Not installed for any runner. ||| Non installé pour aucun runner.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Avertissement : les mods listés ici sont sous la responsabilité de leurs auteurs. Consultez vous-même la page GitHub et assurez-vous de faire confiance à un mod avant de l'installer ou de le mettre à jour. Ce launcher ne vérifie pas leur sécurité.
Working... ||| En cours...
Check manually added exe ||| Vérifier l'exe ajouté manuellement
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Choisissez un darner.exe que vous avez placé vous-même. Il est considéré comme téléchargé ; sa version est affichée comme inconnue.
Delete everything about darner ||| Supprimer tout ce qui concerne Darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| Supprime darner.exe et le dossier darner dans %LOCALAPPDATA% (réglages, cache, fichiers NVIDIA, sauvegardes).
Stop the game before deleting darner. ||| Arrêtez le jeu avant de supprimer darner.
There is nothing to delete yet. Install the runner first. ||| Rien à supprimer pour le moment. Installez d'abord le runner.
Wait until darner has finished. ||| Attendez que darner ait fini.
Choose the darner.exe you added yourself ||| Choisissez le darner.exe que vous avez ajouté
The file must be darner.exe. ||| Le fichier doit être darner.exe.
Checking darner.exe against all releases... ||| Vérification de darner.exe avec toutes les versions...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe est défini. Remarque : game_scarlett_master.exe est introuvable dans ce dossier ; darner doit être dans le dossier du jeu.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| Activé
On + Boost ||| Activé + Boost
UPSCALE ||| UPSCALE
SERIES X INPUT (sets the DLSS mode) ||| ENTRÉE SERIES X (définit le mode DLSS)
SERIES S INPUT (sets the DLSS mode) ||| ENTRÉE SERIES S (définit le mode DLSS)
SERIES X OUTPUT ||| SORTIE SERIES X
SERIES S OUTPUT ||| SORTIE SERIES S
Off (no DLSS) ||| Désactivé (sans DLSS)
Off (no DLSS): 1280x720 ||| Désactivé (sans DLSS) : 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA : 1920x1080 (non pris en charge sur Series S)
Quality: 1280x720 ||| Qualité : 1280x720
Balanced: 1113x626 ||| Équilibré : 1113x626
Performance: 960x540 ||| Performance : 960x540
Ultra Performance: 640x360 ||| Ultra performance : 640x360
1920x1080 (the game's) ||| 1920x1080 (celle du jeu)
2560x1440 (experimental) ||| 2560x1440 (expérimental)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (expérimental, les cartes de 8 Go peuvent manquer de mémoire)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Nécessite DLSS activé, ou FSR 4 comme type de génération d'images.
Get NVIDIA DLSS files ||| Obtenir les fichiers NVIDIA DLSS
Get AMD FSR files ||| Obtenir les fichiers AMD FSR
Open darner-settings.txt ||| Ouvrir darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| Précharge les shaders une seule fois, pour ce lancement seulement, puis lance le jeu.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| Téléchargements : chaque bouton ouvre une fenêtre qui exécute la commande Darner (darner get-dlss ou darner get-fsr) et reste ouverte jusqu'à ce que vous la fermiez.
Pipeline / shared cache for Darner ||| Cache de pipeline / partagé pour Darner
Storage & Cache ||| Stockage et cache
Auto Save ||| Sauvegarde automatique
Re-Save ||| Restaurer la sauvegarde
Darner Save folder ||| Dossier de sauvegarde de Darner
VIctory Based Runners Save folder ||| Dossier de sauvegarde des runners basés sur VIctory
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| Sauvegardes du dossier saves du dépôt GitHub. Installer place la sauvegarde choisie dans Darner, les runners basés sur VIctory, ou les deux.
Controls and display ||| Commandes et affichage
Performance (advanced) ||| Performances (avancé)
FPS and stats position ||| Position des FPS et des statistiques
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| Le coin où s'affichent la ligne d'images par seconde et le panneau de statistiques. Choisissez-en un qui ne masque pas les indicateurs du jeu, comme la santé (en haut à gauche) ou l'argent et les munitions (en haut à droite).
Top left ||| En haut à gauche
Top right ||| En haut à droite
Bottom left ||| En bas à gauche
Bottom right ||| En bas à droite
Stats panel transparency ||| Transparence du panneau de statistiques
How see-through the stats panel is. ||| Degré de transparence du panneau de statistiques.
HDR (turn on Windows HDR first) ||| HDR (activez d'abord le HDR de Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Activé : le jeu affiche le HDR selon la luminosité de votre écran. Désactivé : SDR, comme avant.
Map key speed ||| Vitesse des touches sur la carte
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Jusqu'où les touches poussent le stick sur la carte et dans les menus ; WASD déplace donc la sélection plus lentement. 1 correspond à la vitesse normale du jeu. Les touches à pied ne sont pas modifiées.
0.5 (default) ||| 0,5 (par défaut)
1 (full) ||| 1 (pleine)
Skip intro videos ||| Passer les vidéos d'introduction
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Activé : passe les logos et vidéos d'introduction au démarrage. Les vidéos en cours de jeu sont toujours lues.
Sharpen amount ||| Intensité de netteté
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Affine l'image produite par DLSS avant l'affichage de l'interface. Plus la valeur est élevée, plus l'image est nette. Seulement si DLSS est activé.
Sharpener ||| Sharpener
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS suit les contours. CAS accentue aussi les textures fines. CAS ne fonctionne qu'avec une image en couleurs 8 bits ; sinon, NIS.
Texture LOD bias ||| Biais de LOD des textures
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Un biais de niveau de détail de texture ajouté aux échantillonneurs du jeu. OFF correspond à la valeur d'origine du jeu.
AUTO (DLSS) ||| AUTO (DLSS)
AUTO SOFT ||| AUTO DOUX
Card reads game memory ||| La carte lit la mémoire du jeu
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Activé : la carte lit des parties de la mémoire du jeu à leur emplacement, sans copie. Moins de mémoire PC. Peut être plus lent ou ne pas fonctionner avec toutes les cartes. Désactivé : copies, comme avant.
Off (copies) ||| Désactivé (copies)
Part ||| Partiel
Part and buffers ||| Partiel et tampons
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| Installer worldsmith.dll dans :
Choose at least one runner. ||| Choisissez au moins un runner.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| AVERTISSEMENT : cet avertissement s'applique à TOUS les mods de cette liste. Les mods relèvent de la responsabilité de leurs auteurs. Consultez vous-même la page GitHub de chaque mod et assurez-vous de lui faire confiance avant de l'installer.
1. Get ReVIctory ||| 1. Obtenir ReVIctory
Launch ReVIctory ||| Lancer ReVIctory
Running... ||| En cours...
Choose a ReVIctory release to download: ||| Choisissez une version de ReVIctory à télécharger :
Install downloads victory.exe into your Game Folder (set in Settings). Launch ReVIctory starts it; Stop ends it. ||| Install télécharge victory.exe dans votre Dossier du jeu (dans Paramètres). Launch ReVIctory le lance ; Stop l'arrête.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Définissez d'abord le Dossier du jeu dans Paramètres. victory.exe y sera téléchargé.
Delete victory.exe in folder ||| Supprimer victory.exe du dossier
Delete everything about ReVIctory ||| Supprimer tout ce qui concerne ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| FORMAT D'IMAGE (image 1440p Series X)
""";
}
