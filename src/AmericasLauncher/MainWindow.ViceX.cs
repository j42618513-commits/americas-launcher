// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Auto Mod Installer (Mods page): ViceX-Darner from its release page. Install/Update downloads the release's zip and
/// extracts it into the mods folder of Darner and/or the Victory based runners. Update first deletes the old vicex.dll
/// and vicex folder of that runner.
/// </summary>
public partial class MainWindow
{
    private const string ViceXSite = "https://git.gtahub.st";
    private const string ViceXRepo = "Draco/ViceX-darner";
    private const string ViceXPage = ViceXSite + "/" + ViceXRepo + "/";

    // Keys of AppConfig.ViceXInstalled (runner -> installed tag).
    private const string ViceXKeyDarner = "Darner";

    private string? _viceXLatestTag;   // null until "Check for updates" (or Install) has read the release page
    private string? _viceXLatestUrl;
    private bool _viceXBusy;

    private static string ViceXRunnerName(string key) =>
        key == ViceXKeyDarner ? "Darner" : "VIctory Based Runners";

    private static string ViceXModsFolder(string key) =>
        Path.Combine(key == ViceXKeyDarner ? VictoryHome() : VictoryBasedHome(), "mods");

    /// <summary>ViceX-Darner is for Darner only (the Victory based runners do not work with it).</summary>
    private List<string> ViceXInstalledRunners() =>
        new[] { ViceXKeyDarner }.Where(k => _config.ViceXInstalled.ContainsKey(k)).ToList();

    private void RefreshViceXPanel()
    {
        if (ViceXInstallButton == null) return;
        var installed = ViceXInstalledRunners();
        var hasUpdate = _viceXLatestTag != null && installed.Any(k =>
            !string.Equals(_config.ViceXInstalled[k], _viceXLatestTag, StringComparison.OrdinalIgnoreCase));

        ViceXInstallButton.Content = installed.Count == 0 ? "Install" : "Update";
        ViceXInstallButton.IsEnabled = !_viceXBusy && (installed.Count == 0 || hasUpdate);
        ViceXCheckButton.IsEnabled = !_viceXBusy;
        ViceXDeleteButton.IsEnabled = !_viceXBusy && installed.Count > 0;

        ViceXRunnersText.Text = installed.Count == 0
            ? "Not installed for any runner."
            : "Installed for: " + string.Join(", ", installed.Select(k => $"{ViceXRunnerName(k)} ({_config.ViceXInstalled[k]})"));

        ViceXStatusText.Text = _viceXBusy ? "Working..."
            : _viceXLatestTag == null ? ""
            : hasUpdate ? $"Update available: {_viceXLatestTag}"
            : installed.Count == 0 ? $"Latest version: {_viceXLatestTag}"
            : $"Up to date ({_viceXLatestTag}).";
    }

    private static async Task<System.Text.Json.JsonElement> GetViceXApiAsync(string path)
    {
        using var resp = await NvidiaHttp.GetAsync($"{ViceXSite}/api/v1/repos/{ViceXRepo}/{path}");
        resp.EnsureSuccessStatusCode();
        using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        return doc.RootElement.Clone();
    }

    /// <summary>The zip of a release: the one named vicex*.zip, else the first zip ("" when there is none).</summary>
    private static string ViceXAssetUrl(System.Text.Json.JsonElement release)
    {
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != System.Text.Json.JsonValueKind.Array) return "";
        var fallback = "";
        foreach (var asset in assets.EnumerateArray())
        {
            var name = JsonText(asset, "name");
            var url = JsonText(asset, "browser_download_url");
            if (!name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) continue;
            if (name.StartsWith("vicex", StringComparison.OrdinalIgnoreCase)) return url;
            if (fallback.Length == 0) fallback = url;
        }
        return fallback;
    }

    /// <summary>Reads the newest release. Returns false (with a message) when it cannot.</summary>
    private async Task<bool> ViceXFetchLatestAsync()
    {
        try
        {
            var release = await GetViceXApiAsync("releases/latest");
            var tag = JsonText(release, "tag_name");
            var url = ViceXAssetUrl(release);
            if (tag.Length == 0 || url.Length == 0) throw new InvalidOperationException("the newest release has no ViceX zip.");
            _viceXLatestTag = tag;
            _viceXLatestUrl = url;
            return true;
        }
        catch (Exception ex)
        {
            _viceXLatestTag = null;
            _viceXLatestUrl = null;
            LocBox.Show("Could not read the ViceX-Darner release page: " + ex.Message, "ViceX-Darner", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }

    private async void ViceXCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_viceXBusy) return;
        _viceXBusy = true;
        RefreshViceXPanel();
        try { await ViceXFetchLatestAsync(); }
        finally { _viceXBusy = false; }
        RefreshViceXPanel();
    }

    /// <summary>Deletes only ViceX-Darner (vicex.dll and the vicex folder) from the runners it is installed for.</summary>
    private void ViceXDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_viceXBusy) return;
        var installed = ViceXInstalledRunners();
        if (installed.Count == 0) return;
        if (LocBox.Show("Delete ViceX-Darner (vicex.dll and the vicex folder) from: " + string.Join(", ", installed.Select(ViceXRunnerName)) + "? Other mods are not touched.",
                "ViceX-Darner", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        var errors = new List<string>();
        foreach (var key in installed)
        {
            var mods = ViceXModsFolder(key);
            try
            {
                var dll = Path.Combine(mods, "vicex.dll");
                if (File.Exists(dll)) File.Delete(dll);
                var folder = Path.Combine(mods, "vicex");
                if (Directory.Exists(folder)) Directory.Delete(folder, true);
                _config.ViceXInstalled.Remove(key);
            }
            catch (Exception ex) { errors.Add(ViceXRunnerName(key) + ": " + ex.Message); }
        }
        _configService.Save(_config);
        RefreshViceXPanel();
        RefreshModsPage();
        if (errors.Count > 0)
            LocBox.Show("Could not delete everything: " + string.Join("; ", errors), "ViceX-Darner", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    private void ViceXGitHub_Click(object sender, RoutedEventArgs e) =>
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(ViceXPage) { UseShellExecute = true });

    private async void ViceXInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_viceXBusy) return;
        if (_viceXLatestTag == null || _viceXLatestUrl == null)
        {
            _viceXBusy = true;
            RefreshViceXPanel();
            try { await ViceXFetchLatestAsync(); }
            finally { _viceXBusy = false; }
            RefreshViceXPanel();
            if (_viceXLatestTag == null || _viceXLatestUrl == null) return;
        }

        var chosen = new List<string> { ViceXKeyDarner };
        var tag = _viceXLatestTag!;
        var zipPath = Path.Combine(Path.GetTempPath(), "AmericasLauncher-vicex.zip");

        _viceXBusy = true;
        RefreshViceXPanel();
        try
        {
            using (var resp = await NvidiaHttp.GetAsync(_viceXLatestUrl, System.Net.Http.HttpCompletionOption.ResponseHeadersRead))
            {
                resp.EnsureSuccessStatusCode();
                await using var fs = File.Create(zipPath);
                await resp.Content.CopyToAsync(fs);
            }
            foreach (var key in chosen) ViceXInstallInto(key, zipPath, tag);
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not install ViceX-Darner: " + ex.Message, "ViceX-Darner", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _viceXBusy = false;
            try { if (File.Exists(zipPath)) File.Delete(zipPath); } catch (IOException) { }
        }
        RefreshViceXPanel();
        RefreshModsPage();
    }

    /// <summary>Removes the old vicex.dll and vicex folder of a runner's mods folder, then extracts the zip into it.</summary>
    private void ViceXInstallInto(string key, string zipPath, string tag)
    {
        var mods = ViceXModsFolder(key);
        Directory.CreateDirectory(mods);

        var oldDll = Path.Combine(mods, "vicex.dll");
        if (File.Exists(oldDll)) File.Delete(oldDll);
        var oldFolder = Path.Combine(mods, "vicex");
        if (Directory.Exists(oldFolder)) Directory.Delete(oldFolder, true);

        var root = Path.GetFullPath(mods) + Path.DirectorySeparatorChar;
        using var zip = ZipFile.OpenRead(zipPath);
        foreach (var entry in zip.Entries)
        {
            var target = Path.GetFullPath(Path.Combine(mods, entry.FullName.Replace('\\', '/')));
            if (!target.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("unsafe path in the zip: " + entry.FullName);
            var name = entry.FullName.Replace('\\', '/');
            var isDll = string.Equals(name, "vicex.dll", StringComparison.OrdinalIgnoreCase);
            var isFolder = name.StartsWith("vicex/", StringComparison.OrdinalIgnoreCase);
            if (!isDll && !isFolder) continue;   // only vicex.dll and the vicex folder; INSTALL.txt and the like stay out
            if (entry.FullName.EndsWith('/'))
            {
                Directory.CreateDirectory(target);
                continue;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            entry.ExtractToFile(target, overwrite: true);
        }

        _config.ViceXInstalled[key] = tag;
        _configService.Save(_config);
    }
}
