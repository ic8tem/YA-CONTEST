// YA-CONTEST — GPL-3.0-or-later
using System.Text.Json;
using YaContest.Core.Data;
using YaContest.Core.Model;
using MacroActions = YaContest.Core.Contest.MacroActions;
using VoiceMessage = YaContest.Core.Contest.VoiceMessage;

namespace YaContest.App;

/// <summary>Un unico profilo di configurazione, salvato in JSON ed esportabile.</summary>
public sealed partial class Settings : YaContest.Panadapter.IPanadapterSettings
{
    public static string ConfigDir
    {
        get
        {
            if (Portable) return Path.Combine(AppContext.BaseDirectory, "profilo");
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YA-CONTEST");
        }
    }
    /// <summary>Versione portatile: niente va scritto fuori dalla cartella del programma.</summary>
    public static bool Portable => TrialProfile.On || File.Exists(Path.Combine(AppContext.BaseDirectory, "portable.txt"));   // la prova non usa mai il profilo vero
    public static string LogDir => Path.Combine(ConfigDir, "log");
    /// <summary>Versione di prova (TrialProfile): invii già spenti una volta; quelli a mano che l'operatore ha riacceso; copia del profilo vero già proposta.</summary>
    public bool TrialQuiet { get; set; }
    public List<string> TrialSends { get; set; } = new();
    public bool TrialAsked { get; set; }
    static string FilePath => Path.Combine(ConfigDir, "impostazioni.json");

    public StationInfo Station { get; set; } = new();
    /// <summary>Tema dell'interfaccia: uno dei temi di Themes.All (sei di NBMODES più Arancione, Verde, Rosso); «dark»/«light» dei file vecchi si convertono all'avvio.</summary>
    public string Theme { get; set; } = Themes.DefaultKey;
    /// <summary>Lingua delle finestre (codice di Lang.Languages); vuota = mai scelta: quella del sistema se è tradotta, altrimenti italiano.</summary>
    public string Language { get; set; } = "";
    /// <summary>Lingua del manuale d'uso (codice come in YA-NEC: it, en, pt-br, zh-tw…).</summary>
    public string ManualLanguage { get; set; } = "";
    /// <summary>Verifica guidata delle impostazioni: si apre da sola al primo avvio di una nuova installazione; a che punto è arrivata.</summary>
    public bool GuideOn { get; set; } = true;
    /// <summary>Fra le scelte del primo avvio c'è anche «Arrivo da un altro programma».</summary>
    public bool ArrivalOffer { get; set; } = true;
    public SetupGuideProgress Guide { get; set; } = new();
    /// <summary>Bande che si possono usare, per PC (nome del computer): un profilo portato su un altro PC lì chiede di nuovo. Chi manca: tutte.</summary>
    public Dictionary<string, List<string>> StationBands { get; set; } = new();
    /// <summary>Chiede le bande la prima volta e nasconde quelle non scelte; spento = tutte, come senza scelta.</summary>
    public bool StationBandsOn { get; set; } = true;
    /// <summary>Apre da solo il modulo VHF nei contest che usano una delle bande scelte da 50 MHz in su.</summary>
    public bool VhfModuleAuto { get; set; } = true;
    /// <summary>Bande in comune con le altre postazioni già viste e accettate («Va bene così»).</summary>
    public string SharedBandsOk { get; set; } = "";
    public string EnterMode { get; set; } = "esm";   // esm | ct
    /// <summary>Spazio salta i rapporti già scritti (Tab passa sempre per tutti i campi).</summary>
    public bool SpaceSkipsRst { get; set; }
    /// <summary>Scrittura libera come TACLog: nel campo del nominativo si scrive tutto il QSO, in qualsiasi ordine.</summary>
    public bool FreeEntry { get; set; }
    /// <summary>Run/S&amp;P automatico in HF: F1 mette in RUN, girare il VFO via dal CQ mette in S&amp;P.</summary>
    public bool AutoRunSp { get; set; } = true;
    /// <summary>S&amp;P in HF: girando il VFO via da una stazione non ancora chiamata il campo si svuota (resta un segno nella band map).</summary>
    public bool ClearOnQsy { get; set; } = true;
    /// <summary>ESM in RUN: un doppio si lavora normalmente; spento = Invio manda QSO B4.</summary>
    public bool WorkDupes { get; set; } = true;
    /// <summary>CW in RUN con nominativi in attesa: un messaggio solo chiude il QSO e chiama il prossimo («DL1ABC TU NOW OK2XYZ 5NN 124»).</summary>
    public bool CwTuNow { get; set; }
    /// <summary>Ctrl+Invio con lo scambio incompleto: "warn" = avvisa che il QSO non è valido e chiede, "save" = lo salva e consuma il numero.</summary>
    public string IncompleteQso { get; set; } = "warn";
    /// <summary>CAT caduto: frequenza in rosso, conferma della banda al primo QSO, QSO segnati da rivedere. Non vale senza radio.</summary>
    public bool CatLostWarn { get; set; } = true;
    /// <summary>Il modo DATA della radio (USB-D / LSB-D) significa: contest (secondo il contest aperto) | rtty | ssb.</summary>
    public string RigDataMeans { get; set; } = "contest";
    /// <summary>Avviso «paese sconosciuto: controlla il nominativo» nella riga e nei QSO da rivedere.</summary>
    public bool UnknownCountryWarn { get; set; } = true;
    /// <summary>Avviso «già collegato come IK1ABC» scrivendo IK1ABC/P (/QRP, /M, /A) e viceversa.</summary>
    public bool CallVariantWarn { get; set; } = true;
    /// <summary>Da 50 MHz in su Alt+A mette una stazione sparita a metà fra i QSO «da finire».</summary>
    public bool UnfinishedList { get; set; } = true;
    /// <summary>Segna i QSO col locatore proposto dal programma e mai confermato.</summary>
    public bool MarkUnconfirmedLoc { get; set; } = true;
    /// <summary>Avviso «JN41: qui non si conoscono stazioni DL».</summary>
    public bool LocatorCountryWarn { get; set; } = true;
    /// <summary>Riga sotto i campi quando il contest non ammette il modo o la banda della radio.</summary>
    public bool RuleBanner { get; set; } = true;
    /// <summary>Conto alla rovescia nell'ultimo quarto d'ora; i QSO dopo la fine della gara valgono 0.</summary>
    public bool LateZero { get; set; } = true;
    /// <summary>ESM in RUN: se manca solo il locatore o solo il numero, Invio chiede quello (LOC?, NR?) invece di AGN.</summary>
    public bool EsmAskMissing { get; set; } = true;
    /// <summary>«NL» da una stazione del Labrador: chiede se vale Labrador o Terranova. Spento: solo l'avviso e il QSO fra quelli da rivedere.</summary>
    public bool CodeAsk { get; set; } = true;
    public string LastContest { get; set; } = "CQWWCW";
    public string LastLogFile { get; set; } = "";
    /// <summary>Quel file c'era sul disco: se all'avvio non si trova ci si ferma e si chiede. Null = non si sa (impostazioni di prima).</summary>
    public bool? LastLogSeen { get; set; }
    /// <summary>Log che a un avvio non si trovava, lasciato per un altro: quando ricompare lo si propone.</summary>
    public string MissingLog { get; set; } = "";
    /// <summary>Contest a tappe o a serate: all'avvio un log nuovo se la tappa di quello aperto è finita e ne comincia un'altra.</summary>
    public bool NewLogPerStage { get; set; } = true;
    /// <summary>Ultima volta che un log è stato aperto a mano (File › Apri log).</summary>
    public DateTime? LogByHandUtc { get; set; }
    /// <summary>Il log che era aperto prima di quello di prova: ci si torna quando lo si cancella.</summary>
    public string LogBeforePractice { get; set; } = "";
    public int RunSerial { get; set; } = 1;
    /// <summary>Categoria Cabrillo come parole separate da spazi (es. "SINGLE-OP NON-ASSISTED ALL LOW MIXED"), letta da ContestCategory.Parse.</summary>
    public string Category { get; set; } = "SINGLE-OP ALL HIGH";

    // Radio
    public string RigType { get; set; } = "none";   // none | hamlib | rigctld
    public int HamlibModel { get; set; } = 1;
    public string RigPort { get; set; } = "";
    public string RigLanHost { get; set; } = "";     // radio in rete: indirizzo IP
    public int RigLanPort { get; set; }                // 0 = standard (Icom 50001, Kenwood 60000)
    public string RigLanUser { get; set; } = "";
    public string RigLanPassword { get; set; } = "";
    public bool RigLanAdmin { get; set; } = true;
    public bool RigLanAudio { get; set; }                // radio in rete: audio dalla rete (decodificatori e AFSK) invece della scheda audio
    // IP-TRX-CTRL (server remoto accanto alla radio, di IC8TEM): YA-CONTEST fa da client
    public string RemoteHost { get; set; } = "";         // indirizzo del server (IP, nome o indirizzo VPN)
    public int RemoteControlPort { get; set; }           // porte fisse impostate sul server (Impostazioni › Porte aperte sul router)
    public int RemoteAudioPort { get; set; }
    public string RemoteKey { get; set; } = "";          // chiave dell'abbinamento (segreta, Base64): come una password
    public string RemoteFingerprint { get; set; } = "";  // impronta dell'abbinamento (si può mostrare)
    public string RemoteWideband { get; set; } = "auto"; // flusso a banda larga (panadapter): auto | always | never
    public string RemoteAudioOut { get; set; } = "";     // cuffie del PC per l'audio del server ("" = predefinita)
    public string RemoteMicIn { get; set; } = "";        // microfono del PC verso la radio ("" = predefinito)
    public bool RemoteMicOn { get; set; } = true;        // microfono del PC in SSB/AM/FM durante il PTT
    public int RemoteAudioBufferMs { get; set; } = 150;  // riserva dell'audio in cuffia (la rete arriva a raffiche)
    // Amplificatore: italab | acom | acom2000a | spe | kpa500 | kpa1500 | pgxl | none
    public string AmpType { get; set; } = "none";
    public string AmpPort { get; set; } = "";
    public int AmpBaud { get; set; }                    // 0 = velocità standard del modello
    public string AmpHost { get; set; } = "";           // per KPA1500/SPE via rete e PowerGenius XL
    public int AmpTcpPort { get; set; }                 // 0 = standard
    // confinamento delle bande dell'amplificatore: bande escluse dall'operatore (oltre a quelle non coperte dal modello),
    // azione fuori banda (stby | block | warn), OPER rimesso da solo dopo uno STBY del programma, avviso fuori contest
    public List<string> AmpExcludedBands { get; set; } = new();
    public string AmpOutOfBand { get; set; } = "stby";
    public bool AmpAutoOperate { get; set; } = true;
    public bool AmpContestBandWarn { get; set; }
    public bool AmpPanel { get; set; } = true;          // pannello dell'SPE Expert
    // SO2R: dispositivo OTRSP (none | otrsp), porta, velocità, cuffie (mono | stereo | reverse), banda su AUX/BAND
    public string So2rDevice { get; set; } = "none";
    public string So2rPort { get; set; } = "";
    public int So2rBaud { get; set; } = 9600;
    public string So2rHeadphones { get; set; } = "mono";
    public bool So2rSendBand { get; set; }
    /// <summary>SO2R: seconda radio, di serie spenta.</summary>
    public YaContest.Core.So2r.SecondRadio Radio2 { get; set; } = new();
    /// <summary>Antenne banda per banda, di serie spente. Il numero d'uscita va in RadioInfo e, con AntennaAux, su AUX1/AUX2 al posto del codice di banda.</summary>
    public bool AntennasOn { get; set; }
    public List<AntennaRow>? Antennas { get; set; }
    public bool AntennaAux { get; set; }
    /// <summary>Ultima antenna scelta su ogni banda («1|20» = radio 1, 20 m).</summary>
    public Dictionary<string, string>? AntennaLast { get; set; }
    public bool AmpFollowBand { get; set; } = true;     // banda dell'ampli dalla frequenza della radio     // Kenwood KNS: account amministratore (altrimenti utente registrato)
    public int RigBaud { get; set; } = 19200;
    public bool RigShareThroughBridge { get; set; } = true;
    public string RigctldHost { get; set; } = "127.0.0.1:4532";
    public string PttMethod { get; set; } = "cat";
    public string PttPort { get; set; } = "";       // PTT su DTR/RTS: vuoto = porta del CW (se il CW è su DTR/RTS) o del CAT  // cat | dtr | rts | vox
    public string CwKeyer { get; set; } = "none";   // none | dtr | rts | winkeyer
    public string CwCatPacing { get; set; } = "auto";   // tastiera CW via CAT: auto | letters | words
    /// <summary>Registro dettagliato nella cartella diagnosi (dettaglio.log): cosa fa il programma, con tempi ed errori.</summary>
    public bool VerboseLog { get; set; }
    /// <summary>Argomenti del registro dettagliato (LogTopic); di serie tutti.</summary>
    public int VerboseTopics { get; set; } = (int)LogTopic.All;
    /// <summary>L'argomento «spot» è arrivato dopo la 0.9.3: chi li aveva tutti accesi (31) lo riceve una volta.</summary>
    public bool VerboseSpotsAdded { get; set; }
    public string CwPort { get; set; } = "";        // vuoto = stessa porta del CAT
    public int CwWpm { get; set; } = 28;
    /// <summary>Chiedere alla radio, col CAT, se sta trasmettendo (PTT a mano, pedale, VOX).</summary>
    public bool ReadRadioTx { get; set; } = true;
    /// <summary>IC-9700: log, numeri e rotore sul MAIN anche quando sulla radio è scelto il SUB.</summary>
    public bool FollowMain { get; set; } = true;
    public int PttLeadMs { get; set; } = 50;         // ritardo tra PTT e primo segno CW (ms): non perdere le prime lettere
    public int RttyLeadMs { get; set; } = 150;       // ritardo tra PTT e primo carattere RTTY (ms): AFSK con la nota del mark
    public int PttTailMs { get; set; } = 30;         // coda: PTT ancora chiuso dopo la fine (ms)
    public int TxMaxSeconds { get; set; } = 120;     // tempo massimo di un messaggio in aria (s); 0 = nessun limite
    public int TuneSeconds { get; set; } = 5;        // durata del TUNE (portante per accordare)
    /// <summary>Numeri tagliati nel progressivo in CW: "" = solo 599 → 5NN, "T" = anche 0 → T, "TN" = 0 → T e 9 → N.</summary>
    public string CwCutNumbers { get; set; } = "";
    public string RttyTx { get; set; } = "afsk";    // afsk | fsk-dtr | fsk-rts | fsk-uart
    public string RttyFskPort { get; set; } = "";
    public int RttyMark { get; set; } = 2125;
    public int RttyShift { get; set; } = 170;
    public bool RttyAfc { get; set; } = true;          // AFC: segue il centro della coppia (±60 Hz)
    public bool RttyAtc { get; set; } = true;
    public bool RttyRepeatMatch { get; set; } = true;
    public bool RttyAutoCrLf { get; set; } = true;     // macro RTTY: a capo prima e dopo (come MMTTY e i programmi da contest)
    public bool RttyLiveTyping { get; set; }           // riquadro RTTY: i caratteri partono mentre si scrive (Invio chiude)
    // Disposizione dei pannelli (Impostazioni › Disposizione pannelli): automatica secondo lo schermo o a zone scelte
    public bool CustomLayout { get; set; }
    public Dictionary<string, string> PanelZones { get; set; } = new();   // pannello → zona (L, C, B, R1, R2, X = nascosto)
    public double LayoutLeftW { get; set; } = 330;
    public double LayoutRightW { get; set; } = 340;
    public double LayoutBottomH { get; set; } = 260;
    public double LayoutRightTopShare { get; set; } = 0.5;
    public int RttyDecoderShown { get; set; }          // decoder mostrato: 0 = C (DeepRTTY), 1 = A, 2 = B (indice della scelta)
    // Caratteri dell'interfaccia (Impostazioni › Caratteri): nome della famiglia («Inter» e «Roboto Mono» sono inclusi)
    public string FontUi { get; set; } = "Inter";
    public string FontMono { get; set; } = "Roboto Mono";
    /// <summary>Carattere per sezione della finestra (chiave = sezione, vedi PanelFontScope.Sections): famiglia vuota e dimensione 0 = come il resto.</summary>
    public Dictionary<string, PanelFont> PanelFonts { get; set; } = new();
    public int FontScale { get; set; } = 100;          // % di tutta la finestra  // Repeat Match (2Tone): parole ripetute combinate, tra { }          // ATC: livellamento dei toni contro il fading selettivo (MMTTY)
    public int RttyWfSpan { get; set; }                // vecchia larghezza unica della cascata RTTY: non più usata
    public int RttyWfSpanAudio { get; set; } = 600;    // larghezza con scheda audio / audio LAN (600, 500, 350 Hz)
    public int RttyWfSpanSdr { get; set; }             // larghezza con un SDR (0 = 0–3000 Hz, poi 1000…350)
    public int RttyWfBrightness { get; set; } = 50;
    public int RttyWfContrast { get; set; } = 50;
    public bool CwDecoder { get; set; } = true;     // decodificatore CW (CWKey di IZ0JNY) sull'ingresso audio
    public int CwPitchHz { get; set; } = 600;
    /// <summary>In S&amp;P il nominativo riconosciuto dal decodificatore CW va da solo nel campo vuoto (in RUN è solo proposto).</summary>
    public bool CwDecoderAutoCall { get; set; } = true;
    /// <summary>
    /// Decodifica guidata da MASTER.SCP e call history (CW e RTTY): i nominativi del decodificatore e dello skimmer si
    /// confrontano con quelli attesi (MASTER.SCP, call history, log, band map) con gli errori tipici del modo; quelli
    /// incerti si mostrano con «?», il testo decodificato resta sempre visibile.
    /// </summary>
    public bool CallResolverOn { get; set; } = true;
    // skimmer audio: tutti i CW nella banda passante del ricevitore (~3 kHz) decodificati insieme, spot «SKM» anche in HF
    public bool AudioSkimmerOn { get; set; } = true;
    public int AudioSkimmerMaxChannels { get; set; } = 8;     // segnali decodificati insieme (1–16), i più forti
    public double AudioSkimmerMinSnrDb { get; set; } = 10;    // dB sopra il rumore (canale di circa 30 Hz) per aprire un canale
    // SDRplay in ricezione per il CW (API SDRplay installata a parte): solo SDR oppure diversity con l'audio della radio
    public bool SdrplayOn { get; set; }
    public bool SdrplayDiversity { get; set; } = true;
    public int SdrplayGainReduction { get; set; } = 40;      // dB (20–59)
    public int SdrplayLna { get; set; } = 2;
    public bool SdrplayAgc { get; set; }
    public double SdrplayRate { get; set; } = 192000;
    // transverter: la radio (o l'SDR) lavora sulla frequenza intermedia; RF = IF + LO (Invertito: RF = LO − IF)
    /// <summary>Niente trasmissione nei segmenti dei beacon (144.400–144.500, 432.400–432.490, 1296.800–1296.994 MHz): si può ascoltare, non trasmettere.</summary>
    public bool TxBlockBeacons { get; set; } = true;
    public bool RigXvtrOn { get; set; }
    public double RigXvtrLoMHz { get; set; } = 116;
    /// <summary>Tabella per banda: transverter, amplificatore, potenza, tempi del PTT. Null = il transverter unico di prima non si è potuto legare a una banda.</summary>
    public List<BandRow>? BandRows { get; set; }
    /// <summary>Banda vera su cui si lavora: dice quale riga della tabella vale (28 MHz possono essere i 10 metri o i 144 col transverter).</summary>
    public string BandNow { get; set; } = "";
    /// <summary>Ritardo minimo del PTT col preamplificatore sul palo (ms).</summary>
    public int PreampMinMs { get; set; } = 200;
    public bool RigXvtrInverted { get; set; }
    public bool SdrXvtrOn { get; set; }
    /// <summary>L'SDR è collegato sulla IF del transverter della radio: si sintonizza su RF − oscillatore come la radio (vale se l'SDR non ha un suo transverter).</summary>
    public bool SdrXvtrSameAsRig { get; set; } = true;
    /// <summary>LO lock come in SDRuno: il centro (LO) dell'SDR resta fermo e si sposta solo il canale; si ricentra solo se la frequenza esce dalla banda ricevuta.</summary>
    public bool SdrplayLoLock { get; set; } = true;
    public double SdrXvtrLoMHz { get; set; } = 116;
    public bool SdrXvtrInverted { get; set; }
    // ---- Panadapter (spettro e cascata): sorgente I/Q, velocità, media, colori, spot ed elenco laterale ----
    public const string PanSourceSdrplay = "sdrplay", PanSourceIc7610 = "ic7610", PanSourceRig = "rig", PanSourceTci = "tci", PanSourceExtIo = "extio",
        PanSourceAudio = "audio", PanSourceIf12 = "if12";
    /// <summary>Sorgente I/Q del panadapter e dello skimmer: SDRplay l'uscita I/Q USB 3 dell'IC-7610, il TCI (SunSDR), una DLL ExtIO, oppure lo scopio della radio.</summary>
    public string PanSource { get; set; } = PanSourceSdrplay;
    /// <summary>L'SDR (SDRplay, ExtIO) è sulla presa IF della radio (Elecraft K3: 8215 kHz): resta fermo lì e la frequenza vera si calcola da quella della radio.</summary>
    public bool PanIfTap { get; set; }
    public double PanIfKHz { get; set; } = 8215;
    /// <summary>Verso dello spettro sulla IF: 0 diritto, 1 rovesciato, 2 rovesciato sotto i 50 MHz, 3 rovesciato dai 50 MHz (IfTapSide).</summary>
    public int PanIfSide { get; set; } = 2;
    /// <summary>Correzione della IF (Hz) per modo: la radio la sposta un po' con il modo e il filtro.</summary>
    public double PanIfCorrCwHz { get; set; }
    public double PanIfCorrSsbHz { get; set; }
    public double PanIfCorrRttyHz { get; set; }
    /// <summary>Icom, uscita IF 12 kHz: correzione (Hz) e verso, da verificare con la radio.</summary>
    public double PanIf12CorrHz { get; set; }
    public bool PanIf12Invert { get; set; }
    /// <summary>La IF è stata messa sul cavo USB e non ancora tolta (programma chiuso male): da rimettere sull'audio.</summary>
    public bool Icom12kToRestore { get; set; }
    /// <summary>Filtro AM (Hz) che la radio aveva prima della IF 12 kHz, ancora da rimettere; 0 = niente.</summary>
    public int Icom12kAmFilterHz { get; set; }
    /// <summary>Modo in cui rimettere la radio lasciata in AM per la IF 12 kHz ("CW", "RTTY"); vuoto = niente da rimettere.</summary>
    public string Icom12kMode { get; set; } = "";
    /// <summary>IF 12 kHz anche in RTTY (beta): se no solo in CW.</summary>
    public bool PanIf12Rtty { get; set; }
    /// <summary>TCI: ricevitore (0 = il primo) e campioni al secondo dell'I/Q (48000, 96000, 192000, 384000). L'indirizzo è TciAddress.</summary>
    public int TciIqReceiver { get; set; }
    public int TciIqRate { get; set; } = 192000;
    /// <summary>DLL ExtIO del ricevitore (Winrad/HDSDR), dell'utente; la sua finestra si mostra all'apertura.</summary>
    public string ExtIoDll { get; set; } = "";
    public bool ExtIoShowGui { get; set; } = true;
    /// <summary>Panadapter nel modulo VHF: quando YA-CONTEST-VHF apre il suo panadapter, qui l'SDR si chiude e passa a lui.</summary>
    public bool PanLendToVhf { get; set; } = true;
    /// <summary>IC-7610: libreria D3XX di FTDI (file o cartella); vuoto = percorsi standard. Non è inclusa in YA-CONTEST.</summary>
    public string Ic7610D3xxPath { get; set; } = "";
    /// <summary>FTDX10 e FTDX101: porta seriale dell'adattatore sulla presa ACC, da cui esce lo scopio (vuoto = nessuno).</summary>
    public string YaesuScopePort { get; set; } = "";
    /// <summary>FT-710: cartella delle librerie FTDI D2XX e LibFT4222; vuoto = percorsi standard. Non sono incluse in YA-CONTEST.</summary>
    public string Ft4222Path { get; set; } = "";
    /// <summary>IC-7610: centro dell'I/Q rispetto alla frequenza della radio (Hz), da verificare alla prima prova.</summary>
    public double Ic7610CenterOffsetHz { get; set; }
    /// <summary>IC-7610: spettro invertito (segno di Q), da verificare alla prima prova; di serie spento.</summary>
    public bool Ic7610InvertIq { get; set; }
    public int PanWfRowsPerSec { get; set; } = 12;      // righe della cascata al secondo (2–40)
    public int PanAvg { get; set; } = 3;                // media dello spettro: 1 = nessuna, N = esponenziale su circa N righe
    public string PanPalette { get; set; } = "blu notte"; // tavolozza della cascata (WaterfallPalette.Names)
    public bool PanSpots { get; set; } = true;           // etichette degli spot (cluster e ON4KST) sopra lo spettro
    /// <summary>Panadapter sempre visibile: si riapre con il programma e resta sopra la finestra principale.</summary>
    public bool PanKeepOpen { get; set; }
    public int PanX { get; set; }
    public int PanY { get; set; }
    public double PanW { get; set; }
    public double PanH { get; set; }
    /// <summary>Accende lo skimmer CW quando sullo spettro si vedono segnali CW.</summary>
    public bool SkimmerAuto { get; set; } = true;
    public bool PanSideList { get; set; } = true;        // nei contest VHF: colonna con chat ON4KST e spot della banda
    public double PanFloorDb { get; set; } = -100;       // scala fissa: livello di base (dB) = colore più scuro della cascata
    public double PanRangeDb { get; set; } = 50;         // scala fissa: dinamica (dB) dal livello di base al colore più chiaro
    public bool PanAutoFloor { get; set; }               // livello di base che segue il rumore (di serie spento)
    public double PanSpanHz { get; set; }                // larghezza mostrata intorno alla radio (Hz); 0 = tutta la banda
    // skimmer CW e RTTY sull'IQ dell'SDR: nominativi decodificati come spot nella band map; un interruttore per ciascuno
    public bool SkimmerOn { get; set; } = true;
    public bool RttySkimmerOn { get; set; } = true;
    [System.Text.Json.Serialization.JsonPropertyName("ScopeSkimmerAuto")]   // nome nuovo: nella 0.8 era spento di serie
    public bool ScopeSkimmerOn { get; set; } = true;     // CW dalle righe dello scopio della radio, quando lo spettro è più largo di 3 kHz
    public int SkimmerMaxChannels { get; set; } = 24;    // portanti decodificate insieme (4–64), le più forti
    public double SkimmerMinSnrDb { get; set; } = 10;    // rapporto segnale/rumore minimo (dB nel canale) per aprire un canale
    // ---- fine panadapter ----
    public int CwFilterHz { get; set; } = 500;       // larghezza del filtro CW della radio: il decodificatore cerca il segnale in questa banda
    // filtro di ricezione dedicato per ogni modo, mandato alla radio al cambio di modo; «largo» si sceglie con Ctrl+Maiusc+F
    public bool RigFilterOn { get; set; } = true;
    public int RigFilterCw { get; set; } = 600;
    public double QtcWidth { get; set; } = 385;          // larghezza del riquadro QTC accanto al testo ricevuto (divisione da trascinare)
    public int RigFilterCwWide { get; set; } = 1200;
    public int RigFilterRtty { get; set; } = 250;        // attorno ai toni RTTY (mark + metà shift)
    public int RigFilterRttyWide { get; set; } = 500;
    public int RigFilterSsb { get; set; } = 2400;
    public int RigFilterSsbWide { get; set; } = 3000;
    public int RigFilterData { get; set; } = 3000;       // FT8, FT4, PSK…: tutta la banda, senza stretto e largo
    public int CwWaterfallSeconds { get; set; } = 10;
    /// <summary>Durante la gara il PC non va in sospensione e lo schermo resta acceso.</summary>
    public bool KeepAwake { get; set; } = true;
    /// <summary>All'avvio e ogni ora si confronta l'orologio del PC con un server NTP (avviso se lo scarto supera 2 secondi).</summary>
    public bool ClockCheckNtp { get; set; } = true;
    /// <summary>Avvisi quando restano 30 e 10 minuti di attività (contest con limite di ore).</summary>
    public bool OperatingTimeToasts { get; set; } = true;  // una volta al mese si ricontrollano i regolamenti ufficiali
    /// <summary>Superate le ore ammesse in HF, accanto al totale il punteggio delle sole ore ammesse, da scegliere anche nel Cabrillo.</summary>
    public bool AllowedHoursScore { get; set; } = true;
    /// <summary>Pausa in corso accanto all'orologio, e avviso a chi riprende poco prima che valga.</summary>
    public bool PauseNotes { get; set; } = true;
    /// <summary>Tempi sulla banda (10 minuti, cambi all'ora) accanto all'orologio, e avviso a chi cambia troppo presto.</summary>
    public bool BandTimeNotes { get; set; } = true;
    public int LogVisibleRows { get; set; }             // righe del log a vista (0 = tutte, 5, 10, 15, 20): il resto a testo e cascata // secondi visibili nella cascata orizzontale
    public int CwWeight { get; set; } = 50;          // peso del CW trasmesso (50 = 1:3, più alto = linee e punti più lunghi)        // pitch del CW in ricezione (Hz audio)
    /// <summary>In CW il progressivo si manda con gli zeri iniziali (001); spento = 1 (comandi LZ / NOLZ come QARTest).</summary>
    public bool CwSerialLeadingZeros { get; set; } = true;
    /// <summary>Pausa (s) fra la fine di un CQ (F1) e il CQ successivo con la ripetizione automatica (comandi RPT / NORPT).</summary>
    public double CqRepeatSeconds { get; set; } = 3;
    /// <summary>Operatore attuale (comando OPON): va nel campo Operatore dei QSO; vuoto = il nominativo della stazione.</summary>
    public string CurrentOperator { get; set; } = "";
    /// <summary>Nel log aperto ognuno usa il suo nominativo (IAC): chi opera è <see cref="Station"/>, non <see cref="CurrentOperator"/>.</summary>
    [System.Text.Json.Serialization.JsonIgnore] public bool OwnCalls { get; set; }
    /// <summary>Chi opera adesso.</summary>
    [System.Text.Json.Serialization.JsonIgnore] public string OperatorNow => !OwnCalls && CurrentOperator.Length > 0 ? CurrentOperator : Station.Call;
    /// <summary>Riga «Operatore» sotto i campi, nei contest dove ognuno usa il suo nominativo.</summary>
    public bool OperatorBar { get; set; } = true;
    public bool CutNumbers { get; set; } = true;     // progressivi con le abbreviazioni del CW: N=9, T=0, A=1
    public bool CwDeep { get; set; } = true;         // DeepCW (rete neurale di e04) per il testo CW, dove c'è (.NET 8)
    public int AudioInDevice { get; set; } = -1;
    public int AudioOutDevice { get; set; } = -1;
    /// <summary>Riduzione del rumore in SSB (RNNoise): audio RX della radio ripulito sull'uscita del PC (cuffie). Spenta di serie.</summary>
    public bool DenoiseOn { get; set; }
    /// <summary>Uscita del PC per ascoltare l'audio ripulito ("" = predefinita).</summary>
    public string DenoiseOutDevice { get; set; } = "";
    /// <summary>Quantità di audio ripulito, 0..100 % (il resto è l'audio originale).</summary>
    public int DenoiseMix { get; set; } = 70;
    /// <summary>Riserva tra ingresso e uscita (ms): più alta = meno buchi, più ritardo.</summary>
    public int DenoiseBufferMs { get; set; } = 30;
    /// <summary>Registratore: un file audio per ogni QSO, nella cartella del log. Spento di serie (occupa spazio).</summary>
    public bool RecOn { get; set; }
    /// <summary>Ultimi 30 secondi ricevuti, tenuti solo in memoria: Alt+Y li riascolta, Alt+Maiusc+Y li salva. Spenti di serie.</summary>
    public bool HeardOn { get; set; }
    public int RecBeforeS { get; set; } = 10;
    public int RecAfterS { get; set; } = 15;
    /// <summary>Spazio massimo per ogni log: oltre, si tolgono le registrazioni più vecchie.</summary>
    public double RecMaxGB { get; set; } = 2;
    /// <summary>L'avviso «ascolta dalle cuffie del PC» è già stato mostrato una volta.</summary>
    public bool DenoiseNoticeShown { get; set; }
    public string HamlibPath { get; set; } = "";
    /// <summary>Disegno dell'interfaccia: "auto" | "software" (PC e schede video vecchie) | "wgl" (OpenGL). Vale dal prossimo avvio;
    /// --render=… sulla riga di comando o YA_RENDER hanno la precedenza.</summary>
    public string RenderMode { get; set; } = "auto";

    // Rotori
    public string RotorType { get; set; } = "none"; // none | hamlib | gs232 | spid | easycomm | prosistel | pstrotator
    public int RotorHamlibModel { get; set; } = 1;
    public string RotorPort { get; set; } = "";
    public string RotorHost { get; set; } = "127.0.0.1:12000";
    /// <summary>Gira il rotore da solo verso la stazione appena il suo locatore è noto (campo, call history, chat KST).</summary>
    public bool RotorAuto { get; set; }   // fino alla 0.9.4, per tutte le bande; ora una scelta per gruppo di bande (qui sotto)
    /// <summary>In HF di serie mai: il rotore non gira a ogni nominativo.</summary>
    public YaContest.Radio.Rotators.RotorAutoMode RotorAutoHf { get; set; }
    public YaContest.Radio.Rotators.RotorAutoMode? RotorAuto50 { get; set; }
    public YaContest.Radio.Rotators.RotorAutoMode? RotorAuto144 { get; set; }
    /// <summary>Da 50 MHz in su: avviso nel pannello quando la stazione scritta è fuori dal fascio.</summary>
    public bool RotorBeamWarn { get; set; } = true;
    /// <summary>Corsa massima del rotore (360–450°): oltre 360 il programma prende la strada più breve nell'overlap
    /// (GS-232, SPID, EasyComm, Hamlib). 360 = rotore senza overlap.</summary>
    public int RotorMaxAzimuth { get; set; } = 360;
    /// <summary>Rotori configurati (fino a 4); null = da creare dal rotore unico delle versioni fino alla 0.9.1 (campi qui sopra).</summary>
    public List<YaContest.Radio.Rotators.RotorConfig>? Rotors { get; set; }
    /// <summary>Riga dei rotori nella finestra principale (solo se ce n'è almeno uno).</summary>
    public bool RotorPanelOn { get; set; } = true;
    /// <summary>Settori vietati in rosso sulle rose e sulla mappa.</summary>
    public bool RotorShowSectors { get; set; } = true;
    /// <summary>STOP se il rotore è comandato e la posizione non cambia per questi secondi (0 = mai).</summary>
    public int RotorStallSec { get; set; } = 10;
    /// <summary>STOP dopo questi secondi di giro (0 = mai).</summary>
    public int RotorMaxSec { get; set; } = 120;
    /// <summary>Inseguimento della Luna: elevazione minima e di quanti gradi si sposta prima di muovere l'antenna.</summary>
    public double MoonMinEl { get; set; }
    public double MoonStep { get; set; } = 2;
    /// <summary>Avviso di vento forte (Open-Meteo), spento di serie.</summary>
    public bool WindWarn { get; set; }
    public int WindKmh { get; set; } = 60;

    // Rete
    public string ClusterHost { get; set; } = "dxc.ve7cc.net:23";
    public string ClusterCustom1 { get; set; } = "";   // indirizzi scritti dall'utente (host:porta)
    public string ClusterCustom2 { get; set; } = "";
    public bool ClusterAutoConnect { get; set; }
    /// <summary>All'avvio scarica cty.dat e MASTER.SCP aggiornati se l'ultimo controllo ha più di 7 giorni.</summary>
    public bool AutoUpdateDatabases { get; set; } = true;
    public DateTime? LastDbUpdate { get; set; }
    /// <summary>«Aggiornamento automatico»: all'avvio e ogni 6 ore cerca una versione nuova del programma su GitHub. Spento: nessun controllo, nessuno scaricamento.</summary>
    public bool AutoCheckAppUpdates { get; set; } = true;
    /// <summary>Scarica da solo la versione nuova e la installa quando chiudi il programma; spento, avvisa e chiede. Vale con AutoCheckAppUpdates acceso.</summary>
    public bool AppUpdateAuto { get; set; } = true;
    /// <summary>Anche le versioni di prova (prerelease), oltre a quelle stabili.</summary>
    public bool AppUpdatePrereleases { get; set; }
    /// <summary>Obiettivo della finestra «Andamento del rate» (0 = nessuno), in QSO o in punti.</summary>
    public long RateTarget { get; set; }
    public bool RateTargetIsScore { get; set; }
    /// <summary>Tabella per operatore nella finestra del rate e nel riepilogo del punteggio, quando nel log ce n'è più d'uno.</summary>
    public bool OperatorTable { get; set; } = true;
    public DateTime? LastAppUpdateCheck { get; set; }
    public string SkipAppVersion { get; set; } = "";
    /// <summary>Su Windows 7, 8 e 8.1 dice fino a quando arrivano le novità (OldWindows).</summary>
    public bool OldWindowsNotice { get; set; } = true;
    public DateTime? OldWindowsTold { get; set; }
    /// <summary>Scarica da solo i pacchetti di regole dei contest firmati dall'autore (AppServices.Rules).</summary>
    public bool RulesAutoUpdate { get; set; } = true;
    /// <summary>Pacchetto lasciato da parte con «Torna alle regole del programma»: si usa solo uno con un numero più alto.</summary>
    public int SkipRules { get; set; }
    public DateTime? LastRulesCheck { get; set; }
    /// <summary>Contest cambiati nell'ultimo aggiornamento, da rileggere in Aiuto › Regole dei contest.</summary>
    public string RulesNews { get; set; } = "";
    /// <summary>Versione avviata l'ultima volta e quella che c'era prima: per «Torna alla versione precedente».</summary>
    public string LastAppVersion { get; set; } = "";
    public string PreviousAppVersion { get; set; } = "";
    /// <summary>Elenco dei contest: colonna dell'ordinamento (0 = data) e verso.</summary>
    public int ContestSortColumn { get; set; }
    public bool ContestSortDown { get; set; }
    /// <summary>Mappa dei locatori: nomi dei quadrati (JN70…) e coste/confini.</summary>
    public bool MapLocatorLabels { get; set; } = true;
    public bool MapBorders { get; set; } = true;
    /// <summary>Planisferi: giorno, crepuscolo e notte.</summary>
    public bool MapGrayLine { get; set; } = true;
    /// <summary>Mappa dei locatori: stazioni degli spot dai 50 MHz in su.</summary>
    public bool MapSpots { get; set; } = true;
    /// <summary>Pulsante «Apri il tabellone» nel riquadro del punteggio.</summary>
    public bool ScoreboardButton { get; set; } = true;
    /// <summary>Larghezze delle colonne scelte trascinando le divisioni, per disposizione automatica.</summary>
    public Dictionary<string, string> AutoLayoutWidths { get; set; } = new();
    // band map (stile QARTest): ordine, righello cliccabile, spazi liberi per chiamare
    /// <summary>Nei contest VHF la mappa è un riquadro facoltativo (scheda «Mappa»); la band map resta sempre a sinistra.</summary>
    public bool ShowVhfMap { get; set; } = true;
    public bool BandmapDescending { get; set; }               // true = frequenze che scendono dall'alto in basso
    public bool BandmapShowGaps { get; set; }                 // evidenzia gli spazi senza spot
    public string BandmapGapColor { get; set; } = "#3338B000"; // colore degli spazi liberi (#AARRGGBB)
    public int BandmapGapNarrowHz { get; set; } = 500;         // CW, RTTY e digitali
    public int BandmapGapWideHz { get; set; } = 3500;          // SSB, AM, FM
    public double BandmapKHzPerPixel { get; set; } = 0.04;     // zoom (pulsanti + e −)
    /// <summary>Le stazioni collegate in S&amp;P restano sulla band map alla frequenza del QSO (o a quella di uno spot successivo).</summary>
    public bool BandmapShowWorked { get; set; } = true;
    public int BandmapWorkedMinutes { get; set; } = 60;        // per quanto restano dall'ultima volta viste (0 = tutto il contest)
    /// <summary>Gli spot FT8/FT4 degli skimmer dei cluster non entrano (salvo che si lavori in FT8/FT4).</summary>
    public bool BandmapHideFt8 { get; set; } = true;
    /// <summary>«SSB?» sulla band map dove il panadapter vede una voce, senza ascoltarla.</summary>
    public bool SsbPresenceOn { get; set; } = true;
    /// <summary>Voce entro 500 Hz da una stazione già collegata: in grigio, «forse IK2ABC», e Ctrl+Su/Giù la salta.</summary>
    public bool SsbWorkedGrey { get; set; } = true;
    /// <summary>Spazi per il CQ in fonia da 50 MHz in su: distanza dalle voci deboli e da quelle fortissime.</summary>
    public int CqGapVhfMinHz { get; set; } = 3000;
    public int CqGapVhfMaxHz { get; set; } = 10000;
    /// <summary>Avviso se il CQ automatico parte vicino alla frequenza di chiamata (144,300…).</summary>
    public bool CqCallingWarn { get; set; } = true;
    /// <summary>«Nascondi oltre N km», da 50 MHz in su.</summary>
    public bool BandmapHideFar { get; set; }
    public int BandmapFarKm { get; set; } = 800;
    public bool SelfSpotAlert { get; set; } = true;             // avviso quando spottano questa stazione
    public int SsbPresenceSeconds { get; set; } = 20;          // quanto resta il segno dopo l'ultima voce
    // filtri della band map e delle etichette del panadapter (gli spazi liberi per il CQ contano sempre tutti gli spot)
    public bool BandmapHideDupes { get; set; }
    public bool BandmapHideWorked { get; set; }                // già nel log su questa banda e in questo modo
    public bool BandmapOnlyMults { get; set; }
    public int BandmapMinPoints { get; set; }                  // 0 = nessun limite
    public int SpotMinutesPeople { get; set; } = 30;          // gli spot spariscono solo per età: scritti da persone…
    public int SpotMinutesAuto { get; set; } = 30;            // …e automatici (RBN, skimmer); da 5 a 240
    public bool BandmapOneSpot { get; set; } = true;           // un posto solo per stazione, banda e modo; spot «forse…» spenti e saltati
    public bool SplitResetOnQsy { get; set; } = true;          // cambiando stazione split e RIT si spengono; «UP 2» sugli spot
    public bool SpotSetsMode { get; set; } = true;             // andando su uno spot la radio prende il suo modo, se è chiaro
    public string BandmapHiddenSources { get; set; } = "";     // es. "rbn,kst" (cluster, rbn, skimmer, kst)
    /// <summary>Skimmer: nella band map anche chi è dentro un collegamento e non chiama CQ (in VHF si può lavorare girando l'antenna).</summary>
    public bool SkimmerInQsoHf { get; set; }
    public bool SkimmerInQsoVhf { get; set; } = true;
    public bool N1mmUdp { get; set; } = true;
    /// <summary>Collegamento locale (127.0.0.1:12071) con il modulo VHF YA-CONTEST-VHF.</summary>
    public bool VhfLink { get; set; } = true;
    public string N1mmUdpTarget { get; set; } = "127.0.0.1:12060";
    /// <summary>RadioInfo UDP: spostamento di frequenza (Hz) che fa partire subito un pacchetto (band decoder di rete).</summary>
    public int N1mmRadioInfoThresholdHz { get; set; } = 1000;
    public bool WsjtxUdp { get; set; }                // ricezione da WSJT-X/JTDX (porta UDP): facoltativa, spenta di default
    public bool WsjtxOtherPcs { get; set; }           // anche da un WSJT-X che gira su un altro PC
    public int WsjtxPort { get; set; } = 2237;
    public string WsjtxMulticast { get; set; } = "";   // es. 224.0.0.1 (lo stesso impostato in WSJT-X): più programmi ricevono insieme
    /// <summary>Punteggio online (Impostazioni › Rete): spento di serie, si accende per contest o per tutti.</summary>
    public YaContest.Core.Net.OnlineScoreSettings? OnlineScore { get; set; }
    /// <summary>Vecchie impostazioni (fino alla 0.x): lette una volta e convertite in <see cref="OnlineScore"/>.</summary>
    public bool ScoreUpload { get; set; }
    public int ScoreUploadMinutes { get; set; } = 5;
    public List<string> ScoreServers { get; set; } = new();
    /// <summary>Avviso da mostrare una volta all'avvio dopo una conversione delle impostazioni (non salvato).</summary>
    [System.Text.Json.Serialization.JsonIgnore] public string? StartupNotice { get; set; }
    public string BackupFolder { get; set; } = "";
    /// <summary>Aprendo un contest senza cartella di copia la si propone, una volta per log (BackupAsked: nomi dei log a cui è già stato chiesto).</summary>
    public bool BackupAsk { get; set; } = true;
    public List<string> BackupAsked { get; set; } = new();
    /// <summary>Avviso aprendo un log scritto da un YA-CONTEST più nuovo; la copia accanto al log si fa comunque.</summary>
    public bool NewerLogWarn { get; set; } = true;
    /// <summary>All'avvio ricorda i log di gara finiti e non ancora mandati.</summary>
    public bool LogReminder { get; set; } = true;
    /// <summary>«Mai provato dal vivo» accanto agli apparati e alle funzioni di data/mai-provati.json.</summary>
    public bool UntestedNotes { get; set; } = true;
    /// <summary>Canc sul log chiede prima di togliere il QSO o il QTC (menu Modifica).</summary>
    public bool AskBeforeDelete { get; set; } = true;
    /// <summary>Nel log si scelgono più righe insieme (Ctrl o Maiusc col clic), per correggerle tutte in una volta.</summary>
    public bool LogMultiSelect { get; set; } = true;
    /// <summary>Casella «Cerca nel log» sopra il log.</summary>
    public bool LogSearchBox { get; set; } = true;
    /// <summary>Log «Attivazione»: sotto i campi, a nominativo vuoto, quanti QSO mancano per l'attivazione valida.</summary>
    public bool ActivationProgress { get; set; } = true;
    /// <summary>Voci «Aggiungi un QSO…» e «Modo carta» nel menu Modifica. Il modo carta acceso non si salva: riaprendo il programma è spento.</summary>
    public bool ManualQsoMenu { get; set; } = true;
    /// <summary>«Quale categoria?»: prima dell'invio si guarda quanti QSO sono fuori dalla categoria e il punteggio dichiarato è il suo.</summary>
    public bool CategoryCheck { get; set; } = true;
    // Club Log: invio dei QSO in tempo reale (modalità DXpedition; a scelta in tutti i contest)
    public bool ClubLogEnabled { get; set; }
    public bool ClubLogAllContests { get; set; }
    public string ClubLogEmail { get; set; } = "";
    public string ClubLogPassword { get; set; } = "";
    public string ClubLogCallsign { get; set; } = "";   // vuoto = nominativo della stazione
    public string ClubLogApiKey { get; set; } = "";
    // QRZ.com: ricerca nominativi (abbonamento XML) e logbook QRZ
    public bool QrzLookup { get; set; }
    public string QrzUser { get; set; } = "";
    public string QrzPassword { get; set; } = "";
    public bool QrzLogbookUpload { get; set; }
    public bool QrzAllContests { get; set; }
    public string QrzLogbookKey { get; set; } = "";
    /// <summary>In un gruppo (IAC) ogni operatore ha il suo logbook QRZ: le chiavi degli altri; quella sopra è del titolare. Mai nel log.</summary>
    public List<OperatorQrz> QrzOperators { get; set; } = new();
    /// <summary>Con più stazioni: di quale è la chiave qui sopra (vuoto = la prima); le chiavi delle altre stanno in <see cref="QrzOperators"/>.</summary>
    public string QrzLogbookCall { get; set; } = "";
    /// <summary>LoTW: Station Location di TQSL usata per l'invio e percorso di tqsl (vuoto = quello di serie).</summary>
    public string LotwStation { get; set; } = "";
    public string LotwTqslPath { get; set; } = "";
    // Multi-operatore: più copie di YA-CONTEST in rete, log condiviso e interlock
    public bool MultiOpEnabled { get; set; }
    public bool MultiOpMaster { get; set; } = true;
    public string MultiOpStation { get; set; } = "";       // nome di questa postazione (es. RUN1); vuoto = nome del PC
    public string MultiOpHost { get; set; } = "";          // indirizzo del PC principale (per le altre postazioni)
    public int MultiOpPort { get; set; } = 12070;
    public string MultiOpSecret { get; set; } = "";        // parola segreta comune: la crea la principale, le altre la ricevono entrando
    public string MultiOpKey { get; set; } = "";           // chiave privata di questo PC in rete (il nome in «Key» la tiene fuori dal registro)
    public List<YaContest.Core.MultiOp.TrustedPeer> MultiOpTrusted { get; set; } = new();   // PC di fiducia
    public bool MultiOpCipherOnly { get; set; }            // niente collegamenti in chiaro, nemmeno in rete locale
    public bool MultiOpInternet { get; set; }              // principale: ascolta anche da internet, su una porta sua
    public int MultiOpInternetPort { get; set; } = 12073;
    public bool MultiOpFarAlone { get; set; }              // principale in un'altra casa e linea caduta: si trasmette lo stesso
    public bool NetLineShow { get; set; } = true;          // «Rete cifrata, 45 ms» in alto, e la colonna Linea
    public bool NetSpots { get; set; } = true;             // stazioni segnate e sentite: si scambiano con le altre postazioni
    public bool NetCountryNotice { get; set; } = true;     // avviso quando un'altra postazione corregge un paese
    public string MultiOpRules { get; set; } = AppServices.AutoRules;   // automatica = dal regolamento del contest e dalla categoria
    public int MultiOpTx { get; set; } = 1;                // 1 = run (TX1), 2 = mult (TX2)
    public bool NetPopup { get; set; } = true;             // «Postazioni in rete» compare da sola quando arriva un messaggio
    public int NetWinX { get; set; } = int.MinValue;       // posto e dimensioni di quella finestra (MinValue = mai aperta)
    public int NetWinY { get; set; }
    public double NetWinW { get; set; } = 680;
    public double NetWinH { get; set; } = 320;
    public bool NetDownBar { get; set; } = true;           // striscia «Rete caduta dalle…» col pulsante «Diventa principale»
    public bool CqYields { get; set; } = true;             // il CQ automatico aspetta il QSO di un'altra postazione sulla stessa banda e poi riprende
    public bool QtcOneStation { get; set; } = true;        // WAE: i QTC li manda una postazione sola, scelta sulla principale
    public bool TxBanBanner { get; set; } = true;          // riquadro «TX VIETATO» sopra il log (il blocco di CW e digitali resta)

    // Macro: chiave "CW.F1" → testo
    public Dictionary<string, string> Macros { get; set; } = new();
    // Messaggi vocali: "F1" → percorso WAV, etichetta, testo
    public Dictionary<string, VoiceMessage> Voice { get; set; } = new();

    // quale si usa, con le serie dei contest e i profili degli operatori: Settings.Messages.cs
    // Fonia come in WavPTT: volume logaritmico 0..100 (1000^(v/100)), filtro, compressore, ritardo PTT → voce
    public int VoiceVolume { get; set; } = 1;          // ×1: il file così com'è
    public int VoiceFilter { get; set; } = 1;          // 0 nessuno, 1 = 300–2700, 2 = 500–2400, 3 = 500–2100 Hz
    public int VoiceCompDb { get; set; } = 3;          // 0 = spento, 3..13 dB
    public int VoiceLeadMs { get; set; } = 100;        // attesa tra PTT e voce (0–300 ms)
    /// <summary>Con {NR} nel testo di un messaggio vocale il programma dice il progressivo; spento = {NR} non fa niente, come prima.</summary>
    public bool VoiceNumber { get; set; } = true;
    public bool VoiceGuideOn { get; set; } = true;     // «Registra la voce…» nel menu e nella finestra delle macro
    public string VoiceMicIn { get; set; } = "";       // microfono per registrare la voce ("" = predefinito)
    public bool VoiceDenoise { get; set; } = true;     // registrando si toglie anche il rumore di fondo
    public string VoiceGuideAt { get; set; } = "";     // a quale voce si era arrivati
    // Audio di trasmissione e PTT tramite TCI (SunSDR / ExpertSDR) invece di scheda audio e porta
    public bool TxAudioTci { get; set; }
    public string TciAddress { get; set; } = "127.0.0.1:40001";

    /// <summary>Cartella dei messaggi WAV (come la cartella WAV di WavPTT).</summary>
    public static string WavDir => Path.Combine(ConfigDir, "WAV");
    /// <summary>Percorso del file di un messaggio: i nomi semplici stanno nella cartella WAV.</summary>
    public static string WavFile(string p) => string.IsNullOrEmpty(p) || Path.IsPathRooted(p) ? p : Path.Combine(WavDir, p);

    /// <summary>Il file su disco, letto una volta sola: all'avvio le impostazioni servono prima al disegno, poi ai caratteri e alla finestra.</summary>
    static readonly SettingsFile Disk = new(FilePath, t => JsonSerializer.Deserialize<Settings>(t, Opts) != null);
    /// <summary>Password e chiavi: in chiaro qui, cifrate nel file.</summary>
    static readonly SettingsSecrets Secrets = SettingsSecrets.For(ConfigDir);
    static readonly Lazy<string?> Read = new(() => Disk.Load(TimeSpan.FromSeconds(3), DateTime.UtcNow));

    static string Quiet(string json) => TrialProfile.On ? TrialProfile.QuietOnce(json) : json;   // la prova parte con gli invii spenti

    public static Settings Load()
    {
        try
        {
            if (Read.Value is { } text)
            {
                var s = JsonSerializer.Deserialize<Settings>(Quiet(Secrets.Open(text)), Opts)!;
                if (!s.VerboseSpotsAdded && s.VerboseTopics == 31) s.VerboseTopics = (int)LogTopic.All;
                s.VerboseSpotsAdded = true;
                s.FillDefaults(); return s;
            }
        }
        catch (Exception ex) { Diagnostics.Write("Lettura impostazioni", ex); }
        var d = TrialProfile.On ? JsonSerializer.Deserialize<Settings>(Quiet("{}"), Opts)! : new Settings(); d.FillDefaults(); d.Guide = SetupGuide.OnLoad(d.Guide, Disk.State != SettingsRead.Missing); return d;
    }

    /// <summary>Il file delle impostazioni era rotto o occupato: che cosa è successo, da dire all'avvio. Null se si è letto bene.</summary>
    public static string? LoadProblem()
    {
        var aside = Disk.BrokenCopy.Length > 0 ? "\n\nIl file rovinato è stato messo da parte: " + Disk.BrokenCopy : "";
        return (Disk.State, Disk.FromGoodCopy) switch
        {
            (SettingsRead.Broken, true) => "Il file delle impostazioni è rovinato e non si legge. Ho ripreso quelle dell'ultimo avvio riuscito: se dopo hai cambiato qualcosa, ricontrollalo. I log non sono stati toccati." + aside,
            (SettingsRead.Broken, false) => "Il file delle impostazioni è rovinato e non si legge: si riparte da quelle di serie. I log non sono stati toccati: li riapri da File › Apri log." + aside,
            (SettingsRead.Busy, true) => "Un altro programma (antivirus, copia nel cloud) tiene occupato il file delle impostazioni: non l'ho letto e non l'ho toccato. Per ora si usano quelle dell'ultimo avvio riuscito, e ciò che cambi non si salva. Chiudi YA-CONTEST e riaprilo fra poco.",
            (SettingsRead.Busy, false) => "Un altro programma (antivirus, copia nel cloud) tiene occupato il file delle impostazioni: non l'ho letto e non l'ho toccato. Per ora si usano quelle di serie, e ciò che cambi non si salva. Chiudi YA-CONTEST e riaprilo fra poco.",
            _ => null,
        };
    }

    /// <summary>Dove sono le password su questo PC (finestre delle impostazioni).</summary>
    public static string SecretsNote => Secrets.Describe();
    /// <summary>La voce era cifrata per un altro PC e all'avvio è rimasta vuota.</summary>
    public static bool SecretLost(string name) => Secrets.IsLost(name);
    /// <summary>Password da riscrivere, da dire all'avvio una volta sola per PC; null se non ce ne sono.</summary>
    public string? SecretsProblem() => Secrets.LostNotice(LostTold, Environment.MachineName);
    /// <summary>Avvisi già dati sulle password da riscrivere (impronte).</summary>
    public List<string> LostTold { get; set; } = new();

    /// <summary>Il salvataggio non riesce; arriva da un altro thread, una volta sola finché non riprende.</summary>
    public static event Action<Exception>? SaveFailed { add { Disk.Failed += value; MsgDisk.Failed += value; StDisk.Failed += value; } remove { Disk.Failed -= value; MsgDisk.Failed -= value; StDisk.Failed -= value; } }

    /// <summary>Intestazione del log e categoria di ogni contest (chiave = id del contest): cambiano da un contest all'altro.</summary>
    public Dictionary<string, ContestHeader> ContestHeaders { get; set; } = new();

    /// <summary>Potenza, antenna, altezza e radio di ogni banda per i file EDI (banda → dati); vuoto = quelli unici della stazione.</summary>
    public Dictionary<string, YaContest.Core.Model.BandStation> BandStations { get; set; } = new();

    /// <summary>Nominativo e locatore generali (Impostazioni › Stazione): valgono in ogni contest che non ne ha di suoi.</summary>
    public string GeneralCall { get; set; } = "";
    public string GeneralLocator { get; set; } = "";

    /// <summary>
    /// Carica nei dati della stazione e nella categoria quelli del contest <paramref name="id"/>; la prima volta il
    /// contest parte dai valori in uso.
    /// </summary>
    /// <summary>Sezione EDI scelta per il contest (vuota se non scelta).</summary>
    public string EdiSectionFor(string id) => ContestHeaders.TryGetValue(id, out var h) ? h.EdiSection : "";

    /// <summary>I dati del titolare, mentre in <see cref="Station"/> ci sono quelli di un altro operatore del gruppo.</summary>
    StationInfo? _owner;

    public ContestHeader UseContest(string id)
    {
        var h = HeaderFor(id);
        h.ApplyTo(Station, GeneralStation()); Category = h.Category;
        _owner = h.Operator(h.OnAir) == null ? null : Station.Copy();
        h.ApplyOperator(Station, h.OnAir);
        return h;
    }

    /// <summary>Dati del contest senza metterli in uso; la prima volta partono dai valori in uso.</summary>
    public ContestHeader HeaderFor(string id)
    {
        if (!ContestHeaders.TryGetValue(id, out var h))
        {
            var st = ManyStations ? GeneralStation() : _owner ?? Station;   // il log aperto può essere di un'altra stazione
            ContestHeaders[id] = h = new ContestHeader { Name = st.Name, Email = st.Email, Club = st.Club, Operators = st.Operators, Category = Category };
        }
        return h;
    }

    /// <summary>Dati generali della stazione (Impostazioni › Stazione): <see cref="Station"/> invece è quella del log aperto.</summary>
    public StationInfo? General { get; set; }
    public StationInfo GeneralStation()
    {
        General ??= Station.Copy();
        General.Call = GeneralCall; General.Locator = GeneralLocator;
        return General;
    }

    /// <summary>Dati del contest scritti per esteso, da tenere nel log.</summary>
    public ContestHeader HeaderForLog(string id) => HeaderFor(id).Resolved(GeneralStation());

    /// <summary>Il log aperto qui è in sola lettura (lo usa un'altra copia del programma): le impostazioni sono di quella, da qui non si salvano.</summary>
    [System.Text.Json.Serialization.JsonIgnore] public bool ReadOnly { get; set; }

    /// <summary>Salva in sottofondo. Se un'altra copia del programma ha scritto nel frattempo, entrano solo le modifiche fatte in questa.</summary>
    public void Save() => Save(false);
    /// <summary>Alla chiusura: torna quando è tutto sul disco.</summary>
    public void SaveNow() => Save(true);

    void Save(bool wait)
    {
        try
        {
            if (ReadOnly) return;
            SaveMessages(wait); SaveStations(wait);
            var text = Secrets.Seal(JsonSerializer.Serialize(this, Opts));
            if (!wait) Disk.Save(text);
            else if (Disk.SaveNow(text) is { } ex) Diagnostics.Write("Salvataggio impostazioni", ex);
        }
        catch (Exception ex) { Diagnostics.Write("Salvataggio impostazioni", ex); }
    }

    static readonly JsonSerializerOptions Opts = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    /// <summary>Versione delle impostazioni, per le conversioni una tantum.</summary>
    public int SettingsVersion { get; set; }

    /// <summary>Vie d'invio dei QSO via UDP (HamConnect/N1MM, log di stazione in formato WSJT-X, ADIF semplice).</summary>
    public List<YaContest.Core.Net.QsoRoute>? QsoRoutes { get; set; }

    /// <summary>Invio dei QSO a QLog (scrittura diretta in qlog.db o UDP WSJT-X).</summary>
    public YaContest.Core.Export.QLogSettings? QLog { get; set; }

    void FillDefaults()
    {
        // 0.2.2: i QSO via UDP passano dalle vie d'invio; la prima eredita il vecchio «UDP come N1MM»
        PanelFonts ??= new();
        // 0.9.2: da un rotore solo a una lista
        // dal transverter unico alla tabella per banda: diventa la riga della sua banda
        if (BandRows == null && (!RigXvtrOn || BandSetup.Convert(RigXvtrLoMHz, RigXvtrInverted) != null))
        {
            BandRows = new();
            if (RigXvtrOn && BandSetup.Convert(RigXvtrLoMHz, RigXvtrInverted) is { } row) { BandRows.Add(row); BandNow = row.Band; }
        }
        Rotors ??= YaContest.Radio.Rotators.RotorConfig.FromSingle(RotorType, RotorHamlibModel, RotorPort, RotorHost, RotorMaxAzimuth);
        // 0.9.5: rotazione automatica per gruppo di bande; chi l'aveva accesa la ritrova da 50 MHz in su, non in HF
        var was = RotorAuto ? YaContest.Radio.Rotators.RotorAutoMode.Always : YaContest.Radio.Rotators.RotorAutoMode.Never;
        RotorAuto50 ??= was; RotorAuto144 ??= was;
        // 0.3.1: nominativo e locatore generali separati da quelli di ogni contest
        if (GeneralCall.Length == 0) GeneralCall = Station.Call;
        if (GeneralLocator.Length == 0) GeneralLocator = Station.Locator;
        GeneralStation();
        QsoRoutes ??= YaContest.Core.Net.QsoRoute.Defaults(N1mmUdp, N1mmUdpTarget);
        if (SettingsVersion < 2)
        {
            // 0.1.2: la ricezione da WSJT-X era accesa per default e occupava la porta 2237 anche a chi non la usa
            WsjtxUdp = false;
            SettingsVersion = 2;
        }
        if (OnlineScore == null)
        {
            // punteggio online: dalle vecchie impostazioni (ScoreUpload era spento di serie: se è acceso è una scelta dell'utente e resta)
            var (os, notice) = YaContest.Core.Net.OnlineScoreSettings.FromLegacy(ScoreUpload, ScoreUploadMinutes, ScoreServers);
            OnlineScore = os; StartupNotice = notice;
            ScoreUpload = false; ScoreServers = new();
        }
        if (SettingsVersion < 3)
        {
            // F6 «?» e F7 «QSO B4» (prima al contrario): solo dove i due tasti sono ancora quelli di serie
            static bool Old(VoiceMessage v, string label) => v.Label == label && v.Text.Length == 0 && v.WavPath.Length == 0 && !v.Composed;
            MacroActions.SwapIfDefault(Macros, "CW.F6", "CW.F7", t => t == "QSO B4", t => t == "?");
            if (MacroActions.SwapIfDefault(Macros, "RTTY.F6", "RTTY.F7", t => t == "QSO B4 TU", t => t == "AGN?")) Macros["RTTY.F6"] = "?";
            MacroActions.SwapIfDefault(Voice, "F6", "F7", v => Old(v, "QSO B4"), v => Old(v, "?"));
            SettingsVersion = 3;
        }
        void D(string k, string v) { if (!Macros.ContainsKey(k)) Macros[k] = v; }
        // Run (CW / RTTY) — variabili come N1MM: * mio call, ! suo call, # progressivo, {EXCH} scambio
        D("CW.F1", "CQ TEST * * TEST"); D("CW.F2", "{EXCH}"); D("CW.F3", "TU *"); D("CW.F4", "*"); D("CW.F5", "!");
        D("CW.F6", "?"); D("CW.F7", "QSO B4"); D("CW.F8", "AGN"); D("CW.F9", "NR?"); D("CW.F10", "{SPOT}"); D("CW.F11", "{WIPE}"); D("CW.F12", "QRZ? *"); D("CW.F13", "R");
        D("CW.F14", "AGN {N}"); D("CW.F15", "QTC NR AGN"); D("CW.F16", "ALL AGN"); D("CW.F17", "QRV"); D("CW.F18", "QRV QTC?");
        D("RTTY.F14", "AGN {N} AGN {N}"); D("RTTY.F15", "HEADER AGN HEADER AGN"); D("RTTY.F16", "ALL AGN ALL AGN"); D("RTTY.F17", "QRV QRV"); D("RTTY.F18", "R U QRV BK"); D("RTTY.F19", "QSL?? BK DE * K");
        D("RTTY.F1", "CQ TEST * * TEST"); D("RTTY.F2", "! {EXCH} {EXCH} !"); D("RTTY.F3", "TU * TEST"); D("RTTY.F4", "* *"); D("RTTY.F5", "!");
        D("RTTY.F6", "?"); D("RTTY.F7", "QSO B4 TU"); D("RTTY.F8", "AGN AGN"); D("RTTY.F9", "NR? NR?"); D("RTTY.F10", "QRV QTC?"); D("RTTY.F11", "{WIPE}"); D("RTTY.F12", "QRZ? *");
        D("CW.F20", "LOC?"); D("RTTY.F20", "LOC? LOC?");   // ESM: manca solo il locatore
        if (!Voice.ContainsKey("F20")) Voice["F20"] = new VoiceMessage { Label = "LOC?" };
        string[] labels = { "CQ", "Scambio", "TU", "Mio call", "Suo call", "?", "QSO B4", "AGN", "NR?", "Spot", "Wipe", "QRZ" };
        for (int i = 1; i <= 12; i++)
            if (!Voice.ContainsKey($"F{i}")) Voice[$"F{i}"] = new VoiceMessage { Label = labels[i - 1] };
    }
}

/// <summary>La chiave del logbook QRZ di un operatore di un gruppo.</summary>
public sealed class OperatorQrz
{
    public string Call { get; set; } = "";
    public string LogbookKey { get; set; } = "";
}
