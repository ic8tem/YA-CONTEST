// YA-CONTEST — GPL-3.0-or-later
// Derivato da PC Controller 1K di IC8TEM (CalWindow.cs), riusato con il permesso dell'autore.
namespace YaContest.Radio.Amplifier;

/// <summary>Esito di una taratura: Ok=false con il messaggio d'errore, oppure la nuova taratura e la descrizione.</summary>
public sealed record ItalabCalibrationResult(bool Ok, ItalabCalibration Calibration, string Message);

/// <summary>
/// Taratura di diretta e riflessa con un wattmetro/rosmetro esterno. Si trasmette con potenza stabile, si legge il ROS
/// (e facoltativamente la potenza diretta) sullo strumento; la media delle letture degli ultimi 5 s
/// (<see cref="ItalabAmplifier.RawPowerAverage"/>) dà il nuovo fondo scala.
/// </summary>
public static class ItalabCalibrator
{
    public const double AverageSeconds = 5;

    /// <param name="avgF">media di (S1/255)² negli ultimi secondi</param>
    /// <param name="avgR">media di (S2/255)²</param>
    /// <param name="samples">numero di letture nella media</param>
    /// <param name="current">taratura attuale</param>
    /// <param name="measuredSwr">ROS letto sullo strumento (1..50)</param>
    /// <param name="measuredForwardW">potenza diretta letta sullo strumento; null = la lettura attuale è già giusta</param>
    public static ItalabCalibrationResult Compute(double avgF, double avgR, int samples, ItalabCalibration current,
                                                  double measuredSwr, double? measuredForwardW)
    {
        if (samples < 3 || avgF * current.ForwardFullScaleW < 5)
            return new(false, current, "Serve una trasmissione in corso: negli ultimi 5 secondi non c'è potenza sufficiente.");
        if (double.IsNaN(measuredSwr) || measuredSwr < 1 || measuredSwr > 50)
            return new(false, current, "Inserisci il ROS misurato (es. 1,58).");

        double pwrFs = current.ForwardFullScaleW;
        double pf;
        if (measuredForwardW is double m)
        {
            if (m <= 0 || double.IsNaN(m)) return new(false, current, "Potenza diretta non valida.");
            pf = m;
            pwrFs = pf / avgF;
        }
        else pf = avgF * pwrFs;

        double refFs = current.ReflectedFullScaleW;
        string refNote;
        double g = (measuredSwr - 1) / (measuredSwr + 1);
        double pr = pf * g * g;
        if (measuredSwr <= 1.05 || avgR < Math.Pow(3.0 / 255, 2))
            refNote = "riflessa non tarata (ROS troppo basso o lettura riflessa quasi nulla: serve un carico con un po' di ROS)";
        else
        {
            refFs = pr / avgR;
            refNote = $"riflessa {ItalabUsageLog.Fmt(pr, 1)} W";
        }

        if (pwrFs < 10 || pwrFs > 100000 || refFs < 1 || refFs > 100000)
            return new(false, current, "Risultato fuori dai limiti ragionevoli: controlla i valori inseriti.");

        return new(true, new ItalabCalibration(pwrFs, refFs),
            $"taratura con strumento esterno (diretta {ItalabUsageLog.Fmt(pf, 0)} W, ROS {ItalabUsageLog.Fmt(measuredSwr, 2)}, {refNote}): " +
            $"fondo scala diretta {ItalabUsageLog.Fmt(pwrFs, 0)} W, riflessa {ItalabUsageLog.Fmt(refFs, 1)} W");
    }
}
