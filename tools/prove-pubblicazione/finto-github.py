#!/usr/bin/env python3
"""GitHub finto per provare tools/rilascio.sh col vero «gh» e senza toccare niente di pubblico: release, bozze e file, in memoria.
Le bozze le vede solo il token «scrive», come su GitHub. Le scritture finiscono nel file registro.
Uso: finto-github.py <cartella con cert.pem e chiave.pem> <porta>        GPL-3.0-or-later."""
import hashlib, http.server, json, os, re, ssl, sys, urllib.parse

cart, porta = sys.argv[1], int(sys.argv[2])
REPO = "/api/v3/repos/ic8tem/YA-CONTEST"
rel, prossimo = {}, [1]
segn = {}   # segnalazioni (Issue); chi ha il token «altro-scrive» non è il lavoro di GitHub
base = f"https://localhost:{porta}"


def nuovo():
    prossimo[0] += 1
    return prossimo[0]


class H(http.server.BaseHTTPRequestHandler):
    def log_message(self, *a): pass

    def manda(self, x, stato=200, tipo="application/json"):
        b = x if isinstance(x, bytes) else json.dumps(x).encode()
        self.send_response(stato)
        self.send_header("Content-Type", tipo)
        self.send_header("Content-Length", str(len(b)))
        self.end_headers()
        self.wfile.write(b)

    def vede(self, r):
        return not r["draft"] or "scrive" in self.headers.get("Authorization", "")

    def mostra(self, r):
        return {**{k: v for k, v in r.items() if k != "file"}, "assets": [{k: v for k, v in a.items() if k != "dati"} for a in r["file"]]}

    def fai(self):
        n = int(self.headers.get("Content-Length") or 0)
        corpo = self.rfile.read(n)
        u = urllib.parse.urlsplit(self.path)
        p, m = u.path, self.command
        if m != "GET" and not p.endswith("graphql") and not p.startswith("/prova/"):
            with open(os.path.join(cart, "registro"), "a") as f:
                f.write(f"{m} {self.path} {corpo[:120].decode('utf-8', 'replace') if 'json' in (self.headers.get('Content-Type') or '') else ''}\n")
            if "scrive" not in self.headers.get("Authorization", ""):
                return self.manda({"message": "Resource not accessible by integration"}, 403)
        guasto = os.path.join(cart, "guasto")
        if os.path.exists(guasto) and re.search(open(guasto).read().strip(), f"{m} {self.path}"):
            os.remove(guasto)
            return self.manda({"message": "guasto di prova"}, 502)
        if p == "/prova/pubblica":   # l'utente preme «Publish release»
            for r in rel.values():
                if r["tag_name"] == u.query:
                    r["draft"] = False
            return self.manda({})
        if p == "/api/graphql":
            v = json.loads(corpo)["variables"]
            d = next((r for r in rel.values() if r["tag_name"] == v["tagName"] and self.vede(r)), None)
            return self.manda({"data": {"repository": {"release": d and {"databaseId": d["id"], "isDraft": d["draft"]}}}})
        if p == REPO + "/issues" and m == "GET":
            return self.manda([r for r in sorted(segn.values(), key=lambda r: -r["number"]) if r["state"] == "open" or "state=all" in u.query])
        if p == REPO + "/issues" and m == "POST":
            d, i = json.loads(corpo), nuovo()
            chi = "un-altro" if "altro" in self.headers.get("Authorization", "") else "github-actions[bot]"
            segn[i] = {"number": i, "title": d["title"], "body": d.get("body"), "state": "open", "user": {"login": chi}, "commenti": []}
            return self.manda(segn[i], 201)
        if x := re.fullmatch(REPO + r"/issues/(\d+)(/comments)?", p):
            r = segn[int(x[1])]
            if x[2] and m == "POST":
                r["commenti"].append(json.loads(corpo)["body"])
                return self.manda({"id": nuovo()}, 201)
            if m == "PATCH":
                r.update({k: v for k, v in json.loads(corpo).items() if k in ("title", "body", "state")})
            return self.manda(r)
        if p == REPO:
            return self.manda({"full_name": "ic8tem/YA-CONTEST", "default_branch": "main"})
        if p == REPO + "/releases" and m == "GET":
            return self.manda([self.mostra(r) for r in sorted(rel.values(), key=lambda r: -r["id"]) if self.vede(r)])
        if p == REPO + "/releases" and m == "POST":
            d = json.loads(corpo)
            i = nuovo()
            rel[i] = {"id": i, "draft": d.get("draft", False), "prerelease": d.get("prerelease", False), "tag_name": d["tag_name"], "name": d.get("name"),
                      "body": d.get("body"), "target_commitish": d.get("target_commitish"), "html_url": f"{base}/pagina/{i}", "url": f"{base}{REPO}/releases/{i}",
                      "upload_url": f"{base}/carica/{i}/assets{{?name,label}}", "file": []}
            return self.manda(self.mostra(rel[i]), 201)
        if p == REPO + "/releases/latest":
            s = [r for r in rel.values() if not r["draft"] and not r["prerelease"]]
            s.sort(key=lambda r: [int(x) for x in re.findall(r"\d+", r["tag_name"])])
            return self.manda(self.mostra(s[-1])) if s else self.manda({"message": "Not Found"}, 404)
        if x := re.fullmatch(REPO + "/git/matching-refs/tags/(.*)", p):   # il tag c'è solo dopo la pubblicazione
            return self.manda([{"ref": "refs/tags/" + r["tag_name"]} for r in rel.values() if not r["draft"] and r["tag_name"].startswith(x[1])])
        if x := re.fullmatch(r"/scarica/(\d+)", p):   # indirizzo pubblico di un file: solo delle release pubblicate
            a = next((a for r in rel.values() if not r["draft"] for a in r["file"] if a["id"] == int(x[1])), None)
            return self.manda(a["dati"], tipo="application/octet-stream") if a else self.manda({"message": "Not Found"}, 404)
        if x := re.fullmatch(REPO + "/releases/tags/(.+)", p):
            r = next((r for r in rel.values() if r["tag_name"] == x[1] and not r["draft"]), None)
            return self.manda(self.mostra(r)) if r else self.manda({"message": "Not Found"}, 404)
        if x := re.fullmatch(REPO + r"/releases/(\d+)(/assets)?", p):
            r = rel.get(int(x[1]))
            if not r or not self.vede(r):
                return self.manda({"message": "Not Found"}, 404)
            if m == "PATCH":
                r.update({k: v for k, v in json.loads(corpo).items() if k in ("tag_name", "name", "body", "draft", "prerelease", "target_commitish")})
            return self.manda(self.mostra(r)["assets"] if x[2] else self.mostra(r))
        if x := re.fullmatch(r"/carica/(\d+)/assets", p):
            r, nome = rel[int(x[1])], urllib.parse.parse_qs(u.query)["name"][0]
            if any(a["name"] == nome for a in r["file"]):
                return self.manda({"message": "already_exists"}, 422)
            i = nuovo()
            a = {"id": i, "name": nome, "size": len(corpo), "state": "uploaded", "digest": "sha256:" + hashlib.sha256(corpo).hexdigest(),
                 "url": f"{base}{REPO}/releases/assets/{i}", "browser_download_url": f"{base}/scarica/{i}", "dati": corpo}
            r["file"].append(a)
            return self.manda({k: v for k, v in a.items() if k != "dati"}, 201)
        if x := re.fullmatch(REPO + r"/releases/assets/(\d+)", p):
            for r in rel.values():
                for a in r["file"]:
                    if a["id"] == int(x[1]):
                        if m == "DELETE":
                            r["file"].remove(a)
                            self.send_response(204)
                            return self.end_headers()
                        return self.manda(a["dati"], tipo="application/octet-stream")
        self.manda({"message": "Not Found"}, 404)

    do_GET = do_POST = do_PATCH = do_DELETE = fai


srv = http.server.ThreadingHTTPServer(("127.0.0.1", porta), H)
c = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
c.load_cert_chain(os.path.join(cart, "cert.pem"), os.path.join(cart, "chiave.pem"))
srv.socket = c.wrap_socket(srv.socket, server_side=True)
srv.serve_forever()
