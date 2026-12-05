// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Services;

// English text ||| Simplified Chinese text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string ZhData = """
- New Update available ||| - 有新的更新可用
Minimize ||| 最小化
Maximize / Restore ||| 最大化 / 还原
Close ||| 关闭
Github Page ||| GitHub 页面
Home ||| 主页
Launch ||| 启动
Save ||| 存档
Mods ||| 模组
Port Status ||| 移植进度
Runners ||| 运行器
Settings ||| 设置
Language ||| 语言
A new launcher update is available ||| 启动器有新版本可用
Questions & Requests? ||| 有问题与建议？
Click here ||| 点击这里
Rename this runner ||| 重命名此运行器
Launch options for this runner ||| 此运行器的启动选项
Runner Status ||| 运行器状态
Please select a runner ||| 请选择运行器
Runner Settings ||| 运行器设置
GPU: Off ||| GPU：关闭
Console: OFF ||| 主机：关闭
Console: N/A ||| 主机：不适用
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| 选择你的显卡（AMD、Nvidia 或关闭）。关闭时，推荐设置将被禁用。
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| 点击可在此运行器的 Xbox Series X、Xbox Series S 和关闭之间循环切换。
↻  Update Source ||| ↻  更新源码
Download or update the runner's source with git. Nothing is built or run. ||| 使用 git 下载或更新运行器的源码。不会构建或运行任何内容。
Install / Update ||| 安装 / 更新
⚙  Build ||| ⚙  构建
Build the source that is already downloaded. The source is not updated. ||| 构建已下载的源码。不会更新源码。
▶  Launch Game ||| ▶  启动游戏
Emulator version: - ||| 模拟器版本：-
Emulator version: not installed ||| 模拟器版本：未安装
Emulator version: unknown ||| 模拟器版本：未知
Emulator version: {0} ||| 模拟器版本：{0}
Source: {0} · not built yet ||| 源码：{0} · 尚未构建
Source: {0} · built: {1} ||| 源码：{0} · 已构建：{1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| 尚未选择游戏文件夹和游戏可执行文件。请在设置中选择。
Send ||| 发送
Git is unavailable ||| Git 不可用
Downloaded, not built ||| 已下载，未构建
Not installed ||| 未安装
Checking for updates... ||| 正在检查更新...
Source newer than build ||| 源码比构建版本新
Up to date ||| 已是最新
New update available ||| 有新的更新可用
Could not check for updates ||| 无法检查更新
Best with Both ||| 最佳搭配：两者
Best with AMD ||| 最佳搭配：AMD
Best with Nvidia ||| 最佳搭配：Nvidia
Best with Unknown ||| 最佳搭配：未知
Custom GitHub Repository ||| 自定义 GitHub 仓库
Green: Runner is installed and up to date. ||| 绿色：运行器已安装且为最新。
Red: Runner repository was deleted or is no longer working. ||| 红色：运行器仓库已被删除或已失效。
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| 黄色：上游有新源码（更新源码），或已下载但尚未构建（构建）。
Yellow: Runner is installed, but an update is available. ||| 黄色：运行器已安装，但有可用更新。
Black: Runner is not built yet. ||| 黑色：运行器尚未构建。
Black: Runner is not installed yet. ||| 黑色：运行器尚未安装。
Welcome to Americas Launcher ||| 欢迎使用 Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| 安装一个运行器，选择你的设置，然后启动你自己的游戏副本。本启动器永久免费。
Quick Play ||| 快速开始
Start setup ||| 开始配置
Check Update ||| 检查更新
Build ||| 构建
Play ||| 开始游戏
Update ||| 更新
Quick Play settings ||| 快速开始设置
Change Settings ||| 更改设置
New Setup ||| 新建配置
Delete Setup ||| 删除配置
Planned / Future Updates ||| 计划 / 未来更新
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  更多启动器语言将陆续添加（英语、俄语、西班牙语、法语、土耳其语、波兰语、葡萄牙语和简体中文已可用）。
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  将加入 Kelvaroq 运行器。它仍由其开发者制作中，发布后会加入这里。
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  将支持运行器更新，启动器也会随之保持最新。
Release Notes ||| 更新日志
Buy me a coffee ||| 请我喝杯咖啡
Runner: {0}. Check Update, Build, then Play. ||| 运行器：{0}。请依次检查更新、构建，然后开始游戏。
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| 只需配置一次：选择运行器及其设置。之后只需检查更新、构建和开始游戏。
Darner has nothing to build: Update downloads darner.exe. ||| Darner 无需构建：更新会直接下载 darner.exe。
Setup saved. Press Check Update. ||| 配置已保存。请按检查更新。
Checking... ||| 正在检查...
darner.exe is not downloaded yet. Press Update. ||| darner.exe 尚未下载。请按更新。
A new release is available ({0}). Press Update. ||| 有新版本可用（{0}）。请按更新。
A new release is available. Press Update. ||| 有新版本可用。请按更新。
Up to date. ||| 已是最新。
Not installed yet. Press Update to download it, then Build. ||| 尚未安装。请按更新下载，然后构建。
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| 此自定义运行器还没有 GitHub 网址。请使用齿轮 > 更改设置。
Could not read the latest release. ||| 无法读取最新版本。
Could not check (offline or git missing). ||| 无法检查（离线或缺少 git）。
Could not check: {0} ||| 无法检查：{0}
Rename runner ||| 重命名运行器
Name for this Custom Runner: ||| 此自定义运行器的名称：
OK ||| 确定
Cancel ||| 取消
Next ||| 下一步
1. Choose the runner for Quick Play: ||| 1. 选择用于快速开始的运行器：
Darner: DLSS settings ||| Darner：DLSS 设置
{0}: Custom Runner settings ||| {0}：自定义运行器设置
{0}: Recommended settings & Launch options ||| {0}：推荐设置与启动选项
Save and finish setup ||| 保存并完成配置
Save and close ||| 保存并关闭
Enter the GitHub URL of this Custom Runner first. ||| 请先输入此自定义运行器的 GitHub 网址。
Delete the Quick Play setup? Installed runners and their settings are kept. ||| 删除快速开始配置？已安装的运行器及其设置会保留。
Start a new setup? It replaces the current one. ||| 开始新的配置？它将替换当前配置。
  by TrustNo1-Coder |||   作者：TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| 原为 Nvidia - VIctory：已更名为 Darner，但运行方式不变。搭配 Nvidia 效果最佳。安装会从 git.gtahub.st 上的 Darner 发布页下载最新的 darner.exe；使用帧生成开始游戏会启动它并在下方显示日志。
1. Get the runner ||| 1. 获取运行器
Install ▾ ||| 安装 ▾
Install last ||| 安装最新版
Install old ||| 安装旧版
Downloads the newest darner.exe. ||| 下载最新的 darner.exe。
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| 安装最新版会下载最新的 darner.exe。安装旧版可选择较早的版本。两者都会询问保存位置。
Pick an earlier release of darner.exe, for when the newest one is broken. ||| 选择较早的 darner.exe 版本，用于最新版出现问题时。
Install an older version ||| 安装旧版本
Choose a release of darner.exe to download: ||| 选择要下载的 darner.exe 版本：
Loading releases... ||| 正在加载版本列表...
Could not load the releases: {0} ||| 无法加载版本列表：{0}
No releases with a darner.exe were found. ||| 未找到包含 darner.exe 的版本。
{0}  (installed) ||| {0}  （已安装）
Check for Updates ||| 检查更新
Checks whether the runner has a newer release. ||| 检查运行器是否有更新的版本。
2. Play ||| 2. 开始游戏
Play with Framegen ||| 使用帧生成开始游戏
Starts the downloaded darner.exe. ||| 启动已下载的 darner.exe。
Stop ||| 停止
3. DLSS settings ||| 3. DLSS 设置
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| 与游戏内 F1 菜单相同的设置，保存到 darner-settings.txt（只修改这些项，文件其余内容保持不变）。在下次启动时生效。
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| 要更改这些设置，请安装 Darner 运行器并运行一次游戏。运行时设置文件会自动创建。
Frame generation ||| 帧生成
FRAME GEN TYPE ||| 帧生成类型
FRAME RATE CAP ||| 帧率上限
CONSOLE ||| 主机模式
SERIES X PICTURE ||| Series X 画面
SERIES S PICTURE (sets the DLSS mode) ||| Series S 画面（设置 DLSS 模式）
DLSS MODEL ||| DLSS 模型
MFG Unlocker (mod, RTX 20/30) ||| 多帧生成（MFG）解锁器（模组，RTX 20/30）
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| 非本项目提供的模组：在 RTX 20/30 系列显卡上启用 DLSS 帧生成。
FPS at the top ||| 顶部显示帧率
Shows the frame rate at the top of the picture. ||| 在画面顶部显示帧率。
Stats panel (F3) ||| 统计面板（F3）
The stats panel in the game. ||| 游戏内的统计面板。
Fullscreen (no border) ||| 全屏（无边框）
Mouse capture ||| 鼠标捕获
Mouse and keyboard ||| 鼠标和键盘
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| 使用鼠标和键盘游玩（游戏内 F1 > 按键绑定可更改按键）。
Keybinds ||| 按键绑定
Preload shaders (next start only) ||| 预加载着色器（仅下次启动）
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| 在游戏启动前生成所有着色器：需要一些时间，可能很久。仅在下次使用帧生成开始游戏时执行一次。
Other settings ||| 其他设置
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| 游戏 F1 菜单的其余部分：画面微调、控制方式和性能开关，使用同一个“保存设置”按钮保存。
Save settings ||| 保存设置
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| 提示：进入游戏后，按 F1 打开游戏自身的设置菜单（DLSS、帧生成、帧率上限等）。
Log ||| 日志
Installed: {0} (release {1}) ||| 已安装：{0}（版本 {1}）
Installed: {0} ||| 已安装：{0}
Not installed yet. Click Install. ||| 尚未安装。请点击安装。
Downloading darner.exe... ||| 正在下载 darner.exe...
Downloading darner.exe... {n0}% ||| 正在下载 darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| 正在下载 darner.exe... {n0} MB
Install failed: {0} ||| 安装失败：{0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| 最新版本：{0}。已安装版本未知：点击安装以更新。
Up to date (release {0}). ||| 已是最新（版本 {0}）。
An update is available ({0} -> {1}). Click Install to update. ||| 有可用更新（{0} -> {1}）。点击安装以更新。
Could not check (offline?). ||| 无法检查（离线？）。
Loaded from {0} ||| 已从 {0} 加载
Saved. Applies at the next start of darner.exe. ||| 已保存。在下次启动 darner.exe 时生效。
Could not save: {0} ||| 无法保存：{0}
Choose the folder with your game files and exe ||| 选择包含游戏文件和可执行文件的文件夹
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe 必须下载到包含游戏文件和游戏可执行文件的文件夹（即包含 game_scarlett_master.exe 的文件夹）。
Next, choose that folder. ||| 接下来，选择该文件夹。
Mouse and keyboard defaults (Darner) ||| 鼠标和键盘默认值（Darner）
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| 开启“鼠标和键盘”并保存。在游戏内按 F1 > 按键绑定（鼠标和键盘）更改按键。按键保存在 {0} 的 bindings.ini 中。
Sensitivity ||| 灵敏度
Move up ||| 向上移动
Move down ||| 向下移动
Move left ||| 向左移动
Move right ||| 向右移动
Right trigger (RT) ||| 右扳机（RT）
Left trigger (LT) ||| 左扳机（LT）
Left bumper (LB) ||| 左肩键（LB）
Right bumper (RB) ||| 右肩键（RB）
Left stick click (LS) ||| 左摇杆按下（LS）
Right stick click (RS) ||| 右摇杆按下（RS）
Menu ||| 菜单
View ||| 视图
D-pad up ||| 方向键上
D-pad down ||| 方向键下
D-pad left ||| 方向键左
D-pad right ||| 方向键右
Data is fetched live from  ||| 数据实时获取自 
Loading... ||| 正在加载...
Refresh ||| 刷新
Overall progress · closest effort to playable ||| 总体进度 · 最接近可玩程度
Top 3 avg: --% ||| 前 3 平均：--%
Top 3 avg: {0}% · Reached: {1} ||| 前 3 平均：{0}% · 已达成：{1}
Story progress ||| 剧情进度
Rendering ||| 渲染
Performance ||| 性能
Stability ||| 稳定性
What changed ||| 更新内容
Click any runner to open its GitHub repository in your browser. ||| 点击任意运行器，在浏览器中打开其 GitHub 仓库。
Open GitHub ↗ ||| 打开 GitHub ↗
Standalone program. Opens its GitHub repository. ||| 独立程序。打开其 GitHub 仓库。
Report a test ||| 报告测试结果
Failed to load: {0} ||| 加载失败：{0}
All Victory-based runners support this page. ||| 所有基于 Victory 的运行器都支持此页面。
Save folder ||| 存档文件夹
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自动查找：%LOCALAPPDATA%\darner\data\<TITLE_ID>\saves。每台电脑的标题 ID 不同，因此启动器会为你查找。此处无法更改文件夹。
Open save folder ||| 打开存档文件夹
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| 还没有存档文件夹。请安装 Darner 运行器并运行一次游戏；文件夹会自动创建。
Only works with the Darner based runner. ||| 仅适用于基于 Darner 的运行器。
Mods folder ||| 模组文件夹
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods。若不存在，启动器会创建它。运行器会在下次启动时加载其中的每个 .dll。此处无法更改文件夹。
Open mods folder ||| 打开模组文件夹
No mods are installed. ||| 未安装任何模组。
Installed in the mods folder: {0} ||| 模组文件夹中已安装：{0}
The mods folder could not be created: {0} ||| 无法创建模组文件夹：{0}
Open folder ||| 打开文件夹
Could not open the folder: {0} ||| 无法打开文件夹：{0}
Configure your game directory, executable path, storage, and launcher updates. ||| 配置游戏目录、可执行文件路径、存储和启动器更新。
Auto Update: OFF ||| 自动更新：关闭
Auto Update: ON ||| 自动更新：开启
Current version ||| 当前版本
Current version: v{0} ||| 当前版本：v{0}
Update Now ||| 立即更新
Game Folder ||| 游戏文件夹
Select Game Folder ||| 选择游戏文件夹
Game Executable ||| 游戏可执行文件
Select Game Exe ||| 选择游戏可执行文件
Custom Runners ||| 自定义运行器
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| 三个自定义运行器槽位。输入 GitHub 仓库网址，末尾不要带 .git。示例：https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| 推荐设置与启动选项
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| 各运行器项目推荐的设置（在启动页面选择你的 GPU），以及你自己为其添加的额外参数和变量。你的设置优先于推荐设置。
Recommended settings ||| 推荐设置
Recommended settings: ON ||| 推荐设置：开启
Recommended settings: OFF ||| 推荐设置：关闭
Launch options ||| 启动选项
RUNNER ||| 运行器
EXTRA ARGUMENTS ||| 额外参数
Added after the runner's own arguments, e.g. --console series-s ||| 添加在运行器自身参数之后，例如 --console series-s
ENVIRONMENT VARIABLES ||| 环境变量
Name ||| 名称
Value ||| 值
Remove ||| 移除
None yet. Add one, or paste a list of NAME=value lines. ||| 还没有。添加一个，或粘贴多行 NAME=value 列表。
+ Add ||| + 添加
Add a variable ||| 添加变量
Paste list ||| 粘贴列表
Add NAME=value lines from the clipboard ||| 从剪贴板添加 NAME=value 行
Copy list ||| 复制列表
Copy these variables as NAME=value lines ||| 将这些变量复制为 NAME=value 行
Remove all ||| 全部移除
Remove every variable for this runner ||| 移除此运行器的所有变量
Storage & Cache ||| 存储与缓存
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| 已安装的运行器、管线 / 着色器缓存和自定义文件夹。酷启会重置所有内容。
Cool Start (Reset) ||| 酷启（重置）
Delete all runners, cache, and Americas Launcher local files to start fresh ||| 删除所有运行器、缓存和 Americas Launcher 本地文件，以全新状态开始
Refresh Sizes ||| 刷新大小
Custom Directories ||| 自定义目录
Runners Folder ||| 运行器文件夹
Browse... ||| 浏览...
Reset ||| 重置
Pipeline Cache ||| 管线缓存
Pipeline / Shader Cache ||| 管线 / 着色器缓存
Delete Cache ||| 删除缓存
Installed Runners ||| 已安装的运行器
Delete ||| 删除
Review Before Build: OFF ||| 构建前审查：关闭
Review Before Build: ON ||| 构建前审查：开启
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| 将安装 / 更新拆分为“更新源码”（用 git 下载运行器，不构建也不运行）和“构建”（构建已下载的源码，不更新），以便在构建前检查运行器的新代码。
Select Custom Runners Directory ||| 选择自定义运行器目录
Select Custom Pipeline / Shader Cache Directory ||| 选择自定义管线 / 着色器缓存目录
Select the game folder ||| 选择游戏文件夹
Select the game exe (Game.exe) ||| 选择游戏可执行文件（Game.exe）
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Darner 的推荐设置已禁用（运行器自行管理设置）。
GPU is set to Off — recommended settings are disabled. ||| GPU 已设为关闭——推荐设置已禁用。
This runner has no recommended settings. ||| 此运行器没有推荐设置。
Arguments: {0} ||| 参数：{0}
Environment variables: none. ||| 环境变量：无。
Environment variables: ||| 环境变量：
No runners are installed yet. Install one on the Launch page first. ||| 尚未安装任何运行器。请先在启动页面安装一个。
Nothing to paste: copy lines like NAME=value first. ||| 没有可粘贴的内容：请先复制 NAME=value 格式的行。
Nothing to copy yet. ||| 还没有可复制的内容。
Copied {n0} variable(s) to the clipboard. ||| 已将 {n0} 个变量复制到剪贴板。
Could not copy: {0} ||| 无法复制：{0}
Not saved: {0} ||| 未保存：{0}
Saved. No launch options. It starts normally. ||| 已保存。没有启动选项。将正常启动。
No launch options. It starts normally. ||| 没有启动选项。将正常启动。
Saved. {n0} variable(s), arguments: {1}. ||| 已保存。{n0} 个变量，参数：{1}。
Saved. {n0} variable(s). ||| 已保存。{n0} 个变量。
{n0} variable(s), arguments: {1}. ||| {n0} 个变量，参数：{1}。
{n0} variable(s). ||| {n0} 个变量。
Add a name. ||| 请输入名称。
A name cannot contain =. ||| 名称不能包含 =。
This name is already in a row above. ||| 该名称已在上方某行中存在。
No releases published yet (current: v{0}). ||| 尚未发布任何版本（当前：v{0}）。
Update available: {0} (current: v{1}). ||| 有可用更新：{0}（当前：v{1}）。
You are up to date (v{0}). ||| 已是最新（v{0}）。
Latest release: {0} (current: v{1}). ||| 最新版本：{0}（当前：v{1}）。
Could not check for updates: {0} ||| 无法检查更新：{0}
Update failed: {0} ||| 更新失败：{0}
Update {0} found, but its download is not ready yet. ||| 发现更新 {0}，但其下载尚未准备好。
Updating to {0}... the launcher restarts by itself. ||| 正在更新到 {0}... 启动器会自动重启。
Updating to {0}: {1} ||| 正在更新到 {0}：{1}
Auto Update failed: {0} ||| 自动更新失败：{0}
Downloading update... ||| 正在下载更新...
Extracting update... ||| 正在解压更新...
Restarting launcher... ||| 正在重启启动器...
Error ||| 错误
Cool Start (Clean Reset) ||| 酷启（完全重置）
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| 酷启将删除所有已安装的运行器（Victory / XCL）、管线/着色器缓存，并重置 Americas Launcher 本地文件。
Are you sure you want to start fresh? ||| 确定要重新开始吗？
Cool Start complete. All runners and local files have been reset. ||| 酷启完成。所有运行器和本地文件已重置。
Cool Start failed: {0} ||| 酷启失败：{0}
Remove all {n0} environment variable(s) for {1}? ||| 要移除 {n0} 个环境变量（{1}）吗？
Remove all variables ||| 移除所有变量
Failed to delete pipeline cache: {0} ||| 删除管线缓存失败：{0}
Failed to delete {0}: {1} ||| 删除 {0} 失败：{1}
No GitHub URL is set for this runner yet. ||| 此运行器尚未设置 GitHub 网址。
Could not open browser: {0} ||| 无法打开浏览器：{0}
Before you launch ||| 启动之前
Before the game starts: ||| 游戏开始前：
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • 管线选项已不存在。游戏会在游玩时自行收集缓存。到第二次或第三次游玩时，管线就已构建完成。
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • Xbox Series S / X 选项在某些运行器上无效。如果出现黑屏或崩溃，请尝试另一个 Xbox Series 版本。
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • 建议使用各运行器的推荐设置。可在设置中查看推荐设置及其作用。
What limits FPS (F2) ||| 帧率瓶颈提示（F2）
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| 屏幕顶部会显示当前限制帧率的因素（显卡、CPU、仍在编译的着色器）以及可尝试的优化方向；游戏中按 F2 开关。
Controls ||| 控制方式
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| 自动：根据当前输入设备显示手柄或键鼠提示。手柄 / DualSense：只显示手柄提示。键盘：游戏始终接收键盘和鼠标输入。
Vehicle auto-center ||| 载具镜头自动回正
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| 开启：驾驶载具时，镜头会自动摆回车尾方向。关闭：镜头停在你转动到的位置。
English keyboard ||| 英文键盘布局
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| 开启：游戏窗口使用英文键盘布局，避免其他输入法截获按键。
GPU (part of its name) ||| 显卡（名称片段）
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| 多显卡电脑上指定由哪块显卡运行游戏。自动：交给 Windows 和游戏选择。
Frame gen paused in movies ||| 过场动画暂停帧生成
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| 开启：播放过场动画时暂停帧生成。由于世界场景中几乎每帧都在处理类似过场的数据，开启后可能导致帧生成长时间无法启用。
Force 3x on RTX 40 (mod) ||| RTX 40 强制 3 倍帧生成（模组）
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40 显卡通过 MFG 解锁器（模组）实现 3 倍 DLSS 帧生成。RTX 40 不支持翻转计量，帧节奏不如 2 倍均匀；显卡性能不足时会回退到 2 倍。下次启动生效。
Light estimate ||| 光照估算
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| 为开启光线追踪的区域生成替代光照，数值越高阴影处越亮。关闭：不生成替代光照，房间和阴影会更暗。
Gray shadow lift ||| 暗部阴影提亮
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| 在界面绘制前提亮画面中的暗部像素。0% 关闭，100% 为最大提亮幅度；实时生效，无需重启。
Neutral probe light ||| 中性补光
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| 开启：光照估算没有光照时，用纯灰色光代替带色偏的光。开启光线追踪或关闭光照估算时无效。
Reflection estimate ||| 反射估算
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| 开启：用替代内容代替天空反射。可能出现颜色异常；反射不正确时请关闭。
Fog cap ||| 雾气亮度上限
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| 雾和霾允许的最大亮度。数值越低，雾气越不容易过亮；无：保持游戏默认。
Ray tracing ||| 光线追踪
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| 游戏的光线追踪：光照、阴影、反射。画质最好，但速度较慢且占用更多显存。关闭：由光照估算替代。
Water light ||| 水面光照
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| 开启：水面会根据自身深度获得光照。关闭：水面更暗、更蓝，速度略快。
Face relocation and heat haze ||| 面部重定位与热浪
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| 省略：跳过游戏的两个后处理步骤——面部重定位与热浪扭曲。速度更快，但部分显卡上会破坏画面。运行：执行这两个步骤。
Repainted textures ||| 纹理重绘检测
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| 检查游戏静默重绘纹理的频率。频率越高，变化显示越及时，但更耗时；关闭：使用默认检查频率。
Early depth test ||| 提前深度测试
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| 开启：被其他物体遮挡的像素在着色前就被剔除，与主机版一致，速度更快。关闭仅用于测试。
Skip big copy-backs ||| 跳过大缓冲回读
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| 开启：着色器写入大缓冲的内容留在显卡上，不再每帧回读到内存，速度更快。仅在排查画面缺失时关闭。
Soft views (no cut freezes) ||| 软视图（过场不卡死）
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| 开启：游戏重复映射的内存保存为副本，而不是窗口视图；窗口视图曾导致过场动画卡死。
Texture no wait ||| 纹理异步加载
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| 开启：仍在加载的纹理先显示已有内容，不阻塞等待，可减少卡顿；纹理可能短暂模糊。
Relay (speed, triangles) ||| 绘制中继（提速，可能三角形异常）
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| 用独立线程把游戏的绘制指令提交给显卡。级别越高越快，但部分电脑可能出现三角形破损；出现异常时调低。
Card steps ||| GPU 端步骤
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| 原本在 CPU 上等待显卡的步骤改为在显卡上按顺序执行。级别越高越快；画面异常时调低。
Constants after placed copies ||| 副本写入后常量直读
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| 开启：填充操作读取刚写入副本的数据时直接从显卡读取，不再等待。部分电脑上更快。
Narrow GPU barriers ||| 精简 GPU 同步屏障
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| 开启：GPU 任务之间的等待只覆盖实际用到的资源，而不是全部。可能更快；属于试验项，画面异常时关闭。
Indirect batch ||| 间接绘制批处理
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| 由显卡计算的绘制指令会分批提交。级别越高批处理越多、速度越快；画面缺失时调低。
Card compares from (KB) ||| GPU 端变更检测阈值（KB）
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| 改为在显卡上检测变化的最小缓冲大小。64 表示更多缓冲交给显卡检测：减少 CPU 占用，但增加显存占用。
Constants heap in place ||| 常量堆原地驻留
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| 开启：游戏的小型图形常量堆直接驻留在显存中，而不是创建副本。属于试验项，画面异常时关闭。
Thin lists ||| 精简绘制列表
Video memory limit ||| 显存上限
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| 限制游戏可用的显存，为其他程序留出空间。输入 MB 数值，至少 2048；留空则使用 Windows 的默认预算。
Clear shader cache ||| 清除着色器缓存
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| 开启：启动时删除已转换的着色器并重新构建。更新导致画面异常后使用。
Preload shaders ||| 预加载着色器
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| 开启：在游戏启动前编译全部着色器。之后卡顿更少，但首次启动等待较久。
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| 开启：游戏的绘制调用记录在独立线程上，通常更快。帧生成需要它，或改用异步提交。
Join parts ||| 合并提交批次
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| 把多少份游戏工作合并为一次提交给显卡。8 表示更少、更大的批次：减少 CPU 占用。
Async submit (frame gen without thin) ||| 异步提交（无需精简列表的帧生成）
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| 开启：发往显卡的工作由独立线程按顺序提交。可在关闭精简绘制列表时启用帧生成。
Controls and display ||| 控制与显示
Performance (advanced) ||| 性能（高级）
Picture ||| 画面
Hardware ray tracing ||| 硬件光线追踪
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| 使用显卡的光线追踪核心处理游戏光线。试验项：替代上方的光线追踪，不能同时使用。光线追踪着色器会重新转换。
More options ||| 更多选项
Delete darner.exe in folder ||| 删除文件夹中的 darner.exe
Deletes the darner.exe in the folder you chose. ||| 删除你所选文件夹中的 darner.exe。
Stop the game before deleting darner.exe. ||| 删除 darner.exe 前请先停止游戏。
There is no darner.exe to delete yet. Install the runner first. ||| 还没有可删除的 darner.exe。请先安装运行器。
Could not delete darner.exe: {0} ||| 无法删除 darner.exe：{0}
1. Custom Runner 1 ||| 1. 自定义运行器 1
2. Custom Runner 2 ||| 2. 自定义运行器 2
3. Custom Runner 3 ||| 3. 自定义运行器 3
1. Get FoxHound ||| 1. 获取 FoxHound
1080p to 1440p ||| 1080p 到 1440p
1113x626 (Balanced) ||| 1113x626（均衡）
1280x720 (Quality) ||| 1280x720（质量）
2. Game Settings ||| 2. 游戏设置
3. Settings ||| 3. 设置
30 (the game) ||| 30（游戏默认）
640x360 (Ultra Performance, fastest) ||| 640x360（超级性能，最快）
6x (most) ||| 6 倍（最高）
960x540 (Performance) ||| 960x540（性能）
Auto ||| 自动
Auto (by mode) ||| 自动（按模式）
Balanced ||| 均衡
DARK AREAS (number, e.g. 0.8) ||| 暗部区域（数值，例如 0.8）
DISPLAY ||| 显示
DLAA (native) ||| DLAA（原生）
Default ||| 默认
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| 从最新版本下载 foxhound-windows-x64.zip 并解压。
FRAME RATE ||| 帧率
FSR 3 (older cards) ||| FSR 3（较旧显卡）
Full (default) ||| 完整（默认）
Game exe (game_scarlett_master.exe) ||| 游戏可执行文件（game_scarlett_master.exe）
Half ||| 一半
High ||| 高
Install ||| 安装
LOG (e.g. warn) ||| 日志（例如 warn）
Launch Game ||| 启动游戏
Low ||| 低
Medium ||| 中
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| 需要重启。无论何种设置，加载界面和菜单美术都保持完整分辨率。
None ||| 无
Off ||| 关闭
Open FoxHound ||| 打开 FoxHound
PROCESS PRIORITY ||| 进程优先级
PROFILE ||| 配置文件
Quality ||| 质量
RESOLUTION ||| 分辨率
Releases page ||| 发布页面
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| 独立运行。安装会下载 FoxHound 压缩包并解压；打开 FoxHound 会启动 Foxhound.exe，它有自己的设置窗口（在游戏中按 F1 打开其设置）。
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| STREAMLINE 文件夹（用于 DLSS；NVIDIA Streamline SDK 的 bin\x64）
Series S (faster) ||| Series S（更快）
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| 启动 Foxhound.exe。其设置（分辨率、DLSS、文件夹等）在其自己的窗口中。
TEXTURE LOADING ||| 纹理加载
TEXTURE QUALITY (lower uses less video memory) ||| 纹理质量（越低占用显存越少）
Ultra Performance ||| 超级性能
VRAM LIMIT (GB, or auto) ||| 显存限制（GB，或自动）
WATER (value from launcher.ini) ||| 水面（取自 launcher.ini 的值）
Written as it is. Use the value your launcher.ini already has. ||| 按原样写入。请使用 launcher.ini 中已有的值。
Americas Launcher crashed ||| Americas Launcher 意外退出
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| 开启“鼠标和键盘”并保存。在游戏内按 F1 > 按键绑定（鼠标和键盘）更改按键。
Could not save: ||| 无法保存：
Downloading FoxHound... ||| 正在下载 FoxHound...
Run Foxhound.exe once first: the settings file is created then. ||| 请先运行一次 Foxhound.exe：设置文件会在那时创建。
Saved. FoxHound uses them the next time it starts. ||| 已保存。FoxHound 下次启动时会使用这些设置。
Streamline folder (bin\x64) ||| Streamline 文件夹（bin\x64）
Unpacking... ||| 正在解压...
The mods folder could not be created: ||| 无法创建模组文件夹：
Could not check: ||| 无法检查：
Custom Runner ||| 自定义运行器
Auto Update failed: ||| 自动更新失败：
Could not check for updates: ||| 无法检查更新：
Failed to load: ||| 加载失败：
Install failed: ||| 安装失败：
Loaded from ||| 已从以下位置加载
Update failed: ||| 更新失败：
Checking the download... ||| 正在校验下载文件…
Downloading update... {0}% ||| 正在下载更新… {0}%
Installing update... ||| 正在安装更新…
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| 无法打开启动选项（{0}）。重启启动器之前，所做的更改不会保存。
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| 无法读取启动选项（{0}）。重启启动器之前，所做的更改不会保存。
Launch options could not be read ({0}). The file was kept as {1}. ||| 无法读取启动选项（{0}）。原文件已保留为 {1}。
The launch options file was damaged; it was kept as {0} and rewritten. ||| 启动选项文件已损坏。原文件已保留为 {0}，并已重新生成配置。
Unknown error ||| 未知错误
# Darner settings: drop-down values and the extra groups of the F1 menu page.
On ||| 开启
2x ||| 2 倍
3x ||| 3 倍
4x ||| 4 倍
5x ||| 5 倍
FSR 4 (experimental) ||| FSR 4（实验性）
1920x1080 (DLAA) ||| 1920x1080（DLAA）
Memory ||| 显存
Tools ||| 工具
Keyboard ||| 键盘
Gamepad ||| 手柄
DualSense (native) ||| DualSense（原生）
Left out ||| 省略
Run (slower, smears) ||| 运行（较慢，有拖影）
Every frame ||| 每帧
Every 4 frames ||| 每 4 帧
0% (off) ||| 0%（关闭）
10% ||| 10%
20% ||| 20%
30% ||| 30%
40% ||| 40%
50% ||| 50%
60% ||| 60%
70% ||| 70%
80% ||| 80%
90% ||| 90%
100% (max) ||| 100%（最大）
1 (off) ||| 1（关闭）
0 (off) ||| 0（关闭）
# FoxHound page: values filled by MainWindow.FoxHound.cs.
1080p class: Series S (lightest) ||| 1080p 档：Series S（最轻量）
1440p: Series X (tested) ||| 1440p：Series X（已测试）
4K: Series X profile ||| 4K：Series X 配置
Fullscreen (borderless) ||| 全屏（无边框）
Borderless window ||| 无边框窗口
Window with a title bar ||| 带标题栏的窗口
30 fps (the title's own) ||| 30 fps（游戏自带）
60 fps (experimental) ||| 60 fps（实验性）
Detail on demand ||| 按需加载细节
All detail loaded ||| 全部细节已加载
Normal ||| 普通
Above normal ||| 高于普通
Profile 1 ||| 配置文件 1
Profile 2 ||| 配置文件 2
Profile 3 ||| 配置文件 3
Profile 4 ||| 配置文件 4
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| 已保存至 {0}。FoxHound 启动时会读取这些设置；本页未显示的键保持原样。
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| 还没有 FoxHound 设置。请先运行一次 Foxhound.exe 并选择游戏文件夹，然后这些设置会显示在这里。
Check for updates ||| 检查更新
Custom Runner 1 ||| 自定义 runner 1
Custom Runner 2 ||| 自定义 runner 2
Custom Runner 3 ||| 自定义 runner 3
FRAME GENERATION ||| 帧生成
GAME EXE (game_scarlett_master.exe) ||| 游戏可执行文件 (game_scarlett_master.exe)
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| 预编译文件：“安装最新版”或“安装旧版”会下载 leila.exe，不会编译任何内容。
Could not load the FoxHound releases: {0} ||| 无法加载 FoxHound 版本列表：{0}
(experimental) ||| （实验性）
(installed) ||| （已安装）
No releases with a foxhound zip were found. ||| 未找到包含 foxhound zip 的版本。
Choose a FoxHound release to download: ||| 选择要下载的 FoxHound 版本：
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| “安装最新版”下载最新的稳定版 FoxHound。“安装旧版”可选择任意版本，包括实验版。
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| 下载最新的稳定版 foxhound-windows-x64.zip。不会使用实验版。
Pick any FoxHound release, including experimental ones. ||| 选择任意 FoxHound 版本，包括实验版。
Darner Save ||| Darner 存档
VIctory Based Runners Save ||| 基于 VIctory 的运行器存档
Darner Mods ||| Darner 模组
VIctory Based Runners Mods ||| 基于 VIctory 的运行器模组
Works with the Victory based runners. ||| 适用于基于 Victory 的运行器。
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| 尚无存档文件夹。运行一次基于 Victory 的运行器，文件夹会自动创建。
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自动查找：%LOCALAPPDATA%\victory\data\<TITLE_ID>\saves。每台电脑的 title ID 不同，启动器会为您查找。此处无法更改该文件夹。
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods。缺失时启动器会自动创建。此处无法更改该文件夹。
Recommended Runners for now ||| 目前推荐的运行器
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Auto Mod Installer ||| 自动模组安装器
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Check for updates ||| 检查更新
Delete ||| 删除
Clear all mods ||| 清空所有模组
Darner Mods Folder ||| Darner 模组文件夹
VIctory Based Runners Mods Folder ||| VIctory 系列运行器模组文件夹
Not installed for any runner. ||| 未安装到任何运行器。
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| 警告：此处列出的模组由其作者负责。在安装或更新模组前，请自行查看 GitHub 页面，并确认您信任该模组。本启动器不检查模组的安全性。
Working... ||| 处理中...
Check manually added exe ||| 检查手动添加的 exe
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| 选择您自行放置的 darner.exe。它将视为已下载，版本显示为未知。
Delete everything about darner ||| 删除与 Darner 相关的所有内容
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| 删除 darner.exe 以及 %LOCALAPPDATA% 中的 darner 文件夹（设置、缓存、NVIDIA 文件、存档）。
Stop the game before deleting darner. ||| 删除 darner 前请先关闭游戏。
There is nothing to delete yet. Install the runner first. ||| 暂无可删除的内容。请先安装运行器。
Wait until darner has finished. ||| 请等待 darner 完成。
Choose the darner.exe you added yourself ||| 选择您自行添加的 darner.exe
The file must be darner.exe. ||| 文件必须是 darner.exe。
Checking darner.exe against all releases... ||| 正在将 darner.exe 与所有版本进行比对...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe 已设置。注意：该文件夹中未找到 game_scarlett_master.exe；darner 必须位于游戏文件夹中。
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| 开
On + Boost ||| 开 + Boost
UPSCALE ||| 超分辨率
SERIES X INPUT (sets the DLSS mode) ||| SERIES X 输入（设置 DLSS 模式）
SERIES S INPUT (sets the DLSS mode) ||| SERIES S 输入（设置 DLSS 模式）
SERIES X OUTPUT ||| SERIES X 输出
SERIES S OUTPUT ||| SERIES S 输出
Off (no DLSS) ||| 关闭（无 DLSS）
Off (no DLSS): 1280x720 ||| 关闭（无 DLSS）：1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA：1920x1080（Series S 不支持）
Quality: 1280x720 ||| 质量：1280x720
Balanced: 1113x626 ||| 平衡：1113x626
Performance: 960x540 ||| 性能：960x540
Ultra Performance: 640x360 ||| 超级性能：640x360
1920x1080 (the game's) ||| 1920x1080（游戏原生）
2560x1440 (experimental) ||| 2560x1440（实验性）
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160（实验性，8 GB 显卡可能内存不足）
Needs DLSS on, or FSR 4 as the frame generation type. ||| 需要开启 DLSS，或将帧生成类型设为 FSR 4。
Get NVIDIA DLSS files ||| 获取 NVIDIA DLSS 文件
Get AMD FSR files ||| 获取 AMD FSR 文件
Open darner-settings.txt ||| 打开 darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| 仅本次启动时预加载一次着色器，然后启动游戏。
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| 下载：每个按钮都会打开一个窗口运行 Darner 命令（darner get-dlss 或 darner get-fsr），直到您关闭它为止。
Pipeline / shared cache for Darner ||| Darner 的管线 / 共享缓存
Storage & Cache ||| 存储与缓存
Auto Save ||| 自动存档
Re-Save ||| 恢复存档
Darner Save folder ||| Darner 存档文件夹
VIctory Based Runners Save folder ||| VIctory 系列运行器存档文件夹
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| 来自 GitHub 仓库 saves 文件夹的存档。“安装”会把所选存档放入 Darner、VIctory 系列运行器，或两者。
Controls and display ||| 控制与显示
Performance (advanced) ||| 性能（高级）
FPS and stats position ||| FPS 与统计信息位置
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| 帧率行和统计面板所在的角落。请选择不会遮挡游戏自身显示的位置，例如生命值（左上）或金钱和弹药（右上）。
Top left ||| 左上
Top right ||| 右上
Bottom left ||| 左下
Bottom right ||| 右下
Stats panel transparency ||| 统计面板透明度
How see-through the stats panel is. ||| 统计面板的透明程度。
HDR (turn on Windows HDR first) ||| HDR（请先开启 Windows 的 HDR）
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| 开：游戏根据屏幕亮度输出 HDR。关：与之前一样使用 SDR。
Map key speed ||| 地图按键速度
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| 按键在地图和菜单中推动摇杆的幅度，因此 WASD 移动选择会更慢。1 为游戏原本的全速。步行时的按键不变。
0.5 (default) ||| 0.5（默认）
1 (full) ||| 1（全速）
Skip intro videos ||| 跳过开场视频
On: Skips the logos and intro videos at the start. Videos during play still play. ||| 开：跳过开始时的标志和开场视频。游戏中的视频仍会播放。
Sharpen amount ||| 锐化强度
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| 在绘制界面之前锐化 DLSS 生成的画面。数值越高越锐利。仅在开启 DLSS 时有效。
Sharpener ||| 锐化器
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS 沿边缘锐化。CAS 也会锐化细小纹理。CAS 仅适用于 8 位色彩画面，否则使用 NIS。
Texture LOD bias ||| 纹理 LOD 偏移
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| 添加到游戏采样器的纹理细节层级偏移。OFF 为游戏自身的设置。
AUTO (DLSS) ||| 自动（DLSS）
AUTO SOFT ||| 自动柔和
Card reads game memory ||| 显卡读取游戏内存
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| 开：显卡直接读取游戏内存的部分内容，而不是复制。占用更少的电脑内存。可能较慢，或在某些显卡上无法工作。关：与之前一样使用复制。
Off (copies) ||| 关（复制）
Part ||| 部分
Part and buffers ||| 部分及缓冲区
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| 将 worldsmith.dll 安装到：
Choose at least one runner. ||| 请至少选择一个运行器。
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| 警告：此警告适用于本列表中的所有模组。模组由其作者负责。安装前请自行查看每个模组的 GitHub 页面，并确认您信任它。
1. Get ReVIctory ||| 1. 获取 ReVIctory
Launch ReVIctory ||| 启动 ReVIctory
Running... ||| 运行中...
Choose a ReVIctory release to download: ||| 选择要下载的 ReVIctory 版本：
Install downloads victory.exe into your Game Folder (set in Settings). Launch ReVIctory starts it; Stop ends it. ||| 安装会将 victory.exe 下载到设置中的游戏文件夹。启动 ReVIctory 会运行它；停止会结束它。
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| 请先在设置中选择游戏文件夹，victory.exe 将下载到那里。
Delete victory.exe in folder ||| 删除文件夹中的 victory.exe
Delete everything about ReVIctory ||| 删除有关 ReVIctory 的所有内容
ASPECT RATIO (Series X 1440p picture) ||| 宽高比（Series X 1440p 画面）
""";
}
