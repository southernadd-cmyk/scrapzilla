// Is there a point to the garage? Whole five-yard runs, each with a different habit between yards. node garage.mjs <runs>
import {PARTS,CREWS,START,YARDS,yard,play,over,met} from './yard.mjs';
const N=+(process.argv[2]||30),R=n=>Math.random()*n|0;
const mks=(kit,bag)=>kit.map(p=>bag.filter(q=>q===p).length>1?2:1);
const kits=bag=>{const u=k=>[...new Set(bag)].filter(p=>PARTS[p].slot===k),o=[];for(const a of u(0))for(const b of u(1))for(const c of u(2))o.push([a,b,c]);return o};
function run(habit){const bag=[...START];let kit=[...START];for(let i=0;i<3;i++){const p=R(27);if(i===0)bag.push(p)}
 for(let n=1;n<=YARDS;n++){const y=yard(n,R(n<3?4:8)),all=kits(bag);
  if(habit==='random')kit=all[R(all.length)];
  if(habit==='match'){let best=-1;const some=all.length>10?Array.from({length:10},()=>all[R(all.length)]).concat([kit]):all;for(const k of some){let q=0;for(let i=0;i<3;i++){const s=play(y,k,mks(k,bag),1);q+=(over(s)==='won'?10:0)+s.hp}if(q>best){best=q;kit=k}}}
  const s=play(y,kit,mks(kit,bag),2);if(over(s)!=='won')return n-1;bag.push(...s.got);if(met(s,y))bag.push(R(27))}
 return YARDS}
for(const h of(process.argv[3]||'never,random,match').split(',')){const a=Array.from({length:N},()=>run(h));console.log(h.padEnd(8),'cleared all',Math.round(a.filter(x=>x===YARDS).length/N*100)+'%','average yards',(a.reduce((x,y)=>x+y,0)/N).toFixed(2),'stopped at',[0,1,2,3,4].map(k=>a.filter(x=>x===k).length).join('/'))}
