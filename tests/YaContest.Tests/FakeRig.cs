// YA-CONTEST — GPL-3.0-or-later
// Radio finta via CAT per le prove: può tacere (Answers), perdere il collegamento (Down) o rifiutare il rilascio (FailOff).
using YaContest.Core.Model;
using YaContest.Radio.Rig;

namespace YaContest.Tests;

sealed class FakeRig : RigBase
{
    public volatile bool Down, FailOff, Tx, Opened;
    public readonly ManualResetEventSlim Answers = new(true);
    public readonly List<string> Log = new();
    public FakeRig(bool mute = false) : base("finta") { PollIntervalMs = 20; ReconnectDelayMs = 50; if (mute) Answers.Reset(); }
    public override string Name => "radio finta";
    public override bool CanSendMorse => true;
    void Cmd(string s) { Answers.Wait(20000); if (Down) throw new IOException("nessuna risposta"); lock (Log) Log.Add(s); }
    public string All { get { lock (Log) return string.Join(" ", Log); } }
    protected override void DoConnect() { if (Down) throw new IOException("porta assente"); Opened = true; DoPoll(); }
    protected override void DoDisconnect() => Opened = false;
    protected override void DoPoll() { if (Down) throw new IOException("CAT caduto"); Publish(State with { FreqKHz = 14025, RawMode = "CW", Mode = Mode.CW }); }
    protected override void OnCommandError(Exception ex) { if (ex is IOException) RequestReconnect(ex.Message); }
    protected override void DoSetPtt(bool on) { if (FailOff && !on) throw new IOException("nessuna risposta"); Cmd(on ? "TX" : "RX"); Tx = on; }
    protected override void DoSetFreq(double khz) => Cmd("F" + khz);
    protected override void DoSetMode(string m) => Cmd("M" + m);
    protected override void DoSetFilter(string m, int hz) { }
    protected override void DoSetSplit(bool on, double? tx) { }
    protected override void DoSetRit(int hz) { }
    protected override void DoSendMorse(string t) => Cmd("CW:" + t);
    protected override void DoStopMorse() => Cmd("STOP");
}
