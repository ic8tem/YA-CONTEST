#!/usr/bin/env python3
# Virtual Radar Server finto (AircraftList.json) per le prove del modulo VHF: aerei che attraversano il percorso
# fra il locatore di prova (JN70DS) e 9A2AA (JN75AA). Basic auth "prova:prova".
import http.server, json, math, sys, time, base64
port = int(sys.argv[1]) if len(sys.argv) > 1 else 8099
def planes():
    t = time.time(); res = []
    # il percorso JN70DS → JN75AA va quasi verso nord lungo i 14,1–14,3° E: aerei che lo attraversano da ovest e da est
    for i, (lat, lon, trk, fl) in enumerate([(42.5, 13.5, 90, 360), (43.2, 13.0, 80, 380), (41.8, 14.9, 270, 340), (44.5, 16.5, 90, 120)]):
        res.append({"Icao": f"4CA{i}", "Call": f"TST{i}", "Type": "A320", "Lat": lat, "Long": lon, "Alt": fl * 100, "GAlt": fl * 100, "Spd": 450, "Trak": trk, "Gnd": False, "PosTime": int(t * 1000)})
    return res
class H(http.server.BaseHTTPRequestHandler):
    def do_GET(self):
        if self.headers.get("Authorization") != "Basic " + base64.b64encode(b"prova:prova").decode():
            self.send_response(401); self.end_headers(); return
        b = json.dumps({"acList": planes(), "totalAc": 4}).encode()
        self.send_response(200); self.send_header("Content-Type", "application/json"); self.end_headers(); self.wfile.write(b)
    def log_message(self, *a): pass
http.server.HTTPServer(("127.0.0.1", port), H).serve_forever()
