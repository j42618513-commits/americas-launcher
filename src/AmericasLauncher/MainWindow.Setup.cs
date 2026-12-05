// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    // ---- Custom Runners: rename (Launch page, pencil on the card) -----------------------------------------------

    private void ApplyCustomRunnerNames()
    {
        foreach (var p in _profiles.Where(p => p.IsCustom))
            if (_config.CustomRunnerNames.TryGetValue(p.Id, out var name) && !string.IsNullOrWhiteSpace(name))
                p.Name = name;
    }

    private void RenameRunner_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;   // not a click on the card
        if (sender is not Button { Tag: RunnerProfile profile } || !profile.IsCustom) return;
        var name = AskText("Rename runner", "Name for this Custom Runner:", profile.Name);
        if (name == null) return;
        name = name.Trim();
        if (name.Length == 0) return;
        if (name.Length > 40) name = name[..40];
        profile.Name = name;
        _config.CustomRunnerNames[profile.Id] = name;
        _configService.Save(_config);
        UpdateOneClickState();
    }

    /// <summary>A small window in the launcher's colours with one text box. Null when cancelled.</summary>
    private string? AskText(string title, string label, string initial)
    {
        var box = new TextBox
        {
            Text = initial, Background = Hex("#131823"), Foreground = Hex("#F8FAFC"), CaretBrush = Hex("#F8FAFC"),
            BorderBrush = Hex("#2E3A52"), Padding = new Thickness(10, 8, 10, 8), FontSize = 13, MaxLength = 40
        };
        string? result = null;
        var win = NewDialog(title, 420, 190);
        var ok = new Button { Content = "OK", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(22, 8, 22, 8), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        ok.Click += (_, _) => { result = box.Text; win.Close(); };
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new UIElement[] { Txt(label), box }, ok, cancel);
        win.Loaded += (_, _) => { box.Focus(); box.SelectAll(); };
        win.ShowDialog();
        return result;
    }

    private static Brush Hex(string hex) => (Brush)new BrushConverter().ConvertFromString(hex)!;

    private static TextBlock Txt(string text, double size = 13, string color = "#CBD5E1") => new()
    {
        Text = text, FontSize = size, Foreground = Hex(color), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8)
    };

    private Window NewDialog(string title, double width, double height)
    {
        var win = new Window
        {
            Title = title, Owner = this, Width = width, Height = height, WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = Hex("#191E29"), Foreground = Hex("#F8FAFC"), ShowInTaskbar = false, ResizeMode = ResizeMode.CanResize
        };
        win.Loaded += (_, _) => Localizer.Apply(win);   // the launcher language
        return win;
    }

    private static UIElement DialogLayout(IEnumerable<UIElement> body, params Button[] buttons)
    {
        var grid = new Grid { Margin = new Thickness(20) };
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var stack = new StackPanel();
        foreach (var e in body) stack.Children.Add(e);
        grid.Children.Add(stack);
        var bar = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
        foreach (var b in buttons) bar.Children.Add(b);
        Grid.SetRow(bar, 1);
        grid.Children.Add(bar);
        return grid;
    }

    // ---- Home > Quick Play --------------------------------------------------------------------------------------

    private bool _oneClickUpdateReady;   // the button says "Update" (a check found something)

    private RunnerProfile? OneClickProfile =>
        string.IsNullOrEmpty(_config.OneClickRunnerId) ? null : _profiles.FirstOrDefault(p => p.Id == _config.OneClickRunnerId);

    private void UpdateOneClickState()
    {
        if (OneClickInfoText == null) return;
        var p = OneClickProfile;
        var has = p != null;
        var nvidia = p != null && IsNvidiaProfile(p);
        OneClickInfoText.Text = has
            ? $"Runner: {p!.Name}. Check Update, Build, then Play."
            : "Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play.";
        OneClickSetupButton.Visibility = has ? Visibility.Collapsed : Visibility.Visible;
        OneClickCheckButton.Visibility = OneClickBuildButton.Visibility = OneClickPlayButton.Visibility = has ? Visibility.Visible : Visibility.Collapsed;
        OneClickCheckButton.Content = _oneClickUpdateReady ? "Update" : "Check Update";
        OneClickBuildButton.IsEnabled = has && !nvidia;
        OneClickBuildButton.ToolTip = nvidia ? "Darner has nothing to build: Update downloads darner.exe." : null;
        OneClickChangeButton.IsEnabled = has;
        OneClickDeleteButton.IsEnabled = has;
        if (!has) OneClickStatusText.Text = "";
    }

    private void OneClickGear_Click(object sender, RoutedEventArgs e) => OneClickMenu.IsOpen = !OneClickMenu.IsOpen;

    private void OneClickDelete_Click(object sender, RoutedEventArgs e)
    {
        OneClickMenu.IsOpen = false;
        if (OneClickProfile == null) return;
        if (LocBox.Show("Delete the Quick Play setup? Installed runners and their settings are kept.", "Delete Setup",
                MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK) return;
        _config.OneClickRunnerId = "";
        _configService.Save(_config);
        _oneClickUpdateReady = false;
        UpdateOneClickState();
    }

    private void OneClickChange_Click(object sender, RoutedEventArgs e)
    {
        OneClickMenu.IsOpen = false;
        if (OneClickProfile is { } p) ShowRunnerSettingsPopup(p, finishSetup: false);
    }

    /// <summary>New Setup: pick a runner, then its settings in a pop-up; Save finishes the setup.</summary>
    private void OneClickNewSetup_Click(object sender, RoutedEventArgs e)
    {
        OneClickMenu.IsOpen = false;
        if (OneClickProfile != null &&
            LocBox.Show("Start a new setup? It replaces the current one.", "New Setup", MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK)
            return;

        var list = new ListBox
        {
            ItemsSource = _profiles.ToList(), DisplayMemberPath = "Name", Background = Hex("#131823"), Foreground = Hex("#F8FAFC"),
            BorderBrush = Hex("#2E3A52"), FontSize = 13, Height = 260, SelectedIndex = 0
        };
        RunnerProfile? picked = null;
        var win = NewDialog("New Setup", 460, 440);
        var next = new Button { Content = "Next", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(22, 8, 22, 8), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        next.Click += (_, _) => { picked = list.SelectedItem as RunnerProfile; if (picked != null) win.Close(); };
        cancel.Click += (_, _) => win.Close();
        list.MouseDoubleClick += (_, _) => { picked = list.SelectedItem as RunnerProfile; if (picked != null) win.Close(); };
        win.Content = DialogLayout(new UIElement[] { Txt("1. Choose the runner for Quick Play:", 14, "#F8FAFC"), list }, next, cancel);
        win.ShowDialog();
        if (picked != null) ShowRunnerSettingsPopup(picked, finishSetup: true);
    }

    /// <summary>
    /// Shows the runner's own settings (the same controls as on the Nvidia page, or in Settings) in a pop-up: the controls are
    /// moved into the pop-up and put back when it closes. "Save" saves them, closes the pop-up and, for a new setup, finishes it.
    /// </summary>
    private void ShowRunnerSettingsPopup(RunnerProfile profile, bool finishSetup)
    {
        Expander host;
        string title;
        if (IsNvidiaProfile(profile))
        {
            host = NvSettingsExpander;
            title = "Darner: DLSS settings";
            LoadNvidiaSettings();
        }
        else if (profile.IsCustom)
        {
            host = CustomRunnersExpander;
            title = $"{profile.Name}: Custom Runner settings";
        }
        else
        {
            host = RunnerSettingsExpander;
            title = $"{profile.Name}: Recommended settings & Launch options";
            _launchOptionsTarget = profile;
            LoadLaunchOptionsEditor();
        }

        if (host.Content is not UIElement content) return;
        host.Content = null;

        var scroller = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = content };
        var save = new Button
        {
            Content = finishSetup ? "Save and finish setup" : "Save and close", Style = (Style)FindResource("PatriotBlueButton"),
            Padding = new Thickness(22, 8, 22, 8), Margin = new Thickness(0, 0, 8, 0)
        };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog(title, 940, 760);
        win.MinWidth = 700;
        var grid = new Grid { Margin = new Thickness(20) };
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.Children.Add(scroller);
        var bar = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
        bar.Children.Add(save);
        bar.Children.Add(cancel);
        Grid.SetRow(bar, 1);
        grid.Children.Add(bar);
        win.Content = grid;

        var saved = false;
        save.Click += (_, _) =>
        {
            if (!SaveRunnerSettings(profile)) return;
            saved = true;
            win.Close();
        };
        cancel.Click += (_, _) => win.Close();
        win.Closed += (_, _) =>
        {
            scroller.Content = null;   // the controls go back where they were
            host.Content = content;
        };
        win.ShowDialog();

        if (saved && finishSetup)
        {
            _config.OneClickRunnerId = profile.Id;
            _configService.Save(_config);
            _oneClickUpdateReady = false;
            if (!IsNvidiaProfile(profile)) RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(p => p.Id == profile.Id);
            UpdateOneClickState();
            OneClickStatusText.Text = "Setup saved. Press Check Update.";
        }
    }

    /// <summary>Saves what the pop-up shows; false (pop-up stays open) when something is missing.</summary>
    private bool SaveRunnerSettings(RunnerProfile profile)
    {
        if (IsNvidiaProfile(profile))
        {
            // Locked until the game ran once (it creates the settings file): then there is nothing to save yet.
            if (NvSettingsBody.IsEnabled) NvSaveSettings_Click(this, new RoutedEventArgs());
            return true;
        }
        if (profile.IsCustom)
        {
            var (box, _) = CustomUi(profile.Id);
            if (string.IsNullOrWhiteSpace(box?.Text))
            {
                LocBox.Show("Enter the GitHub URL of this Custom Runner first.", "Custom Runner", MessageBoxButton.OK, MessageBoxImage.Information);
                return false;
            }
            SaveCustomUrl(profile.Id);
            return true;
        }
        FlushLaunchOptionsSave();
        return true;
    }

    // Check Update / Update ------------------------------------------------------------------------------------

    private async void OneClickCheck_Click(object sender, RoutedEventArgs e)
    {
        if (OneClickProfile is not { } p) return;

        if (_oneClickUpdateReady)
        {
            _oneClickUpdateReady = false;
            UpdateOneClickState();
            if (IsNvidiaProfile(p))
            {
                NvidiaNavButton.IsChecked = true;
                NvidiaInstall_Click(this, new RoutedEventArgs());
            }
            else
            {
                RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(x => x.Id == p.Id);
                LaunchNavButton.IsChecked = true;   // the log is on the Launch page
                if (_config.ReviewBeforeBuild) UpdateSource_Click(this, new RoutedEventArgs());
                else Install_Click(this, new RoutedEventArgs());
            }
            return;
        }

        OneClickCheckButton.IsEnabled = false;
        OneClickStatusText.Text = "Checking...";
        try
        {
            if (IsNvidiaProfile(p))
            {
                if (!NvidiaInstalled) { _oneClickUpdateReady = true; OneClickStatusText.Text = "darner.exe is not downloaded yet. Press Update."; }
                else
                {
                    var latest = (await GetLatestNvidiaAsync()).Tag;
                    if (latest.Length == 0) OneClickStatusText.Text = "Could not read the latest release.";
                    else if (!string.Equals(latest, _config.NvidiaTag, StringComparison.OrdinalIgnoreCase))
                    { _oneClickUpdateReady = true; OneClickStatusText.Text = $"A new release is available ({latest}). Press Update."; }
                    else OneClickStatusText.Text = $"Up to date (release {latest}).";
                }
            }
            else if (IsMissingCustomUrl(p))
            {
                OneClickStatusText.Text = "This Custom Runner has no GitHub URL yet. Use the gear > Change Settings.";
            }
            else
            {
                var st = await _runners.CheckForUpdateAsync(p);
                switch (st)
                {
                    case UpdateStatus.UpToDate: OneClickStatusText.Text = "Up to date."; break;
                    case UpdateStatus.UpdateAvailable: _oneClickUpdateReady = true; OneClickStatusText.Text = "A new release is available. Press Update."; break;
                    case UpdateStatus.NotInstalled: _oneClickUpdateReady = true; OneClickStatusText.Text = "Not installed yet. Press Update to download it, then Build."; break;
                    default: OneClickStatusText.Text = "Could not check (offline or git missing)."; break;
                }
            }
        }
        catch (Exception ex)
        {
            OneClickStatusText.Text = "Could not check: " + ex.Message;
        }
        finally
        {
            OneClickCheckButton.IsEnabled = true;
            UpdateOneClickState();
        }
    }

    private void OneClickBuild_Click(object sender, RoutedEventArgs e)
    {
        if (OneClickProfile is not { } p || IsNvidiaProfile(p)) return;
        RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(x => x.Id == p.Id);
        LaunchNavButton.IsChecked = true;
        Install_Click(this, new RoutedEventArgs());   // Build with Review Before Build on, else download and build
    }

    private void OneClickPlay_Click(object sender, RoutedEventArgs e)
    {
        if (OneClickProfile is not { } p) return;
        if (IsNvidiaProfile(p))
        {
            NvidiaNavButton.IsChecked = true;
            NvidiaFramegen_Click(this, new RoutedEventArgs());
            return;
        }
        RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(x => x.Id == p.Id);
        LaunchNavButton.IsChecked = true;
        Launch_Click(this, new RoutedEventArgs());
    }
}
