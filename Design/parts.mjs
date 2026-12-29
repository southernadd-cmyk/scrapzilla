// Does every part, rival crew and hazard earn its place? node parts.mjs <share> <mk> <fights>
import {PARTS,CREWS,HAZARDS,yard,play,over,met} from './yard.mjs';
const mark=+(process.argv[2]||1),N=+(process.argv[3]||40),r=Math.random,R=n=>r()*n|0,avg=a=>a.length?Math.round(a.reduce((x,y)=>x+y,0)/a.length*100):0;
const of=k=>PARTS.map((p,i)=>i).filter(i=>PARTS[i].slot===k),row={},crew=CREWS.map(()=>[]),haz={},deal={};
for(const p of PARTS.keys()){const per=CREWS.map(()=>[]);for(let c=0;c<CREWS.length;c++)for(let i=0;i<N;i++){const kit=[0,1,2].map(k=>PARTS[p].slot===k?p:of(k)[R(9)]),y=yard(3,c),s=play(y,kit,[mark,mark,mark]),w=+(over(s)==='won');per[c].push(w);crew[c].push(w);for(const h of y.hazards)(haz[h]??=[]).push(w);if(w)(deal[y.deal]??=[]).push(+met(s,y))}
 row[p]=per}
console.log('mk',mark,' '.repeat(12)+CREWS.map(c=>c.name.slice(0,8).padStart(9)).join('')+'      all');for(const p of PARTS.keys())console.log(PARTS[p].name.padEnd(17)+row[p].map(a=>String(avg(a)).padStart(9)).join('')+String(avg(row[p].flat())).padStart(9));
console.log('crews'.padEnd(17)+crew.map(a=>String(avg(a)).padStart(9)).join(''));console.log(Object.entries(haz).map(([k,a])=>k+' '+avg(a)).join('  '),'| contracts met by winners:',Object.entries(deal).map(([k,a])=>k+' '+avg(a)).join('  '));
