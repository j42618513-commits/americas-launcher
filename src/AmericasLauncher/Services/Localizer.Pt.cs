// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Services;

// English text ||| Brazilian Portuguese text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string PtData = """
# ---- sidebar and window
- New Update available ||| - Nova atualização disponível
Minimize ||| Minimizar
Maximize / Restore ||| Maximizar / Restaurar
Close ||| Fechar
Github Page ||| Página do GitHub
Home ||| Início
Launch ||| Iniciar
Save ||| Saves
Mods ||| Mods
Port Status ||| Status do port
Runners ||| Runners
Settings ||| Configurações
Language ||| Idioma
A new launcher update is available ||| Há uma nova atualização do launcher disponível
Questions & Requests? ||| Perguntas e sugestões?
Click here ||| Clique aqui
# ---- launch page
Rename this runner ||| Renomear este runner
Launch options for this runner ||| Opções de inicialização deste runner
Runner Status ||| Status do runner
Please select a runner ||| Selecione um runner
Runner Settings ||| Configurações do runner
GPU: Off ||| GPU: desat.
Console: OFF ||| Console: NÃO
Console: N/A ||| Console: n/d
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Escolha sua placa de vídeo (AMD, Nvidia ou desativada). Quando desativada, as configurações recomendadas ficam desativadas.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Clique para alternar entre Xbox Series X, Xbox Series S e NÃO para este runner.
↻  Update Source ||| ↻  Atualizar código
Download or update the runner's source with git. Nothing is built or run. ||| Baixa ou atualiza o código-fonte do runner com o git. Nada é compilado nem executado.
Install / Update ||| Instalar / Atualizar
⚙  Build ||| ⚙  Compilar
Build the source that is already downloaded. The source is not updated. ||| Compila o código-fonte já baixado. O código não é atualizado.
▶  Launch Game ||| ▶  Iniciar jogo
Emulator version: - ||| Versão do emulador: -
Emulator version: not installed ||| Versão do emulador: não instalado
Emulator version: unknown ||| Versão do emulador: desconhecida
Emulator version: {0} ||| Versão do emulador: {0}
Source: {0} · not built yet ||| Código: {0} · ainda não compilado
Source: {0} · built: {1} ||| Código: {0} · compilado: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| A pasta do jogo e o executável do jogo não foram selecionados. Selecione-os em Configurações.
Send ||| Enviar
Git is unavailable ||| O Git não está disponível
Downloaded, not built ||| Baixado, não compilado
Not installed ||| Não instalado
Checking for updates... ||| Verificando atualizações...
Source newer than build ||| Código mais novo que a compilação
Up to date ||| Em dia
New update available ||| Nova atualização disponível
Could not check for updates ||| Não foi possível verificar atualizações
Best with Both ||| Melhor com ambas
Best with AMD ||| Melhor com AMD
Best with Nvidia ||| Melhor com Nvidia
Best with Unknown ||| Melhor com: desconhecido
Custom GitHub Repository ||| Repositório do GitHub personalizado
Green: Runner is installed and up to date. ||| Verde: o runner está instalado e em dia.
Red: Runner repository was deleted or is no longer working. ||| Vermelho: o repositório do runner foi excluído ou não funciona mais.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Amarelo: há código novo no repositório (Atualizar código), ou ele foi baixado mas ainda não compilado (Compilar).
Yellow: Runner is installed, but an update is available. ||| Amarelo: o runner está instalado, mas há uma atualização disponível.
Black: Runner is not built yet. ||| Preto: o runner ainda não foi compilado.
Black: Runner is not installed yet. ||| Preto: o runner ainda não foi instalado.
# ---- home
Welcome to Americas Launcher ||| Boas-vindas ao Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Instale um runner, escolha suas configurações e inicie sua própria cópia do jogo. O launcher é gratuito e sempre será.
Quick Play ||| Jogo rápido
Start setup ||| Iniciar configuração
Check Update ||| Verificar atualização
Build ||| Compilar
Play ||| Jogar
Update ||| Atualizar
Quick Play settings ||| Configurações do jogo rápido
Change Settings ||| Alterar configurações
New Setup ||| Nova configuração
Delete Setup ||| Excluir configuração
Planned / Future Updates ||| Atualizações planejadas / futuras
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Mais idiomas serão adicionados ao launcher com o tempo (inglês, russo, espanhol, francês, turco, polonês, português e chinês simplificado já estão disponíveis).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  O runner Kelvaroq será adicionado. Ele ainda está sendo criado pelo próprio desenvolvedor e será adicionado aqui quando for publicado.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  As atualizações dos runners terão suporte, e o launcher será mantido em dia com elas.
Release Notes ||| Notas da versão
Buy me a coffee ||| Me pague um café
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Verificar atualização, Compilar e depois Jogar.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Configure uma vez: escolha um runner e suas configurações. Depois disso, é só Verificar atualização, Compilar e Jogar.
Darner has nothing to build: Update downloads darner.exe. ||| O Darner não tem nada para compilar: Atualizar baixa o darner.exe.
Setup saved. Press Check Update. ||| Configuração salva. Pressione Verificar atualização.
Checking... ||| Verificando...
darner.exe is not downloaded yet. Press Update. ||| O darner.exe ainda não foi baixado. Pressione Atualizar.
A new release is available ({0}). Press Update. ||| Há uma nova versão disponível ({0}). Pressione Atualizar.
A new release is available. Press Update. ||| Há uma nova versão disponível. Pressione Atualizar.
Up to date. ||| Em dia.
Not installed yet. Press Update to download it, then Build. ||| Ainda não instalado. Pressione Atualizar para baixar e depois Compilar.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Este runner personalizado ainda não tem URL do GitHub. Use a engrenagem > Alterar configurações.
Could not read the latest release. ||| Não foi possível ler a versão mais recente.
Could not check (offline or git missing). ||| Não foi possível verificar (sem conexão ou falta o git).
Could not check: {0} ||| Não foi possível verificar: {0}
Rename runner ||| Renomear runner
Name for this Custom Runner: ||| Nome deste runner personalizado:
OK ||| OK
Cancel ||| Cancelar
Next ||| Avançar
1. Choose the runner for Quick Play: ||| 1. Escolha o runner do jogo rápido:
Darner: DLSS settings ||| Darner: configurações de DLSS
{0}: Custom Runner settings ||| {0}: configurações do runner personalizado
{0}: Recommended settings & Launch options ||| {0}: configurações recomendadas e opções de inicialização
Save and finish setup ||| Salvar e concluir a configuração
Save and close ||| Salvar e fechar
Enter the GitHub URL of this Custom Runner first. ||| Informe primeiro a URL do GitHub deste runner personalizado.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Excluir a configuração do jogo rápido? Os runners instalados e suas configurações são mantidos.
Start a new setup? It replaces the current one. ||| Iniciar uma nova configuração? Ela substitui a atual.
# ---- nvidia page
  by TrustNo1-Coder |||   por TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Antigo Nvidia - VIctory: agora se chama Darner, mas continua funcionando igual. Melhor com Nvidia. Instalar baixa o darner.exe mais recente das versões do Darner no git.gtahub.st; Jogar com Framegen o inicia e mostra o log dele abaixo.
1. Get the runner ||| 1. Obter o runner
Install ▾ ||| Instalar ▾
Install last ||| Instalar a mais recente
Install old ||| Instalar uma antiga
Downloads the newest darner.exe. ||| Baixa o darner.exe mais recente.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| "Instalar a mais recente" baixa o darner.exe mais recente. "Instalar uma antiga" permite escolher uma versão anterior. As duas perguntam onde salvar.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Escolha uma versão anterior do darner.exe, caso a mais recente esteja com problema.
Install an older version ||| Instalar uma versão antiga
Choose a release of darner.exe to download: ||| Escolha uma versão do darner.exe para baixar:
Loading releases... ||| Carregando versões...
Could not load the releases: {0} ||| Não foi possível carregar as versões: {0}
No releases with a darner.exe were found. ||| Nenhuma versão com darner.exe foi encontrada.
{0}  (installed) ||| {0}  (instalada)
Check for updates ||| Verificar atualizações
Checks whether the runner has a newer release. ||| Verifica se o runner tem uma versão mais recente.
2. Play ||| 2. Jogar
Play with Framegen ||| Jogar com Framegen
Starts the downloaded darner.exe. ||| Inicia o darner.exe baixado.
Stop ||| Parar
3. DLSS settings ||| 3. Configurações de DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| As mesmas configurações do menu F1 do jogo, salvas em darner-settings.txt (só estas são alteradas; o resto do arquivo fica como está). Aplicam-se na próxima inicialização.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Para alterar estas configurações, instale o runner Darner e execute o jogo uma vez. O arquivo de configurações é criado automaticamente ao executá-lo.
FRAME GENERATION ||| GERAÇÃO DE QUADROS
FRAME GEN TYPE ||| TIPO DE GERAÇÃO DE QUADROS
FRAME RATE CAP ||| LIMITE DE FPS
CONSOLE ||| CONSOLE
SERIES X PICTURE ||| IMAGEM SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| IMAGEM SERIES S (define o modo DLSS)
DLSS MODEL ||| MODELO DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Um mod que não é deste projeto: geração de quadros DLSS em placas RTX 20 e 30.
FPS at the top ||| FPS no topo
Shows the frame rate at the top of the picture. ||| Mostra a taxa de quadros no topo da imagem.
Stats panel (F3) ||| Painel de estatísticas (F3)
The stats panel in the game. ||| O painel de estatísticas dentro do jogo.
Fullscreen (no border) ||| Tela cheia (sem bordas)
Mouse capture ||| Captura do mouse
Mouse and keyboard ||| Mouse e teclado
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Joga com mouse e teclado (F1 > KEY BINDINGS no jogo altera as teclas).
Keybinds ||| Teclas
Preload shaders (next start only) ||| Pré-carregar shaders (só na próxima inicialização)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Cria todos os shaders antes de o jogo iniciar: demora um pouco, talvez bastante. Feito uma vez, no próximo Jogar com Framegen.
Other settings ||| Outras configurações
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| O restante do menu F1 do jogo: ajustes de imagem, controles e opções de desempenho. Salvo com o mesmo botão Salvar.
Save settings ||| Salvar configurações
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Dica: dentro do jogo, pressione F1 para abrir o menu de configurações do próprio jogo (DLSS, geração de quadros, limite de FPS e mais).
Log ||| Log
Installed: {0} (release {1}) ||| Instalado: {0} (versão {1})
Installed: {0} ||| Instalado: {0}
Not installed yet. Click Install. ||| Ainda não instalado. Clique em Instalar.
Downloading darner.exe... ||| Baixando darner.exe...
Downloading darner.exe... {n0}% ||| Baixando darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Baixando darner.exe... {n0} MB
Install failed: {0} ||| Falha na instalação: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Versão mais recente: {0}. A versão instalada é desconhecida: clique em Instalar para atualizar.
Up to date (release {0}). ||| Em dia (versão {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Há uma atualização disponível ({0} -> {1}). Clique em Instalar para atualizar.
Could not check (offline?). ||| Não foi possível verificar (sem conexão?).
Loaded from {0} ||| Carregado de {0}
Saved. Applies at the next start of darner.exe. ||| Salvo. Aplica-se na próxima inicialização do darner.exe.
Could not save: {0} ||| Não foi possível salvar: {0}
Choose the folder with your game files and exe ||| Escolha a pasta com os arquivos e o exe do jogo
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| O darner.exe precisa ser baixado na pasta onde estão os arquivos do jogo e o exe do jogo (a pasta que contém game_scarlett_master.exe).
Next, choose that folder. ||| Em seguida, escolha essa pasta.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Padrões de mouse e teclado (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Ative "Mouse e teclado" e salve. No jogo, pressione F1 > Key bindings (mouse and keyboard) para alterar as teclas. Elas são salvas em bindings.ini em {0}.
Sensitivity ||| Sensibilidade
Move up ||| Mover para a frente
Move down ||| Mover para trás
Move left ||| Mover para a esquerda
Move right ||| Mover para a direita
Right trigger (RT) ||| Gatilho direito (RT)
Left trigger (LT) ||| Gatilho esquerdo (LT)
Left bumper (LB) ||| Botão superior esquerdo (LB)
Right bumper (RB) ||| Botão superior direito (RB)
Left stick click (LS) ||| Clique do analógico esquerdo (LS)
Right stick click (RS) ||| Clique do analógico direito (RS)
Menu ||| Menu
View ||| View
D-pad up ||| Direcional para cima
D-pad down ||| Direcional para baixo
D-pad left ||| Direcional para a esquerda
D-pad right ||| Direcional para a direita
# ---- port status
Data is fetched live from  ||| Os dados são obtidos ao vivo de
Loading... ||| Carregando...
Refresh ||| Recarregar
Overall progress · closest effort to playable ||| Progresso geral · projeto mais próximo de ser jogável
Top 3 avg: --% ||| Média do top 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Média do top 3: {0}% · Alcançado: {1}
Story progress ||| Progresso da história
Rendering ||| Renderização
Performance ||| Desempenho
Stability ||| Estabilidade
What changed ||| O que mudou
Click any runner to open its GitHub repository in your browser. ||| Clique em qualquer runner para abrir o repositório dele no GitHub no seu navegador.
Open GitHub ↗ ||| Abrir GitHub ↗
Standalone program. Opens its GitHub repository. ||| Programa independente. Abre o repositório dele no GitHub.
Report a test ||| Relatar um teste
Failed to load: {0} ||| Falha ao carregar: {0}
# ---- save and mods
All Victory-based runners support this page. ||| Todos os runners baseados no Victory têm suporte a esta página.
Save folder ||| Pasta de saves
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrada automaticamente: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. O title ID é diferente em cada computador, então o launcher o procura para você. A pasta não pode ser alterada aqui.
Open save folder ||| Abrir pasta de saves
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Ainda não há pasta de saves. Instale o runner Darner e execute o jogo uma vez; a pasta é criada automaticamente.
Only works with the Darner based runner. ||| Funciona apenas com o runner baseado no Darner.
Mods folder ||| Pasta de mods
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. O launcher a cria se não existir. O runner carrega todos os .dll dela na próxima inicialização. A pasta não pode ser alterada aqui.
Open mods folder ||| Abrir pasta de mods
No mods are installed. ||| Nenhum mod instalado.
Installed in the mods folder: {0} ||| Instalados na pasta de mods: {0}
The mods folder could not be created: {0} ||| Não foi possível criar a pasta de mods: {0}
Open folder ||| Abrir pasta
Could not open the folder: {0} ||| Não foi possível abrir a pasta: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configure a pasta do jogo, o caminho do executável, o armazenamento e as atualizações do launcher.
Check for Updates ||| Verificar atualizações
Auto Update: OFF ||| Atualização automática: NÃO
Auto Update: ON ||| Atualização automática: SIM
Current version ||| Versão atual
Current version: v{0} ||| Versão atual: v{0}
Update Now ||| Atualizar agora
Game Folder ||| Pasta do jogo
Select Game Folder ||| Selecionar pasta do jogo
Game Executable ||| Executável do jogo
Select Game Exe ||| Selecionar exe do jogo
Custom Runners ||| Runners personalizados
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Três espaços para seus próprios runners. Informe a URL do repositório do GitHub sem .git no final. Exemplo: https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Configurações recomendadas e opções de inicialização
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| O que o projeto de cada runner recomenda (escolha sua GPU na tela Iniciar) e seus próprios argumentos e variáveis extras para ele. Os seus têm prioridade sobre os recomendados.
Recommended settings ||| Configurações recomendadas
Recommended settings: ON ||| Configurações recomendadas: SIM
Recommended settings: OFF ||| Configurações recomendadas: NÃO
Launch options ||| Opções de inicialização
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGUMENTOS EXTRAS
Added after the runner's own arguments, e.g. --console series-s ||| Adicionados depois dos argumentos do próprio runner, ex.: --console series-s
ENVIRONMENT VARIABLES ||| VARIÁVEIS DE AMBIENTE
Name ||| Nome
Value ||| Valor
Remove ||| Remover
None yet. Add one, or paste a list of NAME=value lines. ||| Nenhuma ainda. Adicione uma ou cole uma lista de linhas NAME=value.
+ Add ||| + Adicionar
Add a variable ||| Adicionar uma variável
Paste list ||| Colar lista
Add NAME=value lines from the clipboard ||| Adiciona linhas NAME=value da área de transferência
Copy list ||| Copiar lista
Copy these variables as NAME=value lines ||| Copia estas variáveis como linhas NAME=value
Remove all ||| Remover todas
Remove every variable for this runner ||| Remove todas as variáveis deste runner
Storage & Cache ||| Armazenamento e cache
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Runners instalados, cache de pipelines / shaders e pastas personalizadas. O Cool Start redefine tudo.
Cool Start (Reset) ||| Cool Start (redefinir)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Exclui todos os runners, o cache e os arquivos locais do Americas Launcher para começar do zero
Refresh Sizes ||| Recalcular tamanhos
Custom Directories ||| Pastas personalizadas
Runners Folder ||| Pasta de runners
Browse... ||| Procurar...
Reset ||| Redefinir
Pipeline Cache ||| Cache de pipelines
Pipeline / Shader Cache ||| Cache de pipelines / shaders
Delete Cache ||| Excluir cache
Installed Runners ||| Runners instalados
Delete ||| Excluir
Review Before Build: OFF ||| Revisar antes de compilar: NÃO
Review Before Build: ON ||| Revisar antes de compilar: SIM
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Divide Instalar / Atualizar em Atualizar código (baixa o runner com o git, sem compilar nem executar nada) e Compilar (compila o código baixado sem atualizá-lo), para que o código novo de um runner possa ser conferido antes de ser compilado.
Select Custom Runners Directory ||| Selecione a pasta de runners personalizada
Select Custom Pipeline / Shader Cache Directory ||| Selecione a pasta personalizada do cache de pipelines / shaders
Select the game folder ||| Selecione a pasta do jogo
Select the game exe (Game.exe) ||| Selecione o exe do jogo (Game.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| As configurações recomendadas ficam desativadas para o Darner (o runner gerencia as próprias configurações).
GPU is set to Off — recommended settings are disabled. ||| A GPU está desativada: as configurações recomendadas ficam desativadas.
This runner has no recommended settings. ||| Este runner não tem configurações recomendadas.
Arguments: {0} ||| Argumentos: {0}
Environment variables: none. ||| Variáveis de ambiente: nenhuma.
Environment variables: ||| Variáveis de ambiente:
No runners are installed yet. Install one on the Launch page first. ||| Ainda não há runners instalados. Instale um primeiro na página Iniciar.
Nothing to paste: copy lines like NAME=value first. ||| Nada para colar: copie antes linhas como NAME=value.
Nothing to copy yet. ||| Ainda não há nada para copiar.
Copied {n0} variable(s) to the clipboard. ||| {n0} variável(is) copiada(s) para a área de transferência.
Could not copy: {0} ||| Não foi possível copiar: {0}
Not saved: {0} ||| Não salvo: {0}
Saved. No launch options. It starts normally. ||| Salvo. Sem opções de inicialização. Inicia normalmente.
No launch options. It starts normally. ||| Sem opções de inicialização. Inicia normalmente.
Saved. {n0} variable(s), arguments: {1}. ||| Salvo. {n0} variável(is), argumentos: {1}.
Saved. {n0} variable(s). ||| Salvo. {n0} variável(is).
{n0} variable(s), arguments: {1}. ||| {n0} variável(is), argumentos: {1}.
{n0} variable(s). ||| {n0} variável(is).
Add a name. ||| Adicione um nome.
A name cannot contain =. ||| Um nome não pode conter =.
This name is already in a row above. ||| Este nome já está em uma linha acima.
# ---- launcher update
No releases published yet (current: v{0}). ||| Nenhuma versão publicada ainda (atual: v{0}).
Update available: {0} (current: v{1}). ||| Atualização disponível: {0} (atual: v{1}).
You are up to date (v{0}). ||| Você está em dia (v{0}).
Latest release: {0} (current: v{1}). ||| Versão mais recente: {0} (atual: v{1}).
Could not check for updates: {0} ||| Não foi possível verificar atualizações: {0}
Update failed: {0} ||| Falha na atualização: {0}
Update {0} found, but its download is not ready yet. ||| Atualização {0} encontrada, mas o download dela ainda não está pronto.
Updating to {0}... the launcher restarts by itself. ||| Atualizando para {0}... o launcher reinicia sozinho.
Updating to {0}: {1} ||| Atualizando para {0}: {1}
Auto Update failed: {0} ||| Falha na atualização automática: {0}
Downloading update... ||| Baixando atualização...
Extracting update... ||| Extraindo atualização...
Restarting launcher... ||| Reiniciando o launcher...
Downloading update... {0}% ||| Baixando atualização... {0}%
Checking the download... ||| Verificando o download...
Installing update... ||| Instalando atualização...
# ---- dialogs
Error ||| Erro
Cool Start (Clean Reset) ||| Cool Start (redefinição completa)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| O Cool Start vai excluir todos os runners instalados (Victory / XCL) e o cache de pipelines/shaders, e redefinir os arquivos locais do Americas Launcher.
Are you sure you want to start fresh? ||| Tem certeza de que deseja começar do zero?
Cool Start complete. All runners and local files have been reset. ||| Cool Start concluído. Todos os runners e arquivos locais foram redefinidos.
Cool Start failed: {0} ||| Falha no Cool Start: {0}
Remove all {n0} environment variable(s) for {1}? ||| Remover todas as {n0} variável(is) de ambiente de {1}?
Remove all variables ||| Remover todas as variáveis
Failed to delete pipeline cache: {0} ||| Não foi possível excluir o cache de pipelines: {0}
Failed to delete {0}: {1} ||| Não foi possível excluir {0}: {1}
No GitHub URL is set for this runner yet. ||| Ainda não há URL do GitHub definida para este runner.
Could not open browser: {0} ||| Não foi possível abrir o navegador: {0}
Before you launch ||| Antes de iniciar
Before the game starts: ||| Antes de o jogo começar:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • A opção Pipeline não existe mais. O jogo já cria o cache enquanto você joga. Na segunda ou terceira vez que jogar, os pipelines já estarão prontos.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • A opção Xbox Series S / X não funciona com alguns runners. Se aparecer uma tela preta ou o jogo travar, tente a outra versão do Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • É recomendável usar as configurações recomendadas de cada runner. Você pode ver quais são e o que fazem em Configurações.
What limits FPS (F2) ||| O que limita os FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Uma linha no topo mostra o que está segurando a taxa de quadros (a placa, a CPU, shaders ainda sendo criados) e o que pode ajudar. F2 a liga ou desliga enquanto você joga.
Controls ||| Controles
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: indicações de controle, ou de teclado quando mouse e teclado estão ativados. Gamepad, DualSense: só controles. Keyboard: o jogo sempre vê o teclado e o mouse.
Vehicle auto-center ||| Centralização automática em veículos
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Sim: o jogo volta a câmera para trás do veículo que você dirige. Não: a câmera fica onde você a virou.
English keyboard ||| Teclado em inglês
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Sim: a janela do jogo usa o layout de teclado em inglês, para que a entrada de outro idioma não capture as teclas.
GPU (part of its name) ||| GPU (parte do nome)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Qual placa de vídeo roda o jogo em um PC com mais de uma. Auto deixa o Windows e o jogo escolherem.
Frame gen paused in movies ||| Geração de quadros pausada em vídeos
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Sim: a geração de quadros pausa enquanto o jogo exibe um vídeo. No mundo aberto, o jogo trabalha com um vídeo em quase todo quadro, então ativar pode deixar a geração de quadros desligada o tempo todo.
Force 3x on RTX 40 (mod) ||| Forçar 3x em RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: geração de quadros DLSS 3x pelo MFG Unlocker (um mod). Sem flip metering na RTX 40: o ritmo é menos uniforme que em 2x. Se a placa entregar menos, fica em 2x. Aplica-se na próxima inicialização.
Light estimate ||| Estimativa de luz
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Luz para lugares que o jogo ilumina com ray tracing, feita sem ele. Mais alto deixa as sombras mais claras. Off: nenhuma, então ambientes internos e sombras ficam mais escuros.
Gray shadow lift ||| Realce de sombras cinza
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Clareia os pixels escuros da cena antes da interface. 0% é desligado, 100% é o realce máximo de cinza. Aplica na hora e salva sem reiniciar.
Neutral probe light ||| Luz neutra de sondas
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Sim: luz cinza simples onde a estimativa de luz não tem nenhuma, em vez de um tom colorido. Sem efeito com ray tracing ligado ou estimativa de luz desligada.
Reflection estimate ||| Estimativa de reflexos
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Sim: os reflexos recebem um substituto do que mostrariam, em vez do céu. Pode pegar cores estranhas: desative se os reflexos parecerem errados.
Fog cap ||| Limite de luz da névoa
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| O máximo de luz que a névoa e a neblina podem ter. Mais baixo evita que a névoa brilhe demais. None: como o jogo a faz.
Ray tracing ||| Ray tracing
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| O ray tracing do jogo: luz, sombras, reflexos. Fica mais bonito, mas é mais lento e exige mais memória da placa. Off: a estimativa de luz o substitui.
Water light ||| Luz da água
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Sim: a água recebe a luz da própria profundidade. Não: a água fica mais escura e azulada, e um pouco mais rápida.
Face relocation and heat haze ||| Realocação de rostos e distorção de calor
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: duas etapas do jogo são puladas, a realocação de rostos e a distorção de calor. Mais rápido, e elas quebravam a imagem em algumas placas. Run: o jogo faz as duas.
Repainted textures ||| Texturas repintadas
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Texturas que o jogo repinta sem avisar são verificadas com esta frequência. Mais vezes mostra as mudanças antes, mas custa tempo. Off: as verificações normais.
Early depth test ||| Teste de profundidade antecipado
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Sim: pixels escondidos atrás de outros são descartados antes de serem coloridos, como no console. Mais rápido. Desativar serve para testes.
Skip big copy-backs ||| Pular cópias de volta grandes
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Sim: o que os shaders escrevem em buffers grandes fica na placa e não é copiado de volta ao PC a cada quadro. Mais rápido. Desative só para testar se falta uma parte da imagem.
Soft views (no cut freezes) ||| Visões suaves (sem travar nos cortes)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Sim: a memória que o jogo mapeia duas vezes é mantida como cópias, e não como visões do Windows, que travavam o jogo nos cortes.
Texture no wait ||| Texturas sem espera
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Sim: uma textura ainda carregando é mostrada com o que já existe, sem esperar. Menos travadas, mas uma textura borrada por um momento.
Relay (speed, triangles) ||| Relay (velocidade, triângulos)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Envia o desenho do jogo para a placa a partir de uma thread nossa. Níveis mais altos são mais rápidos e podem mostrar triângulos quebrados em alguns PCs: reduza se isso acontecer.
Card steps ||| Etapas na placa
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Etapas que esperavam pela placa na CPU são feitas na placa, em ordem. Níveis mais altos são mais rápidos: reduza se a imagem quebrar.
Constants after placed copies ||| Constantes após cópias posicionadas
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Sim: um preenchimento que lê o que uma cópia acabou de escrever o pega da placa, sem esperar. Mais rápido em alguns PCs.
Narrow GPU barriers ||| Barreiras de GPU estreitas
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Sim: as esperas entre trabalhos da GPU cobrem só o que é usado, e não tudo. Pode ser mais rápido. É um teste: desative se a imagem quebrar.
Indirect batch ||| Lote indireto
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Os desenhos que o jogo manda a placa calcular são enviados em lotes. Níveis mais altos agrupam mais: mais rápido. Reduza se partes da imagem sumirem.
Card compares from (KB) ||| Comparação na placa a partir de (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| O menor buffer do jogo cujas mudanças são verificadas na placa em vez da CPU. 64 verifica mais deles lá: menos tempo de CPU, mais memória da placa.
Constants heap in place ||| Heap de constantes no lugar
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Sim: o pequeno heap gráfico do jogo fica na memória da placa, no lugar, e não como cópias. É um teste: desative se a imagem quebrar.
Thin lists ||| Listas finas
Video memory limit ||| Limite de memória de vídeo
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Limita a memória de vídeo que o jogo usa, deixando espaço para outros programas. Um número em MB, no mínimo 2048. Vazio: o limite do Windows.
Clear shader cache ||| Limpar cache de shaders
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Sim: exclui os shaders traduzidos ao iniciar, para que sejam criados de novo. Use se uma atualização quebrar a imagem.
Preload shaders ||| Pré-carregar shaders
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Sim: cria todos os shaders antes de o jogo iniciar. Menos travadas depois, mas uma espera inicial longa.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Sim: as chamadas de desenho do jogo são gravadas nas nossas threads. Costuma ser mais rápido. A geração de quadros precisa disso ou do envio assíncrono.
Join parts ||| Juntar partes
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Quantas partes do trabalho do jogo são enviadas à placa como uma só. 8 envia menos pedaços, porém maiores: menos tempo de CPU.
Async submit (frame gen without thin) ||| Envio assíncrono (geração de quadros sem listas finas)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Sim: o trabalho para a placa é enviado de uma thread nossa, em ordem. Permite que a geração de quadros funcione com as listas finas desativadas.
Controls and display ||| Controles e tela
Frame generation ||| Geração de quadros
Performance (advanced) ||| Desempenho (avançado)
Picture ||| Imagem
Hardware ray tracing ||| Ray tracing por hardware
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Os raios do jogo nos núcleos de ray tracing da placa. Um experimento: no lugar do Ray tracing acima, não junto com ele. Os shaders de ray tracing são traduzidos de novo.
More options ||| Mais opções
Delete darner.exe in folder ||| Excluir darner.exe da pasta
Deletes the darner.exe in the folder you chose. ||| Exclui o darner.exe da pasta que você escolheu.
Stop the game before deleting darner.exe. ||| Pare o jogo antes de excluir o darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Ainda não há darner.exe para excluir. Instale o runner primeiro.
Could not delete darner.exe: {0} ||| Não foi possível excluir o darner.exe: {0}
1. Custom Runner 1 ||| 1. Runner personalizado 1
2. Custom Runner 2 ||| 2. Runner personalizado 2
3. Custom Runner 3 ||| 3. Runner personalizado 3
1. Get FoxHound ||| 1. Obter o FoxHound
1080p to 1440p ||| 1080p a 1440p
1113x626 (Balanced) ||| 1113x626 (Equilibrado)
1280x720 (Quality) ||| 1280x720 (Qualidade)
2. Game Settings ||| 2. Configurações do jogo
3. Settings ||| 3. Configurações
30 (the game) ||| 30 (o jogo)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra desempenho, o mais rápido)
6x (most) ||| 6x (máximo)
960x540 (Performance) ||| 960x540 (Desempenho)
Auto ||| Automático
Auto (by mode) ||| Automático (conforme o modo)
Balanced ||| Equilibrado
DARK AREAS (number, e.g. 0.8) ||| ÁREAS ESCURAS (número, ex.: 0.8)
DISPLAY ||| TELA
DLAA (native) ||| DLAA (nativo)
Default ||| Padrão
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Baixa o foxhound-windows-x64.zip da versão mais recente e o descompacta.
FRAME RATE ||| TAXA DE QUADROS
FSR 3 (older cards) ||| FSR 3 (placas antigas)
Full (default) ||| Completa (padrão)
GAME EXE (game_scarlett_master.exe) ||| EXECUTÁVEL DO JOGO (game_scarlett_master.exe)
Half ||| Metade
High ||| Alta
Install ||| Instalar
LOG (e.g. warn) ||| LOG (ex.: warn)
Launch Game ||| Iniciar jogo
Low ||| Baixa
Medium ||| Média
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Requer reinicialização. As telas de carregamento e a arte dos menus ficam em resolução total em qualquer opção.
None ||| Nenhum
Off ||| Desativado
Open FoxHound ||| Abrir FoxHound
PROCESS PRIORITY ||| PRIORIDADE DO PROCESSO
PROFILE ||| PERFIL
Quality ||| Qualidade
RESOLUTION ||| RESOLUÇÃO
Releases page ||| Página de versões
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Funciona sozinho. Instalar baixa o zip do FoxHound e o descompacta; Abrir FoxHound inicia o Foxhound.exe, que tem a própria janela de configurações (pressione F1 no jogo para as configurações dele).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| PASTA DO STREAMLINE (para DLSS; bin\x64 do SDK Streamline da NVIDIA)
Series S (faster) ||| Series S (mais rápido)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Inicia o Foxhound.exe. As configurações dele (resolução, DLSS, pastas...) ficam na própria janela.
TEXTURE LOADING ||| CARREGAMENTO DE TEXTURAS
TEXTURE QUALITY (lower uses less video memory) ||| QUALIDADE DAS TEXTURAS (mais baixa usa menos memória de vídeo)
Ultra Performance ||| Ultra desempenho
VRAM LIMIT (GB, or auto) ||| LIMITE DE VRAM (GB, ou automático)
WATER (value from launcher.ini) ||| ÁGUA (valor do launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Gravado como está. Use o valor que o seu launcher.ini já tem.
Americas Launcher crashed ||| O Americas Launcher travou
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Ative "Mouse e teclado" e salve. No jogo, pressione F1 > Key bindings (mouse and keyboard) para alterar as teclas.
Could not save: ||| Não foi possível salvar:
Downloading FoxHound... ||| Baixando o FoxHound...
Game exe (game_scarlett_master.exe) ||| Executável do jogo (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Execute o Foxhound.exe uma vez primeiro: o arquivo de configurações é criado nesse momento.
Saved. FoxHound uses them the next time it starts. ||| Salvo. O FoxHound as usará na próxima vez que iniciar.
Streamline folder (bin\x64) ||| Pasta do Streamline (bin\x64)
Unpacking... ||| Descompactando...
The mods folder could not be created: ||| Não foi possível criar a pasta de mods:
Could not check: ||| Não foi possível verificar:
Custom Runner ||| Runner personalizado
Auto Update failed: ||| Falha na atualização automática:
Could not check for updates: ||| Não foi possível verificar atualizações:
Failed to load: ||| Falha ao carregar:
Install failed: ||| Falha na instalação:
Loaded from ||| Carregado de
Update failed: ||| Falha na atualização:
Custom Runner 1 ||| Runner personalizado 1
Custom Runner 2 ||| Runner personalizado 2
Custom Runner 3 ||| Runner personalizado 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Arquivo pronto: «Instalar a última» ou «Instalar uma antiga» baixa o leila.exe. Nada é compilado.
Could not load the FoxHound releases: {0} ||| Não foi possível carregar as versões do FoxHound: {0}
(experimental) ||| (experimental)
(installed) ||| (instalada)
No releases with a foxhound zip were found. ||| Nenhuma versão com o zip do foxhound foi encontrada.
Choose a FoxHound release to download: ||| Escolha uma versão do FoxHound para baixar:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «Instalar a última» baixa o FoxHound estável mais recente. «Instalar uma antiga» permite escolher qualquer versão, inclusive as experimentais.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Baixa o foxhound-windows-x64.zip estável mais recente. Versões experimentais não são usadas.
Pick any FoxHound release, including experimental ones. ||| Escolha qualquer versão do FoxHound, inclusive as experimentais.
Darner Save ||| Salvamentos do Darner
VIctory Based Runners Save ||| Salvamentos dos runners baseados em VIctory
Darner Mods ||| Mods do Darner
VIctory Based Runners Mods ||| Mods dos runners baseados em VIctory
Works with the Victory based runners. ||| Funciona com os runners baseados em Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Ainda não há pasta de salvamentos. Execute um runner baseado em Victory uma vez; a pasta é criada automaticamente.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrada automaticamente: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. O title ID é diferente em cada computador, por isso o launcher o procura para você. A pasta não pode ser alterada aqui.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. O launcher a cria se estiver faltando. A pasta não pode ser alterada aqui.
Recommended Runners for now ||| Runners recomendados por enquanto
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Auto Mod Installer ||| Instalador automático de mods
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Check for updates ||| Verificar atualizações
Delete ||| Apagar
Clear all mods ||| Limpar todos os mods
Darner Mods Folder ||| Pasta de mods do Darner
VIctory Based Runners Mods Folder ||| Pasta de mods dos runners baseados em VIctory
Not installed for any runner. ||| Não instalado para nenhum runner.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Aviso: os mods listados aqui são de responsabilidade de seus autores. Verifique você mesmo a página do GitHub e confirme que confia em um mod antes de instalá-lo ou atualizá-lo. Este launcher não verifica a segurança deles.
Working... ||| Trabalhando...
Check manually added exe ||| Verificar o exe adicionado manualmente
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Escolha um darner.exe que você mesmo colocou. Ele conta como baixado; a versão aparece como desconhecida.
Delete everything about darner ||| Apagar tudo sobre o Darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| Apaga darner.exe e a pasta darner em %LOCALAPPDATA% (configurações, cache, arquivos NVIDIA, saves).
Stop the game before deleting darner. ||| Feche o jogo antes de apagar o darner.
There is nothing to delete yet. Install the runner first. ||| Ainda não há nada para apagar. Instale o runner primeiro.
Wait until darner has finished. ||| Aguarde o darner terminar.
Choose the darner.exe you added yourself ||| Escolha o darner.exe que você adicionou
The file must be darner.exe. ||| O arquivo deve ser darner.exe.
Checking darner.exe against all releases... ||| Verificando darner.exe com todas as versões...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe definido. Observação: game_scarlett_master.exe não foi encontrado nessa pasta; o darner precisa estar na pasta do jogo.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| Ligado
On + Boost ||| Ligado + Boost
UPSCALE ||| UPSCALE
SERIES X INPUT (sets the DLSS mode) ||| ENTRADA SERIES X (define o modo DLSS)
SERIES S INPUT (sets the DLSS mode) ||| ENTRADA SERIES S (define o modo DLSS)
SERIES X OUTPUT ||| SAÍDA SERIES X
SERIES S OUTPUT ||| SAÍDA SERIES S
Off (no DLSS) ||| Desligado (sem DLSS)
Off (no DLSS): 1280x720 ||| Desligado (sem DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (não suportado no Series S)
Quality: 1280x720 ||| Qualidade: 1280x720
Balanced: 1113x626 ||| Equilibrado: 1113x626
Performance: 960x540 ||| Desempenho: 960x540
Ultra Performance: 640x360 ||| Ultra desempenho: 640x360
1920x1080 (the game's) ||| 1920x1080 (o do jogo)
2560x1440 (experimental) ||| 2560x1440 (experimental)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (experimental, placas de 8 GB podem ficar sem memória)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Precisa de DLSS ativado, ou FSR 4 como tipo de geração de quadros.
Get NVIDIA DLSS files ||| Obter arquivos NVIDIA DLSS
Get AMD FSR files ||| Obter arquivos AMD FSR
Open darner-settings.txt ||| Abrir darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| Pré-carrega os shaders uma vez, só para esta inicialização, e depois abre o jogo.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| Downloads: cada botão abre uma janela que executa o comando do Darner (darner get-dlss ou darner get-fsr) e fica aberta até você fechá-la.
Pipeline / shared cache for Darner ||| Cache de pipeline / compartilhado do Darner
Storage & Cache ||| Armazenamento e cache
Auto Save ||| Salvamento automático
Re-Save ||| Restaurar salvamento
Darner Save folder ||| Pasta de salvamentos do Darner
VIctory Based Runners Save folder ||| Pasta de salvamentos dos runners baseados em VIctory
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| Salvamentos da pasta saves do repositório do GitHub. Instalar coloca o salvamento escolhido no Darner, nos runners baseados em VIctory ou em ambos.
Controls and display ||| Controles e tela
Performance (advanced) ||| Desempenho (avançado)
FPS and stats position ||| Posição de FPS e estatísticas
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| O canto onde ficam a linha de FPS e o painel de estatísticas. Escolha um que não cubra os indicadores do jogo, como a vida (canto superior esquerdo) ou dinheiro e munição (canto superior direito).
Top left ||| Canto superior esquerdo
Top right ||| Canto superior direito
Bottom left ||| Canto inferior esquerdo
Bottom right ||| Canto inferior direito
Stats panel transparency ||| Transparência do painel de estatísticas
How see-through the stats panel is. ||| O quanto o painel de estatísticas é transparente.
HDR (turn on Windows HDR first) ||| HDR (ative primeiro o HDR do Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Ligado: o jogo renderiza HDR conforme o brilho da tela. Desligado: SDR, como antes.
Map key speed ||| Velocidade das teclas no mapa
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Quanto as teclas empurram o analógico no mapa e nos menus, então o WASD move a seleção mais devagar. 1 é a velocidade total do jogo. As teclas a pé não mudam.
0.5 (default) ||| 0,5 (padrão)
1 (full) ||| 1 (total)
Skip intro videos ||| Pular vídeos de introdução
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Ligado: pula os logotipos e vídeos de introdução no início. Os vídeos durante o jogo continuam sendo reproduzidos.
Sharpen amount ||| Quantidade de nitidez
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Deixa mais nítida a imagem que o DLSS gera, antes de desenhar a interface. Valor maior é mais nítido. Somente com DLSS ligado.
Sharpener ||| Sharpener
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS segue as bordas. CAS também deixa nítidas as texturas finas. CAS só funciona com imagem de cor de 8 bits; caso contrário, NIS.
Texture LOD bias ||| Viés de LOD de texturas
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Um viés de nível de detalhe de textura somado aos amostradores do jogo. OFF é o valor do próprio jogo.
AUTO (DLSS) ||| AUTO (DLSS)
AUTO SOFT ||| AUTO SUAVE
Card reads game memory ||| A placa lê a memória do jogo
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Ligado: a placa lê partes da memória do jogo onde elas estão, sem copiar. Menos memória do PC. Pode ser mais lento ou não funcionar com todas as placas. Desligado: cópias, como antes.
Off (copies) ||| Desligado (cópias)
Part ||| Parcial
Part and buffers ||| Parcial e buffers
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| Instalar worldsmith.dll em:
Choose at least one runner. ||| Escolha pelo menos um runner.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| AVISO: este aviso vale para TODOS os mods desta lista. Os mods são de responsabilidade de seus autores. Verifique você mesmo a página do GitHub de cada mod e confirme que confia nele antes de instalá-lo.
1. Get ReVIctory ||| 1. Obter ReVIctory
Launch ReVIctory ||| Iniciar ReVIctory
Running... ||| Em execução...
Choose a ReVIctory release to download: ||| Escolha uma versão do ReVIctory para baixar:
Install downloads victory.exe into your Game Folder (set in Settings). Launch ReVIctory starts it; Stop ends it. ||| Install baixa o victory.exe na sua Pasta do jogo (em Configurações). Launch ReVIctory o inicia; Stop o encerra.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Defina primeiro a Pasta do jogo em Configurações. O victory.exe será baixado nela.
Delete victory.exe in folder ||| Excluir victory.exe na pasta
Delete everything about ReVIctory ||| Excluir tudo sobre o ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| PROPORÇÃO (imagem 1440p Series X)
""";
}
