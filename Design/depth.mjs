// Does planning pay? Plays the same bouts with players who look 1, 2, 3... turns ahead.
import {RULE,KIND,yard,N,begin,options,act,over,target} from './yard.mjs';
const p={...RULE,...JSON.parse(process.argv[2]||'{}')},G=+(process.argv[3]||60),pick=a=>a[Math.random()*a.length|0];
const value=s=>s.hp<=0?-500+s.turn:s.hp*4+s.parts*2-s.foes.reduce((a,f)=>a+3+f.hp*1.5,0)-s.next.length*9+(over(s)?50:0);
const look=(s,d)=>{if(!d||over(s))return value(s);let b=-1e9;for(const o of options(s,p))b=Math.max(b,look(act(s,o,p),d-1));return b};
const planner=d=>s=>{let b=-1e9,c=[];for(const o of options(s,p)){const v=look(act(s,o,p),d-1);if(v>b+.01){b=v;c=[o]}else if(v>b-.01)c.push(o)}return pick(c)};
// The one-rule player: get out of the way if marked, otherwise hit whatever is closest.
const rule=s=>{const o=options(s,p),hot=s.foes.some(f=>target(s,f)===s.x)||s.press.t===1&&s.press.x===s.x;if(hot){const m=o.filter(q=>q.do==='drive'&&!s.foes.some(f=>f.aim&&target({...s,x:q.x},f)===q.x));if(m.length)return pick(m)}return o.find(q=>['knock','cut','punch','throw'].includes(q.do))||o.find(q=>q.do==='hook')||pick(o)};
const one=k=>s=>{const o=options(s,p).filter(q=>q.do===k);return o.length?pick(o):pick(options(s,p))};
const players={random:s=>pick(options(s,p)),'only hits':one('knock'),'one rule':rule,...Object.fromEntries([1,2,3,4].map(d=>['plans '+d,planner(d)]))};
const any=()=>yard(p.waves||5);
const set=Array.from({length:G},any),out={};
for(const[n,f]of Object.entries(players)){let w=0,t=0,h=0,u={},pt=0;const g=n.startsWith('plans')&&+n[6]>4?set.slice(0,Math.ceil(G/2)):set;for(const b of g){let s=begin(b,p.hull,0,p);while(!over(s)&&s.turn<60){const o=f(s);u[o.do]=(u[o.do]||0)+1;s=act(s,o,p)}if(over(s)==='won'){w++;h+=s.hp;pt+=s.parts}t+=s.turn}const all=Object.values(u).reduce((a,b)=>a+b);out[n]={win:Math.round(w/g.length*100),hull:+(h/w||0).toFixed(1),parts:+(pt/w||0).toFixed(1),turns:Math.round(t/g.length),...Object.fromEntries(['drive','knock','brace'].map(k=>[k,Math.round((u[k]||0)/all*100)]))}}
console.log(process.argv[2]||'base');console.table(out);
