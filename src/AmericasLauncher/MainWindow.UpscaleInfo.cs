// SPDX-License-Identifier: GPL-2.0-only
using System.Windows;

namespace AmericasLauncher;

/// <summary>
/// The Upscale box on the Nvidia page: the input (drawn) and output sizes of the picture chosen, following the
/// rules of Darner's own play code (DLSS mode sets the drawn size; the output is the chosen picture size).
/// </summary>
public partial class MainWindow
{
    private void NvidiaPreload_Click(object sender, RoutedEventArgs e)
    {
        if (!NvidiaInstalled || _nvidiaRunning) return;
        _preloadOnce = true;   // read by NvidiaFramegen_Click, which then clears it
        NvidiaFramegen_Click(sender, e);
    }

    /// <summary>Recomputes the Upscale box from the picture, DLSS, frame generation type and console chosen.</summary>
    private void UpdateUpscaleInfo()
    {
        if (UpscaleInputText == null || NvConsoleBox == null || NvDlssBox == null || NvFgTypeBox == null) return;
        var (input, output, _) = NvSelectedTag(NvConsoleBox) == "series-s"
            ? SeriesSUpscale(NvSelectedTag(NvDlssBox), NvSelectedTag(NvFgTypeBox))
            : SeriesXUpscale(NvSelectedTag(NvDlssBox));
        UpscaleInputText.Text = "Input: " + input;
        UpscaleOutputText.Text = "Output: " + output;
    }

    private static string UpscaleSize(int w, int h) => $"{w}x{h}";

    /// <summary>The DLSS scale factor of a mode (input = output / factor). DLAA draws at the output size.</summary>
    private static double DlssFactor(string mode) => mode switch
    {
        "dlaa" => 1.0,
        "quality" => 1.5,
        "balanced" => 1.724,
        "performance" => 2.0,
        "ultraperformance" => 3.0,
        _ => 1.5
    };

    private static string DlssLabel(string mode) => mode switch
    {
        "dlaa" => "DLAA",
        "quality" => "Quality",
        "balanced" => "Balanced",
        "performance" => "Performance",
        "ultraperformance" => "Ultra Performance",
        _ => "Quality"
    };

    private (string Input, string Output, string Note) SeriesXUpscale(string dlss)
    {
        var picture = NvSelectedTag(NvXResBox);
        var (ow, oh) = picture == "4k" ? (3840, 2160) : (2560, 1440);
        if (dlss == "off")
        {
            if (picture == "1080to1440")
                return (UpscaleSize(1920, 1080), UpscaleSize(ow, oh), "Without DLSS the game draws at 1080p and shows 1440p.");
            return (UpscaleSize(ow, oh), UpscaleSize(ow, oh), "Without DLSS the game draws at the output size.");
        }
        var factor = DlssFactor(dlss);
        var input = UpscaleSize((int)Math.Round(ow / factor), (int)Math.Round(oh / factor));
        var note = dlss == "dlaa"
            ? "DLAA draws at the output size."
            : "DLSS " + DlssLabel(dlss) + " draws the input size and upscales it to the output.";
        if (picture == "1080to1440")
            note += " With DLSS on, the 1080p option gives the same sizes as 1440p.";
        return (input, UpscaleSize(ow, oh), note);
    }

    private (string Input, string Output, string Note) SeriesSUpscale(string dlss, string fgType)
    {
        var outputTag = NvSelectedTag(NvSOutBox);
        var upscaling = dlss != "off" || fgType == "fsr4";
        // The mode: the DLSS one, or without DLSS the one the picture size chosen stands for.
        var mode = dlss != "off" ? dlss : "quality";
        if (!upscaling)
            return ("1280x720", "1920x1080",
                "Without DLSS or FSR 4 the Series S draws at 720p (the game's own upscaler) and shows 1080p. The 1440p and 4K outputs need DLSS on.");
        if (outputTag == "")
        {
            var input = mode switch
            {
                "quality" => (1280, 720),
                "balanced" => (1113, 626),
                "performance" => (960, 540),
                "ultraperformance" => (640, 360),
                _ => (1280, 720)
            };
            return (UpscaleSize(input.Item1, input.Item2), "1920x1080", "DLSS " + DlssLabel(mode) + " draws this size and upscales it to 1080p.");
        }
        // Larger outputs: the scene is 1280x720 (853x480 at 1440p with Ultra Performance).
        var (ow, oh) = outputTag == "4k" ? (3840, 2160) : (2560, 1440);
        var (iw, ih) = outputTag == "1440" && mode == "ultraperformance" ? (853, 480) : (1280, 720);
        var largeNote = outputTag == "4k"
            ? "At 4K the Series S draws at 720p and shows 4K."
            : "At 1440p the Series S draws at 720p (Ultra Performance: 480p) and shows 1440p.";
        if (dlss == "off") largeNote += " Using FSR 4 as the frame generation type.";
        return (UpscaleSize(iw, ih), UpscaleSize(ow, oh), largeNote);
    }
}
