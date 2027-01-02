// YA-CONTEST — GPL-3.0-or-later
// Sked dalla chat ON4KST: riconoscimento prudente delle proposte ("sked 144.360 at 2130", "QRV 432.200 in 5 min",
// "1296.200 20:45z", "ok 144.370 cw 21.30") nei messaggi fra me e un'altra stazione, ed elenco degli sked con stato,
// avvisi (qualche minuto prima e all'ora, che restano finché non si risponde) e salvataggio. Tutto puro: niente rete né interfaccia.
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using YaContest.Core.Model;

namespace YaContest.Core.Net;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SkedStatus { Proposto, Confermato, Fatto, Scaduto }

public sealed class Sked
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..12];
    public string Call { get; set; } = "";
    public string Locator { get; set; } = "";
    public DateTime TimeUtc { get; set; }
    /// <summary>Frequenza vera (RF) in kHz.</summary>
    public double FreqKHz { get; set; }
    public string Band { get; set; } = "";
    /// <summary>"CW", "SSB", "FM", "FT8", "FT4", "MSK144", "Q65"... oppure "" se non detto.</summary>
    public string Mode { get; set; } = "";
    public SkedStatus Status { get; set; } = SkedStatus.Proposto;
    /// <summary>Messaggio della chat da cui viene (vuoto se inserito a mano).</summary>
    public string Text { get; set; } = "";
    public bool Manual { get; set; }
    public bool AlertedBefore { get; set; }
    public bool AlertedAt { get; set; }
    public DateTime UpdatedUtc { get; set; }
    /// <summary>L'ultima proposta l'ho scritta io.</summary>
    public bool FromMe { get; set; }
    /// <summary>L'avviso è a video e aspetta una risposta («Vai», «Aspetta» o chiudi): fino ad allora lo sked non scade.</summary>
    public bool Alerting { get; set; }
    /// <summary>«Aspetta»: si riavvisa a quest'ora; fino ad allora silenzio, anche all'ora dello sked.</summary>
    public DateTime? RemindUtc { get; set; }
    /// <summary>Rimandato fin qui, o qui ci si è andati: la scadenza si conta da questa, se viene dopo l'ora fissata.</summary>
    public DateTime? HeldUtc { get; set; }
    /// <summary>Chiuso perché uno dei due ha rinunciato («sorry, no sked»).</summary>
    public bool Cancelled { get; set; }
    /// <summary>Stato prima che un QSO del log lo segnasse «fatto»: se il QSO sparisce si torna a questo.</summary>
    public SkedStatus? WasStatus { get; set; }

    /// <summary>Passati 5 minuti dall'ora senza il QSO: l'avviso torna una volta, con «Riprova».</summary>
    public bool Missed { get; set; }
    /// <summary>Lo sked troppo vicino a questo di cui ho già chiuso l'avviso.</summary>
    public string ClashOk { get; set; } = "";

    /// <summary>Ora cambiata: gli avvisi ripartono da capo.</summary>
    public void ResetAlerts() { AlertedBefore = AlertedAt = Alerting = Missed = false; RemindUtc = HeldUtc = null; ClashOk = ""; }

    /// <summary>Un mio invito a cui nessuno ha risposto: resta in giallo nell'elenco, senza avviso.</summary>
    [JsonIgnore] public bool Invite => Status == SkedStatus.Proposto && FromMe && !Manual;
    [JsonIgnore] public string StateText => Status == SkedStatus.Scaduto && Cancelled ? "annullato" : StatusText(Status);
    [JsonIgnore] public bool Open => Status is SkedStatus.Proposto or SkedStatus.Confermato;

    public static string StatusText(SkedStatus s) => s switch
    {
        SkedStatus.Proposto => "proposto", SkedStatus.Confermato => "confermato", SkedStatus.Fatto => "fatto", _ => "scaduto",
    };
}

public enum SkedHintKind { Proposal, Confirm, Done, Cancel }

/// <summary>Quello che un messaggio della chat dice di uno sked con <see cref="Call"/>.</summary>
public sealed record SkedHint(SkedHintKind Kind, string Call, string Locator, DateTime? TimeUtc, double? FreqKHz, string Mode, bool Confirm, bool TimeIsNow, string Text)
{
    /// <summary>L'ho scritto io.</summary>
    public bool FromMe { get; init; }
}

public static class SkedParser
{
    // Lingue: inglese, italiano, tedesco (anche svizzero, austriaco, lussemburghese), francese (anche belga), olandese/fiammingo,
    // danese, svedese, norvegese, islandese, finlandese, estone, lettone, lituano, polacco, ceco, slovacco, sloveno, croato,
    // serbo/bosniaco/montenegrino (latino e cirillico), macedone, bulgaro, russo, ucraino, bielorusso, rumeno, ungherese,
    // albanese, greco, turco, spagnolo, catalano, galiziano, basco, portoghese, maltese, irlandese, gallese, georgiano, armeno
    // (alfabeto proprio e lettere latine, anche senza segni diacritici).
    // Parole lasciate fuori apposta perché si confondono con l'italiano o l'inglese della chat:
    //   "da" (sì russo/mk in lettere latine = it. «da»), "sad" (adesso bs/hr = ingl. «sad»), "most" (ora ungh. = ingl. «most»),
    //   "prima", "po" (sì albanese = it. «po'»; resta solo in «po 5 min» lituano), "per" (alb. «për 5 minuta» = it. «per 5 minuti»
    //   che vuol dire «per la durata di»), "ne" (alle, alb. = it. «ne»), "vo" (alle, mk = it. «vo»), "am" (alle, gallese/tedesco
    //   = ingl. «am»), "ag" (irl.), "iva" (sì maltese = IVA), "sew" (bene, mt), "mire" (bene, alb. = it. «mire»), "selva" (bene, fi
    //   = it. «selva»), "ie" (sì gallese = ingl. «i.e.»), "sea" (sì irl.), "bra" (bene, sv), "na" (adesso, no = «na» polacco/croato),
    //   "xa" (adesso, gl), "deja" (purtroppo, lt = fr. «déjà» scritto senza accenti), "grad" (adesso, svizzero = «Grad» dei gradi),
    //   "gleich" (subito, de = «uguale»), "lav" (bene, hy).
    const RegexOptions O = RegexOptions.CultureInvariant | RegexOptions.IgnoreCase;
    // nominativo nel testo (lettere prima e dopo la cifra), eventualmente /P
    static readonly Regex CallRx = new(@"(?<![\w/])((?:[A-Z]{1,2}|\d[A-Z])\d{1,4}[A-Z]{1,4}(?:/[A-Z0-9]{1,4})?)(?![\w/])", O);
    static readonly Regex NotCall = new(@"^(?:in|at|um|ab|nw)\d+(?:m|min|mins|z|utc)?$|^[A-R]{2}\d{2}[A-X]{2}$|^(?:ft|jt|msk|fsk|q)\d", O);
    static readonly Regex Prefix = new(@"^\s*(?:\(\s*([A-Z0-9/]{3,})\s*\)|/cq\s+([A-Z0-9/]{3,}))\s*", O);

    // ore: 21:30, 21.30, 21h30 (z / utc facoltativi)
    static readonly Regex HhMmSep = new(@"(?<![\d.,:])([01]?\d|2[0-3])[:.h]([0-5]\d)(?!\d|[.,:]\d)\s*(?:z|utc|gmt|-?kor|-?etan)?(?![a-z])", O);
    // ore senza separatore: solo con "at 2130", "@2130", "um 2130", "alle 2130", "ore 2130" oppure "2130z"/"2130 utc"
    static readonly Regex HhMmAt = new(@"(?:(?<![a-z])(?:at|um|alle|ore|ab|for|qrv|time|à|a|vers|om|rond|o|około|okolo|u|oko|ob|la|ora|las|às|as|v|ve|в|στις|stis"
        // nordiche, baltiche, slave orientali e meridionali in cirillico, albanese, turco, catalano/galiziano
        + @"|kl\.?|klo|kell|plkst\.?|apie|о|об|у|во|në|saat|les|ás|á)\s*|@\s*)([01]\d|2[0-3])([0-5]\d)(?![\d.,])", O);
    static readonly Regex HhMmZ = new(@"(?<![\w.,:])([01]\d|2[0-3])([0-5]\d)\s*(?:z|utc|gmt|-?kor|-?etan|'[dt][ae])(?![a-z])", O);
    static readonly Regex HhMmBare = new(@"(?<![\w.,:])([01]\d|2[0-3])([0-5]\d)(?![\w.,])", O);
    static readonly Regex InMin = new(@"(?<![a-z])(?:in|within|tra|fra|entro|nach|dans|over|binnen|za|čez|cez|în|peste|en|em|dentro\s+de|след|sled|σε|se"
        // om (da/sv/no), eftir (is), pēc (lv), po/už (lt), через/за (ru/uk/mk/sr), праз (be), pas (sq), an (lb), fi (mt),
        // i gceann (ga), mewn (cy), endéans (fr del Belgio), d'aquí a (ca)
        + @"|om|eftir|pēc|pec|po|už|uz|через|cherez|čerez|за|праз|praz|pas|an|fi|i\s+gceann|mewn|endéans|endeans|d'aquí\s+a|d'aqui\s+a)"
        + @"\s*(\d{1,3})\s*(?:minút|мин|минути|минута|минут|минуты|минуту|хвилин|хвилини|хв|хвілін|λεπτά|λεπτα|lepta|m|min|mins|minute|minutes|minuti|minuto|minutos|minuten|minuut|minut|minuty|minuta|minutah|minutov|perc"
        + @"|minutter|minuter|minutt|mínútur|minutur|minūtēm|minutem|minūtes|minučių|minuciu|hvylyn|khvylyn|hvilin|khvilin|minuts|minutten|nóiméad|noiméad|noimead|munud|')(?![a-z])", O);
    // numero prima: «5 minuutin päästä» (fi), «5 minuti pärast» (et), «5 dakika sonra» (tr), «5 minutu barru» (eu),
    // «5 წუთში» (ka), «5 րոպե հետո» (hy)
    static readonly Regex InMinPost = new(@"(?<![\d.,])(\d{1,3})\s*(?:(?:min|minuutin|minuutti|minuti|minutit|dakika|dk|minutu|rope|րոպե)\.?\s*(?:päästä|paasta|kuluttua|pärast|parast|sonra|içinde|icinde|barru|heto|հետո)|წუთში|tsutshi)(?![a-z])", O);
    static readonly Regex InMinHu = new(@"(?<![\d.,])(\d{1,3})\s*perc(?:en\s+belül)?\s*(?:múlva|mulva)(?![a-z])", O);   // ungherese: «5 perc múlva»
    static readonly Regex NowRx = new(@"(?<![a-z])(?:now|nw|asap|right\s+now|adesso|subito|jetzt|sofort|maintenant|tout\s+de\s+suite|nu|direct|meteen|teraz|zaraz|natychmiast|sada|odmah|sedaj|zdaj|takoj|acum|imediat|ahora|ya|agora|já|azonnal|rögtön|rogton|teď|ted|hned|hneď|сега|sega|веднага|vednaga|τώρα|τωρα|tora|αμέσως|amesos"
        + @"|straks|med\s+det\s+samme|genast|nå|núna|nuna|strax|nyt|heti|kohe|nüüd|nuud|tagad|tūlīt|tulit|uzreiz|dabar|tuoj|iškart|iskart"
        + @"|сейчас|seychas|sejchas|сразу|srazu|немедленно|зараз|негайно|адразу|adrazu|веднаш|vednaš|vednash|сада|одмах|odma"
        + @"|tani|menjëherë|menjehere|şimdi|simdi|hemen|ara|ara\s+mateix|immediatament|axiña|axina|orain|berehala|elo|jetz|issa|minnufih"
        + @"|anois|nawr|rŵan|rwan|yn\s+syth|ახლა|akhla|հիմա|hima)(?![a-z])", O);
    static readonly Regex ModeRx = new(@"(?<![a-z0-9])(cw|ssb|usb|lsb|fm|ft8|ft4|msk144|msk|q65|jt65|fsk441|jt6m)(?![a-z0-9])", O);
    static readonly Regex KeyRx = new(@"(?<![a-z])(?:skeds?|skd|sched|qrv|try|pse|plz|please|qrg|qsy|listen(?:ing)?|calling|call\s+you|beam|ok|cfm|probiere?n?|versuch|proviamo|prova|ascolto|chiamo|essaie|essayons|essai|écoute|ecoute|j'appelle|probeer|proberen|luister|ik\s+roep|spróbujmy|sprobujmy|próbujemy|probujemy|słucham|slucham|wołam|wolam|probajmo|pokušajmo|pokusajmo|probam|slušam|slusam|zovem|poskusimo|poskusiva|poslušam|poslusam|kličem|klicem|încercăm|incercam|să\s+încercăm|ascult|chem|probamos|probemos|intentamos|escucho|llamo|tentamos|vamos\s+tentar|escuto|chamo|próbáljuk|probaljuk|figyelek|hívlak|hivlak|zkusíme|zkusime|zkusit|poslouchám|posloucham|volám|volam|skúsime|skusime|počúvam|pocuvam|пробваме|probvame|опитваме|opitvame|слушам|slusham|викам|vikam|δοκιμάζουμε|δοκιμαζουμε|ας\s+δοκιμάσουμε|dokimazoume|ακούω|ακουω|akouo|καλώ|καλω"
        + @"|svp|prøv|prøver|prøve|lad\s+os\s+prøve|lytter|kalder|provar|lyssnar|ropar|roper|reynum|hlusta|kokeillaan|yritetään|yritetaan|kuuntelen|kutsun"
        + @"|proovime|kuulan|mēģinām|meginam|klausos|saucu|bandom|bandome|klausau|kviečiu|kvieciu|šaukiu|saukiu"
        + @"|попробуем|poprobuem|слушаю|slushayu|вызываю|vyzyvayu|спробуємо|sprobuyemo|слухаю|sluhayu|викликаю|паспрабуем|pasprabuem|клічу|klichu"
        + @"|пробаме|probame|пробајмо|зовем|provojmë|provojme|dëgjoj|degjoj|thërras|therras|deneyelim|dinliyorum|çağırıyorum|cagiriyorum"
        + @"|provem|escolto|crido|escoito|saiatuko|saia\s+gaitezen|entzuten|deitzen|probéieren|probeieren|probiered|nippruvaw|nisma'"
        + @"|triailfimid|ag\s+éisteacht|ag\s+eisteacht|triwn|gwrando|ვცადოთ|vtsadot|փորձենք|portsenk)(?![a-z])", O);
    static readonly Regex ConfirmRx = new(@"(?<![a-z])(?:ok|okay|cfm|confirmed?|agreed?|fb|rr+|roger|yes|yep|sure|si|sì|va\s+bene|d'accordo|einverstanden|ja|gerne|alles\s+klar|oui|d'accord|entendu|parfait|oké|oke|akkoord|goed|afgesproken|tak|zgoda|dobrze|jasne|može|moze|dogovoreno|važi|vazi|velja|dogovorjeno|lahko|bine|de\s+acord|sigur|vale|de\s+acuerdo|claro|sim|combinado|certo|tá\s+bom|igen|rendben|jó|dobře|dobre|souhlas|ano|áno|súhlas|suhlas|добре|окей|съгласен|soglasen|εντάξει|ενταξει|entaxei|entaksi|ναι|συμφωνώ|symfono"
        + @"|fint|aftalt|avtalt|greit|japp|visst|överens|overens|já|allt\s+í\s+lagi|allt\s+i\s+lagi|samþykkt|kyllä|kylla|joo|sovittu|selvä"
        + @"|jah|sobib|kokku\s+lepitud|kokkulepitud|selge|jā|labi|norunāts|norunats|piekrītu|piekritu|taip|gerai|sutarta|sutinku"
        + @"|да|хорошо|horosho|khorosho|договорились|dogovorilis|ок|так|домовились|domovylys|згоден|zgoden|добра|дамовіліся|damovilisia"
        + @"|може|добро|договорено|важи|mirë|dakord|në\s+rregull|ne\s+rregull|tamam|evet|olur|anlaştık|anlastik|perfecte|de\s+acordo"
        + @"|bai|ados|jo|passt|guet|an\s+der\s+rei|miftiehem|ceart\s+go\s+leor|aontaithe|iawn|cytuno|კარგი|kargi|დიახ|այո|ayo)(?![a-z])", O);
    static readonly Regex DoneRx = new(@"(?<![a-z])(?:t(?:n|h)x\s+(?:fer\s+|for\s+)?(?:the\s+|nice\s+|fb\s+)?qso|tks\s+(?:fer\s+|for\s+)?qso|thanks?\s+(?:for\s+)?(?:the\s+)?qso|qso\s+(?:ok|complete|cpl|done|fatto|completo)|grazie\s+(?:del|per\s+il)\s+qso|danke\s+f(?:ü|ue)r\s+(?:das\s+|den\s+)?qso|vy\s+tnx\s+qso|merci\s+(?:pour\s+)?(?:le\s+)?qso|bedankt\s+(?:voor\s+)?(?:het\s+|de\s+)?qso|dank\s+(?:je|u)\s+(?:voor\s+)?(?:het\s+|de\s+)?qso|dzi(?:ę|e)k(?:i|uj(?:ę|e))\s+za\s+qso|hvala\s+(?:na|za)\s+(?:qso|vezi|zvezo)|mul(?:ț|t)umesc\s+(?:pentru|pt)\s+qso|gracias\s+por\s+(?:el\s+)?qso|obrigad[oa]\s+(?:pelo\s+)?qso|k(?:ö|o)sz(?:ö|o)n(?:ö|o)m\s+a\s+qso|k(?:ö|o)szi\s+a\s+qso|d(?:í|i)ky\s+za\s+qso|d(?:ě|e)kuji\s+za\s+qso|(?:ď|d)akujem\s+za\s+qso|v(?:ď|d)aka\s+za\s+qso|благодаря\s+за\s+(?:qso|връзката)|blagodarya\s+za\s+qso|ευχαριστώ\s+για\s+το\s+qso|ευχαριστω\s+για\s+το\s+qso|efxaristo\s+gia\s+to\s+qso|euxaristo\s+gia\s+to\s+qso"
        + @"|(?:tak|tack|takk)\s+(?:for|för|fyrir)\s+(?:the\s+)?qso(?:'?en|et|:t)?|kiitos\s+(?:qso(?::|-)?sta|yhteydest(?:ä|a))"
        + @"|(?:aitäh|aitah|tänan|tanan)\s+qso\s+eest|paldies\s+par\s+qso|(?:ačiū|aciu|dėkui|dekui)\s+u(?:ž|z)\s+qso"
        + @"|(?:спасибо|spasibo)\s+(?:за|za)\s+(?:qso|связь|svyaz)|(?:дякую|dyakuyu|dyakuju)\s+(?:за|za)\s+(?:qso|зв['ʼ’]язок)"
        + @"|(?:дзякуй|dziakuj|dzyakuy)\s+(?:за|za)\s+qso|(?:фала|fala|благодарам|blagodaram)\s+(?:за|za)\s+qso|хвала\s+(?:на|за)\s+(?:qso|вези)"
        + @"|(?:faleminderit|flm)\s+(?:për|per)\s+(?:qso|lidhjen)|qso\s+i(?:ç|c)in\s+te(?:ş|s)ekk(?:ü|u)r(?:ler|ederim)|te(?:ş|s)ekk(?:ü|u)r(?:ler|ederim)\s+qso"
        + @"|gr(?:à|a)cies\s+pel\s+qso|grazas\s+polo\s+qso|eskerrik\s+asko\s+qso(?:-?agatik)?|merci\s+fir\s+(?:de[nm]?\s+)?qso"
        + @"|(?:danke|merci)\s+f(?:ü|ue|u)rs?\s*(?:'?s\s+)?qso|grazzi\s+(?:tal-|g(?:ħ|h)all-)qso|go\s+raibh\s+maith\s+agat\s+(?:as\s+an\s+|for\s+the\s+)?qso"
        + @"|diolch\s+(?:am\s+)?(?:y\s+)?qso|მადლობა\s+qso|madloba\s+qso|շնորհակալություն\s+qso|shnorhakalutyun\s+qso)(?![a-z])", O);
    static readonly Regex NegRx = new(@"(?<![a-z0-9.,])(?:73|qsl|nil|sri|sorry|qrt|cancel(?:l?ed)?|annullato|no\s+sked|not\s+qrv|no\s+qrv|nicht\s+qrv|non\s+qrv|leider|annulé|annule|pas\s+qrv|désolé|desole|geannuleerd|niet\s+qrv|helaas|odwołane|odwolane|nie\s+qrv|niestety|nažalost|nazalost|nisam\s+qrv|otkazano|žal|zal|nisem\s+qrv|odpovedano|regret|nu\s+sunt\s+qrv|anulat|lo\s+siento|cancelado|não\s+qrv|nao\s+qrv|desculpe|sajnos|nem\s+qrv|törölve|torolve|bohužel|bohuzel|nejsem\s+qrv|zrušeno|zruseno|žiaľ|ziaľ|zial|nie\s+som\s+qrv|zrušené|zrusene|съжалявам|sazhalyavam|не\s+съм\s+qrv|отказ|δυστυχώς|δυστυχως|λυπάμαι|δεν\s+είμαι\s+qrv|ακυρώθηκε|dystyxos"
        + @"|desværre|desvaerre|ikke\s+qrv|aflyst|tyvärr|tyvarr|inte\s+qrv|ej\s+qrv|inställt|installt|förlåt|dessverre|avlyst|beklager"
        + @"|því\s+miður|thvi\s+midur|ekki\s+qrv|valitettavasti|pahoittelen|en\s+ole\s+qrv|peruttu|kahjuks|vabandust|ei\s+ole\s+qrv|pole\s+qrv|tühistatud|tuhistatud"
        + @"|diemžēl|diemzel|neesmu\s+qrv|atcelts|atsiprašau|atsiprasau|nesu\s+qrv|atšaukta|atsaukta"
        + @"|извини|извините|izvini|izvinite|к\s+сожалению|k\s+sozhaleniyu|не\s+qrv|ne\s+qrv|отменено|otmeneno|на\s+жаль|na\s+zhal|вибачте|vybachte|скасовано|skasovano"
        + @"|прабачце|prabachce|адменена|admenena|жал\s+ми\s+е|не\s+сум\s+qrv|ne\s+sum\s+qrv|откажано|нажалост|нисам\s+qrv|отказано"
        + @"|më\s+vjen\s+keq|me\s+vjen\s+keq|nuk\s+jam\s+qrv|anuluar|maalesef|üzgünüm|uzgunum|qrv\s+de(?:ğ|g)ilim|iptal"
        + @"|ho\s+sento|no\s+estic\s+qrv|cancel(?:·|\.)?lat|anul·lat|síntoo|sintoo|non\s+estou\s+qrv|sentitzen\s+dut|barkatu|ez\s+nago\s+qrv|bertan\s+behera"
        + @"|net\s+qrv|ofgesot|sku(?:ż|z)ani|jiddispja(?:ċ|c)ini|mhux\s+qrv|kan(?:ċ|c)ellat|t(?:á|a)\s+br(?:ó|o)n\s+orm|n(?:í|i)l\s+m(?:é|e)\s+qrv|cealaithe"
        + @"|mae'n\s+ddrwg|sori|dim\s+qrv|canslo|სამწუხაროდ|samtsukharod|ցավոք|tsavok)(?![a-z0-9])", O);
    // saluti e scuse: da soli non sono una rinuncia («ok 144.370 at 2130 73 Klaus»). «nil» (non ti sento) non annulla e non propone
    static readonly Regex SoftRx = new(@"^(?:73|qsl|nil|sri|sorry|leider|désolé|desole|helaas|niestety|nažalost|nazalost|žal|zal|regret|lo\s+siento|desculpe|sajnos|bohužel|bohuzel|žiaľ|ziaľ|zial|съжалявам|sazhalyavam|δυστυχώς|δυστυχως|λυπάμαι|dystyxos"
        + @"|desværre|desvaerre|tyvärr|tyvarr|förlåt|dessverre|beklager|því\s+miður|thvi\s+midur|valitettavasti|pahoittelen|kahjuks|vabandust|diemžēl|diemzel|atsiprašau|atsiprasau"
        + @"|извини|извините|izvini|izvinite|к\s+сожалению|k\s+sozhaleniyu|на\s+жаль|na\s+zhal|вибачте|vybachte|прабачце|prabachce|жал\s+ми\s+е|нажалост|më\s+vjen\s+keq|me\s+vjen\s+keq|maalesef|üzgünüm|uzgunum"
        + @"|ho\s+sento|síntoo|sintoo|sentitzen\s+dut|barkatu|sku(?:ż|z)ani|jiddispja(?:ċ|c)ini|t(?:á|a)\s+br(?:ó|o)n\s+orm|mae'n\s+ddrwg|sori|სამწუხაროდ|samtsukharod|ցավոք|tsavok)$", O);
    static readonly Regex NilRx = new(@"(?<![a-z0-9])nil(?![a-z0-9])", O);
    static readonly Regex BandWord = new(@"(?<![\w.,])(?:(6|4|2)\s?m|(70|33|23|13|9|6|3)\s?cm|(50|70|144|432|1296|2320|3400|5760|10368)(?:\s?mhz)?)(?![\w]|[.,]\d)", O);

    static string Base(string call)
    {
        var parts = call.ToUpperInvariant().Split('/');
        return parts.OrderByDescending(p => p.Length).First();
    }

    static string? BandHint(string text)
    {
        var m = BandWord.Match(text);
        if (!m.Success) return null;
        if (m.Groups[1].Success) return m.Groups[1].Value;
        if (m.Groups[2].Success) return m.Groups[2].Value + "cm";
        return m.Groups[3].Value switch
        {
            "50" => "6", "70" => "4", "144" => "2", "432" => "70cm", "1296" => "23cm", "2320" => "13cm", "3400" => "9cm", "5760" => "6cm", _ => "3cm",
        };
    }

    /// <summary>Modo scritto nel testo, in forma normalizzata ("CW", "SSB", "MSK144"...), "" se non c'è.</summary>
    public static string ModeOf(string text)
    {
        var m = ModeRx.Match(text ?? "");
        if (!m.Success) return "";
        return m.Groups[1].Value.ToUpperInvariant() switch { "USB" or "LSB" => "SSB", "MSK" => "MSK144", var x => x };
    }

    /// <summary>
    /// Ora UTC dello sked scritta nel testo ("21:30", "2130z", "at 2130", "in 5 min", "now"), riferita all'ora del
    /// messaggio: un'ora già passata da più di 2 ore vale per il giorno dopo. Null se non c'è.
    /// </summary>
    public static DateTime? TimeOf(string text, DateTime msgUtc, out bool now) => TimeOf(text, msgUtc, false, out now);

    /// <param name="bare">Accetta anche "2135" da solo (nelle conferme brevi senza frequenza: "ok 2135").</param>
    public static DateTime? TimeOf(string text, DateTime msgUtc, bool bare, out bool now)
    {
        now = false;
        text ??= "";
        var cands = new List<(int Pos, DateTime T, bool Now)>();
        DateTime At(int h, int mi)
        {
            var t = new DateTime(msgUtc.Year, msgUtc.Month, msgUtc.Day, h, mi, 0, DateTimeKind.Utc);
            if (t < msgUtc.AddHours(-2)) t = t.AddDays(1);
            else if (t > msgUtc.AddHours(20)) t = t.AddDays(-1);
            return t;
        }
        foreach (var rx in bare ? new[] { HhMmSep, HhMmAt, HhMmZ, HhMmBare } : new[] { HhMmSep, HhMmAt, HhMmZ })
            foreach (Match m in rx.Matches(text))
                cands.Add((m.Index, At(int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture)), false));
        foreach (Match m in InMin.Matches(text).Concat(InMinHu.Matches(text)).Concat(InMinPost.Matches(text)))
            if (int.TryParse(m.Groups[1].Value, out var n) && n <= 180) cands.Add((m.Index, msgUtc.AddMinutes(n), false));
        var nm = NowRx.Match(text);
        if (nm.Success) cands.Add((nm.Index, msgUtc, true));
        if (cands.Count == 0) return null;
        var c = cands.OrderBy(x => x.Pos).First();
        now = c.Now;
        return new DateTime(c.T.Year, c.T.Month, c.T.Day, c.T.Hour, c.T.Minute, c.Now ? c.T.Second : 0, DateTimeKind.Utc);
    }

    /// <summary>
    /// Interpreta un messaggio della chat. <paramref name="from"/> = chi scrive, <paramref name="to"/> = destinatario
    /// dei messaggi diretti ("" o "0" = a tutti). Si considerano solo i messaggi fra me e un'altra stazione: diretti
    /// (da me o a me) oppure pubblici che nominano me (o, se li scrivo io, un'altra stazione). Null = niente sked.
    /// </summary>
    public static SkedHint? Parse(string from, string to, string text, string myCall, DateTime msgUtc,
        IEnumerable<Band>? bands = null, string? currentBand = null)
    {
        if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(myCall) || string.IsNullOrWhiteSpace(from)) return null;
        var me = Base(myCall.Trim());
        text = text.Trim();
        to = (to ?? "").Trim().ToUpperInvariant();
        if (to == "0") to = "";
        // «(DEST) testo» del telnet e «/cq DEST testo» dei messaggi diretti
        var p = Prefix.Match(text);
        if (p.Success)
        {
            if (to.Length == 0) to = (p.Groups[1].Success ? p.Groups[1].Value : p.Groups[2].Value).ToUpperInvariant();
            text = text[p.Length..].Trim();
        }
        bool fromMe = Base(from) == me;
        var calls = CallRx.Matches(text).Select(m => m.Groups[1].Value.ToUpperInvariant()).Where(c => !NotCall.IsMatch(c)).ToList();
        string other;
        if (fromMe)
        {
            if (to.Length > 0 && Base(to) != me) other = to;
            else if (calls.FirstOrDefault(c => Base(c) != me) is { } c) other = c;
            else return null;
        }
        else
        {
            bool toMe = to.Length > 0 ? Base(to) == me : calls.Any(c => Base(c) == me);
            if (!toMe) return null;
            other = from.Trim().ToUpperInvariant();
        }
        if (other.Length < 3) return null;

        // i nominativi non devono confondersi con ore e frequenze
        var clean = CallRx.Replace(text, m => NotCall.IsMatch(m.Groups[1].Value) ? m.Value : " ");
        var loc = fromMe ? "" : KstFreq.Locator(clean);
        if (loc.Length > 0) clean = clean.Replace(loc, " ", StringComparison.OrdinalIgnoreCase);
        var mode = ModeOf(clean);
        if (DoneRx.IsMatch(clean)) return new SkedHint(SkedHintKind.Done, other, loc, null, null, mode, false, false, text) { FromMe = fromMe };
        var neg = NegRx.Matches(clean);
        var bl = (bands ?? KstFreq.VhfBands).ToList();
        var hint = BandHint(clean);
        var freqs = KstFreq.Find(clean, bl, hint ?? currentBand);
        var time = TimeOf(clean, msgUtc, out var isNow);
        bool confirm = ConfirmRx.IsMatch(clean);
        bool later = time > msgUtc.AddMinutes(1);
        if (neg.Any(m => !SoftRx.IsMatch(m.Value) && !(later && m.Value.Equals("qrt", StringComparison.OrdinalIgnoreCase))))   // rinuncia vera: chiude lo sked aperto, sulla banda nominata se c'è
            return new SkedHint(SkedHintKind.Cancel, other, loc, null, freqs.Count > 0 ? freqs[0] : hint != null ? Band.FromName(hint)?.LowKHz : null, mode, false, false, text) { FromMe = fromMe };
        // con un saluto o una scusa vale solo un'ora scritta e non ancora passata: «tnx 144.370, 73» non propone niente
        if (neg.Count > 0 && (!later || NilRx.IsMatch(clean) || neg.Any(m => !SoftRx.IsMatch(m.Value)))) return null;
        if (freqs.Count == 0)
        {
            // solo conferma ("ok", "cfm 2130", "rr tnx"): messaggio breve, diretto o che mi nomina
            if (confirm && clean.Length <= 40)
            {
                time ??= TimeOf(clean, msgUtc, true, out isNow);
                return new SkedHint(SkedHintKind.Confirm, other, loc, time, null, mode, true, isNow, text) { FromMe = fromMe };
            }
            return null;
        }
        if (time == null && !KeyRx.IsMatch(clean)) return null;
        if (time == null) { time = new DateTime(msgUtc.Year, msgUtc.Month, msgUtc.Day, msgUtc.Hour, msgUtc.Minute, msgUtc.Second, DateTimeKind.Utc); isNow = true; }
        return new SkedHint(SkedHintKind.Proposal, other, loc, time, freqs[0], mode, confirm, isNow, text) { FromMe = fromMe };
    }
}

public enum SkedAlertStage { Before, At }

/// <summary>Elenco degli sked di una sessione (thread dell'interfaccia: nessun lock).</summary>
public sealed class SkedBook
{
    /// <summary>Uno sked non fatto diventa "scaduto" quando sono passati questi minuti dall'ora fissata.</summary>
    public const int ExpireMinutes = 15;
    /// <summary>Un mio invito senza risposta si toglie dall'elenco dopo questi minuti.</summary>
    public const int InviteMinutes = 5;
    /// <summary>Due sked più vicini di così si disturbano; dopo lo stesso tempo senza QSO lo sked è andato a vuoto.</summary>
    public const int ClashMinutes = 5, MissedMinutes = 5;

    public List<Sked> Items { get; set; } = new();

    static string Base(string call)
    {
        var parts = call.ToUpperInvariant().Split('/');
        return parts.OrderByDescending(p => p.Length).First();
    }

    static bool Same(string a, string b) => Base(a) == Base(b);

    /// <summary>Applica quello che dice un messaggio; restituisce lo sked creato o cambiato (null = niente da fare).</summary>
    public Sked? Apply(SkedHint h, DateTime now, string locatorIfKnown = "")
    {
        var loc = h.Locator.Length > 0 ? h.Locator : locatorIfKnown;
        switch (h.Kind)
        {
            case SkedHintKind.Proposal when h.FreqKHz is double f && h.TimeUtc is DateTime t:
            {
                var band = Band.FromKHz(f)?.Name ?? "";
                var s = Items.Where(x => x.Open && Same(x.Call, h.Call) && x.Band == band).OrderByDescending(x => x.UpdatedUtc).FirstOrDefault();
                if (s == null)
                {
                    s = new Sked { Call = h.Call, Band = band };
                    Items.Add(s);
                }
                else if (h.TimeIsNow && !h.Confirm && Math.Abs((s.TimeUtc - t).TotalMinutes) < 30 && Math.Abs(s.FreqKHz - f) < 0.05)
                {
                    // "QRV now" sulla stessa frequenza di uno sked già fissato: resta l'ora fissata
                    t = s.TimeUtc < now ? t : s.TimeUtc;
                }
                bool changed = s.FreqKHz != f || s.TimeUtc != t;
                if (s.TimeUtc != t) s.ResetAlerts();
                if (changed || !h.FromMe) s.FromMe = h.FromMe;   // mi risponde con la stessa frequenza: non è più solo un mio invito
                s.FreqKHz = Math.Round(f, 1); s.TimeUtc = t;
                if (h.Mode.Length > 0) s.Mode = h.Mode;
                if (loc.Length > 0) s.Locator = loc;
                s.Status = h.Confirm ? SkedStatus.Confermato : changed ? SkedStatus.Proposto : s.Status;
                s.Text = h.Text.Length > 200 ? h.Text[..200] : h.Text;
                s.UpdatedUtc = now;
                MarkPastAlerts(s, now);
                return s;
            }
            case SkedHintKind.Cancel:
            {
                var band = h.FreqKHz is double f ? Band.FromKHz(f)?.Name : null;
                var s = Items.Where(x => x.Open && Same(x.Call, h.Call) && (band == null || x.Band == band)).OrderByDescending(x => x.UpdatedUtc).FirstOrDefault();
                if (s == null) return null;
                s.Status = SkedStatus.Scaduto; s.Cancelled = true; s.ResetAlerts(); s.UpdatedUtc = now;
                s.Text = h.Text.Length > 200 ? h.Text[..200] : h.Text;
                return s;
            }
            case SkedHintKind.Confirm:
            {
                var s = Items.Where(x => x.Open && Same(x.Call, h.Call) && x.TimeUtc > now.AddMinutes(-ExpireMinutes)).OrderByDescending(x => x.UpdatedUtc).FirstOrDefault();
                if (s == null || s.Invite && h.FromMe) return null;   // il mio «ok» non conferma il mio invito
                // accetta adesso un invito fatto qualche minuto fa: l'ora buona è questa
                if (s.Invite && s.TimeUtc < now) { s.TimeUtc = now; s.ResetAlerts(); MarkPastAlerts(s, now); }
                if (h.TimeUtc is DateTime t && !h.TimeIsNow && t != s.TimeUtc) { s.TimeUtc = t; s.ResetAlerts(); MarkPastAlerts(s, now); }
                if (h.Mode.Length > 0) s.Mode = h.Mode;
                if (loc.Length > 0 && s.Locator.Length == 0) s.Locator = loc;
                s.Status = SkedStatus.Confermato; s.UpdatedUtc = now;
                return s;
            }
            case SkedHintKind.Done:
            {
                Sked? last = null;
                foreach (var s in Items.Where(x => x.Open && Same(x.Call, h.Call) && x.TimeUtc <= now.AddMinutes(10)))
                { s.Status = SkedStatus.Fatto; s.ResetAlerts(); s.UpdatedUtc = now; last = s; }
                return last;
            }
        }
        return null;
    }

    /// <summary>Uno sked arrivato a ora già passata non suona più di un avviso.</summary>
    static void MarkPastAlerts(Sked s, DateTime now)
    {
        if (now >= s.TimeUtc) s.AlertedBefore = true;
        if (now >= s.TimeUtc.AddMinutes(2)) s.AlertedAt = true;
    }

    /// <summary>QSO registrato nel log: gli sked aperti con quella stazione su quella banda diventano "fatto".</summary>
    public List<Sked> MarkWorked(string call, string band, DateTime now)
    {
        var res = new List<Sked>();
        foreach (var s in Items.Where(x => x.Open && Same(x.Call, call) && (band.Length == 0 || x.Band == band) && x.TimeUtc <= now.AddMinutes(30)))
        { s.WasStatus = s.Status; s.Status = SkedStatus.Fatto; s.ResetAlerts(); s.UpdatedUtc = now; res.Add(s); }
        return res;
    }

    /// <summary>QSO tolto o corretto nel log: gli sked segnati «fatto» da quel QSO tornano com'erano (se l'ora è passata scadono da soli).</summary>
    public int Reopen(string call, string band, DateTime now)
    {
        int n = 0;
        foreach (var s in Items.Where(x => x.Status == SkedStatus.Fatto && x.WasStatus != null && Same(x.Call, call) && x.Band == band))
        {
            s.Status = s.WasStatus!.Value; s.WasStatus = null; s.UpdatedUtc = now; n++;
            MarkPastAlerts(s, now);
        }
        return n;
    }

    /// <summary>«Aspetta»: l'avviso si toglie e torna fra questi minuti.</summary>
    public bool Wait(string id, int minutes, DateTime now)
    {
        if (Items.FirstOrDefault(x => x.Id == id) is not { Open: true } s) return false;
        s.Alerting = false; s.RemindUtc = s.HeldUtc = now.AddMinutes(Math.Clamp(minutes, 1, 60));
        return true;
    }

    /// <summary>«Vai» eseguito: l'avviso si toglie (quello all'ora, se non è ancora arrivato, resta).</summary>
    public bool Went(string id, DateTime now)
    {
        if (Items.FirstOrDefault(x => x.Id == id) is not { } s) return false;
        s.Alerting = false; s.RemindUtc = null; s.HeldUtc = now;
        return true;
    }

    /// <summary>Sked del pulsante «Vai»: quello scelto se è aperto, altrimenti quello che sta avvisando, altrimenti il prossimo.</summary>
    public Sked? Target(Sked? selected, DateTime now) =>
        selected is { Open: true } ? selected : Items.Where(x => x.Open && x.Alerting).OrderBy(x => x.TimeUtc).FirstOrDefault() ?? Next(now);

    /// <summary>
    /// Avvisi da dare adesso (<paramref name="leadMinutes"/> minuti prima, all'ora, e alla fine di un «Aspetta») e sked scaduti;
    /// da chiamare ogni secondo. Lo sked avvisato resta <see cref="Sked.Alerting"/> finché l'operatore non risponde.
    /// Avvisano i confermati e le proposte ricevute, non i miei inviti (<see cref="Sked.Invite"/>).
    /// </summary>
    public List<(Sked Sked, SkedAlertStage Stage)> Tick(DateTime now, out bool changed, int leadMinutes = 1, bool missed = false)
    {
        changed = Items.RemoveAll(x => x.Invite && now > x.TimeUtc.AddMinutes(InviteMinutes)) > 0;
        var res = new List<(Sked, SkedAlertStage)>();
        foreach (var s in Items)
        {
            if (!s.Open || s.Invite) continue;
            if (s.RemindUtc is { } again)
            {
                if (now < again) continue;
                s.RemindUtc = null; s.Alerting = true; changed = true;
                if (now >= s.TimeUtc) s.AlertedBefore = s.AlertedAt = true;
                res.Add((s, now >= s.TimeUtc ? SkedAlertStage.At : SkedAlertStage.Before));
                continue;
            }
            var until = s.HeldUtc is { } held && held > s.TimeUtc ? held : s.TimeUtc;
            if (!s.Alerting && now > until.AddMinutes(ExpireMinutes)) { s.Status = SkedStatus.Scaduto; s.UpdatedUtc = now; changed = true; continue; }
            if (missed && !s.Missed && now >= until.AddMinutes(MissedMinutes)) { s.Missed = s.Alerting = s.AlertedBefore = s.AlertedAt = true; changed = true; continue; }
            if (!s.AlertedAt && now >= s.TimeUtc)
            {
                s.AlertedAt = s.AlertedBefore = true; changed = true;
                if (now < s.TimeUtc.AddMinutes(2)) { s.Alerting = true; res.Add((s, SkedAlertStage.At)); }
            }
            else if (!s.AlertedBefore && now >= s.TimeUtc.AddMinutes(-Math.Max(1, leadMinutes)))
            { s.AlertedBefore = s.Alerting = true; changed = true; res.Add((s, SkedAlertStage.Before)); }
        }
        return res;
    }

    /// <summary>Coppie di sked aperti con stazioni diverse a meno di <see cref="ClashMinutes"/> minuti, il primo e quello dopo; non gli inviti
    /// senza risposta né le coppie di cui ho già chiuso l'avviso.</summary>
    public List<(Sked First, Sked Second)> Clashes(DateTime now)
    {
        var l = Items.Where(x => x.Open && !x.Invite && x.TimeUtc > now.AddMinutes(-ClashMinutes)).OrderBy(x => x.TimeUtc).ThenBy(x => x.Id, StringComparer.Ordinal).ToList();
        return l.Zip(l.Skip(1)).Where(p => p.Second.TimeUtc > now && p.Second.TimeUtc - p.First.TimeUtc < TimeSpan.FromMinutes(ClashMinutes)
            && !Same(p.First.Call, p.Second.Call) && p.Second.ClashOk != p.First.Id).ToList();
    }

    /// <summary>Di due sked vicini, quello da spostare: uno non ancora confermato, altrimenti il secondo.</summary>
    public static Sked ToMove(Sked first, Sked second) => first.Status == SkedStatus.Proposto && second.Status == SkedStatus.Confermato ? first : second;

    /// <summary>Prima ora tonda (5 minuti) da <paramref name="from"/> in poi, lontana dagli altri sked e fra almeno 3 minuti.</summary>
    public DateTime FreeTime(Sked s, DateTime from, DateTime now)
    {
        long five = TimeSpan.FromMinutes(5).Ticks;
        var t = from > now.AddMinutes(3) ? from : now.AddMinutes(3);
        t = new DateTime((t.Ticks + five - 1) / five * five, DateTimeKind.Utc);
        while (Items.Any(x => x != s && x.Open && !x.Invite && Math.Abs((x.TimeUtc - t).TotalMinutes) < ClashMinutes)) t = t.AddMinutes(5);
        return t;
    }

    /// <summary>Messaggi da rileggere e mandare a mano: spostare uno sked, riprovarne uno andato a vuoto.</summary>
    public string MoveText(Sked s, DateTime now) => Ask("pse can we move our sked at", s, s.TimeUtc, now);
    public string RetryText(Sked s, DateTime now) => Ask("no copy, pse try again at", s, now, now);
    string Ask(string what, Sked s, DateTime from, DateTime now) =>
        FormattableString.Invariant($"{what} {FreeTime(s, from, now):HHmm} {s.FreqKHz / 1000:0.000} {s.Mode}").TrimEnd() + " ?";

    /// <summary>Prossimo sked aperto (anche appena iniziato, fino a 2 minuti dopo l'ora).</summary>
    public Sked? Next(DateTime now) => Items.Where(x => x.Open && x.TimeUtc >= now.AddMinutes(-2)).OrderBy(x => x.TimeUtc).FirstOrDefault();

    public IEnumerable<Sked> Sorted() => Items.OrderBy(x => x.Open ? 0 : 1).ThenBy(x => x.TimeUtc);

    static readonly JsonSerializerOptions Opts = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    public string ToJson() => JsonSerializer.Serialize(this, Opts);

    public static SkedBook FromJson(string json)
    {
        try { return JsonSerializer.Deserialize<SkedBook>(json, Opts) ?? new(); } catch (JsonException) { return new(); }
    }

    public static SkedBook Load(string path)
    {
        try { return File.Exists(path) ? FromJson(File.ReadAllText(path)) : new(); } catch (IOException) { return new(); } catch (UnauthorizedAccessException) { return new(); }
    }

    public void Save(string path)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var tmp = path + ".tmp";
            File.WriteAllText(tmp, ToJson());
            File.Move(tmp, path, true);
        }
        catch (IOException) { } catch (UnauthorizedAccessException) { }
    }
}

/// <summary>Messaggio "sked" del modulo VHF: QSY, nominativo nel campo e rotore verso la stazione.</summary>
public sealed class VhfLinkSkedGo
{
    [JsonPropertyName("t")] public string T { get; set; } = "sked";
    [JsonPropertyName("call")] public string Call { get; set; } = "";
    [JsonPropertyName("loc")] public string Loc { get; set; } = "";
    /// <summary>Frequenza vera (RF): la conversione del transverter la fa il principale.</summary>
    [JsonPropertyName("freqKHz")] public double FreqKHz { get; set; }
    [JsonPropertyName("mode")] public string Mode { get; set; } = "";
    [JsonPropertyName("rotate")] public bool Rotate { get; set; }
    [JsonPropertyName("longPath")] public bool LongPath { get; set; }
    /// <summary>Lo sked nell'elenco del modulo: quando il principale ci è andato davvero risponde "alert" "go" con questo.</summary>
    [JsonPropertyName("id")] public string Id { get; set; } = "";
}
