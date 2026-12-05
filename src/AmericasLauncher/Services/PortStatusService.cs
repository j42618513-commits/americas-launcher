// SPDX-License-Identifier: GPL-2.0-only
using System.Net.Http;
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>One build of "The race" on portwatch-vi.xyz, as shown in the launcher.</summary>
public sealed record RaceEntry(
    int Rank,
    string Name,
    bool HasRepo,
    string RepoUrl,
    string ScoreText,
    double Score,
    string Reached,
    string FpsText,
    string RenderText,
    string MemoryText,
    string RtText,
    string PlatformText,
    string GpuText,
    string Status,
    string ReportUrl);

public sealed record PortStatusReport(string UpdatedAt, RaceEntry? Leader, double Top3Average, IReadOnlyList<RaceEntry> Race);

/// <summary>
/// Reads portwatch-vi.xyz/data/community.json (the site's main bar and race, from PortWatch Lab player tests).
/// Rules, as on the site: status "testing" with a score; at least 10 reports with evidence; builds the site took
/// down for a DMCA notice are not ranked. Ranked by score, then by number of testers.
/// </summary>
public sealed class PortStatusService
{
    public const string SiteUrl = "https://portwatch-vi.xyz/";

    /// <summary>The PortWatch Lab report page of one build; the build's key (e.g. victory-xmem) follows the #report/.</summary>
    public const string ReportUrlPrefix = "https://portwatch-vi.xyz/lab/#report/";

    private static readonly string[] CommunityUrls =
    [
        "https://portwatch-vi.xyz/data/community.json",
        "https://raw.githubusercontent.com/4lwayz/portwatch-vi/main/data/community.json"
    ];

    /// <summary>Repositories the site disabled after a DMCA notice (its tracker note, 1 Dec 2026).</summary>
    private static readonly HashSet<string> RetiredRepos = new(StringComparer.OrdinalIgnoreCase)
    {
        "trustno1-coder/VIctory-NVIDIA",
        "DexNom/VIctory"
    };

    private const int MinEvidence = 10;

    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd($"AmericasLauncher/{LauncherUpdateService.CurrentVersionString}");
        return client;
    }

    private sealed record Ranked(JsonElement Build, string Name, string Repo, double Score, int Testers, int Evidence,
        string Reached, int Index, string Key);

    public async Task<PortStatusReport> FetchAsync(CancellationToken ct = default)
    {
        string? json = null;
        Exception? lastError = null;
        foreach (var url in CommunityUrls)
        {
            try { json = await Http.GetStringAsync(url, ct); break; }
            catch (Exception ex) { lastError = ex; }
        }
        if (json == null) throw lastError ?? new HttpRequestException("Failed to fetch PortWatch VI data.");

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var updated = Str(root, "updated", "");

        var ranked = new List<Ranked>();
        if (root.TryGetProperty("builds", out var builds) && builds.ValueKind == JsonValueKind.Object)
        {
            foreach (var prop in builds.EnumerateObject())
            {
                var b = prop.Value;
                if (!string.Equals(Str(b, "status", ""), "testing", StringComparison.OrdinalIgnoreCase)) continue;
                if (!b.TryGetProperty("lab", out var lab) || lab.ValueKind != JsonValueKind.Object) continue;
                if (!lab.TryGetProperty("score", out var sc) || !sc.TryGetDouble(out var score)) continue;
                var repo = Str(b, "repo", "");
                if (repo.Length > 0 && RetiredRepos.Contains(repo)) continue;
                var evidence = Int(b, "withEvidence");
                if (evidence < MinEvidence) continue;
                ranked.Add(new Ranked(b, Str(b, "name", prop.Name), repo, score, Int(b, "testers"), evidence,
                    Str(lab, "reached", "groundwork"), ranked.Count, prop.Name));
            }
        }

        ranked.Sort((a, c) => { var x = c.Score.CompareTo(a.Score); return x != 0 ? x : c.Testers.CompareTo(a.Testers); });

        var race = ranked.Take(10).Select((r, i) => ToEntry(r, i + 1)).ToList();
        var top3 = ranked.Count > 0 ? Math.Round(ranked.Take(3).Average(x => x.Score), 1) : 0;
        var leader = race.FirstOrDefault();
        return new PortStatusReport(updated, leader, top3, race);
    }

    private static RaceEntry ToEntry(Ranked r, int rank)
    {
        var b = r.Build;
        var gta = b.TryGetProperty("gta", out var g) && g.ValueKind == JsonValueKind.Object ? g : default;
        var tracks = b.TryGetProperty("lab", out var lab) && lab.TryGetProperty("tracks", out var t) ? t : default;

        var fps = Num(gta, "fps");
        var fpsRange = b.TryGetProperty("fpsRange", out var fr) && fr.ValueKind == JsonValueKind.Array && fr.GetArrayLength() == 2
            ? $" ({Num(fr[0]):0.#}–{Num(fr[1]):0.#})" : "";
        var fpsText = fps > 0 ? $"{fps:0.#} FPS{fpsRange}" : "-";

        var render = Num(tracks, "render");
        var renderText = render > 0 ? $"{render * 100:0}%" : "-";

        var vram = Num(gta, "vramGb");
        var ram = Num(gta, "ramGb");
        var memText = vram > 0 || ram > 0
            ? $"{(vram > 0 ? $"{vram:0.#} GB VRAM" : "")}{(vram > 0 && ram > 0 ? " · " : "")}{(ram > 0 ? $"{ram:0} GB RAM" : "")}"
            : "-";

        var rt = Str(b, "rt", "");
        var rtText = rt switch { "on" => "RT on", "off" => "RT off", _ => "RT -" };

        var gpus = new List<string>();
        if (b.TryGetProperty("byVendor", out var bv) && bv.ValueKind == JsonValueKind.Object)
            foreach (var v in bv.EnumerateObject())
                gpus.Add(v.Name.Equals("NVIDIA", StringComparison.OrdinalIgnoreCase) ? "Nvidia" :
                         v.Name.Equals("AMD", StringComparison.OrdinalIgnoreCase) ? "AMD" : v.Name);
        var gpuText = gpus.Count == 0 ? "-" : string.Join(" / ", gpus);

        var repo = r.Repo;
        var hasRepo = repo.Contains('/');
        var testers = Int(b, "testers");
        return new RaceEntry(
            rank, r.Name, hasRepo, hasRepo ? "https://github.com/" + repo : "",
            $"{r.Score:0.0}%", r.Score, ReachedLabel(r.Reached),
            fpsText, renderText, memText, rtText,
            $"{testers} testers · {r.Evidence} with evidence", gpuText, "",
            ReportUrlPrefix + Uri.EscapeDataString(r.Key));
    }

    private static string ReachedLabel(string key) => key switch
    {
        "loads" => "Exe runs",
        "boots" => "First frame",
        "menu" => "Main menu",
        "world" => "In the world",
        "playable" => "Playable",
        "complete" => "Complete",
        _ => "Groundwork"
    };

    private static double Num(JsonElement obj, string prop) =>
        obj.ValueKind == JsonValueKind.Object && obj.TryGetProperty(prop, out var el) && el.ValueKind == JsonValueKind.Number && el.TryGetDouble(out var v) ? v : 0.0;

    private static double Num(JsonElement el) => el.ValueKind == JsonValueKind.Number && el.TryGetDouble(out var v) ? v : 0.0;

    private static int Int(JsonElement obj, string prop) =>
        obj.ValueKind == JsonValueKind.Object && obj.TryGetProperty(prop, out var el) && el.ValueKind == JsonValueKind.Number && el.TryGetInt32(out var v) ? v : 0;

    private static string Str(JsonElement obj, string prop, string fallback) =>
        obj.ValueKind == JsonValueKind.Object && obj.TryGetProperty(prop, out var el) && el.ValueKind == JsonValueKind.String ? el.GetString() ?? fallback : fallback;
}
