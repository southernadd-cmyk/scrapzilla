// The yard fight: one line of spaces, you, several rivals and a crusher. Nothing is random once a bout starts.
export const N=9,KIND={B:{name:'Bruiser',hp:4},R:{name:'Ripper',hp:3},L:{name:'Lobber',hp:2}};
export const RULE={hull:4,crowd:3,press:4,crush:5,ram:1,shove:2,bump:1,hook:0,flip:0,rest:2,smash:3,charge:2,lob:2};
// A yard with `waves` rivals still to come. Kinds and places vary; from then on nothing is left to chance.
export function yard(waves,roll=Math.random){const pick=a=>a[roll()*a.length|0],k=["B","R","L"],left=pick([0,1]),right=pick([7,8]);return{foes:[[pick(k),left],[pick(k),right]],next:Array.from({length:waves},()=>pick(k)),press:pick([2,3,5,6])}}
export function begin(b,hp=RULE.hull,parts=0,p=RULE){return{x:4,hp,max:p.hull,parts,turn:0,cool:0,press:{x:b.press??2,t:p.press},foes:b.foes.map(([k,x],i)=>({id:i,k,x,hp:KIND[k].hp,dir:x<4?1:-1,aim:null})),next:[...b.next],made:b.foes.length,log:[]}}
const copy=s=>({...s,press:{...s.press},foes:s.foes.map(f=>({...f})),next:[...s.next],log:[]});
const on=(s,x)=>s.foes.find(f=>f.x===x&&f.hp>0);
export const over=s=>s.hp<=0?'lost':!s.foes.length&&!s.next.length?'won':'';
// Everything you can do is a place in the yard, never more than five.
export function options(s){const o=[];for(const d of[-1,1]){const a=s.x+d,f=on(s,a);if(a<0||a>=N)continue;
  if(f){o.push({do:'ram',d,x:a});if(!s.cool&&s.x-d>=0&&s.x-d<N&&!on(s,s.x-d))o.push({do:'flip',d,x:s.x-d})}
  else{o.push({do:'drive',d,x:a});let y=a+d;while(y>=0&&y<N&&!on(s,y))y+=d;if(!s.cool&&y>=0&&y<N)o.push({do:'hook',d,x:y})}}
 o.push({do:'brace',d:0,x:s.x});return o}
function hurt(s,who,n,why){if(n<=0)return;if(who==='me'){n=Math.max(0,n-(s.braced?1:0));s.hp=Math.max(0,s.hp-n);s.log.push({t:'hurt',who:'me',x:s.x,n,why})}else{who.hp-=n;s.log.push({t:'hurt',who:who.id,x:who.x,n,why});if(who.hp<=0){s.log.push({t:'dead',who:who.id,x:who.x,why});if(why==='crush')s.hp=Math.min(s.max??RULE.hull,s.hp+1);else s.parts++}}}
const tidy=s=>{s.foes=s.foes.filter(f=>f.hp>0)};
// The spaces a rival will hit if nothing changes.
export function target(s,f){if(!f.aim)return null;if(f.k==='L')return f.aim.x;if(f.k==='B')return f.x+f.dir;let y=f.x+f.dir;while(y>=0&&y<N&&y!==s.x&&!on(s,y))y+=f.dir;return y}
export function act(old,o,p=RULE){const s=copy(old);s.turn++;s.braced=o.do==='brace';if(s.cool)s.cool--;const L=s.log;
 if(o.do==='drive'){s.x=o.x;L.push({t:'move',who:'me',x:s.x})}
 if(o.do==='ram'){const f=on(s,o.x);L.push({t:'ram',who:'me',d:o.d});hurt(s,f,p.ram,'ram');for(let i=0;i<p.shove&&f.hp>0;i++){const y=f.x+o.d,g=on(s,y);if(y<0||y>=N||g){hurt(s,f,p.bump,'bump');if(g)hurt(s,g,p.bump,'bump');break}f.x=y;L.push({t:'move',who:f.id,x:y})}}
 if(o.do==='hook'){const f=on(s,o.x);f.x=s.x+o.d;s.cool=p.rest;L.push({t:'hook',who:f.id,x:f.x});hurt(s,f,p.hook,'hook')}
 if(o.do==='flip'){const f=on(s,s.x+o.d);f.x=s.x-o.d;s.cool=p.rest;L.push({t:'flip',who:f.id,x:f.x});hurt(s,f,p.flip,'flip')}
 tidy(s);
 for(const f of[...s.foes]){if(f.hp<=0||s.hp<=0)continue;
  if(f.aim){const y=target(s,f),g=on(s,y);f.aim=null;
   if(f.k==='R'){const stop=y-f.dir;L.push({t:'charge',who:f.id,x:stop});f.x=stop;if(y<0||y>=N)hurt(s,f,p.bump,'wall')}else L.push({t:f.k==='B'?'smash':'lob',who:f.id,x:y});
   const n=f.k==='B'?p.smash:f.k==='R'?p.charge:p.lob;if(y===s.x)hurt(s,'me',n,KIND[f.k].name);else if(g)hurt(s,g,n,KIND[f.k].name)}
  else{const d=Math.sign(s.x-f.x),far=Math.abs(s.x-f.x),free=y=>y>=0&&y<N&&y!==s.x&&!on(s,y),go=y=>{f.x=y;L.push({t:'move',who:f.id,x:y})},aim=()=>{f.dir=d;f.aim={x:s.x};L.push({t:'aim',who:f.id})};
   if(f.k==='B'){f.dir=d;if(far===1)aim();else if(free(f.x+d))go(f.x+d)}
   if(f.k==='R'){f.dir=d;if(far===1&&free(f.x-d))go(f.x-d);else aim()}
   if(f.k==='L'){f.dir=d;if(far===1&&free(f.x-d))go(f.x-d);else aim()}}}
 tidy(s);
 if(--s.press.t<=0){L.push({t:'crush',x:s.press.x});if(s.x===s.press.x)hurt(s,'me',p.crush,'crush');const f=on(s,s.press.x);if(f)hurt(s,f,p.crush,'crush');s.press.t=p.press;tidy(s)}
 if(s.hp>0&&s.next.length&&s.foes.length<(p.crowd||2)){const e=s.x<N/2?N-1:0,k=s.next[0],x=!on(s,e)&&s.x!==e?e:N-1-e;if(!on(s,x)&&s.x!==x){s.next.shift();s.foes.push({id:s.made++,k,x,hp:KIND[k].hp,dir:x?-1:1,aim:null});L.push({t:'enter',who:s.made-1,x})}}
 return s}
