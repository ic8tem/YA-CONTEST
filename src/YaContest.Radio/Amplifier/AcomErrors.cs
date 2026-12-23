// YA-CONTEST — GPL-3.0-or-later
// Catalogo dei codici di allarme degli amplificatori ACOM a stato solido (600S, 700S, 1200S, 1400S, 2020S, 500S).
// Codici e gravità dal documento ufficiale ACOM "RS-232 Serial Communication Protocol Description for ACOM solid-state
// amplifiers", seconda edizione R01, gennaio 2026, par. 4.7.1 (fatti di protocollo, testi tradotti in italiano).
// La struttura (codice = parola×16 + bit, blocchi PAM1/PAM2 speculari) è portata da danohman/acom-controller,
// src/protocol/errors.rs (GPL-3.0-or-later, https://github.com/danohman/acom-controller, commit ad1e38e).
namespace YaContest.Radio.Amplifier;

/// <summary>Gravità di un codice ACOM, come la classifica il costruttore.</summary>
public enum AcomSeverity
{
    /// <summary>Messaggio dell'accordatore (accordo in corso, accordato…): non è un guasto.</summary>
    Info,
    /// <summary>Avviso: l'amplificatore continua a funzionare.</summary>
    Warning,
    /// <summary>Guasto leggero: l'amplificatore va in STANDBY, si azzera con il comando di reset errori.</summary>
    SoftFault,
    /// <summary>Guasto grave: l'amplificatore si spegne o resta bloccato; viene registrato nella memoria guasti.</summary>
    HardFault,
}

/// <summary>Un allarme/guasto attivo.</summary>
/// <param name="Code">Codice ACOM (0x00…0xAF per gli S; per il 2000A il codice Exx).</param>
/// <param name="Parameter">Parametro dell'allarme (valore misurato, se l'amplificatore lo manda).</param>
/// <param name="Text">Descrizione in italiano.</param>
public sealed record AcomFault(int Code, AcomSeverity Severity, string Text, int Parameter = 0)
{
    public override string ToString() => $"{Code:X2} {AcomErrors.SeverityText(Severity)}: {Text}";
}

public static class AcomErrors
{
    public static string SeverityText(AcomSeverity s) => s switch
    {
        AcomSeverity.Info => "ATU",
        AcomSeverity.Warning => "AVVISO",
        AcomSeverity.SoftFault => "GUASTO LIEVE",
        _ => "GUASTO GRAVE",
    };

    static string Bias(int i) => $"BIAS_{(i < 4 ? 1 : 2)}{(char)('A' + i % 4)}";

    /// <summary>Descrizione e gravità di un codice degli amplificatori S; null per i bit non assegnati.</summary>
    public static (string Text, AcomSeverity Severity)? Describe(int code)
    {
        const AcomSeverity W = AcomSeverity.Warning, S = AcomSeverity.SoftFault, H = AcomSeverity.HardFault, I = AcomSeverity.Info;
        if (code is >= 0x20 and <= 0x5F)
        {
            int pam = code < 0x40 ? 1 : 2, o = code & 0x1F, b = (pam - 1) * 4;
            return o switch
            {
                0x00 => ($"PAM{pam}: alta tensione troppo bassa", H),
                0x01 => ($"PAM{pam}: alta tensione troppo alta", H),
                0x02 => ($"PAM{pam}: corrente presente quando dovrebbe essere zero", S),
                0x03 => ($"PAM{pam}: corrente di riposo troppo bassa", S),
                0x04 => ($"PAM{pam}: avviso corrente", W),
                0x05 => ($"PAM{pam}: corrente eccessiva", S),
                >= 0x06 and <= 0x09 => ($"{Bias(b + o - 0x06)}: tensione di polarizzazione errata", S),
                >= 0x0A and <= 0x0D => ($"{Bias(b + o - 0x0A)}: tensione presente quando dovrebbe essere zero", H),
                0x0E => ($"PAM{pam}: guadagno troppo basso", S),
                0x0F => ($"PAM{pam}: guadagno troppo alto", S),
                0x10 => ($"PAM{pam}: alta tensione presente quando dovrebbe essere zero", H),
                0x11 => ($"PAM{pam}: corrente presente quando dovrebbe essere zero", H),
                0x12 => ($"PAM{pam}: temperatura eccessiva", H),
                0x13 => ($"PAM{pam}: temperatura troppo alta", W),
                >= 0x14 and <= 0x17 => ($"{Bias(b + o - 0x14)}: tensione presente quando dovrebbe essere zero", H),
                0x18 => ($"PSU{pam}: temperatura eccessiva", W),
                0x19 => ($"PAM{pam}: corrente eccessiva, controlla il ROS o riduci il pilotaggio", S),
                _ => null,
            };
        }
        if (code is >= 0x90 and <= 0x97) return ($"{Bias(code - 0x90)} fuori dalla finestra prevista: se è corretta scegli OFF", W);
        if (code is >= 0x98 and <= 0x9F) return ($"{Bias(code - 0x98)} deve stare sotto la soglia alta", W);
        return code switch
        {
            0x00 => ("Tentativo di commutazione a caldo", W),
            0x01 => ("Relè d'uscita chiuso quando dovrebbe essere aperto", W),
            0x02 => ("Relè d'uscita aperto quando dovrebbe essere chiuso", H),
            0x03 => ("Pilotaggio presente nel momento sbagliato", H),
            0x04 => ("Avviso potenza riflessa", W),
            0x05 => ("Potenza riflessa eccessiva", S),
            0x06 => ("Pilotaggio troppo alto", W),
            0x07 => ("Pilotaggio eccessivo", S),
            0x08 => ("Tentativo di commutazione a caldo", S),
            0x09 => ("Frequenza di pilotaggio fuori gamma", S),
            0x0A => ("Frequenza non consentita", S),
            0x0B => ("Squilibrio d'uscita", S),
            0x0C => ("Potenza RF presente nel momento sbagliato", W),
            0x0D => ("ROS del carico troppo alto", S),
            0x0E => ("Prima interrompi la trasmissione", W),
            0x0F => ("Togli subito il pilotaggio", W),
            0x10 => ("Tensione 5 V troppo bassa", H),
            0x11 => ("Tensione 5 V troppo alta", H),
            0x12 => ("Tensione 26 V troppo bassa", H),
            0x13 => ("Tensione 26 V troppo alta", H),
            0x14 => ("Tempo scaduto: procedura incompleta", S),
            0x15 => ("Ventola PAM1 troppo lenta", H),
            0x16 => ("Ventola PAM2 troppo lenta", H),
            0x17 => ("Ventola dei filtri passa-basso troppo lenta", H),
            0x18 => ("PAM1: dissipazione troppo alta", S),
            0x19 => ("PAM2: dissipazione troppo alta", S),
            0x1A => ("PAM1: avviso dissipazione", W),
            0x1B => ("PAM2: avviso dissipazione", W),
            0x1C => ("PAM1: temperatura troppo alta", W),
            0x1D => ("PAM2: temperatura troppo alta", W),
            0x1E => ("PAM1: temperatura eccessiva", S),
            0x1F => ("PAM2: temperatura eccessiva", S),
            0x60 => ("PSU1/controllo guasto", H),
            0x61 => ("PSU2/controllo guasto", H),
            0x62 => ("PSU1: temperatura eccessiva", S),
            0x63 => ("PSU2: temperatura eccessiva", S),
            0x64 => ("Errore di comunicazione con il pannello", W),
            0x65 => ("Modem: temperatura eccessiva", H),
            0x66 => ("Allarme dall'interruttore di alimentazione dell'ATU/ASEL", W),
            0x67 => ("Comunicazione con l'ATU/ASEL difettosa", S),
            0x68 => ("L'ATU/ASEL non risponde", S),
            0x69 => ("Accordo completato: togli il pilotaggio", I),
            0x6F => ("Dati della EEPROM persi", S),
            0x70 => ("Errore CAT", W),
            0x71 => ("ATU/ASEL escluso automaticamente e fuori servizio", S),
            0x72 => ("ATU in bypass / antenna 1 finché non si scelgono antenna e frequenza", S),
            0x73 => ("Errore di inizializzazione del modem", H),
            0x80 => ("Risposta inattesa dell'ATU", H),
            0x81 => ("Antenna 1 scelta d'ufficio: cambiala dal menu Antenna Assignments", W),
            0x82 => ("Accordo ATU vecchio: puoi rinnovarlo", W),
            0x83 => ("Frequenza cambiata durante l'accordo", W),
            0x84 => ("Nessun adattamento: controlla il ROS dell'antenna", S),
            0x85 => ("Errore di scrittura nella memoria dell'ATU: controlla la batteria", W),
            0x86 => ("Serve un accordo completo dell'ATU", S),
            0x87 => ("Potenza RF presente: commutazione ATU/ASEL incompleta", S),
            0x88 => ("Memoria delle frequenze fisse piena: cancella le registrazioni vecchie", W),
            0x89 => ("Potenza RF nel momento sbagliato: rischio di danni all'ATU", W),
            0x8A => ("Potenza di accordo troppo bassa: riprova", W),
            0x8B => ("Potenza di accordo instabile: riprova", W),
            0x8C => ("Potenza di accordo troppo alta: rischio di danni all'ATU", W),
            0x8D => ("Accordo in corso", I),
            0x8E => ("Accordato: ROS < 1,3", I),
            0x8F => ("Accordato: ROS < 1,6", I),
            0xA0 => ("ATU/ASEL: tensione d'ingresso DC troppo alta", H),
            0xA1 => ("ATU/ASEL: tensione d'ingresso DC troppo bassa", H),
            0xA2 => ("ATU/ASEL: +5 V interna troppo bassa", H),
            0xA3 => ("ATU/ASEL: +5 V interna troppo alta", H),
            0xA4 => ("Tensione d'antenna troppo alta: riduci la potenza", S),
            0xA5 => ("Tensione d'antenna troppo alta: ATU/ASEL spento per rischio di danni", H),
            0xA6 => ("Corrente d'antenna troppo alta: riduci la potenza", S),
            0xA7 => ("Corrente d'antenna troppo alta: ATU/ASEL spento per rischio di danni", H),
            0xA8 => ("Riflessa d'antenna troppo alta: rischio di danni all'ATU/ASEL", S),
            0xA9 => ("Riflessa d'antenna troppo alta: ATU/ASEL spento per rischio di danni", H),
            0xAA => ("Potenza RF in ingresso all'ATU/ASEL troppo alta: rischio di danni", S),
            0xAB => ("Potenza RF in ingresso all'ATU/ASEL troppo alta: spento per rischio di danni", H),
            0xAC => ("ROS d'antenna troppo alto: rischio di danni all'ATU/ASEL", S),
            0xAD => ("ROS d'antenna troppo alto: rischio di danni all'ATU/ASEL", W),
            0xAE => ("ATU/ASEL troppo caldo: spento per rischio di danni", H),
            0xAF => ("ATU/ASEL troppo freddo: spento per rischio di danni", H),
            _ => null,
        };
    }

    /// <summary>Allarme di un amplificatore S (codice sconosciuto: descrizione generica, trattato come guasto lieve).</summary>
    public static AcomFault Fault(int code, int parameter = 0)
    {
        var d = Describe(code);
        return d is { } x ? new AcomFault(code, x.Severity, x.Text, parameter)
                          : new AcomFault(code, AcomSeverity.SoftFault, $"Codice di allarme 0x{code:X2} non documentato", parameter);
    }

    /// <summary>Codici attivi dalle 11 parole "Error Codes 0…A" del messaggio 0x21 (codice = parola×16 + bit).</summary>
    public static List<int> ActiveCodes(IReadOnlyList<ushort> words)
    {
        var r = new List<int>();
        for (int w = 0; w < Math.Min(11, words.Count); w++)
            for (int bit = 0; bit < 16; bit++)
                if ((words[w] & (1 << bit)) != 0) r.Add(w * 16 + bit);
        return r;
    }

    /// <summary>Stato "V" dell'ACOM 2000A (avvisi del pannello).</summary>
    public static string? Acom2000AWarning(int v) => v switch
    {
        0 => null,
        1 => "Togli il pilotaggio",
        2 => "Pilotaggio troppo alto",
        3 => "Dati utente persi",
        4 => "Avviso batteria",
        _ => $"Avviso {v}",
    };

    /// <summary>
    /// Guasto "Exx yy" dell'ACOM 2000A. Né il protocollo né il manuale d'uso ufficiale (ACOM 2000A User's Manual,
    /// luglio 2020, tabella 8-1) danno la corrispondenza fra il numero xx e il testo: il manuale elenca i messaggi del
    /// display in ordine alfabetico, senza codici. Il testo vero si legge sul display del telecomando (RCU); le
    /// traduzioni dei messaggi con i rimedi sono nel manuale di YA-CONTEST.
    /// </summary>
    public static AcomFault Acom2000AFault(int code, int parameter, bool fromAntennaUnit = false) =>
        new(code, AcomSeverity.SoftFault,
            (fromAntennaUnit ? "Unità d'antenna: errore " : "Errore ") + $"E{code:X2} (parametro {parameter:X2}): il messaggio è sul display del telecomando ACOM",
            parameter);
}
