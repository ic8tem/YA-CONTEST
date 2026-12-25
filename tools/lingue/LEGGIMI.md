# Traduzione delle finestre

L'italiano nel codice è la chiave: si scrive come sempre e `Lang` traduce al momento di mostrare. File: `data/lingue/<codice>.txt`.

1. `tools/lingue/estrai.sh` rifà `data/lingue/chiavi.txt` dal codice e controlla le lingue. Un testo nuovo appare in italiano finché manca
   la traduzione. I testi tecnici che il filtro scambia per scritte vanno in `escludi.txt`, quelli brevi che non riconosce in `aggiungi.txt`.
2. `tools/lingue/controlla.py [codice] [-v]`: voci mancanti o di troppo, segnaposto, spazi, voci uguali all'italiano.
3. Lingua nuova: `pezzi.py elenco 1 800`, traduzioni in file `numero|traduzione`, poi `pezzi.py unisci <codice> file…`. Il menu
   «Lingua / Language» mostra da solo le lingue che hanno il file; `unisci` lo scrive solo se è completo.
   `pezzi.py glossario <codice>` dà i nomi di menu e campi già usati nel manuale in quella lingua.
4. `Vetrina` apre tutte le finestre senza schermo in una lingua, salva le fotografie e segnala testi rimasti in italiano o tagliati.
   **Su Windows** `XDG_CONFIG_HOME` non vale: mettere un file `portable.txt` accanto a `Vetrina.dll`, altrimenti usa impostazioni e log veri.

Regole per chi traduce
- Segnaposto `{0}` identici; il codice può attaccare altri pezzi in coda: se la chiave finisce con un segnaposto è meglio che ci finisca
  anche la traduzione. Le poche chiavi in cui un segnaposto è una desinenza italiana sono in `segnaposto_liberi.txt`.
- Spazi iniziali e finali identici (molte chiavi sono pezzi: « (percorso lungo)»).
- `CANCELLA` (conferma da scrivere), sigle Cabrillo/EDI, comandi, nomi di file e di programmi restano come sono.
- Testi composti nel codice: `$"Trovati {n} QSO"` diventa la chiave `Trovati {0} QSO`; meglio frasi intere che pezzi.
