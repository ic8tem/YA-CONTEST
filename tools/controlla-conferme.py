#!/usr/bin/env python3
# Controllo leggero delle conferme «funziona / non funziona» proposte con una pull request (.github/workflows/conferme.yml).
# I file della pull request si leggono con git come dati: non si copiano nella cartella di lavoro, non si eseguono e il loro testo non si
# stampa mai (nel registro di GitHub una riga che comincia per «::» sarebbe un comando). Un file che passa è solo ben scritto: se è vero lo
# decide chi legge. Uso: controlla-conferme.py <base> <proposta>     GPL-3.0-or-later.
import json
import re
import subprocess
import sys

CARTELLA = "conferme/"
PERCORSO = re.compile(r"conferme/([a-z0-9]+(?:-[a-z0-9]+)*)/[0-9]{8}-[0-9a-f]{8}\.txt")
MAX_BYTE = 4096
MAX_FILE = 20
# campi ammessi e lunghezza massima; lo stesso formato lo scrive src/YaContest.Core/Report/GitHubReport.cs
CAMPI = {"formato": 1, "voce": 60, "apparato": 120, "modello": 60, "esito": 12, "versione": 20, "sistema": 80, "data": 10, "nominativo": 15, "note": 500}
OBBLIGATORI = ("formato", "voce", "esito", "versione", "sistema", "data")
FORMA = {
    "formato": r"1",
    "esito": r"funziona|non funziona",
    "versione": r"[0-9]+(\.[0-9]+){1,3}",
    "data": r"20[0-9]{2}-[01][0-9]-[0-3][0-9]",
    "nominativo": r"(?=.*[0-9])(?=.*[A-Z])[A-Z0-9]+(/[A-Z0-9]+){0,2}",
}
VIETATI = (
    (r"[<>`@]", "contiene < > ` o @"),
    (r"(?i)(?<![a-z0-9])[a-z]:[\\/]|\\\\|(?<![\w/:.])(~|/(home|users))/", "contiene il percorso di una cartella"),
    (r"(?i)(?<![a-z0-9])[a-r]{2}[0-9]{2}[a-x]{2}([0-9]{2}([a-x]{2})?)?(?![a-z0-9])", "contiene un locatore"),
)


def controlla(testo, voce, voci):
    """I difetti di una conferma; le frasi sono nostre, mai pezzi del file."""
    errori = []
    campi = {}
    for n, riga in enumerate(testo.replace("\r\n", "\n").rstrip("\n").split("\n"), 1):
        nome, due, valore = riga.partition(": ")
        if not due or nome not in CAMPI:
            errori.append(f"riga {n}: non è «campo: valore» con un campo conosciuto")
            continue
        if nome in campi:
            errori.append(f"riga {n}: il campo «{nome}» c'è già")
            continue
        campi[nome] = valore
        if not valore.strip() or len(valore) > CAMPI[nome]:
            errori.append(f"«{nome}»: vuoto o più lungo di {CAMPI[nome]} caratteri")
        if not valore.isprintable():
            errori.append(f"«{nome}»: caratteri invisibili")
        if nome in FORMA and not re.fullmatch(FORMA[nome], valore):
            errori.append(f"«{nome}»: forma sbagliata")
        if nome in ("modello", "sistema", "note"):
            errori += [f"«{nome}»: {perche}" for forma, perche in VIETATI if re.search(forma, valore)]
    errori += [f"manca «{nome}»" for nome in OBBLIGATORI if nome not in campi]
    if campi.get("voce") != voce:
        errori.append("«voce» non è il nome della cartella")
    if voce not in voci:
        errori.append("la voce non è in data/mai-provati.json")
    return errori


def git(*a):
    return subprocess.run(("git",) + a, check=True, stdout=subprocess.PIPE).stdout


def main():
    base, proposta = sys.argv[1:3]
    if not all(re.fullmatch(r"[0-9a-f]{40}", x) for x in (base, proposta)):
        sys.exit("servono due commit")
    with open("data/mai-provati.json", encoding="utf-8") as f:
        voci = {v["id"] for v in json.load(f)["voci"]}
    # stato e percorso alternati, separati da NUL: un nome strano non può spezzare l'elenco
    pezzi = git("diff", "--name-status", "--no-renames", "-z", f"{base}...{proposta}").decode("utf-8", "replace").split("\0")
    cambi = [(s, p) for s, p in zip(pezzi[0::2], pezzi[1::2])]
    conferme = [(s, p) for s, p in cambi if p.startswith(CARTELLA) and p != CARTELLA + "LEGGIMI.md"]
    male = 0
    if len(conferme) > MAX_FILE:
        sys.exit(f"troppi file insieme: al massimo {MAX_FILE}")
    if conferme and len(conferme) < len(cambi):
        print("::warning::la proposta cambia anche altri file: vanno guardati a parte")
    for n, (stato, percorso) in enumerate(conferme, 1):
        m = PERCORSO.fullmatch(percorso)
        if not m:
            errori, nome = ["il nome non è conferme/<voce>/<data>-<8 cifre>.txt"], f"file n. {n}"
        else:
            nome = percorso
            if stato != "A":
                errori = ["una conferma si aggiunge: non si cambiano né si tolgono quelle che ci sono"]
            elif not git("ls-tree", proposta, "--", percorso).startswith(b"100644 blob "):
                errori = ["non è un file normale"]
            elif int(git("cat-file", "-s", f"{proposta}:{percorso}")) > MAX_BYTE:
                errori = [f"più grande di {MAX_BYTE} byte"]
            else:
                try:
                    errori = controlla(git("cat-file", "blob", f"{proposta}:{percorso}").decode("utf-8"), m.group(1), voci)
                except UnicodeDecodeError:
                    errori = ["non è testo UTF-8"]
        for e in errori:
            print(f"::error::{nome}: {e}")
        print(f"{nome}: {'da correggere' if errori else 'a posto'}")
        male += bool(errori)
    sys.exit(1 if male else 0)


if __name__ == "__main__":
    main()
