// YA-CONTEST — GPL-3.0-or-later
// Multi-operatore: Invio premuto mentre si aspetta il numero dalla postazione principale. Nessun QSO perso o doppio, nessun numero saltato o usato due volte.
using System.Collections.Concurrent;
using System.Net;
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class SerialWaitTests
{
    /// <summary>La finestra principale in piccolo: campo, banda, numero prenotato, log. Le risposte della principale si danno a mano.</summary>
    sealed class Desk
    {
        public object Log = new(); public string Band = "2", Call = "DL1ABC"; public bool PerBand;
        public readonly List<string> Done = new(), Lost = new(); public readonly List<TaskCompletionSource<int?>> Asked = new(); public int Mute; int? _res;
        public readonly SerialWait W; readonly ConcurrentQueue<Action> _ui = new();
        public Desk(Func<string, Task<int?>>? ask = null)
        {
            W = new(() => (Log, Band, Call), ask ?? (_ => { var t = new TaskCompletionSource<int?>(); Asked.Add(t); return t.Task; }), _ui.Enqueue);
            W.Answered += ok => { if (!ok) Mute++; }; W.LeftBehind += r => Lost.Add((r.LostLog ? "QSO " : "messaggio ") + r.Lost);
        }
        public void With(Action? then, bool logs)
        {
            if ((logs || _res == null) && W.Keep(then, logs)) return;
            if (_res != null) { then?.Invoke(); return; }
            W.Get(PerBand, then, logs, nr => _res = nr ?? 900, With);
        }
        public void Reserve() => With(null, false);
        public void F2() => With(() => Done.Add($"F2 {Call} {_res}"), false);
        /// <summary>Con il campo vuoto Invio non registra, come nella finestra: il numero può arrivare fra due pressioni.</summary>
        public void Enter() { if (Call.Length > 0) With(() => { Done.Add($"log {Call} {_res}"); Call = ""; _res = null; }, true); }
        /// <summary>«TU NOW»: chiude il QSO e prende il numero per chi aspetta.</summary>
        public void TuNow(string next) => With(() => { int? n = null; W.Get(PerBand, () => { Done.Add($"log {Call} {_res} NOW {next} {n}"); Call = next; _res = n; }, true, x => n = x, With, next: true); }, true);
        public void Typed(string call) { Call = call; }
        public void Answer(int? nr) { Asked[^1].SetResult(nr); Run(); }
        public bool Run() { bool any = false; for (int i = 0; i < 400 && !any; i++) { while (_ui.TryDequeue(out var a)) { a(); any = true; } if (!any) Thread.Sleep(5); } return any; }
        public override string ToString() => string.Join(", ", Done);
    }

    [Fact]
    public void Invio_mentre_arriva_il_numero_registra_una_volta_col_numero_giusto()
    {
        var d = new Desk(); d.Reserve(); d.Enter(); d.Enter(); Assert.Empty(d.Done);
        d.Answer(7); Assert.Equal("log DL1ABC 7", d.ToString()); Assert.Single(d.Asked); Assert.Empty(d.Lost);
        d.Typed("DL2XYZ"); d.Enter(); d.Answer(8); Assert.Equal("log DL1ABC 7, log DL2XYZ 8", d.ToString());
    }

    [Fact]
    public void Scambio_e_poi_Invio_partono_in_ordine()
    {
        var d = new Desk(); d.F2(); d.Enter(); d.Answer(7); Assert.Equal("F2 DL1ABC 7, log DL1ABC 7", d.ToString());
    }

    [Fact]
    public void La_principale_non_risponde_il_QSO_entra_col_contatore_di_qui()
    {
        var d = new Desk(); d.Reserve(); d.Enter(); d.Answer(null); Assert.Equal("log DL1ABC 900", d.ToString()); Assert.Equal(1, d.Mute);
    }

    [Fact]
    public void Nominativo_cambiato_il_numero_serve_al_prossimo_e_lo_si_dice()
    {
        var d = new Desk(); d.Reserve(); d.Typed("DL1ABD"); d.Answer(7); Assert.Empty(d.Lost); Assert.Empty(d.Done);          // solo il numero: niente da dire
        d.Enter(); Assert.Equal("log DL1ABD 7", d.ToString()); Assert.Single(d.Asked);                                         // 7 non si salta
        d = new Desk(); d.Enter(); d.Typed("DL2XYZ"); d.Answer(7); Assert.Empty(d.Done); Assert.Equal(new[] { "QSO DL1ABC" }, d.Lost);
        d.Enter(); Assert.Equal("log DL2XYZ 7", d.ToString());
        d = new Desk(); d.Enter(); d.Typed("DL2XYZ"); d.Enter(); d.Answer(7); Assert.Equal("log DL2XYZ 7", d.ToString()); Assert.Equal(new[] { "QSO DL1ABC" }, d.Lost);
    }

    [Fact]
    public void Numero_avuto_e_non_usato_non_si_riusa_se_la_principale_e_caduta_o_il_log_e_un_altro()
    {
        var d = new Desk(); d.Reserve(); d.Typed("DL2XYZ"); d.Answer(7); d.W.DropSpare(); d.Enter(); Assert.Equal(2, d.Asked.Count); d.Answer(7); Assert.Equal("log DL2XYZ 7", d.ToString());
        d = new Desk(); d.Enter(); d.Log = new(); d.Answer(7); Assert.Empty(d.Done); Assert.Equal(new[] { "QSO DL1ABC" }, d.Lost); d.Enter(); Assert.Equal(2, d.Asked.Count);
        // cambio di ruolo o di operatore durante l'attesa: quel numero non vale, un Invio nuovo ne chiede un altro
        d = new Desk(); d.Enter(); d.W.Forget(); d.Answer(7); Assert.Empty(d.Done); Assert.Equal(new[] { "QSO DL1ABC" }, d.Lost);
        d = new Desk(); d.Reserve(); d.W.Forget(); d.Enter(); d.Answer(7); Assert.Empty(d.Done); Assert.Equal(2, d.Asked.Count); d.Answer(1); Assert.Equal("log DL1ABC 1", d.ToString());
    }

    [Fact]
    public void Banda_cambiata_con_una_numerazione_per_banda()
    {
        var d = new Desk { PerBand = true }; d.Reserve(); d.Band = "70cm"; d.Enter(); d.Answer(7); Assert.Empty(d.Done); d.Answer(3); Assert.Equal("log DL1ABC 3", d.ToString());
        d.Band = "2"; d.Typed("DL2XYZ"); d.Enter(); Assert.Equal(2, d.Asked.Count); Assert.Equal("log DL1ABC 3, log DL2XYZ 7", d.ToString());
    }

    [Fact]
    public void TU_NOW_il_numero_del_prossimo_non_va_a_un_altro()
    {
        var d = new Desk(); d.TuNow("OK2XYZ"); d.Answer(7); d.Enter(); d.TuNow("OK2XYZ"); d.Answer(8); Assert.Equal("log DL1ABC 7 NOW OK2XYZ 8", d.ToString());
        d.Enter(); Assert.Equal(2, d.Asked.Count); Assert.EndsWith(", log OK2XYZ 8", d.ToString());
        // corretto il nominativo mentre si aspetta: il QSO resta col suo numero, l'8 va a quello dopo
        d = new Desk(); d.TuNow("OK2XYZ"); d.Answer(7); d.Typed("DL1ABD"); d.Enter(); d.Answer(8); Assert.Equal("log DL1ABD 7", d.ToString()); Assert.Equal(new[] { "QSO DL1ABC" }, d.Lost);
        d.Typed("OK2XYZ"); d.Enter(); Assert.Equal("log DL1ABD 7, log OK2XYZ 8", d.ToString());
        d = new Desk(); d.TuNow("OK2XYZ"); d.Answer(7); d.F2(); Assert.Equal("F2 DL1ABC 7", d.ToString());                      // il suo numero ce l'ha: parte subito
    }

    /// <summary>In rete davvero: la principale dà i numeri in fila, poi si spegne mentre si aspetta.</summary>
    [Fact]
    public void In_rete_fino_alla_caduta_della_principale()
    {
        PeerLink New(string st, int port) => new(new PeerLinkOptions { Station = st, IsMaster = port == 0, Port = port, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback });
        var m = New("A", 0); m.Start(); using var c = New("B", m.Port); c.Start(); for (int i = 0; i < 500 && !c.IsConnected; i++) Thread.Sleep(10); Assert.True(c.IsConnected);
        var gate = new TaskCompletionSource<bool>(); bool hold = false; var d = new Desk(async b => { var t = c.RequestSerialAsync(b); if (hold) await gate.Task; return await t; });
        for (int i = 1; i <= 3; i++) { d.Typed("DL" + i + "ABC"); d.Reserve(); d.Enter(); d.Enter(); if (d.Done.Count < i) Assert.True(d.Run()); }
        Assert.Equal("log DL1ABC 1, log DL2ABC 2, log DL3ABC 3", d.ToString());
        m.Dispose(); for (int i = 0; i < 500 && c.IsConnected; i++) Thread.Sleep(10);
        hold = true; d.Typed("DL4ABC"); d.Reserve(); d.Enter(); gate.SetResult(true); Assert.True(d.Run()); Assert.EndsWith(", log DL4ABC 900", d.ToString()); Assert.Equal(1, d.Mute);
    }
}
