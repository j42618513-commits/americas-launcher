// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// CNF (git.gtahub.st/recklessfish/CNF-Larp), a sub-page of Launch after ReVIctory. Install downloads larp.zip from a
/// release, extracts it into %LOCALAPPDATA%\CNF-Larp and writes game-dir.txt there with the Game Folder path only.
/// Play Series S / Play Series X run series-s.cmd / series-x.cmd in that folder, and their output shows in the log.
/// </summary>
public partial class MainWindow
{
    private const string CnfSite = "https://git.gtahub.st";
    private const string CnfRepo = "recklessfish/CNF-Larp";
    private const string CnfPage = CnfSite + "/" + CnfRepo + "/";
    private const string CnfZipName = "larp.zip";

    private bool _cnfBusy;
    private bool _cnfRunning;
    private string? _cnfNote;
    private string? _cnfLatestTag;
    private string? _cnfLatestUrl;
    private Action<string>? _cnfSend;
    private CancellationTokenSource? _cnfCts;
    private readonly ConcurrentQueue<string> _cnfLogQueue = new();

    private static string CnfFolderPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CNF-Larp");

    private bool CnfInstalled => !string.IsNullOrEmpty(_config.CnfTag) && Directory.Exists(CnfFolderPath);

    private void CnfLog(string msg) => _cnfLogQueue.Enqueue(msg);

    private void UpdateCnfState()
    {
        if (CnfStatusText == null) return;
        var installed = CnfInstalled;
        var hasUpdate = _cnfLatestTag != null && installed && !string.Equals(_config.CnfTag, _cnfLatestTag, StringComparison.OrdinalIgnoreCase);

        if (_cnfNote != null) CnfStatusText.Text = _cnfNote;
        else if (_cnfBusy) CnfStatusText.Text = "Working...";
        else if (_cnfRunning) CnfStatusText.Text = "Running...";
        else if (!installed) CnfStatusText.Text = "Not installed yet. Click Install.";
        else if (hasUpdate) CnfStatusText.Text = $"Installed: {_config.CnfTag}. Update available: {_cnfLatestTag}.";
        else CnfStatusText.Text = $"Installed: {_config.CnfTag}" + (_cnfLatestTag == null ? "" : " (up to date).");

        CnfInstallButton.IsEnabled = !_cnfBusy && !_cnfRunning;
        CnfCheckButton.IsEnabled = !_cnfBusy && !_cnfRunning;
        CnfPlaySButton.IsEnabled = installed && !_cnfBusy && !_cnfRunning;
        CnfPlayXButton.IsEnabled = installed && !_cnfBusy && !_cnfRunning;
        CnfStopButton.IsEnabled = _cnfRunning;
    }

    private static async Task<System.Text.Json.JsonElement> GetCnfApiAsync(string path)
    {
        using var resp = await NvidiaHttp.GetAsync($"{CnfSite}/api/v1/repos/{CnfRepo}/{path}");
        resp.EnsureSuccessStatusCode();
        using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        return doc.RootElement.Clone();
    }

    /// <summary>The larp.zip of a release (else the first zip); "" when there is none.</summary>
    private static string CnfAssetUrl(System.Text.Json.JsonElement release)
    {
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != System.Text.Json.JsonValueKind.Array) return "";
        var fallback = "";
        foreach (var asset in assets.EnumerateArray())
        {
            var name = JsonText(asset, "name");
            var url = JsonText(asset, "browser_download_url");
            if (!name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) continue;
            if (string.Equals(name, CnfZipName, StringComparison.OrdinalIgnoreCase)) return url;
            if (fallback.Length == 0) fallback = url;
        }
        return fallback;
    }

    private async Task<bool> CnfFetchLatestAsync()
    {
        try
        {
            var release = await GetCnfApiAsync("releases/latest");
            var tag = JsonText(release, "tag_name");
            var url = CnfAssetUrl(release);
            if (tag.Length == 0 || url.Length == 0) throw new InvalidOperationException($"the newest release has no {CnfZipName}.");
            _cnfLatestTag = tag;
            _cnfLatestUrl = url;
            return true;
        }
        catch (Exception ex)
        {
            _cnfLatestTag = null;
            _cnfLatestUrl = null;
            _cnfNote = "Could not read the CNF release page: " + ex.Message;
            return false;
        }
    }

    private async void CnfCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_cnfBusy || _cnfRunning) return;
        _cnfBusy = true;
        _cnfNote = "Checking for updates...";
        UpdateCnfState();
        try
        {
            if (await CnfFetchLatestAsync())
                _cnfNote = string.IsNullOrEmpty(_config.CnfTag) ? $"Latest release: {_cnfLatestTag}. Click Install to download it."
                    : string.Equals(_cnfLatestTag, _config.CnfTag, StringComparison.OrdinalIgnoreCase) ? $"Up to date ({_cnfLatestTag})."
                    : $"A new release is available ({_config.CnfTag} -> {_cnfLatestTag}). Click Install to update.";
        }
        finally
        {
            _cnfBusy = false;
            UpdateCnfState();
        }
    }

    private void CnfGitHub_Click(object sender, RoutedEventArgs e) =>
        Process.Start(new ProcessStartInfo(CnfPage) { UseShellExecute = true });

    private void CnfInstall_Click(object sender, RoutedEventArgs e) => CnfInstallMenu.IsOpen = true;

    private async void CnfInstallLast_Click(object sender, RoutedEventArgs e)
    {
        CnfInstallMenu.IsOpen = false;
        if (_cnfLatestTag == null || _cnfLatestUrl == null)
        {
            if (!await CnfFetchLatestAsync()) { UpdateCnfState(); return; }
        }
        await CnfInstallAsync(_cnfLatestTag!, _cnfLatestUrl!);
    }

    /// <summary>Install old: lists the releases with a larp.zip and installs the one picked.</summary>
    private async void CnfInstallOld_Click(object sender, RoutedEventArgs e)
    {
        CnfInstallMenu.IsOpen = false;
        if (_cnfBusy || _cnfRunning) return;
        _cnfBusy = true;
        _cnfNote = "Loading releases...";
        UpdateCnfState();
        var list = new List<(string Tag, string Url, bool Pre)>();
        try
        {
            var releases = await GetCnfApiAsync("releases?limit=30");
            if (releases.ValueKind == System.Text.Json.JsonValueKind.Array)
                foreach (var release in releases.EnumerateArray())
                {
                    var tag = JsonText(release, "tag_name");
                    var url = CnfAssetUrl(release);
                    if (tag.Length == 0 || url.Length == 0) continue;
                    var pre = release.TryGetProperty("prerelease", out var p) && p.ValueKind == System.Text.Json.JsonValueKind.True;
                    list.Add((tag, url, pre));
                }
        }
        catch (Exception ex)
        {
            _cnfNote = "Could not load the CNF releases: " + ex.Message;
        }
        finally
        {
            _cnfBusy = false;
            if (list.Count > 0) _cnfNote = null;
            UpdateCnfState();
        }
        if (list.Count == 0)
        {
            if (_cnfNote == null) LocBox.Show("No releases with a larp.zip were found.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var win = NewDialog("Install an older version", 520, 560);
        var stack = new StackPanel();
        foreach (var (tag, url, pre) in list)
        {
            var label = tag + (pre ? "  (experimental)" : "") + (string.Equals(tag, _config.CnfTag, StringComparison.OrdinalIgnoreCase) ? "  (installed)" : "");
            var button = new Button
            {
                Content = label,
                Style = (Style)FindResource("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 6)
            };
            button.Click += async (_, _) =>
            {
                win.Close();
                await CnfInstallAsync(tag, url);
            };
            stack.Children.Add(button);
        }
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        win.Content = DialogLayout(new UIElement[] { Txt("Choose a CNF release to download:", 14, "#F8FAFC"), new ScrollViewer { Content = stack, Height = 410, VerticalScrollBarVisibility = ScrollBarVisibility.Auto } }, close);
        win.ShowDialog();
    }

    /// <summary>Downloads larp.zip, extracts it into the CNF folder, and writes game-dir.txt with the Game Folder path.</summary>
    private async Task CnfInstallAsync(string tag, string url)
    {
        if (_cnfBusy || _cnfRunning) return;
        if (string.IsNullOrWhiteSpace(_config.GameFolder) || !Directory.Exists(_config.GameFolder))
        {
            LocBox.Show("Set the Game Folder in Settings first. game-dir.txt is written with it.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var zipPath = Path.Combine(Path.GetTempPath(), "AmericasLauncher-larp.zip");
        var dir = CnfFolderPath;
        _cnfBusy = true;
        _cnfNote = "Downloading larp.zip...";
        UpdateCnfState();
        try
        {
            using (var resp = await NvidiaHttp.GetAsync(url, System.Net.Http.HttpCompletionOption.ResponseHeadersRead))
            {
                resp.EnsureSuccessStatusCode();
                await using var fs = File.Create(zipPath);
                await resp.Content.CopyToAsync(fs);
            }
            Directory.CreateDirectory(dir);
            var root = Path.GetFullPath(dir) + Path.DirectorySeparatorChar;
            using (var zip = ZipFile.OpenRead(zipPath))
            {
                foreach (var entry in zip.Entries)
                {
                    var target = Path.GetFullPath(Path.Combine(dir, entry.FullName.Replace('\\', '/')));
                    if (!target.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("unsafe path in the zip: " + entry.FullName);
                    if (entry.FullName.EndsWith('/') || entry.FullName.EndsWith('\\'))
                    {
                        Directory.CreateDirectory(target);
                        continue;
                    }
                    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                    entry.ExtractToFile(target, overwrite: true);
                }
            }
            // game-dir.txt holds the Game Folder path and nothing else.
            File.WriteAllText(Path.Combine(dir, "game-dir.txt"), _config.GameFolder);

            _config.CnfTag = tag;
            _configService.Save(_config);
            _cnfLatestTag = tag;
            _cnfNote = null;
            CnfLog($"Installed CNF {tag} into {dir}. game-dir.txt: {_config.GameFolder}");
        }
        catch (Exception ex)
        {
            _cnfNote = "Install failed: " + ex.Message;
        }
        finally
        {
            _cnfBusy = false;
            try { if (File.Exists(zipPath)) File.Delete(zipPath); } catch (IOException) { }
            UpdateCnfState();
        }
    }

    private void CnfPlayS_Click(object sender, RoutedEventArgs e) => _ = CnfRunAsync("series-s.cmd");

    private void CnfPlayX_Click(object sender, RoutedEventArgs e) => _ = CnfRunAsync("series-x.cmd");

    /// <summary>Runs one of the .cmd files in the CNF folder; its output goes to the log below.</summary>
    private async Task CnfRunAsync(string script)
    {
        if (!CnfInstalled || _cnfRunning || _cnfBusy) return;
        var path = Path.Combine(CnfFolderPath, script);
        if (!File.Exists(path))
        {
            LocBox.Show($"{script} is not in the CNF folder. Install CNF again.", "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var cts = new CancellationTokenSource();
        _cnfCts = cts;
        _cnfRunning = true;
        var autoStopped = false;
        _cnfNote = null;
        UpdateCnfState();
        CnfLog($"> {script}");
        try
        {
            // The script ends with a pause ("Press any key to continue"): the game has closed, so the cmd window is stopped.
            void Line(string line)
            {
                CnfLog(line);
                if (!autoStopped && line.Contains("Press any key to continue", StringComparison.OrdinalIgnoreCase))
                {
                    autoStopped = true;
                    cts.Cancel();
                }
            }
            var code = await ProcessRunner.RunInteractiveAsync("cmd.exe", $"/c {script}", CnfFolderPath, Line,
                send => { _cnfSend = send; }, cts.Token);
            CnfLog(autoStopped ? $"{script} closed: the game has exited, so the window was stopped." : $"{script} finished with code {code}.");
        }
        catch (OperationCanceledException)
        {
            CnfLog(autoStopped ? $"{script} closed: the game has exited, so the window was stopped." : $"{script} stopped.");
        }
        catch (Exception ex)
        {
            CnfLog("ERROR: " + ex.Message);
        }
        finally
        {
            _cnfSend = null;
            _cnfCts = null;
            cts.Dispose();
            _cnfRunning = false;
            UpdateCnfState();
        }
    }

    private void CnfStop_Click(object sender, RoutedEventArgs e) => _cnfCts?.Cancel();

    /// <summary>The CNF saves folder: %LOCALAPPDATA%\CNF-Larp\data\TITLE_ID\saves, or null until the game has made it.</summary>
    private static string? CnfSavesPath => FindSavesFolderIn(Path.Combine(CnfFolderPath, "data"));

    private static string CnfModsPath => Path.Combine(CnfFolderPath, "mods");

    /// <summary>Shows the CNF saves and mods folders on the Save and Mods pages. The mods folder is created when missing.</summary>
    private void RefreshCnfPaths()
    {
        if (CnfSavePathBox == null || CnfModsPathBox == null) return;
        var saves = CnfSavesPath;
        CnfSavePathBox.Text = saves ?? "Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh.";
        CnfSaveOpenButton.IsEnabled = saves != null;
        CnfModsPathBox.Text = CnfModsPath;
        try
        {
            Directory.CreateDirectory(CnfModsPath);
            CnfModsOpenButton.IsEnabled = true;
        }
        catch (Exception ex)
        {
            CnfModsOpenButton.IsEnabled = false;
            CnfLog("The CNF folders could not be created: " + ex.Message);
        }
    }

    private void CnfSaveOpen_Click(object sender, RoutedEventArgs e)
    {
        if (CnfSavesPath is string saves) OpenFolder(saves);
    }

    private void CnfSaveRefresh_Click(object sender, RoutedEventArgs e) => RefreshCnfPaths();

    private void CnfModsOpen_Click(object sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(CnfModsPath);
        OpenFolder(CnfModsPath);
    }

    private void CnfInputBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key != System.Windows.Input.Key.Enter) return;
        e.Handled = true;
        SendCnfInput();
    }

    private void CnfSend_Click(object sender, RoutedEventArgs e) => SendCnfInput();

    /// <summary>The input line works at any time; it reaches the script only while one is running.</summary>
    private void SendCnfInput()
    {
        var text = CnfInputBox.Text;
        CnfInputBox.Clear();
        CnfLog($"> {text}");
        if (_cnfSend != null) _cnfSend(text);
        else CnfLog("(No script is running, so nothing received this.)");
    }
}
