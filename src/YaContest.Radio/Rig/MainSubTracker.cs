// YA-CONTEST — GPL-3.0-or-later
// IC-9700 e simili: due ricevitori, MAIN (da dove si trasmette) e SUB (solo ascolto), sempre su bande diverse. La lettura periodica dà la
// frequenza del ricevitore scelto sul pannello senza dire quale sia: lo si suppone dalla banda (Sure = falso) finché HamlibRig non lo accerta.
// Nessun comando alla radio da qui.
namespace YaContest.Radio.Rig;

public sealed class MainSubTracker
{
    /// <summary>Frequenza del MAIN (kHz): l'ultima letta, o quella di prima se adesso è scelto il SUB. 0 = non ancora letta.</summary>
    public double MainKHz { get; private set; }
    /// <summary>Ultima frequenza letta dal SUB; 0 = mai visto.</summary>
    public double SubKHz { get; private set; }
    /// <summary>Sulla radio è scelto il SUB.</summary>
    public bool OnSub { get; private set; }
    /// <summary>Quale dei due sia scelto è certo. Falso alla prima lettura e a ogni cambio di banda sul pannello: può essere passato all'altro ricevitore, oppure aver cambiato banda al MAIN.</summary>
    public bool Sure { get; private set; }
    /// <summary>Frequenza del ricevitore scelto (kHz).</summary>
    public double SelectedKHz => OnSub ? SubKHz : MainKHz;

    /// <summary>Le tre bande della radio: 144, 430 e 1240 MHz.</summary>
    public static int BandOf(double khz) => khz < 200_000 ? 1 : khz < 1_000_000 ? 2 : 3;
    public static bool SameBand(double a, double b) => a > 0 && b > 0 && BandOf(a) == BandOf(b);

    /// <summary>Frequenza letta dal ricevitore scelto: vero se è il MAIN. La prima lettura vale come MAIN.</summary>
    public bool Read(double khz)
    {
        if (!SameBand(khz, SelectedKHz)) Sure = false;
        if (MainKHz <= 0 || SameBand(khz, MainKHz)) { MainKHz = khz; OnSub = false; return true; }
        SubKHz = khz; OnSub = true;
        return false;
    }

    /// <summary>Il MAIN è stato messo qui da un comando: la radio non può avere il SUB sulla stessa banda.</summary>
    public void SetMain(double khz)
    {
        MainKHz = khz; OnSub = false; Sure = true;
        if (SameBand(khz, SubKHz)) SubKHz = 0;
    }

    /// <summary>Accertato: il MAIN è su <paramref name="main"/>, il ricevitore scelto sul pannello su <paramref name="selected"/>.</summary>
    public void Verified(double main, double selected)
    {
        SetMain(main);
        if (!SameBand(main, selected)) { SubKHz = selected; OnSub = true; }
    }

    /// <summary>MAIN e SUB si sono scambiati, ed è scelto il MAIN.</summary>
    public void Swapped() => (MainKHz, SubKHz, OnSub, Sure) = (SubKHz, MainKHz, false, true);

    public void Reset() => (MainKHz, SubKHz, OnSub, Sure) = (0, 0, false, false);
}
