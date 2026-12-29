// The yard fight: one line of spaces, you, several rivals and a crusher. Nothing is random once a bout starts.
export const N=9,KIND={B:{name:'Bruiser',hp:4,heavy:1},R:{name:'Ripper',hp:3,quick:1},L:{name:'Lobber',hp:2}};
export const RULE={hull:4,crowd:3,press:4,crush:5,bump:1,rest:2,plate:4,bounce:2,blast:1,push:1,tough:5,steam:1,worn:0,slam:2,lift:3,heavy:1,quick:1,cut:3,knock:3,toss:0,kit:[0,1,2],mk:[1,1,1],smash:4,charge:2,lob:2};
// The nine parts in the salvage yard. The weapon is what you do to a rival beside you, the hull is what bracing does, the drive is how you move.
export const CREW={Smashers:['B','B','B','R'],Chargers:['R','R','R','B'],Throwers:['L','L','L','B'],Mixed:['B','R','L']};
export const PARTS=[
 {name:'Axle hammer',does:'Hits 1 and knocks a rival 3 spaces. Bruisers will not budge',two:'hits 2'},{name:'Car bonnet',does:'Brace blocks 1 and bounces 2 back',two:'bounces 3'},{name:'Trolley wheels',does:'Rolls 2 spaces at a time',two:'and rams for 1'},
 {name:'Grab claw',does:'Hooks far rivals and throws near ones. Lobbers only',two:'throws hit 1'},{name:'Boiler',does:'Brace blocks 1 and blasts both neighbours for 1',two:'blasts for 2'},{name:'Tracks',does:'Bulldozes a rival 1 space and hits 1',two:'hits 2'},
 {name:'Disc saw',does:'Cuts for 3 but does not move them',two:'cuts for 4'},{name:'Press plate',does:'Brace blocks everything, then rests',two:'and 1 more health'},{name:'Forklift tyres',does:'Swaps places with a rival, then rests',two:'and hits 1'}];
// A yard with `waves` rivals still to come. Kinds and places vary; from then on nothing is left to chance.
export function yard(waves,roll=Math.random,k=["B","R","L"]){const pick=a=>a[roll()*a.length|0],left=pick([0,1]),right=pick([7,8]);return{foes:[[pick(k),left],[pick(k),right]],next:Array.from({length:waves},()=>pick(k)),loot:Array.from({length:waves+2},()=>roll()*9|0),press:pick([2,3,5,6])}}
export function begin(b,hp=RULE.hull,parts=0,p=RULE){return{x:4,hp,max:p.hull,parts,turn:0,cool:0,worn:0,lift:0,press:{x:b.press??2,t:p.press},foes:b.foes.map(([k,x],i)=>({id:i,k,x,hp:k==='B'?p.tough:KIND[k].hp,dir:x<4?1:-1,aim:null,part:b.loot?.[i]})),next:[...b.next],loot:b.loot||[],got:[],made:b.foes.length,log:[]}}
const copy=s=>({...s,press:{...s.press},foes:s.foes.map(f=>({...f})),next:[...s.next],log:[]});
const on=(s,x)=>s.foes.find(f=>f.x===x&&f.hp>0);
export const over=s=>s.hp<=0?'lost':!s.foes.length&&!s.next.length?'won':'';
// Everything you can do is a place in the yard, never more than five.
export function options(s,p=RULE){const o=[],[w,h,v]=p.kit;for(const d of[-1,1]){const a=s.x+d,f=on(s,a);if(a<0||a>=N)continue;
  if(f){if(w!==3)o.push({do:w===0?'knock':'cut',d,x:a});else if(!s.cool&&!KIND[f.k].heavy&&!(p.quick&&KIND[f.k].quick)&&s.x-d>=0&&s.x-d<N&&!on(s,s.x-d))o.push({do:'throw',d,x:s.x-d});else o.push({do:'punch',d,x:a});
   if(v===5)o.push({do:'push',d,x:a});if(v===8&&!s.lift)o.push({do:'swap',d,x:a})}
  else{let x=a;if(v===2&&a+d>=0&&a+d<N&&(!on(s,a+d)||p.mk[2]>1))x=on(s,a+d)?a:a+d;o.push({do:'drive',d,x});let y=a+d;while(y>=0&&y<N&&!on(s,y))y+=d;const g=y>=0&&y<N&&KIND[on(s,y).k];if(w===3&&!s.cool&&g&&!(p.quick&&g.quick))o.push({do:'hook',d,x:y})}}
 o.push({do:h===4?'blast':'brace',d:0,x:s.x});return o}
function hurt(s,who,n,why,by){if(n<=0)return;if(who==='me'){if(s.braced===7)n=0;else if(s.braced===2)n=Math.max(0,n-1);else if(s.braced===1){n=Math.max(0,n-1);if(by&&by.hp>0)hurt(s,by,s.back,'bounce')}if(!n)return;s.hp=Math.max(0,s.hp-n);s.log.push({t:'hurt',who:'me',x:s.x,n,why})}else{who.hp-=n;s.log.push({t:'hurt',who:who.id,x:who.x,n,why});if(who.hp<=0){s.log.push({t:'dead',who:who.id,x:who.x,why});if(why==='crush')s.hp=Math.min(s.max??RULE.hull,s.hp+1);else{s.parts++;s.got.push(who.part)}}}}
const tidy=s=>{s.foes=s.foes.filter(f=>f.hp>0)};
// The spaces a rival will hit if nothing changes.
export function target(s,f){if(!f.aim)return null;if(f.k==='L')return f.aim.x;if(f.k==='B')return f.x+f.dir;let y=f.x+f.dir;while(y>=0&&y<N&&y!==s.x&&!on(s,y))y+=f.dir;return y}
export function act(old,o,p=RULE){const s=copy(old);s.turn++;s.braced=o.do==='brace'?p.kit[1]:0;s.back=p.bounce+p.mk[1]-1;s.got=[...s.got];if(s.cool)s.cool--;if(s.lift)s.lift--;if(s.worn)s.worn--;if(s.braced===7){if(s.worn)s.braced=p.worn?2:0;else s.worn=p.plate}if(s.braced===0&&o.do==='blast')s.braced=p.steam?2:0;const L=s.log;
 if(o.do==='drive'){s.x=o.x;L.push({t:'move',who:'me',x:s.x})}
 const mk=p.mk,near=on(s,s.x+o.d),shove=(f,d,n,k=p.bump)=>{for(let i=0;i<n&&f.hp>0;i++){const y=f.x+d,g=on(s,y);if(y<0||y>=N||g||y===s.x){hurt(s,f,k,'bump');if(g)hurt(s,g,k,'bump');return false}f.x=y;L.push({t:'move',who:f.id,x:y})}return true};
 if(o.do==='drive'&&p.kit[2]===2&&mk[2]>1){const f=on(s,o.x+o.d);if(f)hurt(s,f,1,'ram')}
 if(o.do==='knock'||o.do==='cut'||o.do==='punch'){L.push({t:'ram',who:'me',d:o.d});hurt(s,near,o.do==='cut'?p.cut+mk[0]-1:o.do==='knock'?mk[0]:1,'hit');if(o.do==='knock')shove(near,o.d,p.heavy&&KIND[near.k].heavy?0:p.knock,p.slam)}
 if(o.do==='throw'){near.x=s.x-o.d;s.cool=p.rest;L.push({t:'flip',who:near.id,x:near.x});hurt(s,near,p.toss+mk[0]-1,'throw')}
 if(o.do==='hook'){const f=on(s,o.x);f.x=s.x+o.d;s.cool=p.rest;L.push({t:'hook',who:f.id,x:f.x})}
 if(o.do==='push'){L.push({t:'ram',who:'me',d:o.d});const was=near.x;hurt(s,near,p.push+mk[2]-1,'push');if(near.hp>0)shove(near,o.d,1);if(near.hp<=0||near.x!==was){s.x=was;L.push({t:'move',who:'me',x:was})}}
 if(o.do==='swap'){const x=near.x;s.lift=p.lift;near.x=s.x;s.x=x;L.push({t:'swap',who:near.id,x:near.x});hurt(s,near,mk[2]-1,'swap')}
 if(o.do==='blast'){L.push({t:'blast',x:s.x});for(const d of[-1,1]){const f=on(s,s.x+d);if(f){hurt(s,f,p.blast+mk[1]-1,'blast');if(f.hp>0)shove(f,d,2)}}}
 tidy(s);
 for(const f of[...s.foes]){if(f.hp<=0||s.hp<=0)continue;
  if(f.aim){const y=target(s,f),g=on(s,y);f.aim=null;
   if(f.k==='R'){const stop=y-f.dir;L.push({t:'charge',who:f.id,x:stop});f.x=stop;if(y<0||y>=N)hurt(s,f,p.bump,'wall')}else L.push({t:f.k==='B'?'smash':'lob',who:f.id,x:y});
   const n=f.k==='B'?p.smash:f.k==='R'?p.charge:p.lob;if(y===s.x)hurt(s,'me',n,KIND[f.k].name,f);else if(g)hurt(s,g,n,KIND[f.k].name)}
  else{const d=Math.sign(s.x-f.x),far=Math.abs(s.x-f.x),free=y=>y>=0&&y<N&&y!==s.x&&!on(s,y),go=y=>{f.x=y;L.push({t:'move',who:f.id,x:y})},aim=()=>{f.dir=d;f.aim={x:s.x};L.push({t:'aim',who:f.id})};
   if(f.k==='B'){f.dir=d;if(far===1)aim();else if(free(f.x+d))go(f.x+d)}
   if(f.k==='R'){f.dir=d;if(far===1&&free(f.x-d))go(f.x-d);else aim()}
   if(f.k==='L'){f.dir=d;if(far===1&&free(f.x-d))go(f.x-d);else aim()}}}
 tidy(s);
 if(--s.press.t<=0){L.push({t:'crush',x:s.press.x});if(s.x===s.press.x)hurt(s,'me',p.crush,'crush');const f=on(s,s.press.x);if(f)hurt(s,f,p.crush,'crush');s.press.t=p.press;tidy(s)}
 if(s.hp>0&&s.next.length&&s.foes.length<(p.crowd||2)){const e=s.x<N/2?N-1:0,k=s.next[0],x=!on(s,e)&&s.x!==e?e:N-1-e;if(!on(s,x)&&s.x!==x){s.next.shift();s.foes.push({id:s.made,part:s.loot[s.made++],k,x,hp:k==='B'?p.tough:KIND[k].hp,dir:x?-1:1,aim:null});L.push({t:'enter',who:s.made-1,x})}}
 return s}
