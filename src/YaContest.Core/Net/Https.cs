// YA-CONTEST — GPL-3.0-or-later
using System.Security.Authentication;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Core.Net;

/// <summary>
/// Il solo punto da cui si creano i collegamenti a internet. Windows 7 e 8 conoscono TLS 1.2 ma da soli propongono TLS 1.0, che i siti
/// rifiutano: lì si chiede TLS 1.2. Su tutti gli altri sceglie il sistema, che usa anche TLS 1.3.
/// </summary>
public static class Https
{
    /// <param name="timeout">null: i 100 secondi di .NET.</param>
    /// <param name="redirect">false: non segue i rinvii a un altro indirizzo.</param>
    public static HttpClient Client(TimeSpan? timeout = null, bool redirect = true)
    {
        var http = new HttpClient(new OnlyReads(new HttpClientHandler { SslProtocols = Protocols(OperatingSystem.IsWindows() ? Environment.OSVersion.Version : null), AllowAutoRedirect = redirect }));
        if (timeout is { } t) http.Timeout = t;
        return http;
    }

    /// <summary>Col log di prova si legge e basta: chi manda dati (QSO, punteggio, accessi) usa POST, e non parte.</summary>
    internal sealed class OnlyReads : DelegatingHandler
    {
        public OnlyReads(HttpMessageHandler inner) : base(inner) { }
        static bool Stops(HttpRequestMessage r) => PracticeLog.Silent && r.Method != HttpMethod.Get && r.Method != HttpMethod.Head;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage r, CancellationToken ct) => Stops(r) ? Task.FromException<HttpResponseMessage>(new HttpRequestException(PracticeLog.WhyNotSent)) : base.SendAsync(r, ct);
        protected override HttpResponseMessage Send(HttpRequestMessage r, CancellationToken ct) => Stops(r) ? throw new HttpRequestException(PracticeLog.WhyNotSent) : base.Send(r, ct);
    }

    /// <summary>windows: versione di Windows (6.1 = 7, 6.2 = 8, 6.3 = 8.1); null sugli altri sistemi. None: sceglie il sistema.</summary>
    public static SslProtocols Protocols(Version? windows) => windows != null && windows < new Version(6, 3) ? SslProtocols.Tls12 : SslProtocols.None;
}
