// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>
/// CNF's "3. Game settings": the options of the game's F10 menu. Picture is shown directly, Untested under Other settings.
/// Each change is written into the game's settings.ini (data\TITLE_ID\settings.ini) at once, like the game's own menu does.
/// </summary>
public partial class MainWindow
{
    private const string CnfPictureSection = "picture";
    private const string CnfUntestedSection = "untested";

    private readonly Dictionary<string, (ComboBox Box, string Section)> _cnfCombos = new();
    private bool _cnfLoading;

    /// <summary>The title's data folder (data\TITLE_ID), where settings.ini and saves are. Null until the game has made it.</summary>
    private string? CnfTitleFolder()
    {
        var saves = FindSavesFolderIn(Path.Combine(CnfFolderPath, "data"));
        return saves == null ? null : Path.GetDirectoryName(saves);
    }

    private void BuildCnfSettings()
    {
        foreach (var s in CnfSettings.Picture) CnfPicturePanel.Children.Add(BuildCnfRow(s, CnfPictureSection));
        foreach (var s in CnfSettings.Untested) CnfOtherPanel.Children.Add(BuildCnfRow(s, CnfUntestedSection));
    }

    private FrameworkElement BuildCnfRow(CnfSetting s, string section)
    {
        var panel = new StackPanel { Margin = new Thickness(0, 0, 24, 12), Width = 270 };
        panel.Children.Add(new TextBlock
        {
            Text = s.Label.ToUpperInvariant(),
            FontSize = 11.5,
            FontWeight = FontWeights.SemiBold,
            Foreground = new SolidColorBrush(Color.FromRgb(0x94, 0xA3, 0xB8)),
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 4),
            ToolTip = s.Hint
        });
        var combo = new ComboBox { Width = 260, HorizontalAlignment = HorizontalAlignment.Left, ToolTip = s.Hint };
        if (TryFindResource("ModernComboBox") is Style style) combo.Style = style;
        foreach (var (value, text) in s.Values)
            combo.Items.Add(new ComboBoxItem { Tag = value, Content = text });
        combo.SelectedIndex = 0;
        combo.SelectionChanged += (_, _) =>
        {
            if (!_cnfLoading && IsLoaded && combo.SelectedItem is ComboBoxItem { Tag: string value })
                CnfWriteSetting(s.Key, section, value);
        };
        _cnfCombos[s.Key] = (combo, section);
        panel.Children.Add(combo);
        return panel;
    }

    /// <summary>Shows what settings.ini holds (the game's default for what it does not hold). Disabled until the title's folder exists.</summary>
    private void LoadCnfSettings()
    {
        if (CnfSettingsStatusText == null) return;
        var title = CnfTitleFolder();
        CnfPicturePanel.IsEnabled = title != null;
        CnfOtherExpander.IsEnabled = title != null;
        if (title == null)
        {
            CnfSettingsStatusText.Text = "Not found yet. Start CNF once, so its data\\TITLE_ID folder is made, then open this page again.";
            return;
        }

        var file = Path.Combine(title, "settings.ini");
        var values = ParseIniValues(File.Exists(file) ? File.ReadAllText(file) : "");
        _cnfLoading = true;
        try
        {
            foreach (var s in CnfSettings.Picture.Concat(CnfSettings.Untested))
            {
                if (!_cnfCombos.TryGetValue(s.Key, out var entry)) continue;
                var value = values.TryGetValue(s.Key, out var v) ? v : s.Default;
                var index = entry.Box.Items.Cast<ComboBoxItem>().ToList().FindIndex(i => (string?)i.Tag == value);
                entry.Box.SelectedIndex = index < 0 ? 0 : index;
            }
        }
        finally { _cnfLoading = false; }
        CnfSettingsStatusText.Text = "Changes are written to " + file + " at once. Some take effect at the next start.";
    }

    private void CnfWriteSetting(string key, string section, string value)
    {
        var title = CnfTitleFolder();
        if (title == null) return;
        var file = Path.Combine(title, "settings.ini");
        try
        {
            var text = CnfSetIniValue(File.Exists(file) ? File.ReadAllText(file) : "", section, key, value);
            var temp = file + ".new";
            File.WriteAllText(temp, text);
            File.Move(temp, file, overwrite: true);
            CnfSettingsStatusText.Text = $"{key} = {value} written to settings.ini.";
        }
        catch (Exception ex)
        {
            CnfSettingsStatusText.Text = "Not written: " + ex.Message;
        }
    }

    /// <summary>Key / value pairs of an ini text (comments after ; or # are dropped).</summary>
    private static Dictionary<string, string> ParseIniValues(string text)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var raw in text.Split('\n'))
        {
            var t = raw.Trim();
            if (t.Length == 0 || t[0] is ';' or '#' or '[') continue;
            var eq = t.IndexOf('=');
            if (eq <= 0) continue;
            var value = t[(eq + 1)..].Split(';', '#')[0].Trim();
            values[t[..eq].Trim()] = value;
        }
        return values;
    }

    /// <summary>
    /// The text with key = value in place of the key's line, else added at the end of its section (the section is added at
    /// the end of the file when missing). Every other line, and every comment, stays as it is.
    /// </summary>
    private static string CnfSetIniValue(string text, string section, string key, string value)
    {
        var lines = text.Replace("\r\n", "\n").Split('\n').ToList();
        var line = key + " = " + value;
        for (var i = 0; i < lines.Count; i++)
        {
            var t = lines[i].Trim();
            if (t.Length == 0 || t[0] is ';' or '#' or '[') continue;
            var eq = t.IndexOf('=');
            if (eq > 0 && t[..eq].Trim() == key)
            {
                lines[i] = line;
                return string.Join("\n", lines);
            }
        }

        var header = "[" + section + "]";
        var h = lines.FindIndex(l => l.Trim() == header);
        if (h < 0)
        {
            if (lines.Count > 0 && lines[^1].Length > 0) lines.Add("");
            lines.Add(header);
            lines.Add(line);
        }
        else
        {
            var next = h + 1;
            while (next < lines.Count && !lines[next].Trim().StartsWith('[')) next++;
            var at = next;
            while (at > h + 1 && lines[at - 1].Trim().Length == 0) at--;
            lines.Insert(at, line);
        }
        return string.Join("\n", lines);
    }
}
