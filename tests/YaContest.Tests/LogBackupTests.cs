// YA-CONTEST — GPL-3.0-or-later
// Copie di sicurezza: le ultime 5 con data e ora, solo i file del programma si cancellano, un avviso quando si ferma e uno quando riprende.
using YaContest.Core.Data;
using Xunit;

namespace YaContest.Tests;

public sealed class LogBackupTests : IDisposable
{
    static readonly DateTime T0 = new(2026, 11, 28, 10, 0, 0, DateTimeKind.Utc);
    readonly string _dir = Path.Combine(Path.GetTempPath(), $"ya-bak-{Guid.NewGuid():N}");
    string Log => Path.Combine(_dir, "CQWWCW_IC8TEM_2026.yalog");
    string Out => Path.Combine(_dir, "copie");
    public LogBackupTests() => Directory.CreateDirectory(_dir);
    public void Dispose() => Directory.Delete(_dir, true);

    [Fact]
    public void UltimeCinque_EGliAltriFileRestano()
    {
        Directory.CreateDirectory(Out);
        // file che somigliano a una copia ma non sono di questo log, o non hanno il nome del programma
        var others = new[] { "CQWWCW_IC8TEM_2026.yalog", "CQWWCW_IC8TEM_2026.copia-mia.yalog", "CQWWCW_IC8TEM_2026_2.copia-20200101-000000.yalog", "IOTA.copia-20200101-000000.yalog", "CQWWCW_IC8TEM_2026.copia-20200101-000000.yalog.txt", "xCQWWCW_IC8TEM_2026.copia-20200101-000000.yalog" };
        foreach (var o in others) File.WriteAllText(Path.Combine(Out, o), "mio");
        for (int i = 0; i < 8; i++) { File.AppendAllText(Log, $"riga {i}\n"); Assert.True(LogBackup.Copy(Log, Out, "", T0.AddMinutes(i))); }
        var c = LogBackup.Copies(Log, Out);
        Assert.Equal(Enumerable.Range(3, 5).Reverse().Select(i => $"CQWWCW_IC8TEM_2026.copia-20261128-10{i:00}00.yalog"), c.Select(Path.GetFileName));
        Assert.Equal(File.ReadAllText(Log), File.ReadAllText(c[0]));
        Assert.All(others, o => Assert.Equal("mio", File.ReadAllText(Path.Combine(Out, o))));
    }

    [Fact]
    public void SenzaNovita_NienteCopiaNuova_ERigaAMetaFuori()
    {
        Assert.False(LogBackup.Copy(Log, Out, "", T0));   // log non ancora su disco
        File.WriteAllText(Log, "uno\ndue\n");
        Assert.True(LogBackup.Copy(Log, Out, "", T0));
        Assert.False(LogBackup.Copy(Log, Out, "", T0.AddMinutes(10)));   // ferma da ore: le copie buone non si spingono fuori
        File.AppendAllText(Log, "tre\nquatt");
        Assert.True(LogBackup.Copy(Log, Out, "", T0.AddMinutes(20)));
        Assert.Equal("uno\ndue\ntre\n", File.ReadAllText(LogBackup.Copies(Log, Out)[0]));
        Assert.Empty(Directory.GetFiles(Out, "*.tmp"));
    }

    /// <summary>La copia legge mentre il log è aperto in scrittura, come fa il programma a ogni QSO.</summary>
    [Fact]
    public void LogApertoInScrittura()
    {
        using var w = new FileStream(Log, FileMode.Append, FileAccess.Write, FileShare.Read);
        w.Write("uno\n"u8); w.Flush();
        Assert.True(LogBackup.Copy(Log, Out, "", T0));
    }

    [Fact]
    public void PiuPostazioniNellaStessaCartella()
    {
        for (int i = 0; i < 7; i++)
            foreach (var st in new[] { "RUN1", "MULT" }) { File.WriteAllText(Log, $"{st} {i}\n"); LogBackup.Copy(Log, Out, st, T0.AddMinutes(i)); }
        Assert.Equal((5, 5, 0), (LogBackup.Copies(Log, Out, "RUN1").Count, LogBackup.Copies(Log, Out, "MULT").Count, LogBackup.Copies(Log, Out).Count));
        Assert.StartsWith("RUN1", File.ReadAllText(LogBackup.Copies(Log, Out, "RUN1")[0]));
    }

    [Fact]
    public async Task UnAvvisoQuandoSiFermaEUnoQuandoRiprende()
    {
        bool broken = true; var msgs = new System.Collections.Concurrent.ConcurrentQueue<(string Text, bool Error)>();
        var r = new LogBackupRunner(null, (_, _, _, _) => broken ? throw new IOException("chiavetta staccata") : true);
        r.Notice += (t, e) => msgs.Enqueue((t, e));
        async Task Wait(int n) { for (int i = 0; i < 200 && msgs.Count < n; i++) await Task.Delay(10); await Task.Delay(50); Assert.Equal(n, msgs.Count); }
        for (int i = 0; i < 4; i++) await r.Request("log", "E:\\copie");
        await Wait(1);
        Assert.True(msgs.Last().Error); Assert.Contains("chiavetta staccata", msgs.Last().Text);
        broken = false;
        for (int i = 0; i < 3; i++) await r.Request("log", "E:\\copie");
        await Wait(2);
        Assert.False(msgs.Last().Error);
        broken = true; await r.Request("log", "E:\\copie");
        await Wait(3);
    }

    /// <summary>Cartella di rete che non risponde: chi opera non aspetta, non si accumulano copie, e dopo un minuto lo si dice.</summary>
    [Fact]
    public async Task CartellaLenta_NonBlocca()
    {
        using var gate = new ManualResetEventSlim(); int calls = 0; var now = T0; string? said = null;
        var r = new LogBackupRunner(null, (_, _, _, _) => { Interlocked.Increment(ref calls); gate.Wait(); return true; }, () => now);
        r.Notice += (t, e) => { if (e) said = t; };
        var first = r.Request("log", "rete");
        Assert.False(first.IsCompleted);
        Assert.True(r.Request("log", "rete").IsCompleted); Assert.Null(said);
        now = T0.AddSeconds(61);
        _ = r.Request("log", "rete");
        for (int i = 0; i < 200 && said == null; i++) await Task.Delay(10);
        Assert.Contains("non risponde", said);
        gate.Set(); await first;
        Assert.Equal(1, calls);
    }
}
