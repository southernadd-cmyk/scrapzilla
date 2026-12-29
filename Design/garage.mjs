// Over a whole run of four yards, does choosing gear pay? Everyone fights equally well (two turns ahead); only the garage differs.
import {RULE,CREW,yard,begin,options,act,over} from './yard.mjs';
const G=+(process.argv[2]||60),mode=process.argv[3],pick=a=>a[Math.random()*a.length|0],names=Object.keys(CREW);
const value=s=>s.hp<=0?-500+s.turn:s.hp*4+s.parts*2-s.foes.reduce((a,f)=>a+3+f.hp*1.5,0)-s.next.length*9+(over(s)?50:0);
const fight=(y,kit,mk)=>{const p={...RULE,kit,mk};if(kit[1]===7&&mk[1]>1)p.hull++;let s=begin(y,p.hull,0,p);while(!over(s)&&s.turn<50){let b=-1e9,c=[];for(const o of options(s,p)){const n=act(s,o,p),q=over(n)?value(n):Math.max(...options(n,p).map(z=>value(act(n,z,p))));if(q>b+.01){b=q;c=[o]}else if(q>b-.01)c.push(o)}s=act(s,pick(c),p)}return s};
const kits=own=>{const o=[];for(const w of[0,3,6])for(const h of[1,4,7])for(const v of[2,5,8])if(own[w]&&own[h]&&own[v])o.push([w,h,v]);return o};
let won=0,yards=0;for(let g=0;g<G;g++){const own=Array(9).fill(0);own[0]=own[1]=own[2]=1;own[pick([3,4,5,6,7,8])]=1;let kit=[0,1,2],i=0;for(;i<4;i++){const crew=pick(names),y=yard(i+1,Math.random,CREW[crew]),mk=k=>k.map(x=>own[x]>1?2:1);
  if(mode==='random')kit=pick(kits(own));
  // A thoughtful player imagines this crew with each build they own.
  if(mode==='match'){let b=-1;for(const k of kits(own)){let w=0;for(let r=0;r<14;r++)w+=over(fight(yard(i+1,Math.random,CREW[crew]),k,mk(k)))==='won';if(w>b){b=w;kit=k}}}
  const s=fight(y,kit,mk(kit));if(over(s)!=='won')break;yards++;for(const x of s.got)own[x]++}if(i===4)won++}
console.log(mode.padEnd(8),'finishes the run',Math.round(won/G*100)+'%','| yards cleared',(yards/G).toFixed(1));
