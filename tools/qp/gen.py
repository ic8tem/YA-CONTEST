import os
# Genera data/contests/QP_*.json e data/lists/qp_*.csv dalle configurazioni in cfg_*.py
import json, os, sys, glob, importlib.util, re
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
import os
# cartella di lavoro con i testi scaricati dai siti ufficiali (YA_QP_WORK per cambiarla)
QP = os.environ.get('YA_QP_WORK', os.path.join(os.path.dirname(os.path.abspath(__file__)), 'work'))
US = [l.split(';')[0] for l in open(f'{ROOT}/data/lists/us_states.csv') if re.match(r'^[A-Z]{2};', l)]
US50 = [s for s in US if s != 'DC']
VE13 = ['AB','BC','MB','NB','NL','NS','NT','NU','ON','PE','QC','SK','YT']
def rx(codes): return '^(' + '|'.join(sorted(set(codes), key=lambda c: (-len(c), c))) + ')$'
def F(id, kind, label, lst=None, opt=False):
    d = {'id': id, 'kind': kind, 'label': label}
    if lst: d['list'] = lst
    if opt: d['optional'] = True
    return d

def build(c):
    st = c['st']; lst = 'qp_' + st.lower()
    codes = [l.split(';')[0] for l in open(f"{QP}/lists/{st.lower()}.csv") if l.strip()]
    names = {l.split(';')[0]: l.split(';')[1].strip() for l in open(f"{QP}/lists/{st.lower()}.csv") if l.strip()}
    head = []
    if c.get('opName'): head.append('name')
    if c.get('rst', True): head.append('rst')
    if c.get('serial'): head.append('serial')
    sent_in = head + ['province']; sent_ve = head + ['state']; sent_dx = head + (['dxcc'] if c.get('dxSend') == 'dxcc' else [] if c.get('dxSend') == 'none' else ['text:DX'])
    rf = []
    if c.get('opName'): rf.append(F('name', 'text', 'Nome'))
    if c.get('rst', True): rf.append(F('rst', 'rst', 'RST'))
    if c.get('serial'): rf.append(F('nr', 'serial', 'Nr'))
    rf.append(F('qth', 'qth', c.get('qthLabel', 'Contea/Stato/DX'), lst))
    types = {
        'IN': {'field': 'qth', 'regex': rx(codes), 'myStates': c['inStates']},
        'W/VE': {'countries': c.get('wve', ['K', 'KH6', 'KL7', 'VE'])},
    }
    if c.get('mobSuffixes'): types['MOB'] = {'callSuffixes': c['mobSuffixes']}
    if c.get('clubCalls'): types['CLUB'] = {'callSuffixes': c['clubCalls']}
    pts = []
    if c.get('outOutZero', True): pts.append({'when': {'my': '!IN', 'his': '!IN'}, 'points': 0})
    pts += c['points']
    mults = [{'id': 'cty', 'label': c.get('cntyLabel', 'Contea'), 'source': 'rcvd:qth', 'per': c.get('per', 'contest'), 'when': ({'my': '!IN', 'his': 'IN'} if c.get('cntyOutOnly') else {'his': 'IN'})}]
    mults += c.get('inMults', [])
    for b in c.get('bonusStations', []):
        mults.append({'id': 'bonus_' + b['call'].lower().replace('/', '_'), 'label': 'Stazione bonus', 'source': 'call', 'per': b.get('per', 'contest'),
                      'regex': '^' + b['call'] + '$', 'bonusPoints': b['points'], 'bandWeight': {'*': 0}})
        if b.get('bands'): mults[-1]['when'] = {'band': b['bands']}
    d = {
        'id': c['id'], 'name': c['name'], 'cabrillo': c['cabrillo'], 'sponsor': c['sponsor'], 'rulesUrl': c['url'],
        'rulesVersion': c['ver'], 'when': c['when'], 'modes': c['modes'], 'bands': c['bands'], 'dupe': c.get('dupe', 'bandmode'),
        'stationTypes': types,
        'sent': {'IN': sent_in, 'W/VE': sent_ve, '*': sent_dx},
        'rcvd': {'*': rf},
        'points': pts,
    }
    if c.get('pointAdds'): d['pointAdds'] = c['pointAdds']
    d['mults'] = mults
    d['score'] = c.get('score', 'pointsTimesMultsPlusBonus' if c.get('bonusStations') else 'pointsTimesMults')
    if c.get('powerScoreFactor'): d['powerScoreFactor'] = c['powerScoreFactor']
    d['logFormat'] = 'cabrillo'
    d['notes'] = c['notes']
    if c.get('cabrilloModes'): d['cabrilloModes'] = c['cabrilloModes']
    with open(f"{ROOT}/data/contests/{c['id']}.json", 'w') as f: f.write(json.dumps(d, ensure_ascii=False, indent=1) + '\n')
    with open(f"{ROOT}/data/lists/{lst}.csv", 'w') as f:
        f.write(f"# {c['name']}: {len(codes)} {c.get('listWhat', 'contee')} con le sigle ufficiali ({c.get('listSrc', c['url'])}).\n")
        if c.get('listNote'): f.write('# ' + c['listNote'] + '\n')
        f.write('code;name\n')
        for k in codes: f.write(f'{k};{names[k]}\n')
    if c.get('count') and len(codes) != c['count']: print('ATTENZIONE', st, len(codes), '!=', c['count'])
    print(c['id'], len(codes))

sys.path.insert(0, os.path.dirname(__file__))
import cfgs
for c in cfgs.ALL:
    if len(sys.argv) < 2 or c['st'] in sys.argv[1:]: build(c)
