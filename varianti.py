# varianti.py <mac.py> <dmg nostro>: dall'immagine dentro il .dmg fa le varianti e le prova con hdiutil
import importlib.util, os, plistlib, re, struct, subprocess, sys, zlib
sp = importlib.util.spec_from_file_location('mac', sys.argv[1]); mac = importlib.util.module_from_spec(sp); sp.loader.exec_module(mac)
b = open(sys.argv[2], 'rb').read(); k = b[-512:]; xo, xl = struct.unpack('>QQ', k[216:232])
m = plistlib.loads(b[xo:xo + xl])['resource-fork']['blkx'][0]['Data']; raw = bytearray()
for i in range(struct.unpack('>I', m[200:204])[0]):
    t, _, s, c, o, l = struct.unpack('>IIQQQQ', m[204 + 40 * i:244 + 40 * i])
    if t == 0x80000005: raw += zlib.decompress(b[o:o + l])
open('v.iso', 'wb').write(raw); open('grezza.dmg', 'wb').write(raw)
sist = os.environ['SISTEMA']
def prova(f, nome):
    r = subprocess.run(['hdiutil', 'attach', f, '-nobrowse', '-readonly'], capture_output=True, text=True); o = (r.stdout + r.stderr).strip()
    extra = ''
    if r.returncode == 0:
        v = re.search(r'(/Volumes/.*)', o); extra = ' contiene ' + str(sorted(os.listdir(v[1].strip()))) if v else ' SENZA VOLUME'
        d = re.search(r'/dev/disk\d+', o); subprocess.run(['hdiutil', 'detach', d[0], '-force'], capture_output=True)
    w = subprocess.run(['hdiutil', 'verify', f], capture_output=True, text=True).returncode
    print(f'::notice title={sist} {nome}::attach {r.returncode} verify {w}{extra} | ' + o.replace('\n', ' ').replace('\t', ' ')[-160:], flush=True)
prova('v.iso', 'iso sola'); prova('grezza.dmg', 'iso col nome dmg')
src = open(sys.argv[1], encoding='utf8').read()
U = 'whole disk (unknown partition : 0)'; A = 'YA-CONTEST (Apple_ISO : 0)'
var = {'A id -1': [('"Data": mish, "ID": "0"', '"Data": mish, "ID": "-1"')], 'B nome ISO': [(U, A)],
       'C id -1 e nome ISO': [(U, A), ('"Data": mish, "ID": "0"', '"Data": mish, "ID": "-1"')],
       'D come C senza plst': [(U, A), ('"Data": mish, "ID": "0"', '"Data": mish, "ID": "-1"'), (', "plst": [{\n                "Attributes": "0x0050", "Data": bytes(1032), "ID": "0", "Name": ""}]', '')]}
for n, subs in var.items():
    s = src
    for x, y in subs:
        assert x in s, x
        s = s.replace(x, y)
    g = {'__name__': 'v', '__file__': sys.argv[1]}; exec(compile(s, n, 'exec'), g)
    f = 'v%s.dmg' % n[0]; g['dmg']('v.iso', f); prova(f, n)
