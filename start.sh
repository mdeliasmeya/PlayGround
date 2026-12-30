#!/usr/bin/env bash
set -euo pipefail

# Build and serve the project itself; runtime metadata stays outside its source tree.
PROJECT_DIR="${PROJECT_DIR:-$(cd "$(dirname "$0")" && pwd -P)}"
cd "$PROJECT_DIR"
PROJECT_DIR="$(pwd -P)"
DIST_DIR="$PROJECT_DIR/dist"
PORT="${PORT:-3000}"

run() {
  /usr/bin/time -p "$@"
}

run mkdir -p "$DIST_DIR"

# Install/build only when this project declares a Node package. The current
# Unity-only repository has no web dependencies, so its preview is built below.
if [[ -f package.json ]]; then
  if [[ -f package-lock.json ]]; then
    run npm ci
  else
    run npm install
  fi
  if run node -e 'process.exit(require("./package.json").scripts?.build ? 0 : 1)'; then
    run npm run build
  fi
fi

if [[ ! -s "$DIST_DIR/index.html" ]]; then
  run tee "$DIST_DIR/index.html" >/dev/null <<'HTML'
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <meta name="theme-color" content="#101611">
  <meta name="description" content="MEYA Battle Royale — a real Photon Fusion multiplayer foundation for Unity.">
  <title>MEYA — Battle Royale Foundation</title>
  <style>
    @import url('https://fonts.googleapis.com/css2?family=DM+Mono:wght@400;500&family=Manrope:wght@400;500;600;700;800&display=swap');
    :root{color-scheme:dark;--bg:#101611;--panel:#19221b;--panel2:#202b23;--line:#354239;--text:#f0f3e9;--muted:#a3afa1;--lime:#c8f169;--orange:#ff875c}
    *{box-sizing:border-box}body{margin:0;background:radial-gradient(ellipse at 74% 12%,#35432d 0,transparent 31%),var(--bg);color:var(--text);font-family:Manrope,system-ui,sans-serif;min-height:100vh}
    .shell{max-width:1160px;margin:auto;padding:28px 42px 44px}.topbar{height:44px;display:flex;align-items:center;justify-content:space-between;margin-bottom:50px}
    .brand{display:flex;align-items:center;gap:12px;font-size:13px;font-weight:800;letter-spacing:.18em}.mark{width:32px;height:32px;border-radius:10px;background:var(--lime);display:grid;place-items:center;color:#162017;font-size:18px;font-weight:900;clip-path:polygon(0 0,100% 0,100% 75%,75% 100%,0 100%)}
    .top-note,.eyebrow,.mono{font-family:'DM Mono',monospace;text-transform:uppercase;letter-spacing:.13em;font-size:10px}.top-note{color:var(--muted);display:flex;gap:9px;align-items:center}.dot{width:7px;height:7px;border-radius:50%;background:var(--lime);box-shadow:0 0 12px #c8f169a0}
    .hero{display:grid;grid-template-columns:1.04fr .96fr;gap:42px;align-items:center;min-height:410px}.eyebrow{color:var(--lime);display:flex;align-items:center;gap:10px;margin-bottom:22px}.eyebrow:before{content:'';width:26px;height:1px;background:var(--lime)}h1{font-size:clamp(50px,7vw,91px);line-height:.91;letter-spacing:-.075em;margin:0;font-weight:800}h1 span{display:block;color:var(--lime)}.lede{color:#c1cbbd;line-height:1.75;font-size:14px;max-width:450px;margin:25px 0 26px}.actions{display:flex;gap:12px;align-items:center}.button{background:var(--lime);color:#182119;text-decoration:none;padding:13px 18px;border-radius:8px;font-size:12px;font-weight:800}.text-link{color:var(--muted);font-size:11px;text-decoration:none;padding:12px}.text-link:hover{color:var(--text)}
    .island{position:relative;min-height:340px;overflow:hidden;border:1px solid #495746;border-radius:18px;background:linear-gradient(145deg,#34452f,#1d2b24 58%,#15201e);box-shadow:0 24px 70px #0005}.island:before{content:'';position:absolute;inset:0;background:radial-gradient(ellipse at 50% 62%,#8ca85d25,transparent 55%),repeating-linear-gradient(160deg,transparent 0 31px,#ffffff06 32px,#ffffff06 33px);opacity:.85}
    .island svg{position:absolute;width:100%;height:100%;inset:0}.map-label{position:absolute;z-index:2;padding:8px 10px;border:1px solid #ffffff25;border-radius:6px;background:#111a16bd;color:#e3eadc;font:9px 'DM Mono',monospace;letter-spacing:.12em}.label-a{left:10%;top:20%}.label-b{right:9%;top:37%}.label-c{left:22%;bottom:16%}.coords{position:absolute;right:17px;bottom:15px;color:#dce7cf99;font:9px 'DM Mono',monospace;letter-spacing:.12em}.island-tag{position:absolute;z-index:2;left:18px;top:17px;color:#e5efdc;font:9px 'DM Mono',monospace;letter-spacing:.14em}
    .section-head{display:flex;align-items:end;justify-content:space-between;margin:53px 0 16px}.section-head h2{font-size:19px;letter-spacing:-.04em;margin:0}.section-head p{font-size:11px;color:var(--muted);margin:0}.grid{display:grid;grid-template-columns:repeat(4,1fr);gap:12px}.card{background:linear-gradient(150deg,var(--panel2),var(--panel));border:1px solid var(--line);border-radius:11px;padding:17px 17px 16px;min-height:125px}.card .num{font:10px 'DM Mono',monospace;color:var(--lime)}.card h3{font-size:13px;margin:16px 0 5px}.card p{font-size:10px;color:var(--muted);line-height:1.55;margin:0}
    .bottom{display:grid;grid-template-columns:1fr 1fr;gap:12px;margin-top:12px}.status{border:1px solid var(--line);background:#151e18;border-radius:11px;padding:16px 18px;display:flex;justify-content:space-between;align-items:center}.status strong{font-size:11px}.status span{color:var(--muted);font-size:10px}.status .pill{color:var(--orange);border:1px solid #ff875c5c;border-radius:99px;padding:6px 9px;font:9px 'DM Mono',monospace;letter-spacing:.1em;white-space:nowrap}
    footer{margin-top:33px;padding-top:16px;border-top:1px solid #ffffff17;display:flex;justify-content:space-between;color:#849084;font:9px 'DM Mono',monospace;letter-spacing:.1em;text-transform:uppercase}
    @media(max-width:760px){.shell{padding:18px 20px 30px}.topbar{margin-bottom:28px}.top-note{font-size:8px}.hero{grid-template-columns:1fr;gap:26px;min-height:0}.lede{margin:19px 0}.island{min-height:270px}.section-head{margin-top:35px;display:block}.section-head p{margin-top:7px}.grid{grid-template-columns:repeat(2,1fr)}.bottom{grid-template-columns:1fr}.status{gap:10px}.status strong{max-width:50%}footer{gap:12px;font-size:8px}.hero h1{font-size:clamp(56px,16vw,78px)}}
    @media(max-width:380px){.shell{padding-inline:15px}.top-note{letter-spacing:.04em}.grid{gap:8px}.card{padding:13px}.card p{font-size:9px}}
  </style>
</head>
<body>
  <main class="shell">
    <header class="topbar"><div class="brand"><div class="mark">M</div><span>MEYA / BATTLE ROYALE</span></div><div class="top-note"><i class="dot"></i> PROJECT FOUNDATION</div></header>
    <section class="hero">
      <div><div class="eyebrow">MULTIPLAYER PROTOTYPE · UNITY + FUSION 2</div><h1>DROP IN.<span>FIGHT ON.</span></h1><p class="lede">A real-online third-person battle royale foundation. Host-authoritative sessions, synced movement and combat, and a handcrafted low-poly island — ready for Unity setup and independent-client testing.</p><div class="actions"><a class="button" href="#systems">EXPLORE THE FOUNDATION <span aria-hidden="true">↘</span></a><a class="text-link" href="#readiness">Readiness notes</a></div></div>
      <div class="island" aria-label="Abstract map illustration of a low-poly island"><span class="island-tag">FIELD MAP / 01</span><span class="map-label label-a">NORTH RIDGE</span><span class="map-label label-b">OUTPOST 03</span><span class="map-label label-c">SOUTH SHORE</span><span class="coords">34° 08′ N &nbsp; 118° 19′ W</span>
        <svg viewBox="0 0 560 370" role="img" aria-hidden="true"><defs><linearGradient id="land" x1="0" y1="0" x2="1" y2="1"><stop stop-color="#b0c978"/><stop offset=".48" stop-color="#708951"/><stop offset="1" stop-color="#445c43"/></linearGradient><filter id="shadow"><feGaussianBlur stdDeviation="8"/></filter></defs><ellipse cx="285" cy="210" rx="173" ry="102" fill="#070d0a" opacity=".55" filter="url(#shadow)"/><path d="M119 207 147 166 171 159 190 123 225 134 248 103 279 119 301 100 331 124 369 117 380 147 416 155 407 184 439 210 416 236 427 266 390 278 371 306 337 293 309 324 279 303 249 319 228 284 191 288 179 260 147 251 158 224Z" fill="url(#land)" stroke="#d5e59b" stroke-opacity=".65" stroke-width="2"/><path d="m182 180 33-22 28 9 23-26 30 16 31-16 30 23 34 8-18 25-35 5-20 29-34-10-25 20-29-15-30 6-25-24Z" fill="#c4d48a" opacity=".48"/><path d="M205 236q44-42 92-17t90-9" fill="none" stroke="#e9e9bd" stroke-width="4" stroke-linecap="round" stroke-dasharray="2 9" opacity=".85"/><path d="M290 201c-9-25-20-45-38-62m88 74c19-20 34-32 56-38m-124 83c-15 17-28 34-39 51" fill="none" stroke="#f1e7ba" stroke-width="2" stroke-dasharray="3 7" opacity=".6"/><circle cx="299" cy="204" r="8" fill="#c8f169" stroke="#efffc6" stroke-width="3"/><circle cx="299" cy="204" r="17" fill="none" stroke="#c8f169" opacity=".45"/><g fill="#d5e6a1" opacity=".8"><path d="m200 203 8-16 8 16zM211 205l7-14 8 14zM359 258l8-16 8 16zM366 260l7-14 8 14zM271 278l8-16 8 16z"/></g></svg>
      </div>
    </section>
    <section id="systems"><div class="section-head"><h2>Built for the first drop.</h2><p>Reusable systems · real Photon sessions · no simulated opponents</p></div><div class="grid">
      <article class="card"><span class="num">01 / SESSION</span><h3>Join the lobby</h3><p>Quick match, room codes, player join/leave, reconnect and connection feedback.</p></article>
      <article class="card"><span class="num">02 / MOVEMENT</span><h3>Move together</h3><p>Networked third-person movement, synced state, mobile touch and desktop fallback.</p></article>
      <article class="card"><span class="num">03 / COMBAT</span><h3>Fight & recover</h3><p>Host-authoritative shooting, damage, health, death and timed respawn loop.</p></article>
      <article class="card"><span class="num">04 / WORLD</span><h3>Explore the island</h3><p>Deterministic low-poly terrain, ocean, shelters, rocks and foliage primitives.</p></article>
    </div></section>
    <section id="readiness" class="bottom"><div class="status"><div><strong>Photon App ID + Unity setup</strong><br><span>Configure the Fusion project before joining</span></div><span class="pill">SETUP REQUIRED</span></div><div class="status"><div><strong>Online & scale validation</strong><br><span>Independent clients and 50-player load not yet verified</span></div><span class="pill">NOT TESTED</span></div></section>
    <footer><span>MEYA BATTLE ROYALE / PROTOTYPE</span><span>HOST MODE · NOT A TRUSTED DEDICATED SERVER</span></footer>
  </main>
</body>
</html>
HTML
fi

# Publish the static build location for the preview controller.
run mkdir -p /home/runner/work/_temp/omgithub-web
run node -e 'const fs=require("node:fs"); const path=require("node:path"); const project=path.resolve(process.argv[1]); const directory=path.resolve(project, "dist"); fs.writeFileSync("/home/runner/work/_temp/omgithub-web/deployment-output.json", JSON.stringify({project,directory}, null, 2)+"\n");' "$PROJECT_DIR"

# Built-in Node server keeps the static preview dependency-free and foregrounded.
run node --input-type=module - "$DIST_DIR" <<'NODE'
import { createReadStream } from 'node:fs';
import { stat } from 'node:fs/promises';
import { createServer } from 'node:http';
import { extname, resolve, sep } from 'node:path';
const root = resolve(process.argv[2]);
const port = Number(process.env.PORT || 3000);
if (!Number.isInteger(port) || port < 1 || port > 65535) throw new Error(`Invalid PORT: ${process.env.PORT}`);
const types = { '.html': 'text/html; charset=utf-8', '.css': 'text/css; charset=utf-8', '.js': 'text/javascript; charset=utf-8', '.svg': 'image/svg+xml', '.png': 'image/png', '.json': 'application/json; charset=utf-8' };
const server = createServer(async (request, response) => {
  try {
    const pathname = decodeURIComponent(new URL(request.url || '/', 'http://localhost').pathname);
    let file = resolve(root, `.${pathname}`);
    if (file !== root && !file.startsWith(root + sep)) { response.writeHead(403).end('Forbidden'); return; }
    let info;
    try { info = await stat(file); } catch { response.writeHead(404).end('Not found'); return; }
    if (info.isDirectory()) file = resolve(file, 'index.html');
    const finalInfo = await stat(file);
    if (!finalInfo.isFile()) { response.writeHead(404).end('Not found'); return; }
    response.writeHead(200, { 'Content-Type': types[extname(file)] || 'application/octet-stream', 'Content-Length': finalInfo.size, 'Cache-Control': 'no-cache' });
    createReadStream(file).pipe(response);
  } catch (error) { response.writeHead(400).end('Bad request'); }
});
server.listen(port, '0.0.0.0', () => console.log(`MEYA static preview serving ${root} on 0.0.0.0:${port}`));
NODE
