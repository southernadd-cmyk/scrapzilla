// Writes sample exchanges from the design rules, for the C# rules to reproduce.
import {P,clash} from '../Design/rules.mjs';import fs from 'fs';
let z=7;const R=n=>(z=(z*48271)%2147483647)%n,out=[];
for(let i=0;i<1500;i++){const p={...P,smash:4+R(3),rush:2+R(2),brace:3+R(3),slip:2+R(2)},u=R(3);p.strike=[1+u,1+u,3+u];
 const s={h:1+R(15),e:1+R(15),arm:R(4),leg:R(4),heat:R(4),up:R(2),last:R(4)};
 for(let m=0;m<4;m++)for(let r=0;r<3;r++){const n=clash(s,m,r,p);out.push([p.smash,p.rush,u,p.brace,p.slip,s.h,s.e,s.arm,s.leg,s.heat,s.up,s.last,m,r,n.h,n.e,n.arm,n.leg,n.heat,n.up,n.last,n.hit,n.took,n.read,n.burnt].join(' '))}}
fs.writeFileSync(new URL('clashes.txt',import.meta.url),out.filter((_,i)=>i%6===0||i<600).join('\n')+'\n');
