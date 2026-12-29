// YA-CONTEST — GPL-3.0-or-later
// ON4KST, telnet "migliorato" sulla porta 23001: righe di campi separati da '|', terminate da CRLF.
// Formato ricavato da KST4Contest di DO5AMF (praktimarc/kst4contest, GPL-3, On4KstProtocol.java e
// MessageBusManagementThread.java); qui solo il protocollo, scritto da zero.
namespace YaContest.Vhf.Kst;

public enum KstFrameKind { Unknown, LoginStatus, UserListStart, UserList, UserListEnd, UserJoined, UserLeft, UserState, UserUpdate, Locator, Chat, History, KeepAlive }

public sealed record KstUser(string Call, string Name, string Locator, int State)
{
    /// <summary>Stato dell'utente nella chat: valori diversi da 0 indicano di solito "assente" (away).</summary>
    public bool Away => State != 0;
}

public sealed record KstChat(DateTime TimeUtc, string Call, string Name, string Text, string To, bool History)
{
    /// <summary>Messaggio diretto a qualcuno (non "0" = a tutti).</summary>
    public bool Direct => To.Length > 0 && To != "0";
}

public sealed record KstFrame(KstFrameKind Kind, string Room = "", KstUser? User = null, KstChat? Chat = null, int Status = 0, string Call = "", string Locator = "");

public static class KstProtocol
{
    public const string Host = "www.on4kst.org";
    public const int Port = 23001;

    /// <summary>Stanze della chat (numero usato nel protocollo).</summary>
    public static readonly (int Id, string Name)[] Rooms =
    {
        (1, "50/70 MHz"), (2, "144/432 MHz IARU R1"), (3, "Microonde"), (4, "EME/JT65"), (5, "Low Band (160–80 m)"),
        (6, "50 MHz IARU R3"), (7, "50 MHz IARU R2"), (8, "144/432 MHz IARU R2"), (9, "144/432 MHz IARU R3"),
        (10, "kHz (2000–630 m)"), (11, "Bande WARC"), (12, "28 MHz"), (13, "40 MHz"),
    };

    /// <summary>Stanza adatta alla banda del contest (nome di banda del programma: "6", "4", "2", "70cm"...).</summary>
    public static int RoomForBand(string band) => band switch
    {
        "6" or "4" => 1,
        "2" or "70cm" => 2,
        "160" or "80" => 5,
        "10" => 12,
        _ when band.EndsWith("cm") || band.EndsWith("mm") => 3,
        _ => 2,
    };

    static string Clean(string s) => (s ?? "").Replace("|", "/").Replace("\r", " ").Replace("\n", " ");

    /// <summary>Riga di login (il client dichiara il proprio nome; la password viaggia in chiaro: usarne una dedicata).</summary>
    public static string Login(string call, string password, int room, string client, long lastTs = 0) =>
        $"LOGINC|{Clean(call).ToUpperInvariant()}|{Clean(password)}|{room}|{Clean(client)}|25|0|1|{lastTs}|0|";

    public static string SettingsDone(int room) => $"SDONE|{room}|";
    public static string Message(int room, string text) => $"MSG|{room}|0|{Clean(text)}|0|";
    public static string DirectMessage(int room, string call, string text) => Message(room, $"/cq {Clean(call).ToUpperInvariant()} {Clean(text)}");
    public static string SetLocator(int room, string loc) => Message(room, "/SETLOC " + Clean(loc).ToUpperInvariant());
    public static string KeepAliveReply => "";

    public static KstFrame Parse(string line)
    {
        if (string.IsNullOrEmpty(line)) return new(KstFrameKind.Unknown);
        var f = line.Split('|');
        string F(int i) => i < f.Length ? f[i].Trim() : "";
        int I(int i) => int.TryParse(F(i), out var v) ? v : 0;
        switch (f[0].Trim())
        {
            case "CK": return new(KstFrameKind.KeepAlive);
            case "LOGSTAT": return new(KstFrameKind.LoginStatus, Status: I(1));
            case "UA0": return new(KstFrameKind.UserList, F(1), new KstUser(F(2).ToUpperInvariant(), F(3), F(4).ToUpperInvariant(), I(5)));
            case "UE": return new(KstFrameKind.UserListEnd, F(1));
            case "UA5" or "UA2": return new(KstFrameKind.UserJoined, F(1), new KstUser(F(2).ToUpperInvariant(), F(3), F(4).ToUpperInvariant(), I(5)));
            case "UR6" or "UR7": return new(KstFrameKind.UserLeft, F(1), Call: F(2).ToUpperInvariant());
            case "US4": return new(KstFrameKind.UserState, F(1), Call: F(2).ToUpperInvariant(), Status: I(3));
            case "UM3": return new(KstFrameKind.UserUpdate, F(1), new KstUser(F(2).ToUpperInvariant(), F(3), F(4).ToUpperInvariant(), I(5)));
            case "LOC": return new(KstFrameKind.Locator, Call: F(2).ToUpperInvariant(), Locator: F(3).ToUpperInvariant());
            case "CH" or "CR":
            {
                var ts = long.TryParse(F(2), out var t) ? DateTimeOffset.FromUnixTimeSeconds(t).UtcDateTime : DateTime.UtcNow;
                // il testo può contenere '|' solo se il server non lo filtra: si ricompone tra il campo 6 e l'ultimo
                var text = f.Length > 8 ? string.Join("|", f[6..^2]) : F(6);
                var to = f.Length > 8 ? f[^2].Trim() : F(7);
                return new(f[0] == "CH" ? KstFrameKind.Chat : KstFrameKind.History, F(1), Chat: new KstChat(ts, F(3).ToUpperInvariant(), F(4), text.Trim(), to.ToUpperInvariant(), f[0] == "CR"));
            }
        }
        return new(KstFrameKind.Unknown);
    }

    /// <summary>Significato dei codici LOGSTAT.</summary>
    public static string LoginText(int code) => code switch
    {
        100 => "collegato",
        101 => "nominativo non registrato",
        102 => "nominativo già collegato",
        103 => "accesso rifiutato",
        114 => "password errata",
        _ => "errore " + code,
    };
}
