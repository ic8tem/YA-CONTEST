# Studio: un ascoltatore che trascrive i nominativi in SSB

Data: 25 dicembre 2026. È solo uno studio: nel programma non c'è ancora niente di tutto questo.

## Risposta breve

- **Sul canale che stai ascoltando: si può fare**, ma come suggerimento da confermare a orecchio, non come decodifica affidabile.
- **Su tutta la banda, come lo skimmer CW: oggi no.** Il PC reggerebbe il calcolo, ma i nominativi sbagliati sarebbero troppi. Potrebbe funzionare solo per chi chiama CQ forte e a lungo.
- Non ho trovato nessuno skimmer SSB già esistente, né commerciale né libero.
- **Prima di scrivere codice serve una prova**: 2–3 ore di contest SSB registrate, con 300–500 nominativi segnati a mano, per misurare quanti ne prende giusti ogni motore.

Dove una cifra viene solo da un riassunto e non dal documento letto per intero, c'è scritto *(da estratto)*. Le stime mie sono indicate come tali.

## Perché è più difficile del CW

1. **Un errore basta a rovinare tutto.** Nelle comunicazioni aeree, il caso più simile (radio, accenti, alfabeto NATO), il modello Whisper medium addestrato apposta sbaglia il 17,8 % delle parole, ma il nominativo intero è giusto solo nel 39,2 % dei casi. Senza addestramento: 44,6 % di parole sbagliate e 19,6 % di nominativi giusti [1].
2. **La voce dei radioamatori è peggio.** L'unica misura trovata, una tesi dell'università di Tampere, dà il 64 % di parole sbagliate con Microsoft e il 78 % con Google *(da estratto)* [2].
3. **Manca la portante.** In CW la frequenza si vede; in SSB va stimata dalla voce. I metodi pubblicati arrivano a ±5 Hz, ma con 10–27 secondi di parlato [3]. Chi risponde in un pile-up parla 1–3 secondi. L'intelligibilità misurata cala già oltre 10 Hz di errore [4].
4. **Le voci si sovrappongono.** Sui pile-up non ho trovato nessuna misura.

## Che cosa aiuta

- **Una lista di nominativi attesi.** Negli aerei porta i nominativi giusti fino all'82,9 %, circa 27 punti in più *(da estratto)* [5]. Lì però la lista è di pochi aerei; il MASTER.SCP ne ha decine di migliaia, quindi il guadagno sarà minore (stima mia). Valgono di più cluster, band map e log.
- **Un vocabolario limitato**: solo alfabeto NATO, numeri, «CQ», «contest». Il rischio è che trasformi anche il rumore in lettere, quindi serve una soglia.
- **La ripetizione**: chi chiama CQ ripete il nominativo; si mostra solo ciò che è uscito uguale due volte, come fa già la verifica degli skimmer CW e RTTY.

## Motori possibili, tutti senza rete

| Motore | Peso | Velocità | Giudizio |
|---|---|---|---|
| sherpa-onnx con Zipformer (codice Apache 2.0, pacchetto per C#) [6] | 25–145 MB | 19–31 volte il tempo reale con 2 thread | **primo da provare** |
| Vosk piccolo inglese (Apache 2.0) [7] | 40 MB | gira su un Raspberry Pi 3 B+ | secondo; accetta un vocabolario limitato |
| Whisper small (Whisper.net per C#) [8] | circa 1 GB di RAM | 6 volte il tempo reale con 8 thread | solo per il canale singolo |

Le licenze dei singoli modelli vanno controllate una per una prima di distribuirli.

**Tutta la banda**: 30–60 canali sempre attivi con Zipformer chiederebbero al massimo da 2 a 5 core (stima mia). Whisper ne reggerebbe circa 6.

Il progetto più vicino è **talk-spotter** di NR8E (MIT) [9]: usa Vosk, ascolta una frequenza sola e capisce solo comandi rivolti a lui, detti piano e chiaro.

## Come si farebbe

1. riconoscere quando c'è voce;
2. correggere la sintonia, se l'audio viene da un SDR; sul canale ascoltato ci ha già pensato l'operatore;
3. trascrivere con il vocabolario limitato («India Kilo One Alfa Bravo Charlie»), comprese le varianti usate in radio («Italy», «Radio», «Germany»);
4. ricostruire il nominativo e controllarne la forma;
5. confrontarlo con band map, cluster, log e MASTER.SCP;
6. mostrarlo con il «?», e senza solo quando si ripete.

**Per addestrare** ci sono 176 ore di voce su HF vera dell'università di Paderborn, con licenza CC BY 4.0 [10]: ottime per rumore ed evanescenza, ma senza nominativi. Un archivio pubblico di contest SSB non l'ho trovato. Nelle prove sugli aerei la voce sintetica passata in un canale radio simulato ha quasi dimezzato gli errori, dal 63 al 34 % [11].

## Regolamenti

- **CQ WW e CQ WPX**: è assistenza qualunque tecnologia che ti dia il nominativo di un segnale. Anche sul solo canale ascoltato saresti quindi **Assisted**. Cambiare frequenza, chiamare e mettere a log deve farlo una persona [12].
- **ARRL**: stessa definizione; serve la categoria Unlimited [13].
- **WAE**: il regolamento non parla di skimmer; va chiesto agli organizzatori [14].

Nel programma dovrebbe quindi spegnersi da solo nelle categorie non assistite, e non scrivere mai da solo nel log.

## La prova da fare prima

1. Registrare 2–3 ore di contest SSB dalla radio, meglio se con più bande e segnali sia forti sia deboli.
2. Segnare a mano 300–500 nominativi con l'ora. Il log del contest aiuta molto.
3. Far lavorare Vosk, Zipformer e Whisper sulla stessa registrazione, con e senza lista dei nominativi attesi.
4. **Si va avanti solo se** almeno il 60 % dei nominativi di chi chiama CQ è giusto e meno del 5 % è inventato. Sono soglie che propongo io, non vengono da una fonte.

Le registrazioni contengono voci di altre persone: vanno usate solo per la prova e non pubblicate.

## Che cosa non so

- quanti nominativi giusti si ottengono in un contest SSB vero: nessuno lo ha pubblicato;
- quanto peggiora il riconoscimento con il segnale debole o fuori sintonia, in numeri;
- la velocità dei motori su un PC comune con il nostro audio.

Due documenti utili bloccano l'accesso automatico e andrebbero letti a mano: la tesi di Tampere [2] e lo studio Fraunhofer del 2024 sul riconoscimento vocale in HF (DOI 10.1109/ICMCIS61231.2024.10540964).

## Fonti

1. Idiap 2025: https://publications.idiap.ch/attachments/reports/2025/Piaget_Idiap-RR-04-2025.pdf
2. Tesi di Tampere: https://trepo.tuni.fi/handle/10024/147758
3. Stima della portante dalla voce: https://arxiv.org/abs/2103.01599
4. EUSIPCO 2022, voce fuori sintonia: https://eurasip.org/Proceedings/Eusipco/Eusipco2022/pdfs/0000289.pdf
5. Interspeech 2021, nominativi attesi: https://infoscience.epfl.ch/record/296879?ln=en
6. sherpa-onnx: https://github.com/k2-fsa/sherpa-onnx
7. Modelli Vosk: https://alphacephei.com/vosk/models
8. Whisper.net: https://github.com/sandrohanea/whisper.net · misure di velocità: https://github.com/SYSTRAN/faster-whisper
9. talk-spotter: https://github.com/EvanBoyar/talk-spotter
10. Paderborn: https://arxiv.org/abs/2106.02472 · dati: https://zenodo.org/records/5175960
11. Voce sintetica e canale simulato: https://arxiv.org/pdf/2606.21340
12. CQ WW 2026: https://cqww.com/rules/2026_rules_cqww.pdf · CQ WPX: https://cqwpx.com/rules/
13. ARRL 10 m 2026: https://www.arrl.org/files/file/Contest%20Rules%20PDFs/2026/10%20Meter%20Rules%20v%202_0%20-%202026.pdf
14. WAE: https://www.darc.de/der-club/referate/conteste/wae-dx-contest/en/wae-rules/
