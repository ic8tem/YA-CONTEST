// YA-CONTEST — GPL-3.0-or-later
// Controllo dell'orologio del PC con un server NTP (SNTP, RFC 4330): una domanda UDP sulla porta 123, scarto e ritardo
// col metodo standard ((T2−T1)+(T3−T4))/2. Serve solo ad avvisare: l'ora del PC non si cambia (servono i diritti di amministratore).
using System.Net;
using System.Net.Sockets;

namespace YaContest.Core.Net;

public sealed record NtpResult(string Server, TimeSpan Offset, TimeSpan RoundTrip, int Stratum)
{
    /// <summary>Testo per l'operatore: «avanti»/«indietro» rispetto all'ora vera.</summary>
    public string Describe()
    {
        var s = Math.Abs(Offset.TotalSeconds);
        var how = s < 60 ? $"{s:0.0} s" : s < 3600 ? $"{s / 60:0.0} minuti" : $"{s / 3600:0.0} ore";
        return Offset > TimeSpan.Zero ? $"l'orologio del PC è indietro di {how}" : $"l'orologio del PC è avanti di {how}";
    }
}

public static class NtpClock
{
    static readonly DateTime Epoch = new(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc);
    public static readonly string[] DefaultServers = { "pool.ntp.org", "time.google.com" };

    /// <summary>Pacchetto di domanda di 48 byte: LI 0, versione 4, modo 3 (client); il tempo di partenza nel campo «transmit».</summary>
    public static byte[] BuildRequest(DateTime t1Utc)
    {
        var p = new byte[48];
        p[0] = 0x23;   // 00 100 011
        WriteTimestamp(p, 40, t1Utc);
        return p;
    }

    public static DateTime ReadTimestamp(byte[] p, int off)
    {
        ulong sec = (ulong)p[off] << 24 | (ulong)p[off + 1] << 16 | (ulong)p[off + 2] << 8 | p[off + 3];
        ulong frac = (ulong)p[off + 4] << 24 | (ulong)p[off + 5] << 16 | (ulong)p[off + 6] << 8 | p[off + 7];
        // era 1 (dal 2036): i secondi ricominciano da zero; i valori piccoli si leggono come era 1
        var baseT = sec < 0x80000000UL ? Epoch.AddSeconds(4294967296.0) : Epoch;
        return baseT.AddTicks((long)sec * TimeSpan.TicksPerSecond + (long)(frac * (double)TimeSpan.TicksPerSecond / 4294967296.0));
    }

    public static void WriteTimestamp(byte[] p, int off, DateTime t)
    {
        var span = t.ToUniversalTime() - Epoch;
        ulong sec = (ulong)(span.Ticks / TimeSpan.TicksPerSecond) & 0xFFFFFFFFUL;
        ulong frac = (ulong)((span.Ticks % TimeSpan.TicksPerSecond) * 4294967296.0 / TimeSpan.TicksPerSecond);
        for (int i = 0; i < 4; i++) { p[off + 3 - i] = (byte)(sec >> (8 * i)); p[off + 7 - i] = (byte)(frac >> (8 * i)); }
    }

    /// <summary>
    /// Legge la risposta: <paramref name="t1Utc"/> = partenza della domanda e <paramref name="t4Utc"/> = arrivo della risposta, con l'orologio del PC.
    /// Scarto positivo = il PC è indietro. Null se la risposta non è valida (corta, non da server, «kiss of death», non sincronizzato).
    /// </summary>
    public static NtpResult? Parse(byte[] resp, DateTime t1Utc, DateTime t4Utc, string server = "")
    {
        if (resp.Length < 48) return null;
        int li = resp[0] >> 6, mode = resp[0] & 7, stratum = resp[1];
        if (mode != 4 && mode != 5) return null;          // 4 = server, 5 = broadcast
        if (stratum == 0 || stratum > 15 || li == 3) return null;   // kiss of death o orologio non sincronizzato
        var t2 = ReadTimestamp(resp, 32);   // arrivo al server
        var t3 = ReadTimestamp(resp, 40);   // partenza dal server
        var offset = TimeSpan.FromTicks(((t2 - t1Utc).Ticks + (t3 - t4Utc).Ticks) / 2);
        var delay = (t4Utc - t1Utc) - (t3 - t2);
        if (delay < TimeSpan.Zero) delay = TimeSpan.Zero;
        return new NtpResult(server, offset, delay, stratum);
    }

    /// <summary>Chiede l'ora ai server, uno dopo l'altro, con un'attesa breve; null se nessuno risponde (rete assente o UDP 123 bloccato).</summary>
    public static async Task<NtpResult?> QueryAsync(IEnumerable<string>? servers = null, int timeoutMs = 2000, CancellationToken ct = default)
    {
        foreach (var server in servers ?? DefaultServers)
        {
            try
            {
                var addrs = await Dns.GetHostAddressesAsync(server).ConfigureAwait(false);
                var ip = addrs.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork) ?? addrs.FirstOrDefault();
                if (ip == null) continue;
                using var udp = new UdpClient(ip.AddressFamily);
                udp.Connect(ip, 123);
                var t1 = DateTime.UtcNow;
                var req = BuildRequest(t1);
                await udp.SendAsync(req, req.Length).ConfigureAwait(false);
                var rx = udp.ReceiveAsync();
                var done = await Task.WhenAny(rx, Task.Delay(timeoutMs, ct)).ConfigureAwait(false);
                if (done != rx) continue;
                var t4 = DateTime.UtcNow;
                var r = Parse(rx.Result.Buffer, t1, t4, server);
                if (r != null) return r;
            }
            catch (Exception) when (!ct.IsCancellationRequested) { }
        }
        return null;
    }
}
