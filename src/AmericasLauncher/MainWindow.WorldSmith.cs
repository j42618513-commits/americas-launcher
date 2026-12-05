// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Auto Mod Installer (Mods page): World Smith Trainer VI. Install/Update downloads worldsmith.dll from the newest
/// GitHub release and copies it into the mods folder of Darner and/or the Victory based runners. Update first deletes
/// the old worldsmith.dll of that runner, then places the new one.
/// </summary>
public partial class MainWindow
{
    private const string WorldSmithApi = "https://api.github.com/repos/worldsmithh/WorldSmithTrainerVI/releases/latest";
    private const string WorldSmithPage = "https://github.com/worldsmithh/WorldSmithTrainerVI";
    private const string WorldSmithFile = "worldsmith.dll";

    // Keys of AppConfig.WorldSmithInstalled (runner -> installed tag).
    private const string WorldSmithKeyDarner = "Darner";
    private const string WorldSmithKeyVictory = "VIctory";
    private const string WorldSmithKeyCnf = "CNF";

    private string? _wsLatestTag;   // null until "Check for updates" (or Install) has read the release
    private string? _wsLatestUrl;
    private bool _wsBusy;

    private static string WorldSmithRunnerName(string key) =>
        key switch { WorldSmithKeyDarner => "Darner", WorldSmithKeyCnf => "CNF", _ => "VIctory Based Runners" };

    private static string WorldSmithModsFolder(string key) => key switch
    {
        WorldSmithKeyDarner => Path.Combine(VictoryHome(), "mods"),
        WorldSmithKeyCnf => CnfModsPath,
        _ => Path.Combine(VictoryBasedHome(), "mods")
    };

    private List<string> WorldSmithInstalledRunners() =>
        new[] { WorldSmithKeyDarner, WorldSmithKeyVictory, WorldSmithKeyCnf }.Where(k => _config.WorldSmithInstalled.ContainsKey(k)).ToList();

    private void RefreshWorldSmithPanel()
    {
        if (WorldSmithInstallButton == null) return;
        var installed = WorldSmithInstalledRunners();
        var hasUpdate = _wsLatestTag != null && installed.Any(k =>
            !string.Equals(_config.WorldSmithInstalled[k], _wsLatestTag, StringComparison.OrdinalIgnoreCase));

        WorldSmithInstallButton.Content = installed.Count == 0 ? "Install" : "Update";
        WorldSmithInstallButton.IsEnabled = !_wsBusy && (installed.Count == 0 || hasUpdate);
        WorldSmithCheckButton.IsEnabled = !_wsBusy;
        WorldSmithDeleteButton.IsEnabled = !_wsBusy && installed.Count > 0;

        WorldSmithRunnersText.Text = installed.Count == 0
            ? "Not installed for any runner."
            : "Installed for: " + string.Join(", ", installed.Select(k => $"{WorldSmithRunnerName(k)} ({_config.WorldSmithInstalled[k]})"));

        WorldSmithStatusText.Text = _wsBusy ? "Working..."
            : _wsLatestTag == null ? ""
            : hasUpdate ? $"Update available: {_wsLatestTag}"
            : installed.Count == 0 ? $"Latest version: {_wsLatestTag}"
            : $"Up to date ({_wsLatestTag}).";
    }

    /// <summary>Reads the newest release. Returns false (with a message) when it cannot.</summary>
    private async Task<bool> WorldSmithFetchLatestAsync()
    {
        try
        {
            using var resp = await NvidiaHttp.GetAsync(WorldSmithApi);
            resp.EnsureSuccessStatusCode();
            using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            var release = doc.RootElement;
            var tag = JsonText(release, "tag_name");
            var url = "";
            if (release.TryGetProperty("assets", out var assets) && assets.ValueKind == System.Text.Json.JsonValueKind.Array)
            {
                foreach (var asset in assets.EnumerateArray())
                {
                    if (string.Equals(JsonText(asset, "name"), WorldSmithFile, StringComparison.OrdinalIgnoreCase))
                    {
                        url = JsonText(asset, "browser_download_url");
                        break;
                    }
                }
            }
            if (tag.Length == 0 || url.Length == 0) throw new InvalidOperationException("the newest release has no worldsmith.dll.");
            _wsLatestTag = tag;
            _wsLatestUrl = url;
            return true;
        }
        catch (Exception ex)
        {
            _wsLatestTag = null;
            _wsLatestUrl = null;
            LocBox.Show("Could not read the World Smith Trainer VI release page: " + ex.Message, "World Smith Trainer VI", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }

    private async void WorldSmithCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_wsBusy) return;
        _wsBusy = true;
        RefreshWorldSmithPanel();
        try { await WorldSmithFetchLatestAsync(); }
        finally { _wsBusy = false; }
        RefreshWorldSmithPanel();
    }

    private void WorldSmithGitHub_Click(object sender, RoutedEventArgs e) =>
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(WorldSmithPage) { UseShellExecute = true });

    /// <summary>Deletes only worldsmith.dll from the runners it is installed for.</summary>
    private void WorldSmithDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_wsBusy) return;
        var installed = WorldSmithInstalledRunners();
        if (installed.Count == 0) return;
        if (LocBox.Show("Delete worldsmith.dll from: " + string.Join(", ", installed.Select(WorldSmithRunnerName)) + "? Other mods are not touched.",
                "World Smith Trainer VI", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        var errors = new List<string>();
        foreach (var key in installed)
        {
            try
            {
                var dll = Path.Combine(WorldSmithModsFolder(key), WorldSmithFile);
                if (File.Exists(dll)) File.Delete(dll);
                _config.WorldSmithInstalled.Remove(key);
            }
            catch (Exception ex) { errors.Add(WorldSmithRunnerName(key) + ": " + ex.Message); }
        }
        _configService.Save(_config);
        RefreshWorldSmithPanel();
        RefreshModsPage();
        if (errors.Count > 0)
            LocBox.Show("Could not delete everything: " + string.Join("; ", errors), "World Smith Trainer VI", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    /// <summary>Asks which runner(s) to install into. Installed runners start checked.</summary>
    private List<string>? WorldSmithAskRunners(List<string> preselected)
    {
        var darnerBox = new CheckBox { Content = "Darner", IsChecked = preselected.Contains(WorldSmithKeyDarner), Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = System.Windows.Media.Brushes.White };
        var victoryBox = new CheckBox { Content = "VIctory Based Runners", IsChecked = preselected.Contains(WorldSmithKeyVictory), Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = System.Windows.Media.Brushes.White };
        var ok = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var cnfBox = new CheckBox { Content = "CNF", IsChecked = preselected.Contains(WorldSmithKeyCnf), Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = System.Windows.Media.Brushes.White };
        var win = NewDialog("World Smith Trainer VI", 460, 300);
        var picked = false;
        ok.Click += (_, _) =>
        {
            if (darnerBox.IsChecked != true && victoryBox.IsChecked != true && cnfBox.IsChecked != true)
            {
                LocBox.Show(win, "Choose at least one runner.", "World Smith Trainer VI", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            picked = true;
            win.Close();
        };
        win.Content = DialogLayout(new UIElement[]
        {
            Txt("Install worldsmith.dll into:", 14, "#F8FAFC"),
            darnerBox,
            victoryBox,
            cnfBox
        }, ok, cancel);
        win.ShowDialog();
        if (!picked) return null;

        var chosen = new List<string>();
        if (darnerBox.IsChecked == true) chosen.Add(WorldSmithKeyDarner);
        if (victoryBox.IsChecked == true) chosen.Add(WorldSmithKeyVictory);
        if (cnfBox.IsChecked == true) chosen.Add(WorldSmithKeyCnf);
        return chosen;
    }

    private async void WorldSmithInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_wsBusy) return;
        if (_wsLatestTag == null || _wsLatestUrl == null)
        {
            _wsBusy = true;
            RefreshWorldSmithPanel();
            try { await WorldSmithFetchLatestAsync(); }
            finally { _wsBusy = false; }
            RefreshWorldSmithPanel();
            if (_wsLatestTag == null || _wsLatestUrl == null) return;
        }

        var chosen = WorldSmithAskRunners(WorldSmithInstalledRunners());
        if (chosen == null || chosen.Count == 0) return;
        var tag = _wsLatestTag!;
        var url = _wsLatestUrl!;
        var tempPath = Path.Combine(Path.GetTempPath(), "AmericasLauncher-" + WorldSmithFile);

        _wsBusy = true;
        RefreshWorldSmithPanel();
        var errors = new List<string>();
        try
        {
            using (var resp = await NvidiaHttp.GetAsync(url, System.Net.Http.HttpCompletionOption.ResponseHeadersRead))
            {
                resp.EnsureSuccessStatusCode();
                await using var fs = File.Create(tempPath);
                await resp.Content.CopyToAsync(fs);
            }
            foreach (var key in chosen)
            {
                try
                {
                    // Update: the old worldsmith.dll goes first, then the new one is placed.
                    var mods = WorldSmithModsFolder(key);
                    Directory.CreateDirectory(mods);
                    var target = Path.Combine(mods, WorldSmithFile);
                    if (File.Exists(target)) File.Delete(target);
                    File.Copy(tempPath, target, overwrite: true);
                    _config.WorldSmithInstalled[key] = tag;
                }
                catch (Exception ex) { errors.Add(WorldSmithRunnerName(key) + ": " + ex.Message); }
            }
            _configService.Save(_config);
        }
        catch (Exception ex)
        {
            errors.Add(ex.Message);
        }
        finally
        {
            _wsBusy = false;
            try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch (IOException) { }
        }
        RefreshWorldSmithPanel();
        RefreshModsPage();
        if (errors.Count > 0)
            LocBox.Show("Could not install World Smith Trainer VI: " + string.Join("; ", errors), "World Smith Trainer VI", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
