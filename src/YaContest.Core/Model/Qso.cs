// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Core.Model;

/// <summary>Modo operativo come lo intende un contest.</summary>
public enum Mode { CW, SSB, FM, AM, RTTY, PSK, FT8, FT4, DIGI, MSK144, JT6M, FSK441 }

/// <summary>Una banda radioamatoriale, identificata dal nome usato nei log (es. "20", "2m").</summary>
public sealed record Band(string Name, double LowKHz, double HighKHz, string CabrilloFreq)
{
    public static readonly Band[] All =
    {
        new("160", 1800, 2000, "1800"), new("80", 3500, 4000, "3500"), new("60", 5250, 5450, "5000"),
        new("40", 7000, 7300, "7000"), new("30", 10100, 10150, "10000"), new("20", 14000, 14350, "14000"),
        new("17", 18068, 18168, "18000"), new("15", 21000, 21450, "21000"), new("12", 24890, 24990, "24000"),
        new("10", 28000, 29700, "28000"), new("6", 50000, 54000, "50"), new("4", 70000, 70500, "70"),
        new("2", 144000, 148000, "144"), new("1.25m", 222000, 225000, "222"), new("70cm", 420000, 450000, "432"),
        new("33cm", 902000, 928000, "902"), new("23cm", 1240000, 1300000, "1.2G"),
        new("13cm", 2300000, 2450000, "2.3G"), new("9cm", 3300000, 3500000, "3.4G"), new("6cm", 5650000, 5925000, "5.7G"),
        new("3cm", 10000000, 10500000, "10G"), new("1.2cm", 24000000, 24250000, "24G"), new("6mm", 47000000, 47200000, "47G"),
        new("4mm", 75500000, 81500000, "75G"), new("2.5mm", 122250000, 123000000, "122G"), new("2mm", 134000000, 149000000, "134G"),
        new("1.2mm", 241000000, 250000000, "241G"),
    };

    public static Band? FromKHz(double khz) => All.FirstOrDefault(b => khz >= b.LowKHz && khz <= b.HighKHz);
    public static Band? FromName(string name) => All.FirstOrDefault(b => string.Equals(b.Name, name, StringComparison.OrdinalIgnoreCase));
    public override string ToString() => Name;
}

/// <summary>Un collegamento nel log.</summary>
public sealed class Qso
{
    public long Id { get; set; }
    public DateTime TimeUtc { get; set; }
    public double FreqKHz { get; set; }
    public string Band { get; set; } = "";
    public Mode Mode { get; set; }
    public string Call { get; set; } = "";
    public string SentRst { get; set; } = "";
    public string SentExch { get; set; } = "";
    public string RcvdRst { get; set; } = "";
    /// <summary>Scambio ricevuto, campo per campo (es. ["15"] per CQ WW, ["JN70FQ"] per VHF).</summary>
    public string[] RcvdExch { get; set; } = Array.Empty<string>();
    /// <summary>La sigla che conta al posto di quella ricevuta, scelta dall'operatore dove una sola può voler dire due moltiplicatori («NL» dal
    /// Labrador: LB o NF, vedi <see cref="Contest.CodeQuestion"/>). In <see cref="RcvdExch"/> resta quella ricevuta. Null = non scelta o non serve.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? RcvdAs { get; set; }
    public int SentNr { get; set; }
    public string Operator { get; set; } = "";
    public int Radio { get; set; } = 1;
    public bool IsRun { get; set; }
    public string Comment { get; set; } = "";
    /// <summary>Nominativo della stazione di questa riga di log, per i log multi-op.</summary>
    public string Station { get; set; } = "";
    /// <summary>X-QSO («Non contare»): resta nel log e nel Cabrillo (riga X-QSO:), ma vale 0 e non è un doppio né un moltiplicatore.</summary>
    public bool XQso { get; set; }
    /// <summary>Registrato col CAT perso: banda e frequenza sono quelle sullo schermo, da rivedere.</summary>
    public bool NoCat { get; set; }
    /// <summary>Registrato mentre la categoria multi-operatore vietava di trasmettere su questa banda (10 minuti, cambi finiti): da rivedere.</summary>
    public bool TxForbidden { get; set; }
    /// <summary>Modo digitale vero, come lo vuole l'ADIF («MFSK/Q65», «JT65»), quando <see cref="Mode"/> è solo DIGI. Null = non noto.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? DigitalMode { get; set; }
    /// <summary>Propagazione con la sigla ADIF (EME, MS, ES…), se il programma che ha fatto il QSO la dice.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? PropMode { get; set; }
    /// <summary>Log «Attivazione»: le mie referenze quando ho fatto il QSO («IT-1234, IFF-0001»). Null = quelle del log.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? MyRefs { get; set; }
    /// <summary>Il locatore viene da una banca dati e non è stato copiato né confermato: da rivedere. Resta nel log, non va nelle esportazioni.</summary>
    public bool LocUnconfirmed { get; set; }

    // Calcolati dal motore punteggi
    public int Points { get; set; }
    public bool IsDupe { get; set; }
    public List<string> NewMults { get; } = new();
    /// <summary>Bonus presi con questo QSO (es. «+500 JN63» per un quadrato nuovo nell'IAC).</summary>
    public List<string> Bonuses { get; } = new();
    public string Country { get; set; } = "";
    public string Continent { get; set; } = "";
    public int CqZone { get; set; }
    public int ItuZone { get; set; }
    public int DistanceKm { get; set; }

    /// <summary>Il QSO conta per il punteggio: né doppio né X-QSO.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool Counts => !IsDupe && !XQso;

    /// <summary>Dati scritti da una versione più nuova, che qui non si conoscono: correggendo il QSO restano nel log. Null se non ce ne sono.
    /// In rete e nel file del multi-operatore non vanno (PeerJson).</summary>
    [System.Text.Json.Serialization.JsonExtensionData]
    public Dictionary<string, System.Text.Json.JsonElement>? Extra { get; set; }

    public string Exch(int i) => i < RcvdExch.Length ? RcvdExch[i] : "";
}

/// <summary>Un QTC del WAE: un QSO già fatto, passato a un'altra stazione.</summary>
public sealed class Qtc
{
    public long Id { get; set; }
    public DateTime TimeUtc { get; set; }
    public string Band { get; set; } = "";
    public Mode Mode { get; set; }
    /// <summary>Stazione che riceve il QTC.</summary>
    public string ReceiverCall { get; set; } = "";
    /// <summary>Stazione che invia il QTC.</summary>
    public string SenderCall { get; set; } = "";
    /// <summary>Gruppo "serie/numero", es. "12/7".</summary>
    public string Group { get; set; } = "";
    public string QsoTime { get; set; } = "";   // hhmm
    public string QsoCall { get; set; } = "";
    public string QsoNr { get; set; } = "";
    public bool Sent { get; set; }
    /// <summary>QTC mandato: numero del QSO in questo log (0 = non legato) e sua ora al secondo quando è partito, uguale su tutte le postazioni.</summary>
    public long QsoId { get; set; }
    public DateTime? QsoUtc { get; set; }
    /// <summary>Frequenza in kHz (0 = non nota: nel Cabrillo va l'inizio della banda).</summary>
    public double FreqKHz { get; set; }
    /// <summary>Dati scritti da una versione più nuova, che qui non si conoscono: correggendo il QTC restano nel log. Null se non ce ne sono.
    /// In rete e nel file del multi-operatore non vanno (PeerJson).</summary>
    [System.Text.Json.Serialization.JsonExtensionData]
    public Dictionary<string, System.Text.Json.JsonElement>? Extra { get; set; }
}

/// <summary>Dati della propria stazione.</summary>
public sealed class StationInfo
{
    /// <summary>Copia superficiale (es. per mandare un QSO con il nominativo di una stazione speciale).</summary>
    public StationInfo Copy() => (StationInfo)MemberwiseClone();
    public string Call { get; set; } = "";
    public string Locator { get; set; } = "";
    public int CqZone { get; set; }
    public int ItuZone { get; set; }
    public string Section { get; set; } = "";     // ARRL/RAC, stato, sezione (se non c'è un campo più preciso)
    /// <summary>Sigla della provincia da cui si opera (contest italiani, es. NA).</summary>
    public string Province { get; set; } = "";
    /// <summary>Codice ASC della Sezione ARI di appartenenza (es. C08); vuoto = non socio (NM).</summary>
    public string AriAsc { get; set; } = "";
    public string State { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Club { get; set; } = "";
    public string Address { get; set; } = "";
    public string Operators { get; set; } = "";
    public double PowerW { get; set; } = 100;
    public string Antenna { get; set; } = "";
    /// <summary>Paese DXCC e continente, ricavati dal nominativo con cty.dat.</summary>
    public string Country { get; set; } = "";
    public string Continent { get; set; } = "";
    public bool IsIsland { get; set; }
    public string IotaRef { get; set; } = "";
    /// <summary>Sigla del club e numero di socio per i contest di club (es. "INORC 123", "MF 456").</summary>
    public string MemberNr { get; set; } = "";
    /// <summary>Anno della prima licenza dell'operatore (EUHFC: si inviano le ultime due cifre); 0 = non indicato.</summary>
    public int LicenseYear { get; set; }
}
