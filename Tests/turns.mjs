// Plays the design's own rules and writes every turn down, for the C# rules to reproduce.
import {PARTS,CREWS,KIND,yard,begin,options,act,over,cells,met,fair} from '../Design/yard.mjs';import fs from 'fs';
let z=11;const roll=()=>(z=z*48271%2147483647)/2147483647,pick=a=>a[roll()*a.length|0],out=[];
const of=k=>PARTS.map((p,i)=>i).filter(i=>PARTS[i].slot===k),flat=s=>{const{log,guard,bounce,safe,rise,spent,...r}=s;return r};
out.push(JSON.stringify({parts:PARTS.map(p=>[p.id,p.name,p.from,p.does,p.two]),kinds:Object.entries(KIND).map(([k,v])=>[k,v.name,String(v.hp),String(v.bite),v.from||'',v.does]),crews:CREWS.map(c=>[c.name,c.cast])}));
for(let g=0;g<520;g++){const kit=[g%9,9+(g/9|0)%9,18+(g*5+(g/81|0))%9],mk=[1+roll()*2|0,1+roll()*2|0,1+roll()*2|0],seed=z,n=1+g%5,crew=g%8,y=yard(n,crew,roll);
 out.push(JSON.stringify({seed,n,crew,y}));let s=begin(y,kit,mk,roll()*5|0);while(!over(s)&&s.turn<44){const os=options(s,kit,mk),o=pick(os),w=act(s,o,kit,mk);
  if(roll()<.5)out.push(JSON.stringify({kit,mk,s:flat(s),opts:os,cells:s.foes.map(f=>cells(s,f)),o,w:flat(w),log:w.log.map(l=>[l.t,l.who,l.x,l.n,l.why].join()),over:over(w),met:met(w,y),deal:y}));s=w}}
// The guarantee that every yard can be won must choose the same yards too.
for(let g=0;g<60;g++){const seed=z,n=1+g%5,crew=g%8,bag=[0,9,18,...Array.from({length:n*2},(_,i)=>(g*7+i*11)%27)],mom=g%5;out.push(JSON.stringify({seed,n,crew,bag,mom,fair:fair(n,crew,bag,mom,roll)}))}
fs.writeFileSync(new URL('turns.txt',import.meta.url),out.join('\n')+'\n');console.log(out.length,'lines');
