import re
ROOT = '/home/user/ya-contest'
US = [l.split(';')[0] for l in open(f'{ROOT}/data/lists/us_states.csv') if re.match(r'^[A-Z]{2};', l)]
US50 = [s for s in US if s != 'DC']
VE13 = ['AB','BC','MB','NB','NL','NS','NT','NU','ON','PE','QC','SK','YT']
SECT = [l.split(';')[0] for l in open(f'{ROOT}/data/lists/arrl_sections.csv') if re.match(r'^[A-Z]{2,3};', l)]
def rx(codes): return '^(' + '|'.join(sorted(set(codes), key=lambda c: (-len(c), c))) + ')$'
D = '2026-12-20'
HF6 = ['160', '80', '40', '20', '15', '10']
NOWARC = ['160', '80', '40', '20', '15', '10', '6', '2', '1.25m', '70cm']

def M(id, label, source, when, per='contest', regex=None, **kw):
    d = {'id': id, 'label': label, 'source': source, 'per': per, 'when': when}
    if regex: d['regex'] = regex
    d.update(kw); return d
def stMult(codes, per='contest', label='Stato/Prov.'):   # stati/province per le stazioni in-state
    return M('st', label, 'rcvd:qth', {'my': 'IN', 'his': 'W/VE&!IN'}, per, rx(codes))
def ownState(st, per='contest'):   # lo stato di casa conta con il primo QSO con una contea (cty "K" = valore unico)
    return M('home', 'Stato ' + st, 'dxcc', {'my': 'IN', 'his': 'IN'}, per)
def dxccMult(per='contest'): return M('dxcc', 'DXCC', 'dxcc', {'my': 'IN', 'his': '!W/VE&!IN'}, per)
def dxOne(per='contest'): return M('dx', 'DX', 'rcvd:qth', {'my': 'IN', 'his': '!W/VE&!IN'}, per, '^DX$')
def P(modes, pts, **w): d = {'mode': modes}; d.update(w); return {'when': d, 'points': pts}

ALL = []
ALL.append(dict(st='CA', cntyOutOnly=True, id='QP_CA', name='California QSO Party (CQP)', cabrillo='CA-QSO-PARTY', sponsor='NCCC (Northern California Contest Club)',
  url='https://cqp.org/Rules.html', ver=f'2026 (agg. 19-07-2026) · verificato sul regolamento ufficiale il {D}',
  when='primo sabato e domenica completi di ottobre, 16:00Z sabato – 22:00Z domenica (2026: 3–4 ottobre)',
  modes=['CW', 'SSB'], bands=HF6, inStates=['CA'], rst=False, serial=True, count=58,
  listSrc='https://cqp.org/cqp_multipliers.html',
  points=[P(['CW'], 3), P(['PH'], 3)],
  inMults=[stMult([s for s in US50 if s != 'CA'] + VE13), ownState('CA')],
  notes='Scambio: progressivo + contea a 4 lettere (stazioni CA), stato/provincia o "DX" (fuori CA). 3 punti per QSO in CW e in fonia; '
        'ogni stazione una volta per banda e modo. Fuori CA si lavorano solo stazioni CA (QSO tra non-CA: 0 punti). Moltiplicatori fuori CA: 58 contee '
        '(una volta sola). Stazioni CA: 50 stati (CA con la prima contea) + 13 province, al massimo 58 conteggiati (tetto non modellato); i DX valgono solo punti. '
        'Non modellati: mobili che cambiano contea (si rilavorano: qui risultano doppi) e stazioni su confine di contea (registrare un QSO per contea). '
        'Nome Cabrillo: nome standard WWROF, il regolamento non lo indica.'))
ALL.append(dict(st='FL', cntyOutOnly=True, id='QP_FL', name='Florida QSO Party', cabrillo='FL-QSO-PARTY', sponsor='Florida Contest Group',
  url='https://floridaqsoparty.org/rules/', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='ultimo sabato di aprile e domenica: 16:00Z–01:59Z e 12:00Z–21:59Z (2026: 25–26 aprile)',
  modes=['CW', 'SSB'], bands=['40', '20', '15', '10'], inStates=['FL'], rst=True, dxSend='dxcc', count=67,
  listSrc='https://floridaqsoparty.org/counties/counties-list/',
  points=[P(['CW'], 2), P(['PH'], 1)], per='mode',
  inMults=[stMult(US50 + ['DC'] + VE13, 'mode'), ownState('FL', 'mode'), dxccMult('mode')],
  powerScoreFactor={'QRP': 3, 'LOW': 2},
  notes='Scambio: RS(T) + contea a 3 lettere (FL), stato/provincia (W/VE, anche KH6/KL7), prefisso DXCC (DX, anche KP4; qui "I"). 1 punto in fonia, 2 in CW, '
        'per banda; niente digitali, niente 160/80 m. Moltiplicatori una volta per modo: fuori FL le 67 contee; stazioni FL 50 stati (FL compresa) + DC + 13 province + DXCC '
        '(+ regioni ITU dei /MM, non modellate). Fattore di potenza sul punteggio: ×3 fino a 5 W, ×2 fino a 100 W. Fuori FL si lavorano solo stazioni FL. '
        'Non modellati: mobili/expedition che cambiano contea (si rilavorano), confini di contea (un QSO per contea), stazioni 1×1 dello Spelling Bee.'))
ALL.append(dict(st='NE', cntyOutOnly=True, id='QP_NE', name='New England QSO Party (NEQP)', cabrillo='NEQP', sponsor='New England QSO Party',
  url='https://neqp.org/rules/', ver=f'2026 (agg. 27-04-2026) · verificato sul regolamento ufficiale il {D}',
  when='primo weekend completo di maggio: 20:00Z sabato – 05:00Z domenica e 13:00Z – 24:00Z domenica (2026: 2–3 maggio)',
  modes=['CW', 'SSB', 'RTTY'], bands=['80', '40', '20', '15', '10'], inStates=['CT', 'ME', 'MA', 'NH', 'RI', 'VT'], rst=True, count=68,
  listSrc='https://neqp.org/neqp-county-abbreviations/', listWhat='contee (CT: Regional Councils of Government)', cntyLabel='Contea NE',
  listNote='Sigla a 5 lettere: stato + contea (preferita dal regolamento); nel CT le contee sono sostituite dai COG dal 2024.',
  points=[P(['CW', 'DIG'], 2), P(['PH'], 1)],
  inMults=[stMult([s for s in US50 if s not in ('CT', 'ME', 'MA', 'NH', 'RI', 'VT')] + ['AB','BC','MB','NB','NL','LB','NS','NT','NU','ON','PE','QC','SK','YT'], label='Stato/Prov.'), dxccMult()],
  notes='Scambio: RST + stato/provincia (W/VE), "DX" (DX); le stazioni del New England inviano stato e contea (sigla a 5 lettere, es. MAESS). '
        '1 punto in fonia, 2 in CW e digitale; ogni stazione una volta per banda e modo. Fuori NE si lavorano solo stazioni NE; moltiplicatori le 68 contee (una volta sola). '
        'Stazioni NE: 50 stati (DC = MD), 14 province (VO1 e VO2 separate) e DXCC: gli stati del New England lavorati come contee non sono contati come stati (non modellato). '
        'Non modellati: mobili che cambiano contea (si rilavorano) e confini di contea (due QSO). Nome Cabrillo: nome standard WWROF.'))
ALL.append(dict(st='MI', id='QP_MI', name='Michigan QSO Party (MiQP)', cabrillo='MI-QSO-PARTY', sponsor='Mad River Radio Club',
  url='https://miqp.org/index.php/rules/', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='sabato del terzo weekend completo di aprile, 16:00Z – 04:00Z (2027: 17 aprile)',
  modes=['CW', 'SSB'], bands=['80', '40', '20', '15', '10'], inStates=['MI'], rst=True, count=83,
  listSrc='https://miqp.org/index.php/official-list-of-mults/',
  points=[P(['CW'], 2), P(['PH'], 1)], per='mode',
  inMults=[stMult([s for s in US50 if s != 'MI'] + ['DC'] + VE13, 'mode'), dxOne('mode')],
  notes='Scambio: RST + contea (MI), stato/provincia (W/VE, anche KH6/KL7), "DX" (fuori USA/Canada, anche KP2/KP4). 1 punto in SSB, 2 in CW; '
        'ogni stazione una volta per banda e modo. Fuori MI si lavorano solo stazioni MI; moltiplicatori le 83 contee, una volta per modo (CW e SSB separati). '
        'Stazioni MI: 83 contee + 49 stati + DC + 13 province + "DX" (uno), per modo. Non modellati: mobili/rover che cambiano contea (si rilavorano). '
        'Nome Cabrillo: nome standard WWROF, il regolamento non lo indica.'))
ALL.append(dict(st='OH', id='QP_OH', name='Ohio QSO Party (OhQP)', cabrillo='OH-QSO-PARTY', sponsor='Mad River Radio Club',
  url='https://www.ohqp.org/index.php/rules/', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='quarto sabato di agosto, 16:00Z – 04:00Z (2027: 28 agosto)',
  modes=['CW', 'SSB'], bands=HF6, inStates=['OH'], rst=True, count=88,
  listSrc='https://www.ohqp.org/index.php/official-list-of-mults-for-non-ohio-stations/',
  points=[P(['CW'], 2), P(['PH'], 1)], per='mode',
  inMults=[stMult([s for s in US50 if s != 'OH'] + ['DC', 'NL', 'PE', 'NS', 'NB', 'QC', 'ON', 'MB', 'SK', 'AB', 'BC', 'NT'], 'mode'), dxOne('mode')],
  notes='Scambio: RST + contea (OH), stato/provincia (W/VE, anche KH6/KL7), "DX". 1 punto in SSB, 2 in CW; ogni stazione una volta per banda e modo '
        '(al massimo 12 QSO). Fuori OH si lavorano solo stazioni OH; moltiplicatori le 88 contee, una volta per modo. Stazioni OH: 49 stati + DC + 11 province '
        '(NL, PE, NS, NB, VE2–VE7, NT) + 88 contee + "DX", per modo. Non modellati: mobili/rover che cambiano contea. Log Cabrillo (campi: freq, modo CW/PH, '
        'data, ora, call, RST, QTH, call, RST, QTH) entro 7 giorni. Nome Cabrillo: nome standard WWROF, il regolamento non lo indica.'))
ALL.append(dict(st='NY', id='QP_NY', name='New York QSO Party (NYQP)', cabrillo='NY-QSO-PARTY', sponsor='New York QSO Party',
  url='https://nyqp.org/wordpress/wp-content/uploads/2026/09/2026-New-York-QSO-Party-Rules-v1.1-2026-09-25.pdf', ver=f'2026 v1.1 (25-09-2026) · verificato sul regolamento ufficiale il {D}',
  when='terzo sabato di ottobre, 14:00Z – 01:59Z (2026: 17 ottobre)',
  modes=['CW', 'SSB', 'RTTY'], bands=NOWARC, inStates=['NY'], rst=True, count=62,
  listSrc='regolamento NYQP 2026, "New York County List"',
  points=[P(['CW'], 2), P(['PH'], 1), P(['DIG'], 3)],
  inMults=[stMult([s for s in US50 if s != 'NY'] + VE13), ownState('NY')],
  notes='Scambio: RST + contea a 3 lettere (NY), stato/provincia (W/VE), "DX". 1 punto in fonia, 2 in CW, 3 in RTTY/digitale (tutti i digitali sono un modo); '
        'ogni stazione una volta per banda e modo. Tutte le bande FCC tranne 30, 17 e 12 m (qui fino ai 70 cm). Fuori NY: moltiplicatori le 62 contee (una volta sola). '
        'Stazioni NY: 50 stati (NY con la prima contea) + 62 contee + 13 province, massimo 125; i DX valgono solo punti. Non modellati: mobili/portatili che '
        'cambiano contea (si rilavorano), confini di contea (es. "DUT/PUT": due QSO).'))
ALL.append(dict(st='TN', id='QP_TN', name='Tennessee QSO Party', cabrillo='TN-QSO-PARTY', sponsor='Tennessee Contest Group',
  url='https://tnqp.org/wp-content/uploads/2026/08/Tennessee-QSO-Party-2026-Rules.pdf', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='primo weekend di settembre (domenica del Labor Day), 17:00Z domenica – 03:00Z lunedì (2026: 6–7 settembre)',
  modes=['CW', 'SSB', 'RTTY'], bands=NOWARC, inStates=['TN'], rst=True, dxSend='dxcc', count=95,
  listSrc='regolamento TNQP 2026, "List of Tennessee Counties and Abbreviations"',
  points=[P(['CW', 'PH', 'DIG'], 3)], per='band',
  inMults=[stMult([s for s in US50 if s != 'TN'] + VE13, 'band'), dxccMult('band')],
  bonusStations=[dict(call='K4TCG', points=100, per='bandmode')],
  notes='Scambio: RS(T) + contea (TN), stato, provincia o entità DXCC. 3 punti per QSO in ogni modo; CW, fonia e digitale contano separatamente su ogni banda. '
        'Tutte le bande tranne 60, 30, 17 e 12 m (qui fino ai 70 cm). Moltiplicatori per banda: fuori TN le 95 contee; stazioni TN contee + 49 stati (DC = MD) + 13 province '
        '+ DXCC. Bonus 100 punti per ogni QSO (banda/modo) con K4TCG, aggiunti dopo i moltiplicatori. Non modellati: mobili/rover che cambiano contea, confini di contea, '
        'bonus e moltiplicatore delle contee attivate da mobili/rover. Nome Cabrillo: nome standard WWROF.'))
ALL.append(dict(st='TX', id='QP_TX', name='Texas QSO Party', cabrillo='TX-QSO-PARTY', sponsor='Texas DX Society',
  url='https://txqp.net/?page_id=23', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='terzo weekend di settembre: 14:00Z sabato – 02:00Z domenica e 14:00Z – 20:00Z domenica',
  modes=['CW', 'SSB', 'RTTY'], bands=NOWARC, inStates=['TX'], rst=True, dxSend='dxcc', count=254,
  listSrc='https://txqp.net/?page_id=90',
  points=[P(['CW', 'DIG'], 3), P(['PH'], 2)],
  inMults=[stMult([s for s in US50 if s != 'TX'] + VE13), dxccMult()],
  notes='Scambio: RS(T) + contea a 4 lettere (TX), stato/provincia/regione marittima (fuori TX), prefisso del paese (DX; qui "I"). 2 punti in fonia, 3 in CW e digitale; '
        'ogni stazione una volta per banda e modo (i digitali sono un solo modo). Tutte le bande tranne 60, 30, 17 e 12 m (qui fino ai 70 cm). Fuori TX: moltiplicatori '
        'le 254 contee, una volta sola. Stazioni TX: stati (TX esclusa, DC = MD) + contee + 13 province + DXCC (esclusi USA, Canada, AK, HI). '
        'Non modellati: bonus di 500 punti per ogni mobile TX lavorato in 5 contee diverse, mobili che cambiano contea (si rilavorano), confini di contea (un QSO per contea). '
        'Log solo via web su txqp.contesting.com entro due settimane. Nome Cabrillo: nome standard WWROF.'))
ALL.append(dict(st='PA', id='QP_PA', name='Pennsylvania QSO Party', cabrillo='PA-QSO-PARTY', sponsor='PA QSO Party Association',
  url='https://www.paqso.org/files/PAQSO_Rules.pdf', ver=f'2026 (rev. 20-09-2026) · verificato sul regolamento ufficiale il {D}',
  when='secondo weekend completo di ottobre: 16:00Z sabato – 04:00Z domenica e 13:00Z – 22:00Z domenica (2026: 10–11 ottobre)',
  modes=['CW', 'SSB'], bands=NOWARC, inStates=['PA', 'EPA', 'WPA'], rst=False, serial=True, count=67,
  listSrc='https://www.paqso.org/files/PA_QSO_County_Abbreviations.pdf',
  points=[P(['CW'], 2), P(['PH'], 1)],
  inMults=[M('st', 'Sezione ARRL/RAC', 'rcvd:qth', {'my': 'IN', 'his': 'W/VE&!IN'}, 'contest', rx(SECT)), ownState('PA'), dxOne()],
  bonusStations=[dict(call='K3ZMC', points=200, per='bandmode')],
  powerScoreFactor={'QRP': 2},
  notes='Scambio: progressivo + contea (PA), sezione ARRL o RAC (W/VE, non lo stato), "DX". 1 punto in fonia, 2 in CW; ogni stazione una volta per banda e modo. '
        'Tutte le bande tranne 60, 30, 17 e 12 m (qui fino ai 70 cm). Moltiplicatori una volta sola: fuori PA le 67 contee; stazioni PA sezioni ARRL + sezioni RAC + contee + 1 DX '
        '(EPA/WPA sono aggiunte dagli organizzatori: qui la "sezione" PA conta con la prima contea). Punteggio = punti × moltiplicatori + bonus: stazione bonus 2026 K3ZMC '
        '200 punti per QSO valido (qui per banda e modo). QRP: punti ×2 solo nelle categorie QRP (qui fattore 2 con potenza ≤ 5 W). Non modellati: bonus 500 punti dei '
        'mobili/rover PA, mobili/rover che cambiano contea, stazioni su confine (es. "CAR/LEH": un QSO per contea). Nome Cabrillo: nome standard WWROF. '
        'La stazione bonus cambia ogni anno: aggiornare la regola "bonus_k3zmc".'))
def windowBonus(bands, utc, pts=1):
    b = lambda w: {'id': 'bonusOra', 'label': 'Bonus orario', 'source': 'call', 'per': 'bandmode', 'when': dict(w, band=bands, utc=utc), 'bonusPoints': pts, 'bandWeight': {'*': 0}}
    return [b({'his': 'IN'}), b({'my': 'IN'})]
ALL.append(dict(st='MO', id='QP_MO', name='Missouri QSO Party (MOQP)', cabrillo='MO-QSO-PARTY', sponsor='BEARS-St. Louis (Boeing Employees ARS)',
  url='https://www.w0ma.org/mo_qso_party/results/thisyear/moqp-2026-rules-final.pdf', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='aprile (2026: 11–12 aprile per la Pasqua): 14:00Z sabato – 04:00Z domenica e 14:00Z – 20:00Z domenica',
  modes=['CW', 'SSB', 'RTTY'], bands=['160', '80', '40', '20', '15', '10', '6', '2', '1.25m', '70cm'], inStates=['MO'], rst=True, count=115,
  listSrc='regolamento MOQP 2026, "Table 1: Missouri County List"',
  points=[P(['CW', 'DIG'], 2), P(['PH'], 1)],
  inMults=[stMult([s for s in US50 if s != 'MO'] + VE13), dxOne()] + windowBonus(['80', '40'], '14:00-19:59'),
  bonusStations=[dict(call='W0MA', points=100), dict(call='K0GQ', points=100)],
  notes='Scambio: RST + contea a 3 lettere (MO), stato/provincia (W/VE), "DX". 1 punto in fonia, 2 in CW e digitale (un solo QSO digitale per banda; FT4/FT8 non '
        'ammessi). Fuori MO: moltiplicatori le 115 contee, una volta sola. Stazioni MO: contee + 49 stati + 13 province + 1 se si lavora almeno un DX. '
        'Punteggio = punti × moltiplicatori + bonus: 100 punti una volta per W0MA e per K0GQ; +1 punto per ogni QSO valido su 80/40 m tra le 14:00 e le 20:00Z '
        '(massimo 250, tetto non modellato); +100 per il log Cabrillo elettronico (non modellato). Non modellati: mobili/portatili che cambiano contea (si rilavorano), '
        'confini di contea, moltiplicatore delle contee attivate da mobili con 50 QSO. Nome Cabrillo: nome standard WWROF.'))
ALL.append(dict(st='WV', id='QP_WV', name='West Virginia QSO Party', cabrillo='WV-QSO-PARTY', sponsor='West Virginia State Amateur Radio Council',
  url='https://www.qsl.net/wvqp/2026rules.pdf', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='sabato 20 giugno o il sabato precedente, 16:00Z – 04:00Z (2026: 20 giugno)',
  modes=['CW', 'SSB', 'RTTY'], bands=['80', '40', '20', '15', '10'], inStates=['WV'], rst=True, dxSend='dxcc', count=55,
  listSrc='https://www.qsl.net/wvqp/counties list with abbreviations.pdf',
  points=[P(['CW', 'DIG'], 2), P(['PH'], 1)],
  inMults=[stMult([s for s in US50 if s != 'WV'] + VE13), ownState('WV'), dxccMult()],
  bonusStations=[dict(call='W8WVA', points=100, per='bandmode')],
  notes='Scambio: RST + contea a 3 lettere (WV), stato/provincia/paese DXCC (gli altri; qui "I"). 1 punto in fonia, 2 in CW e digitale; CW, fonia e digitale contano '
        'separatamente su ogni banda. 80–10 m senza WARC. Fuori WV: moltiplicatori le 55 contee (una volta sola). Stazioni WV: contee + 50 stati (WV con la prima contea, '
        'DC = MD) + 13 province + DXCC. Punteggio = punti × moltiplicatori + 100 punti per ogni QSO con W8WVA (una volta per banda e modo). '
        'Il regolamento non dice esplicitamente che i QSO tra stazioni fuori WV non valgono: qui valgono 0 (DA VERIFICARE). Non modellati: mobili che cambiano contea, '
        'confini di contea (2 QSO e 2 moltiplicatori), bonus di 100 punti per contea dei mobili WV. Il nome Cabrillo non è indicato: nome standard WWROF.'))
ALL.append(dict(st='CO', id='QP_CO', name='Colorado QSO Party (COQP)', cabrillo='CO-QSO-PARTY', sponsor='Pikes Peak Radio Amateur Association (PPRAA)',
  url='https://ppraa.org/downloads/coqp/COQP%20Rules.pdf', ver=f'Rev 18-1 (17-07-2018), regolamento pubblicato sul sito nel 2026 · verificato il {D}',
  when='sabato del weekend del Labor Day (inizio settembre), 13:00Z – 04:00Z',
  modes=['CW', 'SSB', 'RTTY'], bands=NOWARC, inStates=['CO'], opName=True, rst=False, dxSend='dxcc', count=64,
  listSrc='https://ppraa.org/downloads/coqp/CO%20Counties%202-2.pdf (Rev 2-2)',
  points=[P(['CW', 'DIG'], 4, his='!W/VE&!IN'), P(['PH'], 2, his='!W/VE&!IN'), P(['CW', 'DIG'], 2), P(['PH'], 1)], per='mode',
  inMults=[stMult([s for s in US50 if s != 'CO'] + ['DC'] + VE13, 'mode'), ownState('CO', 'mode'), dxccMult('mode')],
  bonusStations=[dict(call='AF0S', points=500, per='bandmode'), dict(call='WA0VTU', points=500, per='bandmode')],
  powerScoreFactor={'QRP': 3, 'LOW': 2},
  notes='Scambio: nome + contea a 3 lettere (CO), nome + stato/provincia (W/VE, anche KH6/KL7), nome + prefisso DXCC (DX; qui "I"); senza RST. '
        '1 punto in fonia, 2 in CW e digitale; QSO con stazioni DXCC fuori USA/Canada 2 e 4 punti. Tutte le bande tranne le WARC. '
        'Moltiplicatori una volta per modo: fuori CO le 64 contee; stazioni CO contee + 50 stati (CO con la prima contea) + DC + 13 province + DXCC (+ regioni ITU dei /MM, '
        'non modellate). Fattore di potenza: ×3 fino a 5 W, ×2 fino a 150 W (qui fino a 100 W: tra 100 e 150 W va corretto a mano). Bonus 500 punti per QSO con AF0S e WA0VTU '
        '(qui per banda e modo). Non modellati: punteggio "mixed" come somma dei punteggi per modo, bonus 1000 punti per contea dei mobili/portatili, mobili che cambiano '
        'contea, confini di contea. Il regolamento sul sito è la Rev 18-1 del 2018 (DA VERIFICARE per l’anno in corso); nome Cabrillo non indicato: nome standard WWROF.'))
ALL.append(dict(st='BC', id='QP_BC', name='British Columbia QSO Party (BCQP)', cabrillo='BC-QSO-PARTY', sponsor='Orca DX and Contest Club',
  url='https://orcadxcc.org/bcqp_rules.html', ver=f'2027 (agg. 05-02-2026) · verificato sul regolamento ufficiale il {D}',
  when='primo weekend di febbraio: 16:00Z sabato – 03:59Z domenica e 16:00Z – 23:59Z domenica (2027: 6–7 febbraio)',
  modes=['CW', 'SSB'], bands=HF6, inStates=['BC'], rst=True, count=43, cntyLabel='Distretto BC', qthLabel='Distretto/Stato/Prov./DX',
  listSrc='https://orcadxcc.org/bcqp_districts.html', listWhat='distretti elettorali federali (in vigore dal 2025)',
  points=[P(['CW'], 4), P(['PH'], 2)], per='bandmode',
  inMults=[stMult(US50 + [s for s in VE13 if s != 'BC'], 'bandmode'), ownState('BC', 'bandmode')],
  bonusStations=[dict(call='VA7ODX', points=20, per='bandmode')],
  notes='Scambio: RS(T) + distretto elettorale federale a 3 lettere (BC), stato/provincia (W/VE, KH6 e KL7 come stati) o "DX". 2 punti in fonia, 4 in CW; '
        'ogni stazione una volta per banda e modo. Fuori BC si lavorano solo stazioni BC; moltiplicatori i 43 distretti, una volta per banda e modo. '
        'Stazioni BC: distretti + 13 province (BC con il primo distretto) + 50 stati (DC con MD), per banda e modo. Bonus 20 punti per ogni QSO con VA7ODX, '
        'aggiunti dopo i moltiplicatori. Log Cabrillo BC-QSO-PARTY entro 14 giorni su bcqp.contesting.com.'))
ALL.append(dict(st='CP', cntyOutOnly=True, id='QP_CP', name='Canadian Prairies QSO Party (CPQP)', cabrillo='CP-QSO-PARTY', sponsor='Canadian Prairies QSO Party (cpqp.ve6hams.ca)',
  url='https://cpqp.ve6hams.ca/rules-2/', ver=f'2026 (agg. 08-03-2026) · verificato sul regolamento ufficiale il {D}',
  when='maggio, 17:00Z sabato – 03:00Z domenica (2026: 9–10 maggio)',
  modes=['CW', 'SSB'], bands=['40', '20', '15', '10'], inStates=['AB', 'SK', 'MB'], wve=['K', 'KH6', 'KL7', 'VE'], rst=True, count=65,
  cntyLabel='Distretto', qthLabel='Distretto/Stato/Prov./DX',
  listSrc='https://cpqp.ve6hams.ca/multipliers/ (tabella "Federal Electoral District 2023")', listWhat='distretti elettorali federali di AB, SK e MB',
  listNote='Il regolamento parla ancora di 62 distretti (14+14+34): la tabella aggiornata dei moltiplicatori ne elenca 65 (AB 37, SK 14, MB 14).',
  points=[P(['CW', 'PH'], 1)], per='band',
  inMults=[stMult(US50 + [s for s in VE13 if s not in ('AB', 'SK', 'MB')], 'band'), ownState('AB/SK/MB', 'band')],
  notes='Scambio: RS(T) + distretto elettorale federale a 3 lettere (VE4/VE5/VE6), stato/provincia o "DX" (gli altri). 1 punto per QSO in CW o SSB; '
        'ogni stazione una volta per banda e modo. I QSO tra stazioni fuori dalle province delle praterie non valgono. Moltiplicatori per banda: fuori CP i distretti '
        '(65 nella tabella attuale); stazioni CP 50 stati + 13 province (AB, SK e MB con il primo distretto di quella provincia: qui una sola provincia "di casa" '
        'per banda, approssimazione). I DX valgono solo punti. Non modellati: rover che cambiano distretto (si rilavorano), linee di distretto. '
        'Nome Cabrillo non indicato nel regolamento: CP-QSO-PARTY (DA VERIFICARE).'))
ALL.append(dict(st='HI', id='QP_HI', name="Hawai'i QSO Party (HQP)", cabrillo='HI-QSO-PARTY', sponsor='Hawaii QSO Party',
  url='https://www.hawaiiqsoparty.org/rules-page/', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='fine agosto, 36 ore: 16:00Z sabato – 03:59Z lunedì (2026: 21–23 agosto; 2027: 21–22 agosto)',
  modes=['CW', 'SSB', 'RTTY', 'FT8', 'FT4'], bands=HF6, inStates=['HI'], rst=True, count=14, cntyLabel='Distretto HI', qthLabel='Distretto/Stato/Prov./DX',
  listSrc='https://www.hawaiiqsoparty.org/mult-map/ (mappa dei moltiplicatori)', listWhat='distretti',
  points=[P(['CW', 'DIG'], 3), P(['PH'], 2)], per='band',
  cntyOutOnly=True, inMults=[M('ctyIn', 'Distretto HI', 'rcvd:qth', {'my': 'IN', 'his': 'IN'}, 'contest'), stMult(US + VE13), dxccMult()],
  notes='Scambio: rapporto + distretto a 3 lettere (HI), stato/provincia (W/VE), "DX"; in FT8/FT4 si può passare il quadrato a 4 caratteri (gli organizzatori '
        'ricavano il moltiplicatore dal nominativo: non modellato). 2 punti in SSB, 3 in CW e digitale; ogni stazione una volta per banda e modo (CW, SSB, digitale). '
        'Fuori HI si lavorano solo stazioni HI; moltiplicatori i 14 distretti per banda (massimo 84). Stazioni HI: distretti + stati (con DC) + province + DXCC, '
        'una volta sola. Non modellati: stazioni che cambiano distretto (es. AH7RF/KOH), '
        'confini di distretto (due QSO).'))
ALL.append(dict(st='LA', id='QP_LA', name='Louisiana QSO Party (LAQP)', cabrillo='LA-QSO-PARTY', sponsor='Louisiana Contest Club',
  url='https://laqp.louisianacontestclub.org/laqso-rules-htm/', ver=f'regolamento pubblicato (date dell\u2019edizione 2025) · verificato il {D}',
  when='inizio aprile, 14:00Z sabato – 02:00Z domenica (2025: 5–6 aprile)',
  modes=['CW', 'SSB', 'RTTY'], bands=['160', '80', '40', '20', '15', '10', '6', '2'], inStates=['LA'], rst=True, count=64, cntyLabel='Parrocchia',
  listSrc='https://laqp.louisianacontestclub.org/la-parish-abbreviations/', listWhat='parrocchie (parishes)', qthLabel='Parrocchia/Stato/DX',
  points=[P(['CW', 'DIG'], 4), P(['PH'], 2)], per='bandmode',
  inMults=[stMult([s for s in US50 if s != 'LA'] + VE13, 'bandmode'), dxccMult('bandmode')],
  bonusStations=[dict(call='N5LCC', points=100)],
  notes='Scambio: RS(T) + parrocchia (LA), stato/provincia/paese (gli altri; qui "I" non è previsto: si invia il paese). 2 punti in fonia, 4 in CW e digitale. '
        'Fuori LA si lavorano solo stazioni LA; moltiplicatori le 64 parrocchie per banda e modo. Stazioni LA: parrocchie + stati (LA esclusa) + 13 province + DXCC, '
        'per banda e modo. Bonus 100 punti una volta sola per N5LCC. Approssimazione: CW e digitale sono lo stesso "modo" (un solo QSO e un solo moltiplicatore per banda), '
        'qui sono separati. Non modellati: rover che cambiano parrocchia, linee di parrocchia, 50 punti per parrocchia dei rover. Il regolamento in linea riporta ancora le date '
        'del 2025 (DA VERIFICARE per l\u2019anno in corso). Nome Cabrillo non indicato: nome standard WWROF.'))
ALL.append(dict(st='WI', id='QP_WI', name='Wisconsin QSO Party (WIQP)', cabrillo='WI-QSO-PARTY', sponsor='West Allis Radio Amateur Club (WARAC)',
  url='https://warac.org/wqp/wiqp_rules.htm', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='metà marzo, domenica 18:00Z – 01:00Z (2026: 15 marzo)',
  modes=['CW', 'SSB', 'RTTY'], bands=NOWARC, inStates=['WI'], rst=False, count=72,
  listSrc='https://warac.org/wqp/wiqp_mults.htm',
  points=[P(['CW', 'DIG'], 2), P(['PH'], 1)],
  inMults=[stMult([s for s in US50 if s != 'WI'] + VE13), ownState('WI')],
  bonusStations=[dict(call='W9FK', points=100, per='bandmode', bands=['160', '80', '40', '20', '15', '10'])],
  powerScoreFactor={'QRP': 2, 'LOW': 1.5},
  notes='Scambio: contea a 3 lettere (WI), stato/provincia/paese ("DX" nel formato Cabrillo del WIQP); niente RST. 1 punto in fonia, 2 in CW e digitale '
        '(RTTY, PSK, Olivia, Hell; niente FT8/FT4); ogni stazione una volta per banda e modo, un solo modo digitale per banda. Fuori WI si lavorano solo stazioni WI; '
        'moltiplicatori le 72 contee, una volta sola. Stazioni WI: contee + 50 stati (WI compreso, con la prima contea) + 13 province; i DX valgono solo punti. '
        'Fattore di potenza: ×2 sotto 5 W, ×1,5 fino a 100 W. Bonus 100 punti per ogni QSO con W9FK per banda e modo sotto i 50 MHz. Non modellati: mobili/portatili '
        'che cambiano contea, bonus 500 punti per contea dei mobili WI. Log entro due settimane a wiqp-logs@warac.org.'))
ALL.append(dict(st='NC', id='QP_NC', name='North Carolina QSO Party (NCQP)', cabrillo='NC-QSO-PARTY', sponsor='North Carolina QSO Party Committee (RARS)',
  url='https://ncqsoparty.org/rules/', ver=f'2027 (agg. 07-11-2026) · verificato sul regolamento ufficiale il {D}',
  when='ultima domenica di febbraio, 15:00Z – 01:00Z (2027: 28 febbraio)',
  modes=['CW', 'SSB', 'RTTY'], bands=['80', '40', '20', '15', '10', '6', '2'], inStates=['NC'], rst=False, count=100,
  listSrc='https://ncqsoparty.org/wp-content/uploads/2022/11/NCQP_Abbreviations_221121.pdf (21-11-2022)',
  listNote='La sigla sono le lettere maiuscole del nome nell\u2019elenco ufficiale (es. DaViDson = DVD, GRahaM = GRM, PErQuimans = PEQ, WiLKes = WLK).',
  points=[P(['CW'], 3), P(['PH'], 2), P(['DIG'], 5)],
  inMults=[stMult([s for s in US50 if s != 'NC'] + ['DC'] + VE13), dxOne()],
  bonusStations=[dict(call=c, points=50) for c in ['N4H', 'N4I', 'N4K', 'N4E', 'N4N', 'N4C']],
  notes='Scambio: contea (NC), stato/provincia o "DX" (gli altri); il rapporto è facoltativo. 2 punti in fonia, 3 in CW, 5 in digitale (FT8/FT4 esclusi: hanno '
        'una gara a parte, il Weak Signal Showcase); ogni stazione una volta per banda e modo. 80–10 m, 6 e 2 m (niente 160 e WARC). Fuori NC si lavorano solo '
        'stazioni NC; moltiplicatori le 100 contee, una volta sola. Stazioni NC: contee + 49 stati + DC + 13 province + 1 DX (la propria contea conta anche senza QSO: '
        'non modellato). Bonus dopo i moltiplicatori: 50 punti per ciascuna stazione 1×1 dello "Spelling Bee" 2027 (N4H, N4I, N4K, N4E, N4N, N4C), +200 per tutte e sei '
        '(non modellato); 100 punti per contea dei mobili/portatili NC (non modellato). Non modellati: mobili/portatili che cambiano contea, confini di contea. '
        'Le stazioni 1×1 cambiano ogni anno: aggiornare le regole "bonus_*". Nome Cabrillo non indicato: nome standard WWROF.'))
ALL.append(dict(st='IA', id='QP_IA', name='Iowa QSO Party (IAQP)', cabrillo='IAQP', sponsor='Story County Amateur Radio Club (W0YL)',
  url='https://w0yl.com/IAQP', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='terzo sabato di settembre, 14:00Z – 02:00Z (2026: 19 settembre; 2027: 18 settembre)',
  modes=['CW', 'SSB', 'RTTY'], bands=NOWARC, inStates=['IA'], rst=True, count=99,
  listSrc='https://w0yl.com/wp-content/uploads/IAQP-County-List-2018-06-08.pdf (08-06-2018)',
  points=[P(['CW', 'DIG'], 2), P(['PH'], 1)],
  inMults=[stMult([s for s in US50 if s != 'IA'] + VE13), ownState('IA')],
  notes='Scambio: RS(T) + contea a 3 lettere (IA), stato/provincia (W/VE), "DX". 1 punto in fonia, 2 in CW e digitale (FT8/FT4 non ammessi: non passano lo scambio); '
        'ogni stazione una volta per banda e modo. Tutte le bande tranne 60, 30, 17 e 12 m (qui fino ai 70 cm). Moltiplicatori una volta sola: fuori IA le 99 contee; '
        'stazioni IA contee + stati (IA compreso) + province; i DX valgono solo punti. Il regolamento non dice esplicitamente che i QSO tra stazioni fuori IA non valgono: '
        'qui valgono 0 (DA VERIFICARE). Non modellati: mobili/rover che cambiano contea (si rilavorano). Nome Cabrillo IAQP dal modello Cabrillo degli organizzatori (iaqp-cab-tpl-2021-05-19.txt).'))
ALL.append(dict(st='VA', id='QP_VA', name='Virginia QSO Party (VQP)', cabrillo='VA-QSO-PARTY', sponsor='Sterling Park Amateur Radio Club (SPARC)',
  url='https://www.qsl.net/sterling/VA_QSO_Party/2027_VQP/2027_VAQP_Rules.pdf', ver=f'2027 · verificato sul regolamento ufficiale il {D}',
  when='terzo weekend di marzo: 14:00Z sabato – 04:00Z domenica e 12:00Z – 24:00Z domenica (2027: 20–21 marzo)',
  modes=['CW', 'SSB', 'RTTY'], bands=NOWARC, inStates=['VA'], mobSuffixes=['/M', '/R', '/E'], rst=False, serial=True, count=133, cntyLabel='Contea/città VA', qthLabel='Contea/città/Stato/DX',
  listSrc='https://www.qsl.net/sterling/VA_QSO_Party/2024_VQP/VQP_Counties&Cities.pdf (situazione 2017)', listWhat='contee e città indipendenti (95 + 38)',
  points=[P(['CW', 'PH', 'DIG'], 3, his='IN&MOB'), P(['CW', 'DIG'], 2), P(['PH'], 1)],
  inMults=[stMult([s for s in US50 if s != 'VA'] + VE13), dxccMult()],
  notes='Scambio: progressivo + contea o città indipendente a 3 lettere (VA), stato/provincia o "DX" (gli altri). 1 punto in fonia, 2 in CW e digitale, 3 con i '
        'mobili/expedition/rover VA (riconosciuti qui dal suffisso /M, /R o /E del nominativo: il regolamento chiede "il suffisso appropriato" senza elencarlo, DA VERIFICARE). '
        'Ogni stazione fissa una volta per banda e modo. Fuori VA si lavorano solo stazioni VA; moltiplicatori le 95 contee e 38 città indipendenti, una volta sola. '
        'Stazioni VA: contee e città + stati (VA esclusa) + province + entità DXCC. Non modellati: mobili/rover/expedition che cambiano contea (si rilavorano), '
        'bonus 100 punti per contea dei mobili VA, moltiplicatore delle contee attivate con 10 stazioni. Nome Cabrillo non indicato: nome standard WWROF.'))
ALL.append(dict(st='VT', id='QP_VT', name='Vermont QSO Party', cabrillo='VT-QSO-PARTY', sponsor='Radio Amateurs of Northern Vermont (RANV)',
  url='https://www.ranv.org/vtqso.html', ver=f'2027 (pagina del 30-10-2026 e regolamento vtqso.doc) · verificato il {D}',
  when='primo weekend completo di febbraio, 48 ore: 00:00Z sabato – 24:00Z domenica (2027: 6–7 febbraio)',
  modes=['CW', 'SSB', 'RTTY', 'FT8', 'FT4'], bands=['160', '80', '40', '20', '15', '10', '6', '2'], inStates=['VT'], rst=True, dxSend='none', count=14,
  listSrc='https://www.ranv.org/vtqso.html ("Vermont Counties")',
  listNote='Attenzione: WiNdHam = WNH, WiNdSor = WNS.',
  points=[P(['CW'], 3), P(['DIG'], 2), P(['PH'], 1)], per='mode',
  inMults=[stMult(US50 + VE13, 'mode'), dxccMult('mode'),
           M('club', 'Stazione club', 'call', {'his': 'IN'}, 'mode', '^W1NVT$')],
  powerScoreFactor={'QRP': 2, 'LOW': 1.5},
  notes='Scambio: RST + contea a 3 lettere (VT), RST + stato/provincia (W/VE), solo RST (DX). 1 punto in fonia, 2 in RTTY e nei modi WSJT (FT8/FT4: un solo modo, '
        'si scambia il quadrato), 3 in CW. Fuori VT si lavorano solo stazioni VT; moltiplicatori una volta per modo: le 14 contee + la stazione club 2027 W1NVT '
        '(+ quadrati VT in FT8/FT4, massimo 5: non modellati). Stazioni VT: 50 stati + 13 province + DXCC + contee + W1NVT, per modo (+ quadrati FT8/FT4 diviso 3: '
        'non modellati). Fattore di potenza: ×2 sotto 5 W, ×1,5 fino a 150 W (qui fino a 100 W). Non modellati: mobili su confine di contea (due QSO). '
        'Log Cabrillo (FT8/FT4 in ADIF) su vtqp.contesting.com entro 2 settimane. Nome Cabrillo non indicato: nome standard WWROF.'))
ALL.append(dict(st='ID', id='QP_ID', name='Idaho QSO Party (IDQP)', cabrillo='ID-QSO-PARTY', sponsor='Idaho QSO Party',
  url='https://www.idahoqsoparty.org/rules.htm', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='secondo weekend completo di marzo: 16:00Z sabato – 03:59Z domenica e 14:00Z – 01:59Z lunedì',
  modes=['CW', 'SSB', 'RTTY'], bands=HF6, inStates=['ID'], rst=False, dxSend='dxcc', count=44, cntyOutOnly=True,
  listSrc='https://www.idahoqsoparty.org/MAPcountylist.htm',
  points=[P(['CW', 'DIG'], 2), P(['PH'], 1)], per='mode',
  inMults=[stMult([s for s in US50 if s != 'ID'] + VE13, 'mode'), ownState('ID', 'mode'), dxccMult('mode')],
  notes='Scambio: contea a 3 lettere (ID), stato/provincia (W/VE, anche KH6/KL7), prefisso DXCC (DX; qui "I"); l\u2019RST non fa più parte dello scambio. '
        '1 punto in fonia, 2 in CW e digitale (niente FT8); ogni stazione una volta per banda e modo. 160–10 m senza WARC. Fuori ID: moltiplicatori le 44 contee, '
        'una volta per modo. Stazioni ID: stati (ID compreso) + province + DXCC, una volta per modo (le contee non contano). Il regolamento dice anche che "tutti i QSO QRP '
        'valgono 5 punti" e parla di un "Mode multiplier" senza definirlo: non modellati (DA VERIFICARE). Non modellati: mobili che cambiano contea, confini di contea '
        '(2 QSO e 2 moltiplicatori), bonus per le contee dormienti. Nome Cabrillo non indicato: nome standard WWROF.'))
ALL.append(dict(st='KY', id='QP_KY', name='Kentucky QSO Party (KYQP)', cabrillo='KY-QSO-PARTY', sponsor='Kentucky Contest Group',
  url='https://kyqsoparty.org/rules/', ver=f'2027 (bozza pubblicata dagli organizzatori) · verificato il {D}',
  when='inizio giugno, sabato 13:00Z – 01:00Z (2027: 5 giugno; orario di inizio ancora in discussione)',
  modes=['CW', 'SSB'], bands=['80', '40', '20', '15', '10', '6', '2'], inStates=['KY'], rst=True, count=120,
  listSrc='https://kyqsoparty.org/counties/',
  points=[P(['CW'], 2), P(['PH'], 1)],
  inMults=[stMult([s for s in US50 if s != 'KY'] + ['DC'] + VE13)],
  bonusStations=[dict(call='K4KCG', points=100, per='bandmode')],
  powerScoreFactor={'QRP': 3, 'LOW': 2},
  notes='Scambio: RS(T) + contea a 3 lettere (KY), stato (USA), provincia (Canada), "DX". 1 punto in fonia, 2 in CW; niente digitali; ogni stazione una volta per '
        'banda e modo. I QSO tra stazioni fuori KY non valgono. Moltiplicatori: le 120 contee (una volta sola: il regolamento non dice per banda o modo); stazioni KY '
        'anche stati (con DC) e province; i DX valgono solo punti. Punteggio = punti × moltiplicatori × fattore di potenza (×2 fino a 100 W, ×3 fino a 5 W) + 100 punti '
        'per ogni QSO con K4KCG (per banda e modo) + 100 per il log Cabrillo inviato in linea (non modellato). Regolamento 2027 in BOZZA: DA VERIFICARE prima della gara. '
        'Non modellati: mobili/expedition che cambiano contea, confini di contea (es. "SCO/FAY": due QSO). Nome Cabrillo non indicato: nome standard WWROF.'))
ALL.append(dict(st='MS', id='QP_MS', name='Mississippi QSO Party (MSQP)', cabrillo='MS-QSO-PARTY', sponsor='Vicksburg Amateur Radio Club (ARRL Mississippi Section)',
  url='https://arrlmiss.org/wp-content/uploads/2025/12/2026-MS-QSO-PARTY-RULES-FINAL.pdf', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='inizio aprile, sabato 14:00Z – 02:00Z (2026: 4 aprile)',
  modes=['CW', 'SSB', 'RTTY', 'FT8', 'FT4'], bands=['160', '80', '40', '20', '15', '10', '6', '2'], inStates=['MS'], rst=True, dxSend='dxcc', count=82,
  listSrc='https://arrlmiss.org/wp-content/uploads/2023/09/MSQP-Counties.pdf',
  points=[P(['CW', 'DIG'], 2), P(['PH'], 1)],
  inMults=[stMult([s for s in US50 if s != 'MS'] + VE13), dxccMult()],
  notes='Scambio: rapporto + contea (MS), stato/provincia (W/VE), paese (DX; qui "I"); in FT4/FT8 si scambia il quadrato. 1 punto in SSB, 2 in CW, RTTY e FT4/FT8; '
        'ogni stazione una volta per banda e modo. Moltiplicatori una volta sola: fuori MS le 82 contee (+ i 9 quadrati MS lavorati in FT4/FT8: non modellati); stazioni MS '
        'contee + 49 stati + 13 province + DXCC (+ quadrati FT diviso 4: non modellati). Il regolamento non dice esplicitamente che i QSO tra stazioni fuori MS non valgono: '
        'qui valgono 0 (DA VERIFICARE). Non modellati: mobili/portatili (punteggio come somma per contea). Log entro il 30 aprile a W5XX. Nome Cabrillo non indicato: '
        'nome standard WWROF.'))
ALL.append(dict(st='ON', id='QP_ON', name='Ontario QSO Party (OQP)', cabrillo='ON-QSO-PARTY', sponsor='Contest Club Ontario (CCO)',
  url='https://va3cco.com/oqp/rules.htm', ver=f'2026 (agg. 01-03-2026) · verificato sul regolamento ufficiale il {D}',
  when='terzo weekend completo di aprile: 18:00Z sabato – 03:00Z domenica e 12:00Z – 20:00Z domenica (2026: 18–19 aprile)',
  modes=['CW', 'SSB'], bands=['160', '80', '40', '20', '15', '10', '6', '2'], inStates=['ON', 'ONE', 'ONN', 'ONS', 'GH'], rst=True, dxSend='dxcc', count=50,
  clubCalls=['VA3CCO', 'VE3CCO', 'VE3ODX', 'VE3RHQ', 'VA3RAC'], cntyLabel='Contea ON', qthLabel='Contea/Prov./Stato/DX',
  listSrc='https://va3cco.com/oqp/OQPMultList.pdf (in vigore dal 01-01-2023)', listWhat='contee, distretti e municipalità (con la sezione RAC)',
  points=[P(['CW', 'PH'], 10, his='IN&CLUB'), P(['CW', 'PH'], 2)], per='band',
  inMults=[stMult(US50 + ['DC'] + [s for s in VE13 if s != 'ON'], 'band', 'Prov./Stato'), dxccMult('band')],
  notes='Scambio: RST + sigla della contea (ON), provincia/stato o paese DXCC (gli altri; qui "I", anche "DX" è accettato). 2 punti per QSO in fonia e in CW, una volta per '
        'banda e modo; 10 punti con le stazioni club VA3CCO, VE3CCO, VE3ODX, VE3RHQ e VA3RAC. Fuori ON si lavorano solo stazioni ON. Moltiplicatori per banda: le 50 '
        'contee per tutti; le stazioni ON anche province, stati (+ DC) e DXCC. Non modellati: mobili/rover che cambiano area (si rilavorano), stazioni su confine di contea '
        '(un QSO per contea), bonus 300 punti per area attivata dai mobili. Log entro un mese. Nome Cabrillo non indicato: nome standard WWROF.'))
ALL.append(dict(st='SC', id='QP_SC', name='South Carolina QSO Party (SCQP)', cabrillo='SC-QSO-PARTY', sponsor='Columbia Amateur Radio Club (con Swamp Fox Contest Group e YCARS)',
  url='https://scqso.com/wp-content/uploads/2026/02/SCQPRULES2024_0126.pdf', ver=f'rev. 2.2.26 · verificato sul regolamento ufficiale il {D}',
  when='quarto sabato di febbraio, 15:00Z – 01:59Z (2026: 28 febbraio)',
  modes=['CW', 'SSB', 'RTTY', 'FT8', 'FT4'], bands=['160', '80', '40', '20', '15', '10', '6', '2'], inStates=['SC'], rst=True, count=46,
  listSrc='regolamento SCQP rev. 2.2.26, sezione 14.1',
  points=[P(['CW', 'PH', 'DIG'], 4, my='IN', his='!IN'), P(['CW', 'PH', 'DIG'], 2)], per='bandmode',
  inMults=[stMult([s for s in US50 if s != 'SC'] + ['DC'] + VE13, 'bandmode'), ownState('SC', 'bandmode')],
  bonusStations=[dict(call='W4CAE', points=350, per='bandmode'), dict(call='WW4SF', points=250, per='bandmode'), dict(call='K4YTZ', points=250, per='bandmode')],
  notes='Scambio: rapporto + contea a 4 lettere (SC), stato (DC compreso), provincia, "DX" (non il paese). Fuori SC: 2 punti per QSO con stazioni SC in ogni modo; '
        'stazioni SC: 2 punti con altre SC, 4 con le altre. Tutti i digitali (RTTY, PSK, FT8/FT4) sono un solo modo; ogni stazione una volta per banda e modo. '
        'Moltiplicatori per banda e modo: fuori SC le 46 contee; stazioni SC contee + stati (SC con la prima contea, DC compreso) + province; i DX valgono solo punti. '
        'Bonus dopo i moltiplicatori, una volta per banda e modo: W4CAE 350, WW4SF 250, K4YTZ 250. I QSO tra stazioni fuori SC non valgono. Non modellati: mobili/expedition '
        'che cambiano contea (si rilavorano), moltiplicatori delle contee attivate dai mobili SC, confini di contea. Log Cabrillo SC-QSO-PARTY entro 14 giorni.'))
ALL.append(dict(st='NH', id='QP_NH', name='New Hampshire QSO Party (NHQP)', cabrillo='NH-QSO-PARTY', sponsor='W1WQM (Wireless Society of Southern Maine / NH QSO Party)',
  url='https://w1wqm.org/wp-content/uploads/2026/08/NHQP_Rules.pdf', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='terzo weekend di settembre: 16:00Z sabato – 04:00Z domenica e 12:00Z – 22:00Z domenica (2026: 19–20 settembre)',
  modes=['CW', 'SSB'], bands=['80', '40', '20', '15', '10'], inStates=['NH'], rst=True, count=10, cntyOutOnly=True,
  listSrc='regolamento NHQP 2026, "NH Counties (Abbreviations)"',
  points=[P(['CW'], 2), P(['PH'], 1)], per='band',
  inMults=[M('ctyIn', 'Contea NH', 'rcvd:qth', {'my': 'IN', 'his': 'IN'}, 'contest'), stMult([s for s in US50 if s != 'NH'] + VE13), dxccMult()],
  notes='Scambio: RS(T) + contea a 3 lettere (NH), stato/provincia (W/VE), "DX". 1 punto in fonia, 2 in CW; ogni stazione una volta per banda e modo; 80–10 m senza WARC. '
        'Fuori NH: moltiplicatori le 10 contee per banda (massimo 50). Stazioni NH: contee, stati, province e fino a 10 DXCC, una volta sola (tetto dei DXCC non '
        'modellato). Il regolamento non dice esplicitamente che i QSO tra stazioni fuori NH non valgono: qui valgono 0 (DA VERIFICARE). Non modellati: mobili/portatili '
        'che cambiano contea. Log su w1wqm.org entro il 1° ottobre (N1MM+ preferito). Nome Cabrillo non indicato: nome standard WWROF.'))
ALL.append(dict(st='AR', id='QP_AR', name='Arkansas QSO Party (ARQP)', cabrillo='AR-QSO-PARTY', sponsor='Noise Blankers Radio Group',
  url='https://arkqp.com/arkansas-qso-party-rules/', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='terzo sabato di maggio, 14:00Z – 02:00Z (2026: 16 maggio)',
  modes=['CW', 'SSB', 'RTTY'], bands=['160', '80', '40', '20', '15', '10', '6', '2'], inStates=['AR'], rst=True, count=75,
  listSrc='https://arkqp.com/wp-content/uploads/2022/02/Arkansas-County-Abbreviations-Arkansas-QSO-party.pdf (sigle a 3 lettere dal 2022)',
  points=[P(['CW', 'PH', 'DIG'], 1)],
  inMults=[stMult([s for s in US50 if s != 'AR'] + VE13), dxOne()],
  bonusStations=[dict(call='WR5P', points=200, per='bandmode')],
  notes='Scambio: rapporto + contea a 3 lettere (AR), stato/provincia (DC come MD), "DX". 1 punto per QSO in ogni modo (2 per i mobili/portatili/rover che li '
        'dichiarano: non modellato); ogni stazione una volta per banda e modo. I QSO tra stazioni fuori AR non valgono. Moltiplicatori una volta sola: fuori AR le 75 '
        'contee; stazioni AR contee + 49 stati + 13 province + 1 DX. Bonus dopo i moltiplicatori: 200 punti per ogni QSO valido con WR5P (qui per banda e modo); '
        'non modellati: 200 punti per contea dei mobili/rover, 500 per la diretta streaming, mobili che cambiano contea, linee di contea. Log solo dal modulo web entro '
        'il 1° giugno. Nome Cabrillo non indicato: nome standard WWROF.'))
ALL.append(dict(st='KS', id='QP_KS', name='Kansas QSO Party (KSQP)', cabrillo='KS-QSO-PARTY', sponsor='Kansas QSO Party (Santa Fe Trail ARC e sponsor)',
  url='https://ksqsoparty.org/rules/KSQPRules2026.pdf', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='ultimo weekend di agosto: 14:00Z sabato – 02:00Z domenica e 14:00Z – 20:00Z domenica (2026: 29–30 agosto)',
  modes=['CW', 'SSB', 'RTTY'], bands=['80', '40', '20', '15', '10', '6'], inStates=['KS'], rst=True, count=105,
  listSrc='https://ksqsoparty.org/kscounties/',
  points=[P(['CW', 'DIG'], 3), P(['PH'], 2)],
  inMults=[stMult([s for s in US50 if s != 'KS'] + VE13), ownState('KS'), dxOne()],
  bonusStations=[dict(call='KS0KS', points=100)],
  notes='Scambio: rapporto + contea a 3 lettere (KS), stato/provincia o "DX". 2 punti in fonia, 3 in CW e RTTY; ogni stazione una volta per banda e modo '
        '(FT4/FT8 hanno una classifica separata senza moltiplicatori: non modellata). 80–10 m e 6 m. Moltiplicatori una volta sola: fuori KS le 105 contee; stazioni '
        'KS 50 stati (KS con la prima contea) + 13 province + 1 DX (massimo 64). Bonus 100 punti una volta sola per KS0KS, dopo i moltiplicatori. Fuori KS si lavorano '
        'solo stazioni KS. Non modellati: mobili/rover che cambiano contea, confini di contea, stazioni 1×1 (solo premi). Log su ksqp.contesting.com entro il 1° ottobre. '
        'Nome Cabrillo non indicato: nome standard WWROF.'))
ALL.append(dict(st='QC', id='QP_QC', name='Québec QSO Party (QCQP)', cabrillo='QC-QSO-PARTY', sponsor="Club Radio Amateur de l'Outaouais (CRAO)",
  url='https://quebecqsoparty.org/rules-quebec-qso-party/', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='domenica del terzo weekend completo di aprile, 13:00Z – 24:00Z (2026: 19 aprile)',
  modes=['CW', 'SSB'], bands=['80', '40', '20', '15', '10', '6', '2'], inStates=['QC'], rst=True, count=17, cntyLabel='Regione QC', qthLabel='Regione/Prov./Stato/DX',
  listSrc='https://quebecqsoparty.org/rules-quebec-qso-party/ (Appendix I)', listWhat='regioni amministrative',
  points=[P(['CW'], 2), P(['PH'], 1)], per='band',
  inMults=[stMult(US50 + [s for s in VE13 if s != 'QC'], 'band', 'Prov./Stato'), dxOne('band')],
  notes='Scambio: rapporto + regione amministrativa a 3 lettere (VE2), provincia, stato o "DX" (gli altri). 1 punto in fonia, 2 in CW; ogni stazione una volta per banda e modo. '
        'Fuori dal Québec si lavorano solo stazioni VE2. Moltiplicatori per banda: le 17 regioni per tutti; le stazioni VE2 anche province, stati e 1 DX per banda. '
        'Dal 2026 nessuna stazione bonus. Non modellati: mobili che cambiano regione (si rilavorano), confini di regione, bonus 300 punti per regione dei mobili. '
        'Log Cabrillo entro 14 giorni. Nome Cabrillo non indicato (sigla QCQP): QC-QSO-PARTY, DA VERIFICARE.'))
ALL.append(dict(st='AC', id='QP_AC', name='Atlantic Canada QSO Party (ACQP)', cabrillo='AC-QSO-PARTY', sponsor='Atlantic Canada QSO Party (acqp.ca)',
  url='https://www.acqp.ca/rules/', ver=f'2026 (regole B-V26.0.1) · verificato sul regolamento ufficiale il {D}',
  when='prima domenica di giugno, 14:00Z – 01:00Z (2027: 6 giugno)',
  modes=['CW', 'SSB'], bands=['80', '40', '20', '15', '10'], inStates=['NL', 'PE', 'NB', 'NS'], rst=True, count=47, cntyOutOnly=True,
  cntyLabel='Contea/divisione', qthLabel='Contea/Prov./Stato/DX',
  listSrc='https://www.acqp.ca/resources/ (Provinces & County/Division Abbreviations)', listWhat='contee (NB, NS, PE) e divisioni (NL)',
  listNote='Sigla a 5 lettere: provincia + contea/divisione (es. NSHRM).',
  points=[P(['CW', 'PH'], 1)], per='band',
  inMults=[stMult(US50 + [s for s in VE13 if s not in ('NL', 'PE', 'NB', 'NS')], 'band'), ownState('NL/PE/NB/NS', 'band')],
  bonusStations=[dict(call=c, points=5, per='bandmode') for c in ['VE1RAC', 'VE9RAC', 'VY2RAC', 'VO1RAC', 'VO2RAC', 'VE0CNM', 'VE0MMA', 'VO1ACQ', 'VE9ACQ', 'VA1ACQ']],
  notes='Scambio: RS(T) + provincia e contea/divisione a 5 lettere (NL, PE, NB, NS), provincia/stato (W/VE), "DX". 1 punto per QSO in ogni modo; niente digitali; '
        'ogni stazione una volta per banda e modo. Fuori dalla regione si lavorano solo stazioni atlantiche; moltiplicatori le 47 contee/divisioni per banda. '
        'Stazioni atlantiche: 13 province + 50 stati (DC = MD) per banda (la propria provincia con la prima stazione atlantica: il regolamento dice per banda e modo, '
        'qui per banda e una sola provincia "di casa", approssimazione); le contee e i DX non sono moltiplicatori. Bonus 5 punti una volta per banda e modo con le stazioni RAC e club '
        '(VE1RAC, VE9RAC, VY2RAC, VO1RAC, VO2RAC, VE0CNM, VE0MMA, VO1ACQ, VE9ACQ, VA1ACQ: "VEOCNM" nel regolamento letto come VE0CNM). Non modellati: mobili/portatili '
        'che cambiano contea, confini di contea. Log Cabrillo AC-QSO-PARTY entro 10 giorni su acqp.ca/logs.'))
ALL.append(dict(st='MN', id='QP_MN', name='Minnesota QSO Party (MNQP)', cabrillo='MN-QSO-PARTY', sponsor='Minnesota Wireless Association (W0AA)',
  url='https://www.w0aa.org/wp-content/docs/mnqp/MNQP_Contest_Rules.pdf', ver=f'Rev 30 (13-08-2024), regolamento in vigore sul sito · verificato il {D}',
  when='primo sabato di febbraio, 14:00Z – 23:59Z',
  modes=['CW', 'SSB'], bands=HF6, inStates=['MN'], opName=True, rst=False, dxSend='none', count=87,
  listSrc='https://www.w0aa.org/wp-content/docs/mnqp/MNQP-MN-Counties.pdf',
  points=[P(['CW', 'PH'], 2)],
  inMults=[stMult([s for s in US50 if s != 'MN'] + ['DC'] + VE13), dxOne()],
  notes='Scambio: nome + contea a 3 lettere (MN), nome + stato/provincia (W/VE), solo il nome (DX: il corrispondente registra "DX"). 2 punti per QSO in CW e in fonia; '
        'ogni stazione una volta per banda e modo; 160–10 m senza WARC. Fuori MN si lavorano solo stazioni MN; moltiplicatori le 87 contee, una volta sola. '
        'Stazioni MN: contee + 49 stati + DC + 13 province + 1 DX. Non modellati: mobili/rover che cambiano contea (si rilavorano; firmano es. W0AA/DAK). '
        'Log Cabrillo su mnqp.contesting.com entro 14 giorni. Nome Cabrillo non indicato: nome standard WWROF.'))

# --- QSO party mancanti (AL, AZ, GA, IL, IN, ME, MD-DC, NM, OK, SD; DE in PENDING), regolamenti ufficiali letti il 2026-12-20 ---
ALL.append(dict(st='AL', id='QP_AL', name='Alabama QSO Party (AQP)', cabrillo='AL-QSO-PARTY', sponsor='Alabama Contest Group',
  url='http://alabamacontestgroup.org/aqp/rules/', ver=f'2026 (regole identiche al 2025) · verificato sul regolamento ufficiale il {D}',
  when='fine luglio, sabato 15:00Z – 03:00Z (2026: 25 luglio)',
  modes=['CW', 'SSB'], bands=['80', '40', '20', '15', '10'], inStates=['AL'], rst=True, dxSend='dxcc', count=67,
  listSrc='http://alabamacontestgroup.org/aqp/counties/',
  points=[P(['CW', 'PH'], 2)], per='mode',
  inMults=[stMult([s for s in US50 if s != 'AL'] + VE13, 'mode'), ownState('AL', 'mode'), dxccMult('mode')],
  notes='Scambio: RS(T) + contea a 4 lettere (AL), stato/provincia (W/VE, anche KH6/KL7), prefisso del paese (DX, anche KP2/KP4; qui "I"). 2 punti per QSO '
        'in CW e in fonia; niente digitali; ogni stazione si può rilavorare su ogni banda e modo. 80–10 m senza WARC. Fuori AL si lavorano solo stazioni AL; '
        'moltiplicatori le 67 contee, una volta per modo (massimo 134 in misto). Stazioni AL, una volta per modo: 50 stati (AL con la prima contea, DC = MD) + '
        '13 province + contee AL + DXCC (il regolamento elenca "63 per modo, 67 contee, più i DXCC": le contee AL valgono anche per le stazioni AL, DA VERIFICARE). '
        'Non modellati: mobili AL che cambiano contea (si rilavorano), finestre di frequenza dei mobili. Le linee di contea NON sono ammesse. '
        'Log Cabrillo entro 30 giorni per e-mail o con il modulo web del sito. Nome Cabrillo non indicato: nome standard WWROF.'))
ALL.append(dict(st='AZ', id='QP_AZ', name='Arizona QSO Party (AZQP)', cabrillo='AZ-QSO-PARTY', sponsor='Arizona QSO Party (ARRL Arizona Section)',
  url='https://www.azqp.org/rules', ver=f'2026 (Rev 2502 del 05-10-2026) · verificato sul regolamento ufficiale il {D}',
  when='secondo sabato di ottobre, 15:00Z – 05:00Z (2026: 10 ottobre; 2027: 9 ottobre)',
  modes=['CW', 'SSB'], bands=HF6, inStates=['AZ'], rst=True, dxSend='dxcc', count=15, cntyOutOnly=True,
  listSrc='https://www.azqp.org/_files/ugd/7bfd55_8d9f8a406a1549ac904274682ee286f0.pdf (AZQP Multipliers)',
  listNote='Nel 7QP le stesse contee hanno la sigla a 5 lettere (AZMCP): qui vale quella a 3 lettere dell\u2019AZQP.',
  points=[P(['CW'], 2), P(['PH'], 1)], per='bandmode',
  inMults=[stMult([s for s in US50 if s != 'AZ'] + VE13, 'mode'), ownState('AZ', 'mode'), dxccMult('mode')],
  bonusStations=[dict(call='K7A', points=100)],
  notes='Scambio: RS(T) + contea a 3 lettere (AZ), stato o provincia/territorio a 2 lettere (W/VE), prefisso DXCC (DX; qui "I"). 1 punto in fonia, 2 in CW; '
        'ogni stazione fissa una volta per banda e modo (al massimo 12 QSO). Fuori AZ si lavorano solo stazioni AZ; moltiplicatori le 15 contee per banda e modo '
        '(massimo 180). Stazioni AZ, una volta per modo: 50 stati (AZ con la prima contea AZ, MD e DC insieme) + 13 province + DXCC; le contee non sono moltiplicatori '
        'per chi è in AZ. Punteggio = punti × moltiplicatori + 100 punti una volta sola per il QSO con K7A. Non modellati: mobili/expedition che cambiano contea '
        '(si rilavorano) e linee di contea (un QSO per contea). Log Cabrillo entro 10 giorni (2026: 21 ottobre 00:00Z) con l\u2019app web azqp.contesting.com. '
        'Nome Cabrillo non indicato dagli organizzatori: nome standard WWROF.'))
ALL.append(dict(st='GA', id='QP_GA', name='Georgia QSO Party (GQP)', cabrillo='GA-QSO-PARTY', sponsor='Southeastern Contest Club (SECC) e Southeast DX Club (SEDXC)',
  url='https://gaqsoparty.com/georgia-qso-party-rules/', ver=f'regolamento in vigore sul sito (© 2026) · verificato sul regolamento ufficiale il {D}',
  when='secondo weekend completo di aprile: 18:00Z sabato – 03:59Z domenica e 14:00Z – 23:59Z domenica',
  modes=['CW', 'SSB'], bands=['160', '80', '40', '20', '15', '10', '6'], inStates=['GA'], rst=True, count=159, cntyOutOnly=True,
  listSrc='https://gaqsoparty.com/county-list/',
  points=[P(['CW'], 2), P(['PH'], 1)], per='mode',
  inMults=[stMult([s for s in US50 if s != 'GA'] + ['DC'] + VE13, 'mode'), ownState('GA', 'mode')],
  notes='Scambio: RS(T) + contea a 4 lettere (GA), stato (sigla postale), provincia o "DX". 1 punto in SSB, 2 in CW; niente digitali; ogni stazione una volta '
        'per banda e modo. Fuori GA si lavorano solo stazioni GA; moltiplicatori le 159 contee, una volta per modo (non per banda; massimo 318). '
        'Stazioni GA, una volta per modo: 50 stati (GA compresa, qui con la prima contea) + DC + 13 province (massimo 128); i DX valgono solo punti. '
        'Il regolamento non elenca le bande: qui quelle delle frequenze suggerite (160–10 m e 6 m). Non modellati: rover/portatili GA che cambiano contea '
        '(si rilavorano una volta per contea, banda e modo; firmano es. KU8E/HARR), linee di contea (due QSO). Log Cabrillo GA-QSO-PARTY entro due settimane '
        'dalla pagina di invio del sito (in caso di problemi a gqplogs@gaqsoparty.com).'))
ALL.append(dict(st='IL', id='QP_IL', name='Illinois QSO Party (ILQP)', cabrillo='IL-QSO-PARTY', sponsor='Western Illinois Amateur Radio Club (WIARC)',
  url='https://w9awe.org/ilqp/', ver=f'2026 ("Announcing the 2026 Illinois QSO Party") · verificato sul regolamento ufficiale il {D}',
  when='domenica del terzo weekend completo di ottobre, 17:00Z – 01:00Z (2026: 18 ottobre; 2027: 17 ottobre)',
  modes=['CW', 'SSB', 'RTTY'], bands=['160', '80', '40', '20', '15', '10', '6', '2'], inStates=['IL'], rst=True, dxSend='dxcc', count=102,
  listSrc='https://w9awe.org/download/68/ilqp/1919/ilqp-counties-abbreviations (ILQP Counties Chart)',
  listNote='Il regolamento accetta anche il nome completo della contea; attenzione a WHIT/WTSD (White/Whiteside) e MASN/MACN (Mason/Macon).',
  points=[P(['CW', 'DIG'], 2), P(['PH'], 1)],
  inMults=[stMult([s for s in US50 if s != 'IL'] + VE13), dxccMult()],
  bonusStations=[dict(call='W9AWE', points=100), dict(call='W9OAB', points=100)],
  notes='Scambio: RS(T) + contea (IL, sigla a 4 lettere, LEE per Lee), stato, provincia o paese (gli altri; qui "I"). 1 punto in fonia, 2 in CW e digitale '
        '(FT4/FT8 non valgono); ogni stazione una volta per banda e modo (fonia e CW/digitale). 160–2 m senza WARC. Fuori IL: moltiplicatori le 102 contee, una volta sola. '
        'Stazioni IL: contee + stati + province + DXCC (massimo 5: tetto non modellato; Canada, KH6 e KL7 non sono DX). Bonus 100 punti per il QSO con W9AWE e 100 con '
        'W9OAB (stazioni del club 2025/2026: aggiornare le regole "bonus_*"), dopo i moltiplicatori. Il regolamento non dice esplicitamente che i QSO tra stazioni '
        'fuori IL non valgono: qui valgono 0 (DA VERIFICARE). Non modellati: mobili/rover che cambiano contea, stazioni su confine di 2/3/4 contee (2/3/4 QSO). '
        'Log Cabrillo (niente ADIF) a n9jf@arrl.net entro il 4 novembre 2026 (mezzanotte ora centrale). Nome Cabrillo non indicato: nome standard WWROF.'))
ALL.append(dict(st='IN', id='QP_IN', name='Indiana QSO Party (INQP)', cabrillo='IN-QSO-PARTY', sponsor='Hoosier DX and Contest Club (HDXCC)',
  url='http://www.hdxcc.org/inqp/rules.html', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='primo weekend completo di maggio, sabato 15:00Z – 02:59Z (2026: 2 maggio; 2027: 1 maggio)',
  modes=['CW', 'SSB'], bands=HF6, inStates=['IN'], rst=True, count=92,
  listSrc='http://www.hdxcc.org/inqp/counties.html', listNote='Sigla a 5 lettere: "IN" + contea (es. INMRN = Marion); dal 2017.',
  points=[P(['CW', 'PH'], 2)], per='mode',
  inMults=[stMult([s for s in US50 if s != 'IN'] + VE13, 'mode')],
  notes='Scambio: RS(T) + sigla a 5 lettere "IN" + contea (IN), stato/provincia/territorio (W/VE), "DX". 2 punti per QSO in CW e in fonia (novità 2026); '
        'ogni stazione una volta per banda e modo (al massimo 12 QSO). Fuori IN si lavorano solo stazioni IN; moltiplicatori le 92 contee, una volta per modo. '
        'Stazioni IN, una volta per modo: 92 contee + 49 stati (DC = MD) + 13 province; i DX valgono solo punti. Non modellati: mobili/rover che cambiano contea '
        '(si rilavorano), stazioni su confine di contea (un QSO per contea), stazioni di 7QP/NEQP/DEQP concomitanti. Log Cabrillo a inqplogs@fastmail.com '
        'entro il 1° giugno. Nome Cabrillo non indicato: nome standard WWROF.'))
ALL.append(dict(st='ME', id='QP_ME', name='Maine QSO Party (MEQP)', cabrillo='ME-QSO-PARTY', sponsor='Wireless Society of Southern Maine (WS1SM)',
  url='http://www.ws1sm.com/MEQP.html', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='ultimo weekend completo di settembre, 12:00Z sabato – 12:00Z domenica (2026: 26–27 settembre; 2027: 25–26 settembre)',
  modes=['CW', 'SSB'], bands=HF6, inStates=['ME'], rst=True, count=16, outOutZero=False,
  listSrc='http://www.ws1sm.com/MEQP.html ("Maine County Abbreviations")',
  points=[P(['CW', 'PH'], 2, his='IN'), P(['CW', 'PH'], 1)], per='bandmode',
  inMults=[M('st', 'Stato/Prov.', 'rcvd:qth', {'his': 'W/VE&!IN'}, 'bandmode', rx([s for s in US50 if s != 'ME'] + ['NB', 'NS', 'QC', 'ON', 'MB', 'SK', 'AB', 'BC', 'NT', 'NF', 'LB', 'YT', 'PE', 'NU'])),
           M('home', 'Stato ME', 'dxcc', {'his': 'IN'}, 'bandmode'),
           M('dxcc', 'DXCC', 'dxcc', {'his': '!W/VE&!IN'}, 'bandmode')],
  notes='Scambio: rapporto + contea a 3 lettere (ME), stato/provincia (W/VE), "DX". Tutti lavorano tutti: 2 punti per i QSO con stazioni del Maine, 1 punto per '
        'gli altri (anche tra stazioni fuori ME e tra DX); ogni stazione una volta per banda e modo (CW e fonia). Moltiplicatori uguali per tutti, una volta per modo '
        'su ogni banda: 16 contee + 50 stati (qui il Maine con la prima contea, DA VERIFICARE; DC e MD sono un solo moltiplicatore: inviare MD) + 14 province '
        '(Terranova NF e Labrador LB separate, non NL) + DXCC. Non modellati: mobili che cambiano contea (si rilavorano), linee di contea (due QSO), divieto di CW nei '
        'segmenti fonia e viceversa. Log Cabrillo (obbligatorio da 10 QSO) a maineqsoparty@gmail.com entro il 12 ottobre 2026. Nome Cabrillo non indicato: nome standard WWROF.'))
ALL.append(dict(st='MD', id='QP_MD', name='Maryland-DC QSO Party (MDC QSO Party)', cabrillo='MD-QSO-PARTY', sponsor='Anne Arundel Radio Club (AARC, W3VPR)',
  url='https://w3vpr.org/wp/wp-content/uploads/2026/05/MDCQSOPartyRules_Revised_8-06-24_ras_v5.pdf',
  ver=f'regolamento v.5 rivisto il 06-08-2024, pubblicato per il 2026 · verificato sul regolamento ufficiale il {D}',
  when='secondo sabato di agosto, 14:00Z – 04:00Z (2026: 8 agosto; 2027: 14 agosto)',
  modes=['CW', 'SSB'], bands=HF6, inStates=['MD', 'DC'], rst=False, dxSend='dxcc', count=25, cntyLabel='Contea/città MDC', qthLabel='Contea/città/Stato/DX',
  listSrc='regolamento MDC QSO Party v.5, "Table 1"', listWhat='contee, Baltimore City e Washington DC',
  points=[P(['CW'], 3), P(['PH'], 1)],
  inMults=[stMult([s for s in US50 if s != 'MD'] + VE13), dxccMult()],
  bonusStations=[dict(call='W3VPR', points=50)],
  powerScoreFactor={'QRP': 3, 'LOW': 2},
  notes='Scambio: solo nominativo e località, senza rapporto: contea/città a 3 lettere (MD e DC, Table 1), stato o provincia (W/VE), paese (DX; qui "I"). 1 punto in fonia, '
        '3 in CW; ogni stazione una volta per banda e modo. 160–10 m senza WARC, 60 m e VHF. Fuori MD/DC si lavorano solo stazioni MDC; moltiplicatori le 25 località '
        '(23 contee + Baltimore City + DC), una volta sola. Stazioni MDC: 25 località + 49 stati (MD non conta) + 13 province + DXCC (esclusi USA, Canada, KH6, KL7). '
        'Punteggio = punti × fattore di potenza (QRP ×3, fino a 100 W ×2) × fattore di categoria × moltiplicatori + bonus: 50 punti per il QSO con W3VPR. '
        'Non modellati: fattore di categoria (Rover ×4, Portable ×3, Mobile ×2, Club e Fixed ×1: con Fixed il punteggio qui è giusto), bonus 500 punti per tutte le 25 '
        'località o 250 per 13, mobili che cambiano località (si rilavorano). Niente auto-spot. Log Cabrillo solo dal modulo web del sito AARC entro 14 giorni. '
        'Nome Cabrillo non indicato: MD-QSO-PARTY (DA VERIFICARE).'))
ALL.append(dict(st='NM', id='QP_NM', name='New Mexico QSO Party (NMQP)', cabrillo='NM-QSO-PARTY', sponsor='New Mexico QSO Party (club ospite 2027: High Desert ARC of New Mexico)',
  url='https://www.newmexicoqsoparty.org/wp/details/rules/', ver=f'2026 (Form Packet del 09-04-2026) · verificato sul regolamento ufficiale il {D}',
  when='secondo sabato di aprile, 14:00Z – 02:00Z (2026: 11 aprile; 2027: 10 aprile)',
  modes=['CW', 'SSB', 'RTTY'], bands=['160', '80', '40', '20', '15', '10', '6', '2'], inStates=['NM'], rst=True, count=33,
  listSrc='http://www.newmexicoqsoparty.org/wp/wp-content/uploads/2026/04/NMQP_Forms.pdf (Check Sheet)',
  points=[P(['CW', 'DIG'], 2), P(['PH'], 1)],
  inMults=[stMult([s for s in US50 if s != 'NM'] + VE13), ownState('NM'), dxccMult()],
  powerScoreFactor={'QRP': 5, 'LOW': 2},
  notes='Scambio: RS(T) + contea a 3 lettere (NM), stato/provincia/entità DXCC (gli altri; nel Cabrillo i DX registrano "DX", come qui). 1 punto in fonia, 2 in CW '
        'e digitale (FT8/FT4 solo con lo scambio completo); ogni stazione una volta per banda e modo. 160–10 m senza WARC, 6 e 2 m. Fuori NM si lavorano solo stazioni NM; '
        'moltiplicatori le 33 contee, una volta sola. Stazioni NM: contee + 50 stati (qui NM con la prima contea, DA VERIFICARE; DC = MD) + 13 province + DXCC (esclusi '
        'USA e Canada), una volta sola. Fattore di potenza: QRP ×5, fino a 150 W ×2 (qui fino a 100 W: tra 100 e 150 W va corretto a mano). Non modellati: bonus 5000 '
        'punti per contea dei mobili NM (15 QSO), mobili che cambiano contea, linee di contea; il bonus W1AW/5 valeva solo nel 2026. Log Cabrillo a logs@newmexicoqsoparty.org '
        'entro due settimane (2026: 25 aprile).'))
ALL.append(dict(st='OK', id='QP_OK', name='Oklahoma QSO Party (OKQP)', cabrillo='OK-QSO-PARTY', sponsor='Oklahoma QSO Party (K5CM)',
  url='http://www.k5cm.com/okqp2026rules.pdf', ver=f'2026 · verificato sul regolamento ufficiale il {D}',
  when='marzo: 14:00Z – 02:00Z sabato e 14:00Z – 22:00Z domenica (2026: 14–15 marzo)',
  modes=['CW', 'SSB', 'RTTY'], bands=['80', '40', '20', '15', '10', '6', '2'], inStates=['OK'], rst=True, dxSend='dxcc', count=77,
  listSrc='http://www.k5cm.com/counties_files/counties-x.htm',
  listNote='Attenzione: GAR/GRV (Garfield/Garvin), GRA/GNT (Grady/Grant), HAR/HRP (Harmon/Harper), MCL/MCU, ROG/RGM, WAS/WAT, WOO/WDW.',
  points=[P(['CW', 'DIG'], 3), P(['PH'], 2)],
  inMults=[stMult([s for s in US50 if s != 'OK'] + VE13), ownState('OK'), dxccMult()],
  notes='Scambio: rapporto + contea a 3 lettere (OK), stato/provincia (W/VE, anche KH6/KL7), prefisso DXCC (DX, anche KH2/KP4; qui "I"). 2 punti in fonia, 3 in CW '
        'e digitale (solo PSK, RTTY e JS8Call: niente FT8/FT4); ogni stazione una volta per banda e modo (CW e digitale separati). 80–10 m senza WARC, 6 e 2 m. '
        'Fuori OK si lavorano solo stazioni OK; moltiplicatori le 77 contee, una volta sola. Stazioni OK: 50 stati (qui OK con la prima contea, DA VERIFICARE; DC = MD) '
        '+ 13 province + 77 contee + DXCC (esclusi USA, Canada, KH6, KL7), una volta sola. Non modellati: bonus 500 punti per contea dei mobili OK (10 QSO), mobili che '
        'cambiano contea, linee di 2/3/4 contee (una riga Cabrillo per contea). Log su okqp.contesting.com entro il 5 aprile 2026.'))
ALL.append(dict(st='SD', id='QP_SD', name='South Dakota QSO Party (SDQP)', cabrillo='SD-QSO-PARTY', sponsor='Prairie Dog Amateur Radio Club (PDARC)',
  url='https://pdarc.org/sd-qso-party', ver=f'2027 (pagina ufficiale aggiornata dopo l\u2019edizione 2026) · verificato sul regolamento ufficiale il {D}',
  when='secondo weekend completo di ottobre, 18:00Z sabato – 18:00Z domenica (2027: 9–10 ottobre)',
  modes=['CW', 'SSB', 'RTTY', 'FT8', 'FT4'], bands=NOWARC, inStates=['SD'], rst=True, dxSend='dxcc', count=66,
  listSrc='https://pdarc.org/sd-qso-party ("Counties")',
  points=[P(['CW'], 2), P(['PH', 'DIG'], 1)],
  inMults=[stMult([s for s in US50 if s != 'SD'] + VE13), dxccMult()],
  bonusStations=[dict(call='W0OJY', points=100)],
  notes='Scambio: rapporto + contea a 4 lettere (SD), stato/provincia/paese DXCC (gli altri; qui "I"); in digitale lo scambio standard FT (quadrato). '
        '1 punto in fonia e digitale, 2 in CW; ogni stazione una volta per banda e modo, 160 m – 70 cm senza WARC, niente ripetitori. Moltiplicatori una volta sola: '
        'fuori SD le 66 contee; stazioni SD contee + stati + province + DXCC. Punteggio = punti × moltiplicatori + 100 punti una volta sola per il QSO con W0OJY. '
        'Il regolamento non dice esplicitamente che i QSO tra stazioni fuori SD non valgono: qui valgono 0 (DA VERIFICARE). Non modellati: moltiplicatori a quadrati '
        'per i QSO digitali ("Digital contacts multiply qso points by grids"), mobili/rover che cambiano contea, linee di contea (più QSO). Log Cabrillo a w0ej@arrl.net '
        'entro le 13:00Z del 23 ottobre 2027. Nome Cabrillo non indicato: nome standard WWROF.'))
# In attesa: il Delaware ha solo 3 contee e il test generico ScoringTests_QsoParty chiede almeno 5 sigle; aggiungerlo ad ALL quando il test lo permette.
ALL += [dict(st='DE', id='QP_DE', name='Delaware QSO Party (DEQP)', cabrillo='DE-QSO-PARTY', sponsor='First State Amateur Radio Club (FSARC)',
  url='https://fsarc.org/qsoparty/rules-2024.html', ver=f'regolamento "Current Rules" del sito (2024), date 2026 dalla home · verificato sul regolamento ufficiale il {D}',
  when='primo weekend completo di maggio (2026: 17:00Z 2 maggio – 23:59Z 3 maggio)',
  modes=['CW', 'SSB', 'RTTY', 'FT8', 'FT4'], bands=['160', '80', '40', '20', '15', '10', '6', '2', '1.25m', '70cm'], inStates=['DE'], rst=True, count=3, cntyOutOnly=True,
  listSrc='https://fsarc.org/qsoparty/rules-2024.html ("The county designations are")',
  points=[P(['PH'], 1, band=['6', '2', '1.25m', '70cm']), P(['CW', 'DIG'], 2, band=['6', '2', '1.25m', '70cm']),
          P(['PH'], 1, my='IN'), P(['CW', 'DIG'], 2, my='IN'), P(['PH'], 10), P(['CW', 'DIG'], 20)], per='band',
  inMults=[stMult([s for s in US50 if s != 'DE'] + VE13, 'band'), dxccMult('band')],
  powerScoreFactor={'QRP': 3, 'LOW': 2},
  notes='Scambio: rapporto + contea (DE: NDE, KDE, SDE), stato/provincia o "DX" (gli altri). Punti in HF: stazioni fuori DE 10 in fonia e 20 in CW/digitale; '
        'stazioni DE 1 in fonia e 2 in CW/digitale; dai 6 m in su per tutti 1 in fonia e 2 in CW/digitale (anche via ripetitore dentro il Delaware). Ogni stazione una volta '
        'per banda e modo (CW, fonia, digitale). Fuori DE si lavorano solo stazioni DE; moltiplicatori le 3 contee. Stazioni DE: stati + province + DXCC; i QSO tra '
        'stazioni DE valgono solo punti. Il regolamento dice "Multipliers are counted only once" e "Multipliers are by Band": qui una volta per banda (DA VERIFICARE). '
        'Punteggio × fattore di potenza (fino a 100 W ×2, fino a 5 W ×3) + 50 punti per il log elettronico (non modellato). FT8/FT4 con la modalità Field Day di '
        'WSJT-X (1A/2A/3A DE) in un secondo log Cabrillo: non modellato. Non modellati: mobili che cambiano contea, linee di contea (due QSO). Log per e-mail entro 30 giorni '
        '(il regolamento indica anche il 10 giugno). Nome Cabrillo non indicato: nome standard WWROF.')]
PENDING = []
