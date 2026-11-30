using System.Globalization;
using System.Text.Json;
using BoardScout.Models;
using System.Text.RegularExpressions;

namespace BoardScout.Views;

/// <summary>
/// Boards BoardScout knows slot by slot. For one of them the Overview names each part the way the board prints it,
/// adds the slots, ports, and headers nothing is plugged into, and says what the manual says about lane sharing.
/// Any other board is drawn only from what the system reports. Shared by both editions.
/// </summary>
internal static partial class BoardProfiles
{
    public sealed record Result(IReadOnlyList<BoardPart> Parts, string? Layout, IReadOnlyList<string> Notes);

    /// <param name="board">The board's maker and model, as firmware reports it.</param>
    /// <param name="fanHelp">What to say on a fan header without a reading (it differs per edition).</param>
    /// <param name="memoryGb">Installed memory, for what the memory slots say about it.</param>
    /// <param name="socket">The processor socket as firmware names it, when it does.</param>
    public static Result Apply(string board, IReadOnlyList<BoardPart> parts, string fanHelp, double memoryGb = 0, string? socket = null)
    {
        var noted = parts.Select(p => p.Note is null && PartNotes.For(p, memoryGb) is { } note ? p with { Note = note } : p).ToList();
        if (socket is not null)
            noted = noted.Select(p => p.Kind != "cpu" ? p : p with
            {
                Silk = p.Silk ?? socket,
                Facts = p.Facts.Prepend(new Fact("Socket", socket)).ToList()
            }).ToList();
        if (Find(board) is { } profile) return FromProfile(profile, noted, fanHelp);
        // Any board: say the headers weren't read, instead of leaving them off the drawing.
        if (!noted.Any(p => p.Zone == "fans" && p.Kind == "fan"))
            noted.Add(new BoardPart("fan-none", "fans", "fan", "Fan headers", "No reading", "info", [], Note: fanHelp));
        return new Result(noted, null, []);
    }

    /// <summary>One board part per cooler, listing every value it reports.</summary>
    public static IEnumerable<BoardPart> Coolers(IReadOnlyList<CoolerDevice> coolers, Func<string, string> scrub) =>
        Live(coolers, scrub).Select((c, i) => new BoardPart(
            "cooler-" + i, "fans", "cooler", scrub(coolers[i].Name), c.Line, "good", c.Facts.ToList(), Live: c.Key,
            Note: "Everything this cooler reports over USB. The maker's own software can hold the device and stop these readings."));

    /// <summary>The same readings as they are right now, keyed to the board parts.</summary>
    public static List<CoolerLive> Live(IReadOnlyList<CoolerDevice> coolers, Func<string, string> scrub) =>
        coolers.Select((c, i) => new CoolerLive($"cooler:{i}", CoolerLine(c),
            c.Sensors.Select(s => new Fact(scrub(s.Label),
                (s.Value.ToString("0.##", CultureInfo.InvariantCulture) + " " + s.Unit).TrimEnd())).ToList())).ToList();

    // The short line on the part: the first temperature (the coolant's) and the pump or first speed.
    private static string CoolerLine(CoolerDevice cooler)
    {
        var temp = cooler.Sensors.FirstOrDefault(s => s.Kind == "temperature");
        var speed = cooler.Sensors.FirstOrDefault(s => s.Kind == "speed" && s.Label.Contains("Pump", StringComparison.OrdinalIgnoreCase))
            ?? cooler.Sensors.FirstOrDefault(s => s.Kind == "speed");
        var words = new[]
        {
            temp is null ? null : temp.Value.ToString("0.#", CultureInfo.InvariantCulture) + " °C",
            speed is null ? null : speed.Value.ToString("0", CultureInfo.InvariantCulture) + " RPM"
        }.Where(w => w is not null);
        var line = string.Join(" · ", words);
        return line.Length > 0 ? line : $"{cooler.Sensors.Count} readings";
    }

    private static string Join(string first, string? second) => second is null ? first : first + " " + second;

    /// <summary>"cpu" or "chipset": from the part itself, or from the "… · CPU" / "… · chipset" ending of its detail.</summary>
    public static string? SideOf(BoardPart part) =>
        part.Side ?? (part.Detail?.EndsWith("· CPU", StringComparison.Ordinal) == true ? "cpu"
            : part.Detail?.EndsWith("· chipset", StringComparison.Ordinal) == true ? "chipset" : null);

    // ---- Boards as data -------------------------------------------------------------------------------
    // Each known board is one JSON file in Assets\boards, written from the board's manual: its slots and sockets in the
    // order they sit, which side (CPU or chipset) runs each, which ports share lanes, and its headers. The rules below
    // put the parts that were read into those slots; Assets\boards\README.md says how to write a file.

    /// <summary>The boards that have a profile, read once from Assets\boards.</summary>
    public static IReadOnlyList<Profile> Known => known.Value;

    private static readonly Lazy<IReadOnlyList<Profile>> known = new(() => LoadFolder(Path.Combine(AppContext.BaseDirectory, "Assets", "boards")));

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true
    };

    /// <summary>Every *.json profile in a folder; a file that doesn't read is left out rather than stopping the Overview.</summary>
    public static IReadOnlyList<Profile> LoadFolder(string folder)
    {
        if (!Directory.Exists(folder)) return [];
        var list = new List<Profile>();
        foreach (var file in Directory.EnumerateFiles(folder, "*.json").Order(StringComparer.OrdinalIgnoreCase))
            try { if (Parse(File.ReadAllText(file)) is { } profile) list.Add(profile); }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException) { /* skip this board */ }
        return list;
    }

    /// <summary>One profile from its JSON, or null when it has no name or nothing to match a board by.</summary>
    public static Profile? Parse(string json) =>
        JsonSerializer.Deserialize<Profile>(json, Json) is { Name.Length: > 0, Match.Count: > 0 } profile ? profile : null;

    public static Profile? Find(string board) =>
        Known.FirstOrDefault(p => p.Match.Any(m => board.Contains(m, StringComparison.OrdinalIgnoreCase)));

    public sealed record Profile(
        string Name, IReadOnlyList<string> Match, string? Source = null, string? Socket = null, string? Chipset = null, string? MemoryPrefix = null,
        IReadOnlyList<Spot>? M2 = null, IReadOnlyList<Spot>? Slots = null, IReadOnlyList<string>? Order = null, Sata? Sata = null,
        IReadOnlyList<string>? FanHeaders = null, IReadOnlyList<string[]>? Headers = null, RearIo? RearIo = null, IReadOnlyList<Note>? Notes = null);

    /// <summary>An M.2 socket or a PCIe slot. Key "E" is a Wi-Fi socket; any other M.2 socket takes an NVMe drive.
    /// UsedNoteMode says what happens to the note of a part found in it: replace (default), before, keep, ifNone.</summary>
    public sealed record Spot(
        string Id, string Silk, string Side, int? Lanes = null, string? Key = null, string? Detail = null, string? Note = null,
        string? UsedNote = null, string? UsedNoteMode = null, IReadOnlyList<string[]>? Facts = null, IReadOnlyList<string>? Shares = null);

    public sealed record Sata(string Prefix, int Ports, string Side = "chipset");

    public sealed record RearIo(string Detail, IReadOnlyList<string[]>? Facts = null, string? Note = null);

    /// <summary>A line under the board: Text always, or Used / Empty by whether the socket named in When holds something.</summary>
    public sealed record Note(string? Text = null, string? When = null, string? Used = null, string? Empty = null);

    private static List<Fact> Facts(IReadOnlyList<string[]>? pairs) =>
        pairs?.Where(f => f.Length >= 2).Select(f => new Fact(f[0], f[1])).ToList() ?? [];

    internal static Result FromProfile(Profile board, IReadOnlyList<BoardPart> parts, string fanHelp)
    {
        var list = parts.ToList();
        BoardPart? Take(Func<BoardPart, bool> match) => list.FirstOrDefault(match);
        void Swap(BoardPart old, BoardPart next) => list[list.IndexOf(old)] = next;
        var filled = new HashSet<string>(StringComparer.Ordinal);

        // The CPU socket, the chipset, and the memory slots keep their parts; they only gain the board's labels.
        if (Take(p => p.Kind == "cpu") is { } cpu) Swap(cpu, cpu with { Silk = board.Socket ?? cpu.Silk, Side = "cpu" });
        if (Take(p => p.Kind == "chipset") is { } chipset) Swap(chipset, chipset with { Silk = board.Chipset ?? chipset.Silk, Side = "chipset" });
        if (board.MemoryPrefix is { } prefix)
            foreach (var dimm in list.Where(p => p.Kind == "dimm").ToList())
                Swap(dimm, dimm with { Silk = DimmSlot().IsMatch(dimm.Detail ?? "") ? prefix + dimm.Detail!.ToUpperInvariant() : dimm.Silk, Side = "cpu" });

        // M.2: each drive goes to the first free socket on the side (CPU or chipset) its lanes come from.
        foreach (var socket in board.M2 ?? [])
        {
            var wifiSocket = string.Equals(socket.Key, "E", StringComparison.OrdinalIgnoreCase);
            var part = wifiSocket
                ? Take(p => p.Kind == "wifi" && p.Silk is null)
                : Take(p => p.Kind == "nvme" && p.Silk is null && SideOf(p) == socket.Side);
            if (part is null)
            {
                list.Add(Open(socket, "m2", wifiSocket ? "wifi" : "slot") with { Shares = socket.Shares });
                continue;
            }
            filled.Add(socket.Silk);
            if (wifiSocket)
            {
                // The card's own name ("Intel Wi-Fi 6E AX210") says more than the adapter's ("Wi-Fi").
                var card = part.Facts.FirstOrDefault(f => f.Label == "Adapter")?.Value is { Length: > 0 } adapter
                    ? Trademarks().Replace(adapter, "").Replace("  ", " ").Trim() : part.Name;
                Swap(part, part with { Zone = "m2", Name = card, Silk = socket.Silk, Side = socket.Side, Detail = "M.2 Key E · " + (part.Detail ?? "Wi-Fi"), Note = UsedNote(socket, part.Note) });
            }
            else
                Swap(part, part with { Zone = "m2", Silk = socket.Silk, Side = socket.Side, Shares = socket.Shares, Note = UsedNote(socket, part.Note) });
        }

        // PCIe slots: x1 slots first, so a narrow card isn't taken by a wide slot that a wide card needs.
        foreach (var slot in (board.Slots ?? []).OrderBy(s => s.Lanes == 1 ? 0 : 1))
        {
            var cards = list.Where(p => p.Zone == "slots" && p.Silk is null && SideOf(p) == slot.Side).ToList();
            var part = slot.Lanes == 1 ? cards.FirstOrDefault(p => p.Width == 1) : cards.FirstOrDefault(p => p.Width != 1) ?? cards.FirstOrDefault();
            if (part is null) { list.Add(Open(slot, "slots", "slot")); continue; }
            filled.Add(slot.Silk);
            Swap(part, part with { Silk = slot.Silk, Side = slot.Side, Note = UsedNote(slot, part.Note) });
        }

        // SATA ports: drives by the port they report, else in order. A port that shares lanes with a filled socket is off.
        if (board.Sata is { Ports: > 0 } sata)
        {
            var off = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var socket in (board.M2 ?? []).Concat(board.Slots ?? []).Where(s => filled.Contains(s.Silk)))
                foreach (var port in socket.Shares ?? [])
                    off.TryAdd(port, socket.Silk);
            string Name(int n) => sata.Prefix + n.ToString(CultureInfo.InvariantCulture);

            var drives = list.Where(p => p.Zone == "sata" && p.Kind is "disk" or "optical").ToList();
            var used = new HashSet<int>();
            var numbered = new List<(BoardPart Part, int Port)>();
            foreach (var drive in drives)
                if (ReportedPort(drive) is { } port && port >= 1 && port <= sata.Ports && used.Add(port)) numbered.Add((drive, port));
            foreach (var drive in drives.Where(d => numbered.All(n => n.Part != d)))
                if (Enumerable.Range(1, sata.Ports).FirstOrDefault(n => !used.Contains(n) && !off.ContainsKey(Name(n))) is var free and > 0 && used.Add(free))
                    numbered.Add((drive, free));
            foreach (var (drive, port) in numbered)
                Swap(drive, drive with { Silk = Name(port), Side = sata.Side });
            for (var port = 1; port <= sata.Ports; port++)
            {
                if (used.Contains(port)) continue;
                var silk = Name(port);
                list.Add(off.TryGetValue(silk, out var owner)
                    ? new BoardPart($"sata-port-{port}", "sata", "port", "Off", $"Shared with {owner}", "off",
                        [new("Port", silk), new("Why it's off", $"{owner} holds a drive, and they share lanes")],
                        Empty: true, Silk: silk, Side: sata.Side,
                        Note: $"Off while {owner} holds a drive: the two share lanes. Empty {owner} to use this port.")
                    : new BoardPart($"sata-port-{port}", "sata", "port", "Open", "SATA 6 Gb/s", "open", [new("Port", silk), new("Speed", "6 Gb/s")],
                        Empty: true, Silk: silk, Side: sata.Side, Note: "A free SATA port for an SSD, a hard drive, or an optical drive."));
            }
        }

        // Fan headers. Readings have parts of their own, named by the sensor chip, which doesn't say which printed header
        // each one is; the printed names then go with the other headers rather than being guessed onto readings.
        var fanHeaders = board.FanHeaders ?? [];
        var fansRead = list.Any(p => p.Zone == "fans" && p.Kind == "fan");
        foreach (var header in fanHeaders)
        {
            var what = header.Contains("WP", StringComparison.Ordinal) || header.Contains("PUMP", StringComparison.OrdinalIgnoreCase) ? "4-pin fan or water pump" : "4-pin fan";
            var slug = header.Replace('/', '-').ToLowerInvariant();
            list.Add(fansRead
                ? new BoardPart("hdr-" + slug, "headers", "header", header, what, "info", [new("Header", header)], Silk: header)
                : new BoardPart("fan-" + slug, "fans", "fan", header, "No reading", "info", [new("Header", what)], Silk: header, Note: fanHelp));
        }
        if (fanHeaders.Count == 0 && !fansRead)
            list.Add(new BoardPart("fan-none", "fans", "fan", "Fan headers", "No reading", "info", [], Note: fanHelp));
        foreach (var pair in board.Headers ?? [])
            if (pair is [var header, var what, ..])
                list.Add(new BoardPart("hdr-" + header.ToLowerInvariant().Replace("_", ""), "headers", "header", header, what, "info", [new("Header", header), new("For", what)], Silk: header));

        if (board.RearIo is { } io)
            list.Insert(0, new BoardPart("rear-io", "io", "rear-io", "Rear I/O", io.Detail, "info", Facts(io.Facts), Note: io.Note));

        var notes = (board.Notes ?? [])
            .Select(n => n.When is null ? n.Text : filled.Contains(n.When) ? n.Used : n.Empty)
            .OfType<string>().ToList();
        return new Result(Order(list, board.Order ?? [], board.Sata?.Prefix), board.Name, notes);
    }

    // What a part found in a socket says: the socket's note in place of its own, before it, only if it has none, or its own.
    private static string? UsedNote(Spot socket, string? own) => (socket.UsedNoteMode ?? "replace").ToLowerInvariant() switch
    {
        "before" => Join(socket.UsedNote ?? socket.Note ?? "", own),
        "keep" => own,
        "ifnone" => own ?? socket.UsedNote ?? socket.Note,
        _ => socket.UsedNote ?? socket.Note ?? own
    };

    private static BoardPart Open(Spot socket, string zone, string kind) =>
        new(socket.Id, zone, kind, "Open", socket.Detail, "open", Facts(socket.Facts), Width: socket.Lanes, Empty: true,
            Silk: socket.Silk, Side: socket.Side, Note: socket.Note);

    // The port a SATA drive reports, as "(port 2)" in its link or a "Port" fact.
    private static int? ReportedPort(BoardPart drive)
    {
        foreach (var text in new[] { drive.Detail }.Concat(drive.Facts.Where(f => f.Label.Contains("port", StringComparison.OrdinalIgnoreCase)).Select(f => f.Value)))
            if (text is not null && PortNumber().Match(text) is { Success: true } match)
                return int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        return null;
    }

    // Slots top to bottom, in the profile's order; SATA ports by number after the controller.
    private static List<BoardPart> Order(List<BoardPart> parts, IReadOnlyList<string> order, string? sataPrefix)
    {
        int Rank(BoardPart p)
        {
            if (p.Silk is { } silk)
            {
                var at = order.ToList().IndexOf(silk);
                if (at >= 0) return at;
                if (sataPrefix is not null && silk.StartsWith(sataPrefix, StringComparison.Ordinal)
                    && int.TryParse(silk.AsSpan(sataPrefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var n))
                    return 1001 + n;
            }
            return p.Kind == "sata" ? 1000 : 2000;
        }
        return parts.Select((p, i) => (p, i)).OrderBy(x => x.p.Zone is "m2" or "slots" or "sata" ? Rank(x.p) : 0).ThenBy(x => x.i).Select(x => x.p).ToList();
    }

    [GeneratedRegex(@"^[A-H][1-4]$", RegexOptions.IgnoreCase)]
    private static partial Regex DimmSlot();

    [GeneratedRegex(@"port\s*(\d)", RegexOptions.IgnoreCase)]
    private static partial Regex PortNumber();

    [GeneratedRegex(@"\((R|TM)\)", RegexOptions.IgnoreCase)]
    private static partial Regex Trademarks();
}

/// <summary>
/// One plain sentence about what a part is suited to, from what is known about it: core count, graphics tier,
/// installed memory. Estimates, worded as such; the Overview's inspector shows them under the part's details.
/// </summary>
internal static partial class PartNotes
{
    public static string? For(BoardPart part, double memoryGb) => part.Kind switch
    {
        "cpu" => CoreCount().Match(part.Detail ?? "") is { Success: true } m ? int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) switch
        {
            >= 16 => "Workstation-class core count: heavy rendering, compiling, simulation, and other parallel work.",
            >= 8 => "Plenty of cores for gaming, content creation, streaming, and heavy multitasking.",
            >= 6 => "Well balanced for modern games, office work, and everyday creative work.",
            >= 4 => "Fine for everyday work, media, and moderate multitasking.",
            _ => "Best suited to light everyday work."
        } : null,
        "gpu" when part.Zone == "slots" => Graphics(part.Name),
        "gpu" => "Graphics built into the processor: fine for the desktop, video, several displays, and light 3D.",
        "dimm" when !part.Empty && memoryGb > 0 => memoryGb switch
        {
            >= 60 => "A lot of memory: large creative projects, virtual machines, datasets, and heavy multitasking.",
            >= 30 => "Comfortable for modern games, content creation, development, and heavy multitasking.",
            >= 15 => "Solid mainstream memory for games, office work, and moderate creative work.",
            _ => "Enough for light work; memory-hungry apps would run better with more."
        },
        "nvme" => "Fast, low-latency storage: right for the system, apps, games, and projects. How fast depends on the PCIe generation and lanes it gets.",
        "chipset" => "Runs the USB and SATA ports, the extra slots, and onboard devices. All of them share its one link to the CPU.",
        _ => null
    };

    // GeForce by the last two digits of the model (3050 → 50), Radeon by its hundreds (6600 → 60).
    private static string Graphics(string name)
    {
        if (GpuModel().Match(name) is not { Success: true } match) return "A graphics card: games, video, and GPU-accelerated apps. How fast depends on the model, power, and cooling.";
        var number = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
        var tier = match.Groups[1].Value.Equals("RX", StringComparison.OrdinalIgnoreCase) ? number % 1000 / 100 * 10 : number % 100;
        return tier switch
        {
            >= 80 => "High-end graphics: demanding high-resolution games, GPU rendering, and heavy compute.",
            >= 70 => "Performance graphics: high-refresh games, content creation, and GPU-accelerated work.",
            >= 60 => "Mainstream graphics: modern games, with useful acceleration in creative apps.",
            _ => "Entry-level graphics: esports and lighter 1080p games, video acceleration, and some GPU compute."
        };
    }

    [GeneratedRegex(@"(\d+)\s+cores?")]
    private static partial Regex CoreCount();

    [GeneratedRegex(@"\b(RTX|GTX|RX|Arc\s+[AB])\s*(\d{3,4})", RegexOptions.IgnoreCase)]
    private static partial Regex GpuModel();
}
