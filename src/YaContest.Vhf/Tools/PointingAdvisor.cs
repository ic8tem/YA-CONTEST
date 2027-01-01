// YA-CONTEST — GPL-3.0-or-later
// Aiuto al puntamento da 50 MHz in su: in quale direzione conviene girare l'antenna adesso. Per ogni direzione si sommano
// i km delle stazioni ancora da collegare dentro il lobo, pesati secondo quanto è probabile trovarle (sked vicino, in
// chat, spot recente, sola banca dati), e si abbassano le direzioni già ascoltate da poco.
namespace YaContest.Vhf.Tools;

/// <summary>Stazione da collegare vista dalla mia: azimut, km e peso (0–1; oltre 1 = sked vicino). Live = chat, cluster o sked.</summary>
public readonly record struct AimTarget(string Call, double Az, int Km, double Weight, bool Live);

/// <summary>Direzione consigliata: Live = stazioni in chat o sul cluster, InDb = altre note solo dalla banca dati.</summary>
public sealed record Aim(int Az, int Live, int InDb, int LiveKm, double Score, string FarCall, int FarKm);

public sealed class PointingAdvisor
{
    public const double SkedWeight = 4, DbWeight = 0.02;
    /// <summary>Peso di uno spot del cluster secondo l'età: 0,8 appena arrivato, 0,2 dopo un'ora.</summary>
    public static double SpotWeight(double minutes) => Math.Clamp(0.8 - minutes / 100, 0.2, 0.8);

    /// <summary>Peso della tropo: fino all'indice 2 niente, poi +15% a ogni punto (indice 8 o più: quasi il doppio). Senza dati niente.</summary>
    public static double TropoFactor(double index) => double.IsNaN(index) ? 1 : 1 + 0.15 * Math.Clamp(index - 2, 0, 6);

    // secondi di ascolto recenti per grado, che svaniscono in una ventina di minuti
    readonly double[] _heard = new double[360];

    /// <summary>Una volta al secondo: l'antenna è puntata qui.</summary>
    public void Listened(double? az, double beam, double seconds = 1)
    {
        double k = Math.Exp(-seconds / 1200);
        for (int i = 0; i < 360; i++)
        {
            _heard[i] *= k;
            if (az is double a && BeamLobe.InLobe(i, a, beam)) _heard[i] += seconds;
        }
    }

    public void Forget() => Array.Clear(_heard);

    /// <summary>1 = non ascoltata da poco; 0,5 dopo cinque minuti di ascolto.</summary>
    double Fresh(int az) => 1 / (1 + _heard[az] / 300);

    /// <summary>Punteggio grado per grado (360 valori).</summary>
    public double[] Scores(IReadOnlyList<AimTarget> targets, double beam)
    {
        // ogni stazione conta in tutte le direzioni che la tengono nel lobo; al bordo (−3 dB) vale un po' meno
        var s = new double[360]; var db = new double[360];
        int half = (int)Math.Floor(beam / 2);
        foreach (var t in targets)
        {
            var to = t.Live ? s : db;
            for (int d = -half; d <= half; d++)
            {
                int i = (((int)Math.Round(t.Az) + d) % 360 + 360) % 360;
                double off = BeamLobe.AngleDiff(i, t.Az);
                to[i] += t.Km * t.Weight * (1 - 0.5 * Math.Min(1, off / Math.Max(1, beam / 2)));
            }
        }
        // le banche dati hanno migliaia di stazioni: contano al massimo per un quarto di chi c'è davvero adesso
        double live = s.Max(), known = db.Max(), k = live > 0 && known > 0 ? Math.Min(1, 0.25 * live / known) : 1;
        for (int i = 0; i < 360; i++) s[i] += k * db[i];
        for (int i = 0; i < 360; i++) s[i] *= Fresh(i);
        return s;
    }

    /// <summary>Le migliori direzioni, distanti fra loro almeno un lobo; a parità conviene quella più vicina all'antenna.</summary>
    public List<Aim> Best(IReadOnlyList<AimTarget> targets, double beam, double? rotorAz, int count = 5, double[]? scores = null)
    {
        var s = scores ?? Scores(targets, beam);
        int step = beam < 12 ? 1 : 5;
        double Value(int a) => s[a] * (rotorAz is double r ? 1 - 0.15 * BeamLobe.AngleDiff(a, r) / 180 : 1);
        var res = new List<Aim>();
        foreach (var a in Enumerable.Range(0, 360 / step).Select(i => i * step).Where(a => s[a] > 0).OrderByDescending(Value).ThenBy(a => a))
        {
            if (res.Any(x => BeamLobe.AngleDiff(x.Az, a) < Math.Max(beam, 2 * step))) continue;
            var inside = targets.Where(t => BeamLobe.InLobe(t.Az, a, beam)).ToList();
            var live = inside.Where(t => t.Live).ToList();
            var far = (live.Count > 0 ? live : inside).OrderByDescending(t => t.Km).FirstOrDefault();
            res.Add(new Aim(a, live.Count, inside.Count - live.Count, live.Sum(t => t.Km), s[a], far.Call ?? "", far.Km));
            if (res.Count >= count) break;
        }
        return res;
    }
}
