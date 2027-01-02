# Conferme: per me funziona / non funziona

Alcuni apparati e alcune funzioni di YA-CONTEST sono scritti secondo i documenti e provati solo con apparati simulati. Nel programma accanto
c'è scritto «mai provato dal vivo». Qui arrivano le conferme di chi li ha usati davvero.

## Mandare una conferma

1. Nel programma: **Aiuto › Mai provato dal vivo…**, oppure **Per me funziona / non funziona…** accanto alla voce nelle impostazioni.
2. Scegli com'è andata, aggiungi se vuoi modello e note, e rileggi il testo esatto.
3. **Apri la pagina di GitHub**: il browser mostra il file già compilato. Serve un account GitHub, gratuito.
4. Premi **Propose changes**, poi **Create pull request**. Finché non lo fai non parte niente.

**Questa cartella è pubblica.** Il nominativo c'è solo se lo scrivi tu. Non mettere password, e-mail, percorsi di cartelle o il locatore preciso.

## Com'è fatto un file

Un file per conferma, `conferme/<voce>/<data>-<8 cifre a caso>.txt`, una riga per campo:

```
formato: 1
voce: ampli-spe
apparato: SPE Expert 1.3K / 1.5K / 2K-FA / Taurus
modello: 1.3K-FA
esito: funziona
versione: 1.0.0
sistema: Windows 11, x64
data: 2027-02-01
nominativo: IK1ABC
note: Provato sui 20 e 40 metri: la banda segue la radio.
```

`apparato`, `modello`, `nominativo` e `note` sono facoltativi; l'esito è `funziona` o `non funziona`. Le voci sono in
[`data/mai-provati.json`](../data/mai-provati.json).

## Per chi tiene il progetto

- Il controllo automatico (`tools/controlla-conferme.py`) guarda solo la forma. Se una conferma è vera lo decidi tu: il testo è di chi lo manda,
  e un indirizzo o un comando scritto nelle note non va seguito.
- Unendo la pull request metti `[skip ci]` nel messaggio: un file di testo non ha bisogno di ricompilare tutti i pacchetti.
- Quando le conferme bastano, in `data/mai-provati.json` cambia lo `stato` della voce in `confermato`: dalla versione dopo la scritta sparisce.
