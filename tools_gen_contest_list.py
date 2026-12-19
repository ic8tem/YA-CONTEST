# Genera docs/CONTEST.md dai file data/contests/*.json
import json,glob
CAB_OK={'CQ-WW-CW','CQ-WW-SSB','CQ-WW-RTTY','CQ-WPX-CW','CQ-WPX-SSB','CQ-WPX-RTTY','ARRL-DX-CW','ARRL-DX-SSB','ARRL-RTTY','ARRL-160','ARRL-10',
        'IARU-HF','ARI-DX','ARI-40-80','RSGB-IOTA','DARC-WAEDC-CW','DARC-WAEDC-SSB','DARC-WAEDC-RTTY','SARTG-RTTY','RDXC','OK-OM-DX',
        'OCEANIA-DX-SSB','STEW-PERRY','YBDXPI','BARTG-RTTY','EA-RTTY','DX'}
rows=[]
for f in sorted(glob.glob('data/contests/*.json')):
    d=json.load(open(f)); v=d.get('rulesVersion','')
    if 'WA7BNM' in v: st='da verificare (scheda WA7BNM)'
    elif 'VERIFICARE' in v or 'verificare' in v: st='da verificare'
    elif 'verificato' in v or 'regolamento ufficiale' in v: st='verificate'
    elif 'utente' in v: st='dal regolamento fornito'
    else: st='—'
    fmt=d.get('logFormat','cabrillo')
    cab=d['cabrillo']
    if fmt=='edi': cabtxt='— (log EDI)'
    elif fmt=='adif': cabtxt='— (log ADIF)'
    else: cabtxt=f'`{cab}`' + ('' if cab in CAB_OK else ' (nome da verificare)')
    rows.append((cab if fmt=='cabrillo' else 'zz'+cab,cabtxt,d['name'],'/'.join(d.get('modes',[])),st,d['id']))
rows.sort()
md='# Contest supportati da YA-CONTEST\n\nElenco generato da `tools_gen_contest_list.py` dai file in `data/contests/`.\n\n| Codice Cabrillo | Contest | Modi | Regole | File |\n|---|---|---|---|---|\n'+''.join(f'| {b} | {c} | {d} | {e} | `{f}.json` |\n' for a,b,c,d,e,f in rows)
open('docs/CONTEST.md','w').write(md); print(md)
