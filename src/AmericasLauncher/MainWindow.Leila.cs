// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;
using Microsoft.Win32;

namespace AmericasLauncher;

/// <summary>
/// Leila (github.com/tshadofr/Leila): a prebuilt runner. Install last / Install old on the Launch tab download leila.exe
/// from its GitHub releases into a folder the user picks; Launch starts leila.exe and nothing else (Leila sets up its
/// own game folder and settings). Nothing is built, and it has no page of its own.
/// </summary>
public partial class MainWindow
{
    private const string LeilaId = "leila";
    private const string LeilaRepo = "tshadofr/Leila";
    private const string LeilaExeName = "leila.exe";

    // SHA-256 of leila.exe as the release notes of each tag give it. A tag listed here is checked before the file is kept;
    // a tag that is not listed is downloaded and its hash is written to the log.
    private static readonly Dictionary<string, string> LeilaSha256 = new(StringComparer.OrdinalIgnoreCase)
    {
        ["v1.0.0"] = "c79e0264a17807e407ba15d8a8f05d6329b3418352e32e7afc8fcea902190b08",
    };

    private bool _leilaBusy;

    private static bool IsLeila(RunnerProfile p) => string.Equals(p.Id, LeilaId, StringComparison.OrdinalIgnoreCase);

    private string LeilaExe => string.IsNullOrWhiteSpace(_config.LeilaFolder) ? "" : Path.Combine(_config.LeilaFolder, LeilaExeName);
    private bool LeilaInstalled => LeilaExe != "" && File.Exists(LeilaExe);

    /// <summary>Installed: Leila by its leila.exe in the chosen folder; every other runner by its own check.</summary>
    private bool RunnerInstalled(RunnerProfile p) => IsLeila(p) ? LeilaInstalled : _runners.IsInstalled(p);

    /// <summary>Leila shows Install last / Install old in place of Install / Update.</summary>
    private void UpdateLeilaButtons()
    {
        if (LeilaInstallLastButton == null) return;
        var leila = Selected is { } p && IsLeila(p);
        InstallButton.Visibility = leila ? Visibility.Collapsed : Visibility.Visible;
        LeilaInstallLastButton.Visibility = leila ? Visibility.Visible : Visibility.Collapsed;
        LeilaInstallOldButton.Visibility = leila ? Visibility.Visible : Visibility.Collapsed;
        var idle = !_leilaBusy && _launchCts == null;
        LeilaInstallLastButton.IsEnabled = idle;
        LeilaInstallOldButton.IsEnabled = idle;
    }

    /// <summary>Releases of Leila that have a leila.exe, newest first. Install last takes the first one.</summary>
    private static async Task<List<(string Tag, string Label, string Url)>> LeilaReleasesAsync()
    {
        var list = new List<(string Tag, string Label, string Url)>();
        using var resp = await NvidiaHttp.GetAsync($"https://api.github.com/repos/{LeilaRepo}/releases?per_page=30");
        resp.EnsureSuccessStatusCode();
        using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        foreach (var rel in doc.RootElement.EnumerateArray())
        {
            if (rel.TryGetProperty("draft", out var draft) && draft.ValueKind == System.Text.Json.JsonValueKind.True) continue;
            var tag = JsonText(rel, "tag_name");
            var name = JsonText(rel, "name");
            var url = "";
            if (rel.TryGetProperty("assets", out var assets) && assets.ValueKind == System.Text.Json.JsonValueKind.Array)
                foreach (var asset in assets.EnumerateArray())
                    if (string.Equals(JsonText(asset, "name"), LeilaExeName, StringComparison.OrdinalIgnoreCase))
                        url = JsonText(asset, "browser_download_url");
            if (tag.Length == 0 || url.Length == 0) continue;
            list.Add((tag, name.Length > 0 ? name : tag, url));
        }
        return list;
    }

    private async void LeilaInstallLast_Click(object sender, RoutedEventArgs e) => await LeilaInstallAsync(null, null);

    private async void LeilaInstallOld_Click(object sender, RoutedEventArgs e)
    {
        if (_leilaBusy || _launchCts != null) return;
        _leilaBusy = true;
        UpdateLeilaButtons();
        List<(string Tag, string Label, string Url)> releases;
        try { releases = await LeilaReleasesAsync(); }
        catch (Exception ex)
        {
            Log("Could not load the Leila releases: " + ex.Message);
            return;
        }
        finally
        {
            _leilaBusy = false;
            UpdateLeilaButtons();
        }

        if (releases.Count == 0)
        {
            LocBox.Show("No releases with a leila.exe were found.", "Install old", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var win = NewDialog("Install an older version", 520, 560);
        var list = new StackPanel();
        foreach (var (tag, label, url) in releases)
        {
            var installed = string.Equals(tag, _config.LeilaTag, StringComparison.OrdinalIgnoreCase);
            var button = new Button
            {
                Content = installed ? $"{label}  (installed)" : label,
                Style = (Style)FindResource("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 6),
                ToolTip = tag
            };
            button.Click += async (_, _) =>
            {
                win.Close();
                await LeilaInstallAsync(tag, url);
            };
            list.Children.Add(button);
        }
        var scroll = new ScrollViewer { Content = list, Height = 410, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        win.Content = DialogLayout(new UIElement[] { Txt("Choose a release of leila.exe to download:", 14, "#F8FAFC"), scroll }, close);
        win.ShowDialog();
    }

    /// <summary>Downloads leila.exe (the newest release, or the given tag) into a folder the user picks.</summary>
    private async Task LeilaInstallAsync(string? releaseTag, string? downloadUrl)
    {
        if (_leilaBusy || _launchCts != null) return;
        var dlg = new OpenFolderDialog
        {
            Title = Localizer.T("Choose the folder for leila.exe (Leila sets up its game folder on first start)"),
            InitialDirectory = Directory.Exists(_config.LeilaFolder) ? _config.LeilaFolder : ""
        };
        if (dlg.ShowDialog(this) != true || string.IsNullOrWhiteSpace(dlg.FolderName)) return;

        var folder = dlg.FolderName;
        var target = Path.Combine(folder, LeilaExeName);
        var part = target + ".part";
        _leilaBusy = true;
        UpdateLeilaButtons();
        Log(releaseTag == null ? "Downloading the newest leila.exe..." : $"Downloading leila.exe of release {releaseTag}...");
        try
        {
            var tag = releaseTag ?? "";
            var url = downloadUrl;
            if (url == null)
            {
                var newest = (await LeilaReleasesAsync()).FirstOrDefault();
                if (newest.Url == null) throw new InvalidOperationException("no release with a leila.exe was found");
                tag = newest.Tag;
                url = newest.Url;
            }

            using (var resp = await NvidiaHttp.GetAsync(url, System.Net.Http.HttpCompletionOption.ResponseHeadersRead))
            {
                resp.EnsureSuccessStatusCode();
                await using var input = await resp.Content.ReadAsStreamAsync();
                await using var output = new FileStream(part, FileMode.Create, FileAccess.Write, FileShare.None);
                await input.CopyToAsync(output);
            }

            // Leila's release notes give the file's SHA-256 for each release: a listed release that does not match is not kept.
            string hash;
            await using (var check = File.OpenRead(part))
                hash = Convert.ToHexString(await SHA256.HashDataAsync(check)).ToLowerInvariant();
            if (LeilaSha256.TryGetValue(tag, out var expected))
            {
                if (!string.Equals(hash, expected, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException($"the SHA-256 does not match the release notes of {tag}; leila.exe was not kept");
                Log($"SHA-256 matches the release notes of {tag}.");
            }
            else
                Log($"SHA-256 of this release is not listed in the launcher ({hash}); it is not verified.");

            File.Move(part, target, overwrite: true);
            _config.LeilaFolder = folder;
            _config.LeilaTag = tag;
            _configService.Save(_config);
            Log($"Downloaded: {target}" + (tag.Length > 0 ? $" (release {tag})" : ""));
        }
        catch (Exception ex)
        {
            try { if (File.Exists(part)) File.Delete(part); } catch { /* ignore */ }
            Log("Install failed: " + ex.Message);
        }
        finally
        {
            _leilaBusy = false;
            UpdateLeilaButtons();
            RefreshVersionAsync().ConfigureAwait(false);
        }
    }

    /// <summary>Launch for Leila: starts leila.exe with no arguments. Leila itself handles the rest.</summary>
    private void LaunchLeila(RunnerProfile profile)
    {
        var cts = new CancellationTokenSource();
        _launchCts = cts;
        _launchProfile = profile;
        SetLaunchUi(true);
        try
        {
            var process = Process.Start(new ProcessStartInfo(LeilaExe)
            {
                WorkingDirectory = _config.LeilaFolder,
                UseShellExecute = false
            }) ?? throw new InvalidOperationException("leila.exe did not start");
            process.EnableRaisingEvents = true;
            process.Exited += (_, _) =>
            {
                try { Dispatcher.Invoke(() => EndLaunch(cts)); }
                catch { /* the window is closing */ }
            };
            _runningProcess = process;
            Log("Started leila.exe.");
        }
        catch (Exception ex)
        {
            Log("ERROR: " + ex.Message);
            EndLaunch(cts);
        }
    }
}
