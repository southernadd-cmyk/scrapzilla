// Is there a point to the garage, and is every yard fair? Whole five-yard runs, each with a different habit. node garage.mjs <runs> <habits>
import {PARTS,START,YARDS,fair,kits,marks,play,over,met} from './yard.mjs';
const N=+(process.argv[2]||30),R=n=>Math.random()*n|0;
// Keep the parts that open up the most: a second copy of something fitted, or something new.
const keep=(got,bag,kit,n)=>[...got].sort((a,b)=>(kit.includes(b)?2:!bag.includes(b))-(kit.includes(a)?2:!bag.includes(a))).slice(0,n);
function run(habit){const bag=[...START,R(27)];let kit=[...START],mom=0,tries=0,first=0;
 for(let n=1;n<=YARDS;n++){for(let t=0;;t++){const y=fair(n,R(n<3?4:8),bag,mom),all=kits(bag,Math.random,1e9);
   if(habit==='random')kit=all[R(all.length)];
   if(habit==='match'){let best=-1;for(const k of kits(bag,Math.random,10).concat([kit])){let q=0;for(let i=0;i<3;i++){const s=play(y,k,marks(k,bag),1,Math.random,mom);q+=(over(s)==='won'?10:0)+s.hp}if(q>best){best=q;kit=k}}}
   const s=play(y,kit,marks(kit,bag),2,Math.random,mom);tries++;if(over(s)==='won'){if(!t)first++;mom=s.mom;bag.push(...keep([...new Set(s.got)],bag,kit,2));if(met(s,y))bag.push(R(27));break}if(tries>=15)return[n-1,tries,first]}}
 return[YARDS,tries,first]}
for(const h of(process.argv[3]||'never,random,match').split(',')){const a=Array.from({length:N},()=>run(h)),m=i=>a.reduce((x,y)=>x+y[i],0)/N;console.log(h.padEnd(8),'cleared all five within 15 fights',Math.round(a.filter(x=>x[0]===YARDS).length/N*100)+'%','| without a loss',Math.round(a.filter(x=>x[2]===YARDS).length/N*100)+'%','| fights',m(1).toFixed(1))}
