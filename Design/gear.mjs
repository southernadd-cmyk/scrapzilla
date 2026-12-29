// Is the garage a real choice? Plays every load-out against crews of different kinds.
import {RULE,PARTS,CREW,yard,begin,options,act,over} from './yard.mjs';
const X=JSON.parse(process.argv[2]||'{}'),G=+(process.argv[3]||40),D=+(process.argv[4]||2),MK=X.marks||[1,1,1];
const value=s=>s.hp<=0?-500+s.turn:s.hp*4+s.parts*2-s.foes.reduce((a,f)=>a+3+f.hp*1.5,0)-s.next.length*9+(over(s)?50:0);
const look=(s,d,p)=>{if(!d||over(s))return value(s);let b=-1e9;for(const o of options(s,p))b=Math.max(b,look(act(s,o,p),d-1,p));return b};
let seed=1;const roll=()=>(seed=seed*48271%2147483647)/2147483647;
const table={},score={};
for(const[c,k]of Object.entries(CREW)){seed=99;const yards=Array.from({length:G},()=>yard(X.waves||4,roll,k));
 for(const w of[0,3,6])for(const h of[1,4,7])for(const v of[2,5,8]){const p={...RULE,...X,kit:[w,h,v],mk:MK};if(h===7&&MK[1]>1)p.hull++;let win=0;
  for(const y of yards){let s=begin(y,p.hull,0,p);while(!over(s)&&s.turn<50){let b=-1e9,c=[];for(const o of options(s,p)){const q=look(act(s,o,p),D-1,p);if(q>b+.01){b=q;c=[o]}else if(q>b-.01)c.push(o)}s=act(s,c[roll()*c.length|0],p)}win+=over(s)==='won'}
  const r=win/G*100;(table[c]??=[]).push([r,[w,h,v]]);for(const id of[w,h,v])((score[PARTS[id].name]??={})[c]??=[]).push(r)}}
const out=[process.argv.slice(2).join(' '),' '.repeat(15)+Object.keys(CREW).map(c=>c.padStart(9)).join('')+'      all'];
for(const id of[0,3,6,1,4,7,2,5,8]){const o=score[PARTS[id].name],m=Object.values(o).map(a=>a.reduce((x,y)=>x+y)/a.length);out.push(PARTS[id].name.padEnd(15)+[...m,m.reduce((a,b)=>a+b)/m.length].map(x=>String(Math.round(x)).padStart(9)).join(''))}
for(const[c,t]of Object.entries(table)){t.sort((a,b)=>b[0]-a[0]);out.push(c.padEnd(9)+' best '+t.slice(0,3).map(([r,k])=>Math.round(r)+'% '+k.map(i=>PARTS[i].name).join('+')).join(' | ')+' | worst '+Math.round(t[26][0])+'%')}
console.log(out.join('\n')+'\n');
