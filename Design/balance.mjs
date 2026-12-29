import {P,TELLS,RIVALS,start,clash} from './rules.mjs';
const E=19,key=(h,e,a,l,q,u,z)=>(((((h*E+e)*4+a)*4+l)*4+q)*2+u)*4+z;
export function solve(rival,p=P,T=20){const w=RIVALS[rival],W=w.reduce((a,b)=>a+b),size=13*E*4*4*4*2*4;let V=new Float64Array(size),Q=null;
 for(let t=0;t<T;t++){const N=new Float64Array(size);Q=new Float32Array(size*7*4);
  for(let h=1;h<=12;h++)for(let e=1;e<=p.foe;e++)for(let a=0;a<4;a++)for(let l=0;l<4;l++)for(let q=0;q<4;q++)for(let u=0;u<2;u++)for(let z=0;z<4;z++){const s={h,e,arm:a,leg:l,heat:q,up:u,last:z},k=key(h,e,a,l,q,u,z);
   const out=[];for(let m=0;m<4;m++)for(let r=0;r<3;r++){const n=clash(s,m,r,p);out.push(n.e===0?1:n.h===0?0:V[key(n.h,n.e,n.arm,n.leg,n.heat,n.up,n.last)])}
   let v=0;TELLS.forEach((d,i)=>{let b=0;for(let m=0;m<4;m++){const x=d[0]*out[m*3]+d[1]*out[m*3+1]+d[2]*out[m*3+2];Q[(k*7+i)*4+m]=x;if(x>b)b=x}v+=b*w[i]/W});N[k]=v}
  V=N}return{V,Q,w,W}}
const pick=(d,x=Math.random())=>{for(let i=0;i<d.length;i++)if((x-=d[i])<0)return i;return d.length-1};
export function report(rival,p=P,N=12000,T=20){const S=solve(rival,p,T),out={};
 const counter=[2,1,0];
 const pol={random:()=>Math.random()*4|0,'only strike':()=>0,'only brace':()=>1,'only slip':()=>2,
  'counter likeliest':(s,i)=>counter[TELLS[i].indexOf(Math.max(...TELLS[i]))],
  'same, but vents':(s,i)=>s.heat>=3?3:counter[TELLS[i].indexOf(Math.max(...TELLS[i]))],
  best:(s,i)=>{const o=(key(s.h,s.e,s.arm,s.leg,s.heat,s.up,s.last)*7+i)*4;let b=0;for(let m=1;m<4;m++)if(S.Q[o+m]>S.Q[o+b])b=m;return b}};
 for(const n in pol){let w=0,R=0,left=0,close=0,use=[0,0,0,0],tense=0,dec=0,arm=0,leg=0;for(let g=0;g<N;g++){let s=start(p.hull,p.foe),t=0;while(s.h>0&&s.e>0&&t<60){const i=pick(S.w.map(x=>x/S.W)),m=pol[n](s,i);
    if(n==='best'){const o=(key(s.h,s.e,s.arm,s.leg,s.heat,s.up,s.last)*7+i)*4,q=[...S.Q.slice(o,o+4)].sort((a,b)=>b-a);dec++;if(q[0]-q[1]<.03)tense++}
    use[m]++;s=clash(s,m,pick(TELLS[i]),p);t++}
   if(s.e<=0){w++;left+=s.h;if(s.h<=4)close++;arm+=s.arm===0;leg+=s.leg===0}else if(s.e<=4)close++;R+=t}
  const u=use.reduce((a,b)=>a+b);out[n]={win:Math.round(w/N*100),rounds:+(R/N).toFixed(1),close:Math.round(close/N*100),use:use.map(x=>Math.round(x/u*100)).join('/'),...(n==='best'?{nearTies:Math.round(tense/dec*100),armBroken:Math.round(arm/w*100),legBroken:Math.round(leg/w*100)}:{})}}
 return out}
if(process.argv[1].endsWith('balance.mjs'))for(const r in RIVALS){console.log(r);console.table(report(r,P,20000))}
