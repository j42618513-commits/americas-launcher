// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Models;

public sealed class AppConfig
{
    /// <summary>Darner page: the folder darner.exe was downloaded to (next to the game files and exe).</summary>
    public string NvidiaFolder { get; set; } = "";

    /// <summary>FoxHound page: the release tag of the FoxHound zip that was unpacked.</summary>
    public string FoxHoundTag { get; set; } = "";
    public string ReVIctoryTag { get; set; } = "";
    public string CnfTag { get; set; } = "";
    public string ReVIctoryFolder { get; set; } = "";

    /// <summary>Darner page: the release tag of the darner.exe that was downloaded.</summary>
    public string NvidiaTag { get; set; } = "";

    /// <summary>Leila page-less runner: the folder its leila.exe was downloaded to.</summary>
    public string LeilaFolder { get; set; } = "";

    /// <summary>Leila: the release tag of the leila.exe that was downloaded.</summary>
    public string LeilaTag { get; set; } = "";

    /// <summary>Custom Runner id -> the name the user gave it (Launch page, pencil on the card).</summary>
    public Dictionary<string, string> CustomRunnerNames { get; set; } = new();

    /// <summary>Home > Quick Play: the runner of the finished setup ("" = no setup).</summary>
    public string OneClickRunnerId { get; set; } = "";

    public string GameFolder { get; set; } = "";
    public string GameExe { get; set; } = "";
    public string SelectedRunnerId { get; set; } = "nvidia";
    /// <summary>Apply each runner's recommended settings when it starts (your own Launch Options win over them).</summary>
    public bool UseRecommended { get; set; } = true;
    public bool AutoUpdate { get; set; } = false;

    /// <summary>Launcher language: "en", "ru", "es", "fr", "tr", "pl" or "pt".</summary>
    public string Language { get; set; } = "en";

    /// <summary>
    /// On (default): "Update Source" only downloads and "Build" only builds, so new runner code can be checked in between.
    /// Off: one "Install / Update" button downloads and builds a runner.
    /// </summary>
    public bool ReviewBeforeBuild { get; set; } = true;
    public string? PendingUpdateNotes { get; set; }
    public string? PendingUpdateVersion { get; set; }
    public string CustomRunnersDir { get; set; } = "";
    public string CustomCacheDir { get; set; } = "";
    public string CustomRunnerGitUrl { get; set; } = "";
    public string CustomRunner2GitUrl { get; set; } = "";
    public string CustomRunner3GitUrl { get; set; } = "";

    /// <summary>Runner id -> true when Xbox Series S is chosen (legacy, migrated to ConsoleMode).</summary>
    public Dictionary<string, bool> SeriesS { get; set; } = new();

    /// <summary>Runner id -> "x", "s", or "off" (default "x").</summary>
    public Dictionary<string, string> ConsoleMode { get; set; } = new();

    /// <summary>Runner id -> "amd", "nvidia", or "off": the graphics card whose recommended settings are used.</summary>
    public Dictionary<string, string> RunnerGpu { get; set; } = new();

    /// <summary>Runner id -> installed source revision (short git hash).</summary>
    public Dictionary<string, string> InstalledVersions { get; set; } = new();

    /// <summary>Auto Save: runner label ("Darner" or "VIctory") -> the name of the save installed there.</summary>
    public Dictionary<string, string> AutoSaveInstalled { get; set; } = new();

    /// <summary>ViceX-Darner: runner key (Darner or VIctory) to the release tag installed for it.</summary>
    public Dictionary<string, string> ViceXInstalled { get; set; } = new();
    /// <summary>World Smith Trainer VI: runner key ("Darner" or "VIctory") -> installed release tag.</summary>
    public Dictionary<string, string> WorldSmithInstalled { get; set; } = new();
}
