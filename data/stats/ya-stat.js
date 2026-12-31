// YA-CONTEST — GPL-3.0-or-later — grafici, tabelle e mappa delle pagine statistiche (nessuna libreria esterna)
// Mappa: stile e regole delle etichette da YA-PROP di IC8TEM (GPL-3.0), riscritti qui per la pagina.
(function(){'use strict';
const D=window.YA,T=D.t,$=(s,e)=>(e||document).querySelector(s),nf=new Intl.NumberFormat(document.documentElement.lang),F=n=>nf.format(n);
const el=(t,a,...k)=>{const e=document.createElement(t);for(const i in a||{})i==='class'?e.className=a[i]:i.startsWith('on')?e[i]=a[i]:e.setAttribute(i,a[i]);e.append(...k.filter(x=>x!=null));return e};
const css=n=>getComputedStyle(document.documentElement).getPropertyValue(n).trim();
const redraw=[];
// tema chiaro e scuro
const tb=$('#theme');if(tb)tb.onclick=()=>{const r=document.documentElement,dark=r.dataset.theme?r.dataset.theme==='dark':matchMedia('(prefers-color-scheme:dark)').matches;r.dataset.theme=dark?'light':'dark';redraw.forEach(f=>f())};
matchMedia('(prefers-color-scheme:dark)').addEventListener('change',()=>redraw.forEach(f=>f()));
// riquadro del mouse
let tip;function showTip(x,y,...k){if(!tip){tip=el('div',{class:'tip'});document.body.append(tip)}tip.replaceChildren(...k);tip.hidden=false;const r=tip.getBoundingClientRect();
 tip.style.left=Math.max(4,Math.min(innerWidth-r.width-4,x+14))+'px';tip.style.top=(y+r.height+18>innerHeight?y-r.height-12:y+14)+'px'}
function hideTip(){if(tip)tip.hidden=true}
const color=i=>`var(--s${i+1})`;
const bandName=b=>{const s=/^\d+$/.test(b)?b+' m':b.replace(/^([\d.]+)(\D+)$/,'$1 $2');return document.documentElement.dir==='rtl'?'\u2066'+s+'\u2069':s};

// ------------------------------------------------------------------ tabella ordinabile
function table(cols,rows,o){o=o||{};const t=el('table'),hd=el('tr'),bd=el('tbody');let sort=o.sort??-1,dir=o.dir||-1;
 const cell=(c,r)=>{const v=c.v(r);return el('td',c.n?{class:'n'}:{},c.html?c.html(r):typeof v==='number'?(c.f||F)(v):v??'')};
 const fill=()=>{let q=rows.slice();if(sort>=0){const c=cols[sort];q.sort((a,b)=>{const x=c.v(a),y=c.v(b);return dir*(typeof x==='number'&&typeof y==='number'?x-y:String(x??'').localeCompare(String(y??'')))})}
  bd.replaceChildren(...q.map((r,i)=>{const tr=el('tr',r.off?{class:'off'}:{},...cols.map(c=>c.pos?el('td',{class:'n'},r.off?'–':String(i+1)):cell(c,r)));return tr}));
  [...hd.children].forEach((h,i)=>{i===sort?h.setAttribute('aria-sort',dir<0?'descending':'ascending'):h.removeAttribute('aria-sort')})};
 cols.forEach((c,i)=>{const th=el('th',c.n||c.pos?{class:'n',scope:'col'}:{scope:'col'});if(c.pos||o.fixed)th.textContent=c.h;else th.append(el('button',{type:'button',onclick(){if(sort===i)dir=-dir;else{sort=i;dir=c.n?-1:1}fill()}},c.h));hd.append(th)});
 t.append(el('thead',{},hd),bd);fill();return{node:el('div',{class:'scroll'},t),set(r){rows=r;fill()}}}

// ------------------------------------------------------------------ grafici
const NS='http://www.w3.org/2000/svg',sv=(t,a,...k)=>{const e=document.createElementNS(NS,t);for(const i in a)e.setAttribute(i,a[i]);e.append(...k);return e};
function ticks(max){const p=Math.pow(10,Math.floor(Math.log10(max/4||1)));const s=[1,2,5,10].map(m=>m*p).find(x=>max/x<=5)||1,st=Math.max(1,s),a=[];for(let v=0;v<max+st;v+=st)a.push(v);return a}
const hour=t=>{const d=new Date(t);return String(d.getUTCHours()).padStart(2,'0')};
const day=t=>new Date(t).toLocaleDateString(document.documentElement.lang,{day:'numeric',month:'short',timeZone:'UTC'});
function frame(box,h,max,n,x){const W=Math.max(300,box.clientWidth||700),tk=ticks(max),top=tk[tk.length-1],L=Math.max(46,F(top).length*7.2+12),R=14,B=36,y=v=>h-B-(h-B-10)*v/top;const s=sv('svg',{viewBox:`0 0 ${W} ${h}`,role:'img'});
 for(const v of tk)s.append(sv('line',{x1:L,x2:W-R,y1:y(v),y2:y(v),stroke:v?'var(--line)':'var(--axis)'}),sv('text',{x:L-6,y:y(v)+4,'text-anchor':'end'},F(v)));return{s,W,L,R,B,y,h}}
function xlabels(f,n,cx,t){const every=[1,2,3,4,6,12,24].find(e=>(f.W-f.L-f.R)/n*e>30)||24;let last='';
 for(let i=0;i<n;i++){const H=new Date(t(i)).getUTCHours();if(H%every===0)f.s.append(sv('text',{x:cx(i),y:f.h-f.B+16,'text-anchor':'middle'},hour(t(i))));const d=day(t(i));if(d!==last){last=d;if(n-i>2)f.s.append(sv('text',{x:cx(i),y:f.h-4,'text-anchor':i?'middle':'start'},d))}}}
function legend(names){return el('div',{class:'legend'},...names.map((b,i)=>el('span',{},el('i',{style:'background:'+color(i)}),b)))}
/** QSO per ora, a colonne impilate per banda */
function hours(box,H,bands){stack(box,H,bands,(f,cx)=>xlabels(f,H.length,cx,i=>H[i].t),r=>`${day(r.t)} ${hour(r.t)}:00 UTC`,{h:'UTC',v:r=>new Date(r.t).toISOString().slice(0,16).replace('T',' ')})}
/** QSO per distanza */
function bins(box,H,bands){const st=H.length>1?H[1].l-H[0].l:100;stack(box,H,bands,(f,cx)=>{const e=Math.ceil(H.length*40/(f.W-60));H.forEach((r,i)=>{if(i%e===0)f.s.append(sv('text',{x:cx(i),y:f.h-f.B+16,'text-anchor':'middle'},F(r.l)))})},r=>`${F(r.l)}–${F(r.l+st)} km`,{h:'km',n:1,v:r=>r.l})}
function stack(box,H,bands,xl,name,col){const draw=()=>{const max=Math.max(1,...H.map(r=>r.n.reduce((a,b)=>a+b,0))),f=frame(box,260,max,H.length),w=(f.W-f.L-f.R)/H.length,bw=Math.min(24,Math.max(2,w-2)),cx=i=>f.L+w*(i+.5);
 xl(f,cx);
 H.forEach((r,i)=>{let acc=0;const top=r.n.reduce((a,v,k)=>v?k:a,-1);r.n.forEach((v,k)=>{if(!v)return;const y1=f.y(acc),y2=f.y(acc+v);acc+=v;const g=k===top?0:Math.min(2,(y1-y2)/3),h=Math.max(.5,y1-y2-g),ra=k===top?Math.min(4,h,bw/2):0,x=cx(i)-bw/2,yt=y2+g;
   f.s.append(sv('path',{fill:color(k),d:`M${x} ${yt+h}V${yt+ra}q0 ${-ra} ${ra} ${-ra}h${bw-2*ra}q${ra} 0 ${ra} ${ra}V${yt+h}z`}))});
  const hit=sv('rect',{x:f.L+w*i,y:10,width:w,height:f.h-f.B-10,fill:'transparent'});hit.onpointermove=e=>showTip(e.clientX,e.clientY,el('b',{},`${name(r)} · ${F(r.n.reduce((a,b)=>a+b,0))} QSO`),...r.n.map((v,k)=>v?el('div',{},el('i',{style:'background:'+color(k)}),`${bandName(bands[k])}: ${F(v)}`):null).filter(Boolean));hit.onpointerleave=hideTip;f.s.append(hit)});
 box.replaceChildren(bands.length>1?legend(bands.map(bandName)):'',f.s)};draw();redraw.push(draw);
 box.after(el('details',{},el('summary',{},T.table),table([col,...bands.map((b,k)=>({h:bandName(b),n:1,v:r=>r.n[k]})),{h:T.total,n:1,v:r=>r.n.reduce((a,b)=>a+b,0)}],H).node))}
/** QSO accumulati: una o più linee */
function lines(box,S,t0,unit){unit=unit??'QSO';const n=Math.max(...S.map(s=>s.c.length)),draw=()=>{const f=frame(box,260,Math.max(1,...S.map(s=>s.c[s.c.length-1])),n),w=(f.W-f.L-f.R)/n,x=i=>f.L+w*(i+1),t=i=>t0+i*36e5;xlabels(f,n,i=>f.L+w*(i+.5),t);
 S.forEach((s,k)=>{f.s.append(sv('path',{fill:'none',stroke:color(k),'stroke-width':2,'stroke-linejoin':'round',d:'M'+f.L+' '+f.y(0)+s.c.map((v,i)=>`L${x(i).toFixed(1)} ${f.y(v).toFixed(1)}`).join('')}))});
 const cur=sv('line',{y1:10,y2:f.h-f.B,stroke:'var(--ink2)',visibility:'hidden'}),hit=sv('rect',{x:f.L,y:10,width:f.W-f.L-f.R,height:f.h-f.B-10,fill:'transparent'});
 hit.onpointermove=e=>{const r=f.s.getBoundingClientRect(),i=Math.max(0,Math.min(n-1,Math.round((e.clientX-r.left)*f.W/r.width-f.L)/w-1|0));cur.setAttribute('x1',x(i));cur.setAttribute('x2',x(i));cur.setAttribute('visibility','visible');
  showTip(e.clientX,e.clientY,el('b',{},`${day(t(i))} ${hour(t(i))}:59 UTC`),...S.map((s,k)=>el('div',{},el('i',{style:'background:'+color(k)}),(S.length>1?s.name+': ':'')+F(s.c[Math.min(i,s.c.length-1)])+' '+unit)))};
 hit.onpointerleave=()=>{hideTip();cur.setAttribute('visibility','hidden')};f.s.append(cur,hit);box.replaceChildren(S.length>1?legend(S.map(s=>s.name)):'',f.s)};draw();redraw.push(draw);
 box.after(el('details',{},el('summary',{},T.table),table([{h:'UTC',v:r=>new Date(r.t).toISOString().slice(0,13).replace('T',' ')+':59'},...S.map(s=>({h:S.length>1?s.name:unit,n:1,v:r=>s.c[Math.min(r.i,s.c.length-1)]}))],[...Array(n).keys()].map(i=>({i,t:t0+i*36e5}))).node))}
/** Tabella a due entrate con lo sfondo secondo il valore */
function heat(rows,cols,val,h0){const max=Math.max(1,...rows.flatMap(r=>cols.map(c=>val(r,c)||0)));const t=el('table',{},el('thead',{},el('tr',{},el('th',{scope:'col'},h0),...cols.map(c=>el('th',{class:'n',scope:'col'},c.n)),el('th',{class:'n',scope:'col'},T.total))),
 el('tbody',{},...rows.map(r=>el('tr',{},el('td',{},r.n),...cols.map(c=>{const v=val(r,c)||0;return el('td',v?{class:'n',style:`background:rgba(var(--wash),${(.06+.34*v/max).toFixed(2)})`}:{class:'n'},v?F(v):'·')}),el('td',{class:'n'},F(cols.reduce((a,c)=>a+(val(r,c)||0),0)))))));return el('div',{class:'scroll'},t)}

// ------------------------------------------------------------------ mappa
function map(box,M,bands){const A=window.YAMAP,cv=el('canvas',{tabindex:'0',role:'img','aria-label':T.map}),g=cv.getContext('2d'),RAD=Math.PI/180;
 const parse=s=>s.trim().split('\n').map(l=>l.split(';').map(p=>{const i=p.indexOf(',');return[+p.slice(0,i),+p.slice(i+1)]}));if(!A.L){A.L=parse(A.land);A.B=parse(A.borders)}
 const home=M.home;let azi=false,paths={},k=1,ox=0,oy=0,W=0,H=0,band='',hits=[],first=true;
 const lay={dxcc:M.dxcc.length>0,area:M.area.length>0&&!M.sq.length,iota:M.iota.length>0,sq:M.sq.length>0,path:false};
 const merc=(lon,lat)=>{lat=Math.max(-85,Math.min(85,lat));return[(lon+180)/360,.5-Math.log(Math.tan(Math.PI/4+lat*RAD/2))/(2*Math.PI)]};
 const az=(lon,lat)=>{const f1=home[0]*RAD,f2=lat*RAD,dl=(lon-home[1])*RAD,c=Math.acos(Math.max(-1,Math.min(1,Math.sin(f1)*Math.sin(f2)+Math.cos(f1)*Math.cos(f2)*Math.cos(dl)))),th=Math.atan2(Math.sin(dl)*Math.cos(f2),Math.cos(f1)*Math.sin(f2)-Math.sin(f1)*Math.cos(f2)*Math.cos(dl)),r=c/Math.PI/2;return[.5+r*Math.sin(th),.5-r*Math.cos(th)]};
 const P=(lon,lat)=>azi?az(lon,lat):merc(lon,lat);
 const inside=(ring,x,y)=>{let c=false;for(let i=0,j=ring.length-1;i<ring.length;j=i++){const[a,b]=ring[i],[p,q]=ring[j];if(b>y!==q>y&&x<(p-a)*(y-b)/(q-b)+a)c=!c}return c};
 function build(){const key=azi?'a':'m';if(paths[key])return paths[key];const land=new Path2D(),odd=new Path2D(),coast=new Path2D(),bor=new Path2D(),anti=azi?[home[1]>0?home[1]-180:home[1]+180,-home[0]]:null;let hasOdd=false;
  for(const r of A.L){const over=azi&&inside(r,anti[0],anti[1]),tg=over?odd:land;if(over)hasOdd=true;let pen=false;r.forEach((p,i)=>{const[x,y]=P(p[0],p[1]);i?tg.lineTo(x,y):tg.moveTo(x,y);const cut=Math.abs(p[0])>179.8||p[1]<-89;cut||!pen?coast.moveTo(x,y):coast.lineTo(x,y);pen=!cut});tg.closePath();if(over)tg.arc(.5,.5,.5,0,7)}
  for(const r of A.B)r.forEach((p,i)=>{const[x,y]=P(p[0],p[1]);i?bor.lineTo(x,y):bor.moveTo(x,y)});return paths[key]={land,odd:hasOdd?odd:null,coast,bor}}
 const fit=()=>{if(azi){k=Math.min(W,H)-16;ox=(W-k)/2;oy=(H-k)/2;return}
  // si parte dalla zona dei collegamenti; se sono in tutto il mondo, dal mondo intero centrato sulla stazione
  const pts=[...M.dxcc,...M.sq.map(s=>({lat:s.lat+.5,lon:s.lon+1}))].filter(p=>p.b!=='');if(home)pts.push({lat:home[0],lon:home[1]});
  const q=pts.map(p=>merc(p.lon,p.lat)),xs=q.map(p=>p[0]),ys=q.map(p=>p[1]);let x0=Math.min(...xs),x1=Math.max(...xs),y0=Math.min(...ys),y1=Math.max(...ys);
  if(!q.length||x1-x0>.45){k=Math.max(W,H/.72);const c=home?merc(home[1],home[0])[0]:.53;ox=W/2-c*k;oy=H/2-.45*k;return}
  const m=.012;x0-=m;x1+=m;y0-=m;y1+=m;k=Math.min(W/(x1-x0),H/(y1-y0),40*Math.max(W,H));ox=W/2-(x0+x1)/2*k;oy=H/2-(y0+y1)/2*k};
 // replay: durante la riproduzione contano solo i QSO fino a quel minuto (o.rb, o.rq)
 const R=M.rep;let live=false,pos=0,cur=0,fresh=[];const byKey={};for(const[p,l]of[['d',M.dxcc],['a',M.area],['s',M.sq],['i',M.iota]])for(const o of l)byKey[p+o.k]=o;
 const bs=o=>live?(o.rb||[]):o.b===''?[]:o.b,qs=o=>live?(o.rq||0):o.q,any=o=>bs(o).length>0;
 const has=o=>band?bs(o).includes(band):any(o);
 function draw(){const dpr=devicePixelRatio||1,r=cv.getBoundingClientRect();if(!r.width)return;W=r.width;H=r.height;if(cv.width!==Math.round(W*dpr)||cv.height!==Math.round(H*dpr)){cv.width=Math.round(W*dpr);cv.height=Math.round(H*dpr)}if(first){fit();first=false}
  const p=build(),C=n=>css(n),offs=[];if(azi)offs.push(0);else{let i=Math.floor(-ox/k);for(;i*k+ox<W;i++)offs.push(i)}
  g.setTransform(dpr,0,0,dpr,0,0);g.fillStyle=azi?C('--panel'):C('--sea');g.fillRect(0,0,W,H);
  for(const o of offs){g.setTransform(k*dpr,0,0,k*dpr,(ox+o*k)*dpr,oy*dpr);if(azi){g.beginPath();g.arc(.5,.5,.5,0,7);g.fillStyle=C('--sea');g.fill()}g.fillStyle=C('--land');g.fill(p.land);if(p.odd)g.fill(p.odd,'evenodd');g.lineWidth=1/k;g.strokeStyle=C('--border');g.stroke(p.bor);g.lineWidth=.9/k;g.strokeStyle=C('--coast');g.stroke(p.coast);if(azi){g.beginPath();g.arc(.5,.5,.5,0,7);g.lineWidth=1.2/k;g.stroke()}}
  g.setTransform(dpr,0,0,dpr,0,0);hits=[];const boxes=[],S=(lon,lat,o)=>{const[x,y]=P(lon,lat);return[ox+(x+o)*k,oy+y*k]},ppd=k/360;
  if(lay.sq){const m=Math.max(1,...M.sq.filter(has).map(qs));for(const o of offs)for(const s of M.sq){if(!has(s))continue;const c=[[0,0],[2,0],[2,1],[0,1]].map(d=>S(s.lon+d[0],s.lat+d[1],o));if(c.every(q=>q[0]<0)||c.every(q=>q[0]>W)||c.every(q=>q[1]<0)||c.every(q=>q[1]>H))continue;g.beginPath();c.forEach((q,i)=>i?g.lineTo(...q):g.moveTo(...q));g.closePath();g.fillStyle=`rgba(${C('--sq')},${.25+.6*Math.sqrt(qs(s)/m)})`;g.fill();g.strokeStyle=C('--panel');g.lineWidth=.7;g.stroke();
    const xs=c.map(q=>q[0]),ys=c.map(q=>q[1]);hits.push([Math.min(...xs),Math.min(...ys),Math.max(...xs),Math.max(...ys),s.k,s]);if(!azi&&2*ppd>34){g.font='600 11px system-ui';g.textAlign='center';g.textBaseline='middle';g.fillStyle=C('--ink');g.fillText(s.k,(xs[0]+xs[1])/2,(ys[0]+ys[2])/2)}}}
  if(lay.path&&home){g.strokeStyle=C('--home');g.globalAlpha=.55;g.lineWidth=1;const v=(la,lo)=>[Math.cos(la*RAD)*Math.cos(lo*RAD),Math.cos(la*RAD)*Math.sin(lo*RAD),Math.sin(la*RAD)],a=v(...home);
   for(const d of(M.sq.length?M.sq:M.dxcc)){if(!has(d))continue;const b=M.sq.length?v(d.lat+.5,d.lon+1):v(d.lat,d.lon),w=Math.acos(Math.max(-1,Math.min(1,a[0]*b[0]+a[1]*b[1]+a[2]*b[2])));if(w<.001)continue;const q=[];let pl=home[1];for(let i=0;i<=40;i++){const f=i/40,s1=Math.sin((1-f)*w)/Math.sin(w),s2=Math.sin(f*w)/Math.sin(w),x=a.map((c,j)=>c*s1+b[j]*s2);let lo=Math.atan2(x[1],x[0])/RAD;while(lo-pl>180)lo-=360;while(lo-pl<-180)lo+=360;pl=lo;q.push([lo,Math.atan2(x[2],Math.hypot(x[0],x[1]))/RAD])}
    for(const o of azi?[0]:[offs[0]-1,...offs,offs[offs.length-1]+1]){g.beginPath();q.forEach((e,i)=>{const z=S(e[0],e[1],o);i?g.lineTo(...z):g.moveTo(...z)});g.stroke()}}g.globalAlpha=1}
  // etichette: prima quelle collegate, poi le altre dove c'è posto
  const free=(x0,y0,x1,y1)=>x1>0&&y1>0&&x0<W&&y0<H&&!boxes.some(b=>x0<b[2]&&x1>b[0]&&y0<b[3]&&y1>b[1]);
  if(home)for(const o of offs){const[x,y]=S(home[1],home[0],o);if(x<-9||x>W+9)continue;boxes.push([x-8,y-8,x+8,y+8]);g.beginPath();g.arc(x,y,5.5,0,7);g.fillStyle=C('--home');g.fill();g.lineWidth=2;g.strokeStyle=C('--panel');g.stroke();hits.push([x-9,y-9,x+9,y+9,D.call||'',null])}
  const label=(e,txt,col,on,part,size)=>{for(const o of offs){let[x,y]=S(e.lon,e.lat,o);if(x<-40||x>W+40||y<-20||y>H+20)continue;g.font=(on||part?'600 ':'')+size+'px system-ui';const w=g.measureText(txt).width/2+(on||part?4:2),h=size/2+(on||part?3:1);
    const spot=[[0,0],[0,h*2+1],[0,-h*2-1],[w+4,0],[-w-4,0]].find(q=>free(x+q[0]-w,y+q[1]-h,x+q[0]+w,y+q[1]+h));if(!spot||(!on&&!part&&spot[1]+spot[0]))continue;x+=spot[0];y+=spot[1];boxes.push([x-w-1,y-h-1,x+w+1,y+h+1]);
    g.textAlign='center';g.textBaseline='middle';if(on||part){g.beginPath();g.roundRect(x-w,y-h,2*w,2*h,4);g.fillStyle=on?C(col):C('--panel');g.fill();if(!on){g.lineWidth=1.3;g.strokeStyle=C(col);g.stroke()}}
    g.globalAlpha=on||part?1:.62;g.fillStyle=on?C('--chipink'):C(col);if(!on&&!part){g.lineWidth=2.5;g.strokeStyle=C('--land');g.lineJoin='round';g.strokeText(txt,x,y)}g.fillText(txt,x,y+.5);g.globalAlpha=1;if(on||part)hits.push([x-w,y-h,x+w,y+h,txt,e])}};
  const pass=(list,col,name,worked,size)=>{for(const e of list){const w=any(e);if(w!==worked)continue;const on=w&&has(e);label(e,name(e),col,on,w&&!on,size)}};
  const manyQ=(a,b)=>(b.q||0)-(a.q||0);for(const l of[M.iota,M.area,M.dxcc])if(!l.s){l.sort(manyQ);l.s=1}
  if(lay.iota)pass(M.iota,'--iota',e=>e.k,true,11);
  const detail=azi||ppd>=2.2;if(lay.area&&detail)pass(M.area,'--area',e=>e.k,true,11);if(lay.dxcc)pass(M.dxcc,'--dx',e=>e.k,true,11);if(lay.area&&!detail)pass(M.area,'--area',e=>e.k,true,11);
  if(lay.dxcc&&ppd>1.5)pass(M.dxcc,'--dx',e=>e.k,false,10.5);if(lay.area&&ppd>3.5)pass(M.area,'--area',e=>e.k,false,10.5);
  // replay: un cerchio dove si è appena collegato
  if(live)for(const[e,a]of fresh){const sq=e.sq1,x0=S(sq?e.lon+1:e.lon,sq?e.lat+.5:e.lat,0);for(const o of offs){const x=x0[0]+o*k,y=x0[1];if(x<-20||x>W+20)continue;g.beginPath();g.arc(x,y,7+13*a,0,7);g.globalAlpha=1-a;g.lineWidth=2.5;g.strokeStyle=C('--home');g.stroke();g.globalAlpha=1}}}
 const zoom=(x,y,f)=>{const n=Math.max(Math.min(W,H)*.8,Math.min(k*f,Math.max(W,H)*90));f=n/k;ox=x-(x-ox)*f;oy=y-(y-oy)*f;k=n;draw()};
 const ps=new Map();let moved=0;cv.onpointerdown=e=>{cv.setPointerCapture(e.pointerId);ps.set(e.pointerId,[e.offsetX,e.offsetY]);moved=0;hideTip()};
 cv.onpointerup=cv.onpointercancel=e=>{ps.delete(e.pointerId);if(e.type==='pointerup'&&moved<5)hover(e)};
 cv.onpointermove=e=>{const o=ps.get(e.pointerId);if(!o){hover(e);return}const n=[e.offsetX,e.offsetY];moved+=Math.abs(n[0]-o[0])+Math.abs(n[1]-o[1]);if(ps.size===1){ox+=n[0]-o[0];oy+=n[1]-o[1];ps.set(e.pointerId,n);draw()}else{const other=[...ps].find(q=>q[0]!==e.pointerId)[1],d0=Math.hypot(o[0]-other[0],o[1]-other[1]),d1=Math.hypot(n[0]-other[0],n[1]-other[1]);ps.set(e.pointerId,n);if(d0>0)zoom((n[0]+other[0])/2,(n[1]+other[1])/2,d1/d0)}};
 cv.onpointerleave=hideTip;cv.addEventListener('wheel',e=>{e.preventDefault();zoom(e.offsetX,e.offsetY,Math.exp(-e.deltaY*.0016))},{passive:false});cv.ondblclick=e=>zoom(e.offsetX,e.offsetY,2);
 cv.onkeydown=e=>{const s=60,m={ArrowLeft:[s,0],ArrowRight:[-s,0],ArrowUp:[0,s],ArrowDown:[0,-s]}[e.key];if(m){ox+=m[0];oy+=m[1];draw();e.preventDefault()}else if(e.key==='+'||e.key==='=')zoom(W/2,H/2,1.4);else if(e.key==='-')zoom(W/2,H/2,1/1.4);else if(e.key==='0'){fit();draw()}};
 function hover(e){const h=hits.slice().reverse().find(q=>e.offsetX>=q[0]&&e.offsetX<=q[2]&&e.offsetY>=q[1]&&e.offsetY<=q[3]);if(!h){hideTip();return}const o=h[5];if(!o){showTip(e.clientX,e.clientY,h[4]);return}
  const got=bs(o),no=bands.filter(b=>!got.includes(b));showTip(e.clientX,e.clientY,el('b',{},h[4]+(o.n&&o.n!==h[4]?' · '+o.n:'')),el('div',{},F(qs(o))+' QSO'),bands.length>1?el('div',{},T.worked+': '+(got.map(bandName).join(', ')||'–')):null,bands.length>1&&no.length?el('div',{},T.missing+': '+no.map(bandName).join(', ')):null)}
 const chk=(id,t)=>{const i=el('input',{type:'checkbox'});i.checked=lay[id];i.onchange=()=>{lay[id]=i.checked;draw()};return el('label',{},i,t)},c=el('div',{class:'ctl'});
 if(M.dxcc.length)c.append(chk('dxcc',T.countries));if(M.area.length)c.append(chk('area','Call area'));if(M.iota.length)c.append(chk('iota','IOTA'));if(M.sq.length)c.append(chk('sq',T.squares));if(home)c.append(chk('path',T.paths));
 if(bands.length>1){const s=el('select',{},el('option',{value:''},T.allBands),...bands.map(b=>el('option',{value:b},bandName(b))));s.onchange=()=>{band=s.value;draw()};c.append(el('label',{},T.band,s))}
 if(home){const s=el('select',{},el('option',{value:''},T.mercator),el('option',{value:'1'},T.azimuthal));s.onchange=()=>{azi=!!s.value;fit();draw()};c.append(el('label',{},T.projection,s))}
 c.append(el('button',{type:'button',onclick(){fit();draw()}},T.reset));box.append(c,el('div',{class:'map'},cv));if(R)box.append(player());draw();redraw.push(draw);
 function player(){const N=R.q.length,end=R.q[N-1][0]+1,rng=el('input',{type:'range',min:0,max:end,value:end,'aria-label':T.time}),lab=el('output',{}),sp=el('select',{},...[.5,1,2,4].map(v=>el('option',v===1?{value:v,selected:''}:{value:v},v+'×'))),bt=el('button',{type:'button'},'▶ '+T.replay);let run=0,last=0;
  for(const o of M.sq)o.sq1=1;
  const reset=()=>{for(const i in byKey){byKey[i].rb=null;byKey[i].rq=0}cur=0;fresh=[]};
  const to=m=>{if(m<pos||!live){reset();live=true}pos=m;const near=end/90;for(;cur<N&&R.q[cur][0]<=m;cur++){const q=R.q[cur],b=bands[q[1]];let top=null;for(let i=2;i<q.length;i++){const o=byKey[R.k[q[i]]];if(!o)continue;o.rq=(o.rq||0)+1;if(b&&!(o.rb||(o.rb=[])).includes(b))o.rb.push(b);if(R.k[q[i]][0]!=='d'||!top)top=o}if(top&&(!band||b===band))fresh.push([top,0,q[0]])}
   fresh=fresh.filter(f=>m-f[2]<near).slice(-60);for(const f of fresh)f[1]=(m-f[2])/near;
   const t=R.t0+m*6e4;lab.textContent=`${day(t)} ${new Date(t).toISOString().slice(11,16)} · ${F(cur)} QSO`;rng.value=m;draw()};
  const stop=()=>{cancelAnimationFrame(run);run=0;bt.textContent='▶ '+T.replay};
  const step=n=>{const m=pos+Math.min(200,n-last)*end/40000*sp.value;last=n;if(m>=end){to(end);stop();live=false;draw();return}to(m);run=requestAnimationFrame(step)};
  bt.onclick=()=>{if(run){stop();return}if(!live||pos>=end)to(0);bt.textContent='❚❚ '+T.pause;last=performance.now();run=requestAnimationFrame(step)};
  rng.oninput=()=>{stop();to(+rng.value);if(+rng.value>=end){live=false;draw()}};
  lab.textContent=F(N)+' QSO';return el('div',{class:'ctl play'},bt,rng,lab,el('label',{},T.speed,sp))}
 const all=[...M.iota.map(o=>({...o,z:'IOTA'})),...M.area.map(o=>({...o,z:'Call area'})),...M.dxcc.map(o=>({...o,z:'DXCC'})),...M.sq.map(o=>({...o,z:T.squares}))].filter(o=>o.b!=='');
 box.append(el('details',{},el('summary',{},T.table),table([{h:T.kind,v:r=>r.z},{h:T.code,v:r=>r.k},{h:T.name,v:r=>r.n||''},{h:'QSO',n:1,v:r=>r.q},{h:T.bands,v:r=>r.b.join(' ')}],all,{sort:3}).node))}

// ------------------------------------------------------------------ pagine
const B=D.bands;
if(D.map&&$('#map'))map($('#map'),D.map,B);
if(D.hours&&D.hours.length)hours($('#hours'),D.hours,B);
if(D.cum&&D.cum.length)lines($('#cum'),D.cum,D.t0);
const bc=B.map((b,i)=>({n:bandName(b),i}));
if(D.cont)$('#cont').append(heat(D.cont.map(r=>({n:r[0],v:r[1]})),bc,(r,c)=>r.v[c.i],T.continent));
if(D.mults&&D.mults.length)$('#mults').append(heat(D.mults.map(r=>({n:r[0],v:r[1]})),bc,(r,c)=>r.v[c.i],T.mults));
if(D.dist)bins($('#dist'),D.dist,B);
if(D.odx)$('#odx').append(table([{h:T.station,v:r=>r[0]},{h:T.square,v:r=>r[1]},{h:T.band,v:r=>r[2],html:r=>bandName(r[2])},{h:T.mode,v:r=>r[3]},{h:'UTC',v:r=>r[4]},{h:'km',n:1,v:r=>r[5]}],D.odx,{sort:5}).node);
if(D.top)$('#top').append(table([{h:'DXCC',v:r=>r[0]},{h:T.name,v:r=>r[1]},{h:'QSO',n:1,v:r=>r[2]}],D.top,{sort:2}).node);
if(D.copy)$('#copy').append(table([{h:T.sent,v:r=>r[0]},{h:T.written,v:r=>r[1]},{h:T.times,n:1,v:r=>r[2]}],D.copy,{sort:2}).node);
if(D.cmp){const C=D.cmp,hm=m=>Math.floor(m/60)+':'+String(m%60).padStart(2,'0');
 $('#cmp').append(table([{h:T.station,v:r=>r.name},{h:T.category,v:r=>r.cat},{h:'QSO',n:1,v:r=>r.qso},{h:T.points,n:1,v:r=>r.pts},{h:T.multsShort,n:1,v:r=>r.mult},{h:T.score,n:1,v:r=>r.score},{h:T.onlyHere,n:1,v:r=>r.only},{h:T.breaks,n:1,v:r=>r.brk,f:hm}],C,{sort:5}).node);
 lines($('#cumScore'),D.cumScore,D.t0,'');
 $('#qband').append(heat(C.map(r=>({n:r.name,v:r.q})),bc,(r,c)=>r.v[c.i],T.station));
 if($('#mband'))$('#mband').append(heat(C.map(r=>({n:r.name,v:r.m})),bc,(r,c)=>r.v[c.i],T.station));
 if($('#miss')){const s=el('select',{},...D.miss.map((m,i)=>el('option',{value:i},`${m.name} (${F(m.n)})`))),t=table([{h:T.mults,v:r=>r[0]},{h:T.band,v:r=>r[1],html:r=>r[1].split(' ').map((x,i)=>i?x:bandName(x)).join(' ')},{h:T.workedBy,v:r=>r[2]}],D.miss[0].r);s.onchange=()=>t.set(D.miss[s.value].r);$('#miss').append(el('div',{class:'ctl'},el('label',{},T.missingFor,s)),t.node)}}
if(D.rank){const one=D.rank.every(r=>r.claimed==null),cols=[{h:'#',pos:1},{h:T.station,v:r=>r.call,html:r=>r.page?el('a',{href:r.page},r.call):r.call},{h:T.country,v:r=>r.dxcc},{h:T.category,v:r=>r.cat},{h:'QSO',n:1,v:r=>r.qso},{h:T.points,n:1,v:r=>r.pts},{h:T.multsShort,n:1,v:r=>r.mult},{h:T.score,n:1,v:r=>r.score}];
 if(!one)cols.push({h:T.claimed,n:1,v:r=>r.claimed??''});if(D.crossed)cols.push({h:T.errors,n:1,v:r=>r.err,f:v=>v.toLocaleString(document.documentElement.lang,{minimumFractionDigits:1,maximumFractionDigits:1})+' %'});
 const t=table(cols,D.rank,{fixed:1}),cats=[...new Set(D.rank.filter(r=>!r.off).map(r=>r.cat))].filter(Boolean).sort();
 if(cats.length>1){const s=el('select',{},el('option',{value:''},T.allCats),...cats.map(x=>el('option',{value:x},x)));s.onchange=()=>t.set(D.rank.filter(r=>!s.value||r.cat===s.value));$('#rank').append(el('div',{class:'ctl'},el('label',{},T.category,s)))}$('#rank').append(t.node)}
let rt;addEventListener('resize',()=>{clearTimeout(rt);rt=setTimeout(()=>redraw.forEach(f=>f()),120)});
})();
