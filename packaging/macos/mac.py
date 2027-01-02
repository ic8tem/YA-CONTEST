#!/usr/bin/env python3
"""Pezzi del pacchetto macOS che si fanno senza un Mac (li chiama make-app.sh).
  mac.py app <cartella pubblicata osx> <versione> <YA-CONTEST.app>   prepara l'app (senza firma)
  mac.py macho <cartella>                                            elenca i file Mach-O
  mac.py dmg <immagine iso> <file.dmg>                               comprime un'immagine in un .dmg (UDZO)
  mac.py prova <file.dmg> [immagine iso]                             controlla un .dmg riaprendolo
GPL-3.0-or-later."""
import os, plistlib, shutil, struct, sys, zlib

MACHO = {b"\xcf\xfa\xed\xfe", b"\xca\xfe\xba\xbe"}


def is_macho(p):
    with open(p, "rb") as f:
        return f.read(4) in MACHO


def machos(root):
    for d, _, files in os.walk(root):
        for n in sorted(files):
            p = os.path.join(d, n)
            if not os.path.islink(p) and is_macho(p):
                yield p


def app(src, ver, dst):
    """Il programma sta tutto in Contents/Resources/app; in Contents/MacOS c'è solo l'avviatore. In MacOS la firma vuole
    soltanto programmi, e lì dentro ci sarebbero anche i dati (data/) e le DLL di .NET."""
    here = os.path.dirname(os.path.abspath(__file__))
    root = os.path.join(here, "..", "..")
    shutil.rmtree(dst, ignore_errors=True)
    res = os.path.join(dst, "Contents", "Resources")
    mac = os.path.join(dst, "Contents", "MacOS")
    os.makedirs(res), os.makedirs(mac)
    shutil.copytree(src, os.path.join(res, "app"), ignore=shutil.ignore_patterns("portable.txt", "portable.txt.esempio"))
    # l'avviatore di .NET ha dentro il percorso della DLL (campo di 1024 byte): si allunga fino a Resources/app
    b = open(os.path.join(src, "YA-CONTEST"), "rb").read()
    old = b"YA-CONTEST.dll\0"
    new = b"../Resources/app/YA-CONTEST.dll\0"
    if b.count(old) != 1:
        sys.exit("avviatore: percorso della DLL non trovato")
    i = b.index(old)
    if any(b[i + len(old):i + len(new)]):
        sys.exit("avviatore: non c'è posto per il percorso nuovo")
    exe = os.path.join(mac, "YA-CONTEST")
    with open(exe, "wb") as f:
        f.write(b[:i] + new + b[i + len(new):])
    for p in (exe, os.path.join(res, "app", "YA-CONTEST"), os.path.join(res, "app", "YA-CONTEST-VHF")):
        os.chmod(p, 0o755)
    # icona: un .icns può contenere direttamente il PNG da 256 («ic08»)
    png = open(os.path.join(root, "src", "YaContest.App", "Assets", "Icon", "icon-256.png"), "rb").read()
    with open(os.path.join(res, "YA-CONTEST.icns"), "wb") as f:
        f.write(b"icns" + struct.pack(">I", 16 + len(png)) + b"ic08" + struct.pack(">I", 8 + len(png)) + png)
    with open(os.path.join(dst, "Contents", "Info.plist"), "wb") as f:
        plistlib.dump({
            "CFBundleName": "YA-CONTEST", "CFBundleDisplayName": "YA-CONTEST",
            "CFBundleIdentifier": "it.ic8tem.yacontest", "CFBundleExecutable": "YA-CONTEST",
            "CFBundleIconFile": "YA-CONTEST", "CFBundlePackageType": "APPL",
            "CFBundleShortVersionString": ver, "CFBundleVersion": ver,
            "LSMinimumSystemVersion": "11.0", "NSHighResolutionCapable": True,
            "LSApplicationCategoryType": "public.app-category.utilities",
            "NSMicrophoneUsageDescription": "YA-CONTEST ascolta l'audio della radio per decodificare CW e RTTY e registra i messaggi vocali.",
        }, f)


SECT, RUN = 512, 2048   # una striscia compressa = 1 MiB


def dmg(iso, out):
    """UDIF compresso con zlib (UDZO) attorno a un'immagine: formato come in libdmg-hfsplus e nella documentazione di 7-Zip."""
    size = os.path.getsize(iso)
    sectors = (size + SECT - 1) // SECT
    runs, off, crc_raw, crc_fork = [], 0, 0, 0
    with open(iso, "rb") as f, open(out, "wb") as o:
        for s in range(0, sectors, RUN):
            n = min(RUN, sectors - s)
            d = f.read(n * SECT).ljust(n * SECT, b"\0")
            crc_raw = zlib.crc32(d, crc_raw)
            z = zlib.compress(d, 9)
            crc_fork = zlib.crc32(z, crc_fork)
            o.write(z)
            runs.append(struct.pack(">IIQQQQ", 0x80000005, 0, s, n, off, len(z)))
            off += len(z)
        runs.append(struct.pack(">IIQQQQ", 0xFFFFFFFF, 0, sectors, 0, off, 0))
        csum = lambda v: struct.pack(">III", 2, 32, v) + bytes(124)
        mish = struct.pack(">4sIQQQII", b"mish", 1, 0, sectors, 0, RUN + 8, 0) + bytes(24) + csum(crc_raw) \
            + struct.pack(">I", len(runs)) + b"".join(runs)
        # la prima partizione deve avere il numero -1, come nei .dmg fatti da hdiutil: con 0 macOS risponde «Bad file descriptor»
        xml = plistlib.dumps({"resource-fork": {"blkx": [{
            "Attributes": "0x0050", "CFName": "YA-CONTEST (Apple_ISO : 0)", "Data": mish, "ID": "-1",
            "Name": "YA-CONTEST (Apple_ISO : 0)"}], "plst": [{
                "Attributes": "0x0050", "Data": bytes(1032), "ID": "0", "Name": ""}]}})
        o.write(xml)
        master = zlib.crc32(struct.pack(">I", crc_raw))
        koly = struct.pack(">4sIIIQQQQQII", b"koly", 4, 512, 1, 0, 0, off, 0, 0, 1, 1) + os.urandom(16) + csum(crc_fork) \
            + struct.pack(">QQ", off, len(xml)) + bytes(120) + csum(master) + struct.pack(">IQ", 1, sectors) + bytes(12)
        assert len(koly) == 512
        o.write(koly)


def prova(path, iso=None):
    b = open(path, "rb").read()
    k = b[-512:]
    assert k[:4] == b"koly"
    fork = struct.unpack(">Q", k[32:40])[0]
    xo, xl = struct.unpack(">QQ", k[216:232])
    blkx = plistlib.loads(b[xo:xo + xl])["resource-fork"]["blkx"][0]
    assert blkx["ID"] == "-1", "numero della prima partizione: macOS non aprirebbe il .dmg"
    m = blkx["Data"]
    sectors, n = struct.unpack(">Q", m[16:24])[0], struct.unpack(">I", m[200:204])[0]
    raw = bytearray()
    for i in range(n):
        t, _, s, c, o, l = struct.unpack(">IIQQQQ", m[204 + 40 * i:244 + 40 * i])
        if t == 0x80000005:
            assert s * SECT == len(raw)
            raw += zlib.decompress(b[o:o + l])
    assert len(raw) == sectors * SECT and struct.unpack(">Q", k[492:500])[0] == sectors
    assert zlib.crc32(raw) == struct.unpack(">I", m[72:76])[0], "somma dell'immagine"
    assert zlib.crc32(b[:fork]) == struct.unpack(">I", k[88:92])[0], "somma dei dati"
    if iso:
        r = open(iso, "rb").read()
        assert raw[:len(r)] == r
    print(f"{os.path.basename(path)}: a posto, {len(raw) >> 20} MB dentro {len(b) >> 20} MB")


if __name__ == "__main__":
    c, a = sys.argv[1], sys.argv[2:]
    if c == "macho":
        print("\n".join(machos(a[0])))
    else:
        {"app": app, "dmg": dmg, "prova": prova}[c](*a)
