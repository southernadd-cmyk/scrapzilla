// A whole run: four fights, damage carries over. After each win: patch the hull, or take a part you did not break.
import {P,TELLS,RIVALS,clash,start} from './rules.mjs';
const G=+(process.argv[2]||3),H=+(process.argv[3]||4),pick=d=>{let x=Math.random()*d.reduce((a,b)=>a+b);for(let i=0;i<d.length;i++)if((x-=d[i])<0)return i;return d.length-1};
const foes=[['Bruiser',8],['Ripper',10],['Schemer',12],['Schemer',14]];
function go(choose){let h=P.hull,p={...P};for(let f=0;f<4;f++){let s=start(h,foes[f][1]);while(s.h>0&&s.e>0){const t=TELLS[pick(RIVALS[foes[f][0]])],m=s.heat>=3?3:[2,1,0][t.indexOf(Math.max(...t))];s=clash(s,m,pick(t),p)}
 if(s.h<=0)return f;h=s.h;if(f<3){const c=choose(h),can=['plate'];if(s.arm)can.push('arm');if(s.leg)can.push('leg');const k=c==='part'?can[Math.random()*can.length|0]:c;
  if(k==='repair'||!can.includes(k))h=Math.min(P.hull,h+H);else if(k==='arm')p={...p,strike:p.strike.map(x=>x+G)};else if(k==='leg')p={...p,slip:p.slip+G};else p={...p,brace:p.brace+G}}}return 4}
const say=(n,c)=>{const N=40000,w=[0,0,0,0,0];for(let i=0;i<N;i++)w[go(c)]++;console.log(n.padEnd(32),'wins run',(w[4]/N*100).toFixed(0)+'%')};
say('always repair',()=>'repair');say('always take a part',()=>'part');say('coin flip',()=>Math.random()<.5?'repair':'part');say('repair only when hurt (6 or less)',h=>h<=6?'repair':'part');say('repair when 8 or less',h=>h<=8?'repair':'part');for(const k of['arm','leg','plate'])say('hurt: repair, else always '+k,h=>h<=8?'repair':k);
