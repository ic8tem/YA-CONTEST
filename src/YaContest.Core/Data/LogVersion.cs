// YA-CONTEST — GPL-3.0-or-later
// Versione scritta nel log: un programma più vecchio si accorge di un log fatto da uno più nuovo, ne fa una copia e avvisa.
// È una riga del diario come le altre, {"Op":"ver","F":formato,"V":"programma"}: le versioni fino alla 0.9.9 la saltano.
using System.Text.Json;

namespace YaContest.Core.Data;

/// <param name="Format">Formato del log; i log senza la riga (fino alla 0.9.9) sono il formato 1.</param>
/// <param name="Program">Versione di YA-CONTEST che l'ha scritto per ultima; vuota se non si sa. Se il formato è più nuovo del nostro
/// resta quella che lo ha scritto in quel formato.</param>
public sealed record LogVersion(int Format, string Program)
{
    /// <summary>Formato scritto da questo programma. Si alza SOLO quando un programma più vecchio, correggendo il log, perderebbe o
    /// capirebbe male qualcosa; non a ogni versione, altrimenti l'avviso comparirebbe per niente.</summary>
    public const int Current = 1;

    public bool Newer => Format > Current;

    const string Head = "{\"Op\":\"ver\"";
    sealed class Line { public string Op { get; set; } = "ver"; public int F { get; set; } public string? V { get; set; } }

    /// <summary>Il formato più alto scritto nel log. Non modifica niente e non ferma chi lo sta scrivendo.</summary>
    public static LogVersion Read(string file)
    {
        var v = new LogVersion(1, "");
        if (!File.Exists(file)) return v;
        using var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var rd = new StreamReader(fs);
        while (rd.ReadLine() is { } line)
        {
            if (!line.StartsWith(Head, StringComparison.Ordinal)) continue;
            try { if (JsonSerializer.Deserialize<Line>(line) is { } l && l.F >= v.Format) v = new(l.F, l.V ?? ""); } catch (JsonException) { }   // riga troncata
        }
        return v;
    }

    /// <summary>Scrive nel log formato e versione del programma, se sono cambiati. Un log più nuovo resta com'è: il numero non si abbassa mai.</summary>
    public static void Stamp(string file, string program)
    {
        var v = Read(file);
        if (v.Newer || v.Program == program) return;
        Append(file, JsonSerializer.Serialize(new Line { F = Current, V = program }));
    }

    /// <summary>Aggiunge una riga in fondo a un log che c'è già.</summary>
    internal static void Append(string file, string line)
    {
        using var fs = new FileStream(file, FileMode.Open, FileAccess.ReadWrite, FileShare.Read);
        bool cut = false;   // ultima riga troncata da un crash: si chiude, come fa ContestSession
        if (fs.Length > 0) { fs.Seek(-1, SeekOrigin.End); cut = fs.ReadByte() != '\n'; }
        fs.Seek(0, SeekOrigin.End);
        fs.Write(System.Text.Encoding.UTF8.GetBytes((cut ? "\n" : "") + line + "\n"));
    }

    /// <summary>Copia del log com'è adesso, accanto a lui: «LOG_versione-1-2-0.copia-data-ora.yalog». Una sola per log e versione:
    /// se c'è già si restituisce quella. Eccezione se non riesce.</summary>
    public string KeepCopy(string log, DateTime nowUtc)
    {
        var dir = Path.GetDirectoryName(Path.GetFullPath(log))!;
        var tag = Program.Length > 0 ? "versione-" + Program : "formato-" + Format;
        string? Have() => LogBackup.Copies(log, dir, tag).LastOrDefault();
        if (Have() is { } old) return old;
        LogBackup.Copy(log, dir, tag, nowUtc);
        return Have() ?? throw new IOException("il log non è su disco");
    }

    /// <summary>L'avviso per l'operatore. <paramref name="failed"/>: perché la copia non è riuscita, o null.</summary>
    public string Warning(string program, string? copy, string? failed) =>
        $"Questo log è stato scritto da YA-CONTEST {(Program.Length > 0 ? Program + ", più nuovo" : "più nuovo")} di questo ({program}): qualche dato può non vedersi. "
        + (failed == null ? "Puoi lavorare; copia di com'era: " + copy : $"La copia di scorta NON è riuscita: {failed}. Puoi lavorare, ma prima copia il log a mano.");
}

/// <summary>Scrive la versione nel log alla prima modifica, non all'apertura: un log solo guardato resta com'è.</summary>
public sealed class LogStamp
{
    readonly string _program;
    readonly long _size;
    bool _done;

    static long Size(string file) => File.Exists(file) ? new FileInfo(file).Length : 0;

    public LogStamp(string file, string program) { _program = program; _size = Size(file); }

    /// <summary>Da chiamare a ogni cambiamento del log; finché il file non è cresciuto non fa niente. Se non riesce si riprova al prossimo.</summary>
    /// <param name="file">Il log può aver cambiato nome mentre è aperto.</param>
    public void Changed(string file)
    {
        if (_done || Size(file) == _size) return;
        LogVersion.Stamp(file, _program); _done = true;
    }
}
