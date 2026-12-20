// YA-CONTEST — GPL-3.0-or-later
// Formato dei pacchetti del protocollo di rete Icom (quello di RS-BA1), ricavato da wfview
// (https://gitlab.com/eliggett/wfview, GPL-3: include/packettypes.h, include/icomudpbase.h), a sua volta basato su
// "kappanhang" di HA2NON, ES1AKOS e W6EL. Tutti i campi sono little-endian salvo quelli segnati BE.
// I pacchetti si riconoscono dalla lunghezza (CONTROL 0x10, PING 0x15, TOKEN 0x40, STATUS 0x50, LOGIN_RESPONSE 0x60,
// LOGIN 0x80, CONNINFO 0x90, CAPABILITIES 0x42 + n*0x66) e dal campo type (0x00 dati/idle, 0x01 richiesta di
// ritrasmissione, 0x03 are-you-there, 0x04 I-am-here, 0x05 disconnect, 0x06 are-you-ready / I-am-ready, 0x07 ping).
using System.Buffers.Binary;
using System.Text;

namespace YaContest.Radio.Icom;

internal static class IcomPkt
{
    // periodi (ms) come in wfview
    public const int TokenRenewalMs = 60000;
    public const int PingPeriodMs = 500;
    public const int IdlePeriodMs = 100;
    public const int AreYouTherePeriodMs = 500;
    public const int RetransmitPeriodMs = 100;
    public const int BufSize = 500;     // pacchetti tenuti per le ritrasmissioni
    public const int MaxMissing = 50;   // oltre: rete messa male, si azzera

    // lunghezze fisse
    public const int ControlSize = 0x10;
    public const int WatchdogSize = 0x14;
    public const int PingSize = 0x15;
    public const int OpenCloseSize = 0x16;
    public const int RetransmitRangeSize = 0x18;
    public const int TokenSize = 0x40;
    public const int StatusSize = 0x50;
    public const int LoginResponseSize = 0x60;
    public const int LoginSize = 0x80;
    public const int ConnInfoSize = 0x90;
    public const int CapabilitiesSize = 0x42;
    public const int RadioCapSize = 0x66;
    public const int CivHeaderSize = 0x15;

    // tipi
    public const ushort TypeData = 0x00;
    public const ushort TypeRetransmit = 0x01;
    public const ushort TypeAreYouThere = 0x03;
    public const ushort TypeIAmHere = 0x04;
    public const ushort TypeDisconnect = 0x05;
    public const ushort TypeAreYouReady = 0x06;
    public const ushort TypePing = 0x07;

    // token: requesttype
    public const byte TokenRemove = 0x01;
    public const byte TokenNew = 0x02;
    public const byte TokenStream = 0x03;   // usato da conninfo / status
    public const byte TokenRenew = 0x05;

    public const uint LoginErrorBadPassword = 0xFEFFFFFF;   // come letto in little-endian
    public const uint StatusErrorRefused = 0xFFFFFFFF;

    public static uint Len(byte[] p) => BinaryPrimitives.ReadUInt32LittleEndian(p.AsSpan(0));
    public static ushort Type(byte[] p) => BinaryPrimitives.ReadUInt16LittleEndian(p.AsSpan(4));
    public static ushort Seq(byte[] p) => BinaryPrimitives.ReadUInt16LittleEndian(p.AsSpan(6));
    public static uint SentId(byte[] p) => BinaryPrimitives.ReadUInt32LittleEndian(p.AsSpan(8));
    public static uint RcvdId(byte[] p) => BinaryPrimitives.ReadUInt32LittleEndian(p.AsSpan(12));
    public static void SetSeq(byte[] p, ushort seq) => BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(6), seq);

    public static ushort U16(byte[] p, int o) => BinaryPrimitives.ReadUInt16LittleEndian(p.AsSpan(o));
    public static uint U32(byte[] p, int o) => BinaryPrimitives.ReadUInt32LittleEndian(p.AsSpan(o));
    public static ushort U16BE(byte[] p, int o) => BinaryPrimitives.ReadUInt16BigEndian(p.AsSpan(o));
    public static uint U32BE(byte[] p, int o) => BinaryPrimitives.ReadUInt32BigEndian(p.AsSpan(o));
    public static void W16(byte[] p, int o, ushort v) => BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(o), v);
    public static void W32(byte[] p, int o, uint v) => BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(o), v);
    public static void W16BE(byte[] p, int o, ushort v) => BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(o), v);
    public static void W32BE(byte[] p, int o, uint v) => BinaryPrimitives.WriteUInt32BigEndian(p.AsSpan(o), v);

    /// <summary>Intestazione comune: len, type, seq, sentid, rcvdid.</summary>
    public static byte[] New(int size, ushort type, ushort seq, uint sentId, uint rcvdId)
    {
        var p = new byte[size];
        W32(p, 0, (uint)size); W16(p, 4, type); W16(p, 6, seq); W32(p, 8, sentId); W32(p, 12, rcvdId);
        return p;
    }

    /// <summary>Pacchetto 0x40/0x50/0x60/0x80/0x90 con la parte "autenticata" (payloadsize BE, requestreply, requesttype, innerseq BE, tokrequest, token).</summary>
    public static byte[] NewAuth(int size, uint sentId, uint rcvdId, byte requestReply, byte requestType, ushort innerSeq, ushort tokRequest, uint token)
    {
        var p = New(size, TypeData, 0, sentId, rcvdId);
        W32BE(p, 0x10, (uint)(size - 0x10));
        p[0x14] = requestReply; p[0x15] = requestType;
        W16BE(p, 0x16, innerSeq);
        W16(p, 0x1a, tokRequest);
        W32(p, 0x1c, token);
        return p;
    }

    /// <summary>Stringa terminata da zero (o lunga quanto il campo).</summary>
    public static string CStr(byte[] p, int o, int max)
    {
        int n = 0;
        while (n < max && o + n < p.Length && p[o + n] != 0) n++;
        return Encoding.ASCII.GetString(p, o, n);
    }

    public static void PutStr(byte[] p, int o, int max, string s)
    {
        var b = Encoding.ASCII.GetBytes(s);
        Buffer.BlockCopy(b, 0, p, o, Math.Min(b.Length, max));
    }

    // Tabella della codifica di utente e password (wfview, icomudpbase.h: passcode()).
    static readonly byte[] PassTable = BuildPassTable();
    static byte[] BuildPassTable()
    {
        byte[] seq =
        {
            0x47,0x5d,0x4c,0x42,0x66,0x20,0x23,0x46,0x4e,0x57,0x45,0x3d,0x67,0x76,0x60,0x41,0x62,0x39,0x59,0x2d,0x68,0x7e,
            0x7c,0x65,0x7d,0x49,0x29,0x72,0x73,0x78,0x21,0x6e,0x5a,0x5e,0x4a,0x3e,0x71,0x2c,0x2a,0x54,0x3c,0x3a,0x63,0x4f,
            0x43,0x75,0x27,0x79,0x5b,0x35,0x70,0x48,0x6b,0x56,0x6f,0x34,0x32,0x6c,0x30,0x61,0x6d,0x7b,0x2f,0x4b,0x64,0x38,
            0x2b,0x2e,0x50,0x40,0x3f,0x55,0x33,0x37,0x25,0x77,0x24,0x26,0x74,0x6a,0x28,0x53,0x4d,0x69,0x22,0x5c,0x44,0x31,
            0x36,0x58,0x3b,0x7a,0x51,0x5f,0x52,
        };
        var t = new byte[256];
        Buffer.BlockCopy(seq, 0, t, 32, seq.Length);   // indici 32..126
        return t;
    }

    /// <summary>Codifica di utente/password come fa RS-BA1 (al massimo 16 caratteri; quelli non ASCII diventano '?').</summary>
    public static byte[] Passcode(string s)
    {
        var n = Math.Min(s.Length, 16);
        var o = new byte[n];
        for (int i = 0; i < n; i++)
        {
            int c = s[i] is >= ' ' and <= '~' ? s[i] : '?';
            int p = c + i;
            if (p > 126) p = 32 + p % 127;
            o[i] = PassTable[p];
        }
        return o;
    }

    public static string Hex(byte[] d, int count = -1)
    {
        if (count < 0) count = d.Length;
        var n = Math.Min(count, 48);
        var s = BitConverter.ToString(d, 0, n).Replace('-', ' ');
        return n < count ? s + " …" : s;
    }
}
