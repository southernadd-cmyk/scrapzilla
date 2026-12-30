// The yard fight: one line of spaces, you, several rivals and whatever the yard has lying about.
// Nothing is random once a bout starts. Unity/Assets/Brawl.cs is the same thing for the game.
export const N=9,ME=-1,CROWD=3,EVERY=4,CRUSH=5,YARDS=5;
// Weapon: what you do to a rival. Hull: what bracing does. Drive: how you move. `two` is the Mk 2 improvement.
export const PARTS=[
 {id:'digger',slot:0,name:'Excavator',from:'Titan',does:'Hits 1 and knocks back 3. Heavy ones take 2',two:'hits 1 more'},
 {id:'claw',slot:0,name:'Hydraulic claw',from:'Crusher',does:'Hooks far rivals, throws or crushes near ones',two:'throws hit 1'},
 {id:'saw',slot:0,name:'Disc saw',from:'Ripper',does:'Cuts for 3, does not move them',two:'cuts for 4'},
 {id:'magnet',slot:0,name:'Magnet',from:'Magnetron',does:'Drags any far rival 2 spaces closer',two:'and hits 1'},
 {id:'burner',slot:0,name:'Burner',from:'Firestorm',does:'Burns everyone within 3 spaces for 1',two:'burns for 2'},
 {id:'scrubber',slot:0,name:'Scrubber drum',from:'Spin Cycle',does:'Hits 1 and spins a rival to face away',two:'hits 2'},
 {id:'harpoon',slot:0,name:'Harpoon',from:'Deep Six',does:'Spears a far rival for 2, then reloads',two:'spears for 3'},
 {id:'pan',slot:0,name:'Frying pan',from:'Lunchbox',does:'Hits 1 and stuns: it misses a turn',two:'hits 2'},
 {id:'fork',slot:0,name:'Hay fork',from:'Haywire',does:'Stabs 2 deep, and whoever is behind',two:'stabs for 3'},
 {id:'grille',slot:1,name:'Truck grille',from:'Crusher',does:'Blocks 1 and bounces 2 back',two:'bounces 3'},
 {id:'boiler',slot:1,name:'Steam boiler',from:'Whistle',does:'Blocks 1, blasts both sides away for 1',two:'blasts for 2'},
 {id:'cage',slot:1,name:'Roll cage',from:'Titan',does:'Blocks everything, then 1 while it rests',two:'1 more health'},
 {id:'washer',slot:1,name:'Washing machine',from:'Spin Cycle',does:'Blocks 1, spins both sides to face away',two:'and hits 1'},
 {id:'telly',slot:1,name:'Television',from:'Dead Air',does:'Every rival loses its aim, then blocks 1',two:'rests less'},
 {id:'fridge',slot:1,name:'Fridge',from:'Cold Snap',does:'Blocks 1, freezes both sides for a turn',two:'freezes for 2'},
 {id:'toaster',slot:1,name:'Toaster',from:'Lunchbox',does:'Blocks 1 and repairs 1, then rests',two:'rests less'},
 {id:'battery',slot:1,name:'Transformer',from:'Blackout',does:'Blocks 1, next hit does 2 more',two:'3 more'},
 {id:'vacuum',slot:1,name:'Vacuum',from:'Dust Devil',does:'Blocks 1, sucks in the nearest each side',two:'and hits 1'},
 {id:'wheels',slot:2,name:'Six wheels',from:'Magnetron',does:'Rolls 2 spaces at a time',two:'and rams for 1'},
 {id:'tracks',slot:2,name:'Tracks',from:'Dust Devil',does:'Bulldozes a rival 1 space for 1',two:'for 2'},
 {id:'spider',slot:2,name:'Spider legs',from:'Ripper',does:'Swaps places with a rival, then rests',two:'and hits 1'},
 {id:'walker',slot:2,name:'Walker legs',from:'Firestorm',does:'Leaps over a rival to the space behind',two:'and hits 1'},
 {id:'roller',slot:2,name:'Road roller',from:'Roadkill',does:'Driving up to a rival hits 1',two:'hits 2'},
 {id:'ram',slot:2,name:'Cowcatcher',from:'Whistle',does:'Drives until it hits something, for 2',two:'for 3'},
 {id:'skis',slot:2,name:'Skis',from:'Cold Snap',does:'Blocks 1 whenever you move',two:'blocks 2'},
 {id:'tractor',slot:2,name:'Tractor',from:'Haywire',does:'Rolls 2, towing a rival behind you for 1',two:'for 2'},
 {id:'stilts',slot:2,name:'Insulated legs',from:'Blackout',does:'Yard hazards never hurt you',two:'1 more health'}];
const ID=Object.fromEntries(PARTS.map((p,i)=>[p.id,i]));
export const START=[ID.digger,ID.grille,ID.wheels];
// bite: damage. heavy: cannot be knocked, hooked or thrown. quick: cannot be hooked or thrown.
export const KIND={
 B:{name:'Bruiser',hp:5,bite:4,heavy:1,from:'Deep Six',does:'Smashes the space in front'},
 R:{name:'Ripper',hp:3,bite:2,quick:1,from:'Ripper',does:'Charges until it hits someone'},
 L:{name:'Lobber',hp:2,bite:2,from:'Firestorm',does:'Lobs at where you stood'},
 S:{name:'Shield',hp:3,bite:2,from:'Roadkill',does:'First hit from the front only breaks its shield'},
 T:{name:'Whistle',hp:4,bite:3,quick:1,from:'Whistle',does:'Charges hard, then needs a rest'},
 P:{name:'Magnetron',hp:3,bite:1,from:'Magnetron',does:'Drags you 2 spaces closer'},
 H:{name:'Dust Devil',hp:3,bite:1,from:'Dust Devil',does:'Blows you 2 spaces away'},
 M:{name:'Mender',hp:2,bite:0,from:'Spin Cycle',does:'Repairs the others'},
 X:{name:'Toaster',hp:1,bite:3,from:'Lunchbox',does:'Blows up both sides, even when wrecked'},
 Z:{name:'Blackout',hp:4,bite:2,from:'Blackout',does:'Zaps the spaces 2 away'},
 K:{name:'Compactor',hp:9,bite:3,heavy:1,from:'Titan',does:'Boss: smashes 2 deep. Half wrecked, it charges'},
 D:{name:'Fuel drum',hp:1,bite:2,does:'Blows up both sides when hit'}};
export const CREWS=[{name:'Smashers',cast:'BBSR',easy:1},{name:'Chargers',cast:'RRTB',easy:1},{name:'Throwers',cast:'LLHB',easy:1},{name:'All sorts',cast:'BRLS',easy:1},
 {name:'Menders',cast:'MBSR'},{name:'Bombers',cast:'XXLB'},{name:'Magnets',cast:'PPTS'},{name:'Live wires',cast:'ZZLX'}];
export const HAZARDS={press:'Crusher: slams every 4 turns',oil:'Oil: anyone who lands on it slides on',wire:'Live wire: hurts whoever ends a turn there',drums:'Fuel drums: blow up when hit',belt:'Belt: carries everyone along each turn',pit:'Open ends: shove rivals off'};
// What clears a yard. Wrecking everyone always does.
export const GOALS={wreck:'Wreck every rival',hold:'Hold the marked space for 5 turns',heist:'Collect all 3 crates',boss:'Wreck the Compactor'};
export const HOLD=5,FULL=5;
export const DEALS={clean:'Take 2 damage or less',fast:'Finish quickly',scrap:'Lose 2 rivals to the yard',traitor:'Make rivals wreck 2 of their own'};

export function yard(n,crew,roll=Math.random){const pick=a=>a[roll()*a.length|0],c=CREWS[crew].cast,waves=n+(n>1?2:0),h=[];
 const all=Object.keys(HAZARDS);h.push(n===1?'press':pick(all));if(n>1){let b=pick(all);while(b===h[0])b=pick(all);h.push(b)}
 const y={n,crew,press:-1,oil:-1,wire:-1,belt:0,pit:h.includes('pit'),drums:[],hazards:h},spots=[2,3,5,6],take=()=>spots.splice(roll()*spots.length|0,1)[0];
 if(h.includes('press'))y.press=take();if(h.includes('oil'))y.oil=take();if(h.includes('wire'))y.wire=take();if(h.includes('drums'))y.drums=[take(),take()];if(h.includes('belt'))y.belt=pick([-1,1]);
 y.goal=n===1?'wreck':n===YARDS?'boss':pick(['wreck','hold','heist']);y.spot=-1;y.crates=[];if(y.goal==='hold')y.spot=pick([3,4,5].filter(x=>x!==y.wire));if(y.goal==='heist')y.crates=[pick([0,1]),pick([3,5]),pick([7,8])];
 y.kinds=[pick(c),pick(c)];y.at=[pick([0,1]),pick([7,8])];if(n>2){y.kinds.push(pick(c));y.at.push(pick([1-y.at[0],15-y.at[1]]))}y.next=Array.from({length:waves},()=>pick(c));if(n===YARDS)y.next[y.next.length-1]='K';
 y.loot=Array.from({length:waves+y.kinds.length},()=>roll()*PARTS.length|0);
 const d=['clean','fast','traitor'];if(y.press>=0||y.pit)d.push('scrap');y.deal=pick(d);return y}
// A yard is only offered if some gear you own is known to win it, and no gear you own is doomed from the start.
export function doomed(s,kit,mk,d=3){if(s.hp<=0)return true;if(!d||over(s)==='won')return false;for(const o of options(s,kit,mk))if(!doomed(act(s,o,kit,mk),kit,mk,d-1))return false;return true}
export function solve(y,kit,mk,mom=0){let s=begin(y,kit,mk,mom);while(!over(s)){let b=-1e9,c=null;for(const o of options(s,kit,mk)){const a=act(s,o,kit,mk);let q;if(over(a))q=value(a);else{q=-1e9;for(const p of options(a,kit,mk))q=Math.max(q,value(act(a,p,kit,mk)))}if(q>b){b=q;c=o}}s=act(s,c,kit,mk)}return over(s)==='won'}
export function kits(bag,roll,most){const u=k=>[...new Set(bag)].filter(p=>PARTS[p].slot===k).sort((a,b)=>a-b),all=[];for(const a of u(0))for(const b of u(1))for(const c of u(2))all.push([a,b,c]);while(all.length>most)all.splice(roll()*all.length|0,1);return all}
export const marks=(kit,bag)=>kit.map(p=>bag.filter(q=>q===p).length>1?2:1);
// Every yard goes through the same proof, however many tries it takes. Each set of failures eases the next ones a little:
// fewer rivals, then fewer to come, then no hazards. The goal and the boss always stay.
export const TRIES=12,EASE=5;
export function ease(y,k){
 if(k>0&&y.kinds.length>2){y.kinds.pop();y.at.pop()}
 if(k>1)y.next=y.next.slice(k>3?-1:k>2?-2:-3);
 if(k>2){Object.assign(y,{hazards:[],press:-1,oil:-1,wire:-1,belt:0,pit:false,drums:[]});if(y.deal==='scrap')y.deal='clean'}
 if(k>3&&y.kinds.length>1){y.kinds.pop();y.at.pop()}
 return y}
function prove(y,bag,mom,roll){
  const from=mom?[0,mom]:[0], all=kits(bag,roll,Infinity);
  if(all.some(k=>from.some(m=>doomed(begin(y,k,marks(k,bag),m),k,marks(k,bag)))))return false;
  const pool=y.eased===EASE?all:kits(bag,roll,8);
  const win=pool.find(k=>from.every(m=>solve(y,k,marks(k,bag),m)));
  if(!win)return false;
  y.key=win;
  return true;
}
export function fair(n,crew,bag,mom=0,roll=Math.random,allowDraw=null){
  let y;
  for(let t=0;t<TRIES*EASE;t++){
    y=ease(yard(n,crew,roll),t/TRIES|0);y.eased=t/TRIES|0;
    if((!allowDraw||allowDraw(y))&&prove(y,bag,mom,roll))return y;
  }
  for(const kind of ['B','X'])for(let x=0;x<=2;x++){
    const reserve={...y,eased:EASE,deal:'clean',pit:true,belt:1,hazards:['belt','pit'],
      kinds:[kind],at:[x],next:n===YARDS?['K']:[]};
    if(prove(reserve,bag,mom,roll))return reserve;
  }
  throw new Error('No verified yard for this inventory');
}
export const limit=y=>10+3*y.next.length;
// Turns of fuel. Once it runs dry you lose 1 health a turn, so nobody can dodge forever.
export const tank=y=>limit(y)+8;
export const hull=(kit,mk)=>4+(kit[1]===ID.cage&&mk[1]>1?1:0)+(kit[2]===ID.stilts&&mk[2]>1?1:0);
// Rivals in later yards wear extra armour.
export const armour=n=>n>1?1:0;
const full=(s,k)=>KIND[k].hp+('DX'.includes(k)?0:s.tough);
export function begin(y,kit,mk,mom=0){const hp=hull(kit,mk),tough=armour(y.n),foe=(k,x,id,part)=>({id,k,x,hp:full({tough},k),dir:x<4?1:-1,aim:-1,wait:0,bare:0,part});
 const s={x:4,hp,max:hp,turn:0,arm:0,body:0,legs:0,charge:0,press:y.press,slam:EVERY,tough,fuel:tank(y),oil:y.oil,wire:y.wire,belt:y.belt,pit:y.pit,foes:y.kinds.map((k,i)=>foe(k,y.at[i],i,y.loot[i])),next:[...y.next],loot:y.loot,got:[],made:y.kinds.length,lost:0,mates:0,fell:0,goal:y.goal,spot:y.spot,held:0,crates:[...y.crates],mom,log:[]};
 y.drums.forEach((x,i)=>s.foes.push(foe('D',x,90+i,-1)));return s}
const copy=s=>({...s,foes:s.foes.map(f=>({...f})),next:[...s.next],got:[...s.got],crates:[...s.crates],log:[]});
const In=x=>x>=0&&x<N,on=(s,x)=>s.foes.find(f=>f.x===x&&f.hp>0),real=s=>s.foes.filter(f=>f.k!=='D');
export const over=s=>s.hp<=0?'lost':!real(s).length&&!s.next.length||s.goal==='hold'&&s.held>=HOLD||s.goal==='heist'&&!s.crates.length||s.goal==='boss'&&!s.next.includes('K')&&!s.foes.some(f=>f.k==='K')?'won':'';
export const met=(s,y)=>y.deal==='clean'?s.lost<=2:y.deal==='fast'?s.turn<=limit(y):y.deal==='scrap'?s.fell>=2:s.mates>=2;
const light=f=>!KIND[f.k].heavy&&!KIND[f.k].quick;
// Everything you can do is a place in the yard, never more than five.
export function options(s,kit,mk){const o=[],w=PARTS[kit[0]].id,h=PARTS[kit[1]].id,v=PARTS[kit[2]].id;for(const d of[-1,1]){const a=s.x+d,f=In(a)?on(s,a):null;if(!In(a))continue;
  let y=a;while(In(y)&&!on(s,y))y+=d;const far=In(y)?on(s,y):null;
  if(f){if(w==='claw')o.push(!s.arm&&light(f)&&In(s.x-d)&&!on(s,s.x-d)?{act:'throw',d,x:s.x-d}:{act:'punch',d,x:a});
   else o.push({act:{digger:'knock',saw:'cut',burner:'burn',scrubber:'spin',pan:'stun',fork:'stab'}[w]||'punch',d,x:a});
   if(v==='tracks')o.push({act:'push',d,x:a});if(v==='spider'&&!s.legs)o.push({act:'swap',d,x:a});if(v==='walker'&&In(a+d)&&!on(s,a+d))o.push({act:'leap',d,x:a+d})}
  else{let x=a;if((v==='wheels'||v==='tractor')&&In(a+d)&&!on(s,a+d))x=a+d;if(v==='ram')while(In(x+d)&&!on(s,x+d))x+=d;o.push({act:'drive',d,x});
   if(far){if(w==='claw'&&!s.arm&&light(far))o.push({act:'hook',d,x:y});if(w==='magnet')o.push({act:'pull',d,x:y});if(w==='harpoon'&&!s.arm)o.push({act:'spear',d,x:y});if(w==='burner'&&Math.abs(y-s.x)<=3)o.push({act:'burn',d,x:y})}}}
 if(s.mom>=FULL)o.push({act:'over',d:0,x:s.x});if(o.length<5)o.push({act:'brace',d:0,x:s.x});return o}
const note=(s,t,who,x,n=0,why='')=>s.log.push({t,who,x,n,why});
// `from` is where the blow comes from, so a Shield can stop it. `why` names what did it.
function hurt(s,f,n,why,from=null){if(n<=0||f.hp<=0)return;if(f.k==='S'&&from!==null&&Math.sign(from-f.x)===f.dir&&!f.bare){f.bare=1;note(s,'crack',f.id,f.x);return}
 f.hp-=n;note(s,'hurt',f.id,f.x,n,why);if(f.k!=='D'&&'bump crush foe boom wire'.includes(why))surge(s);if(f.hp<=0)die(s,f,why)}
// Momentum: turning the yard and the rivals against each other, or making an attack miss or stopping it dead. One a turn at most.
// Any robot can dodge, and Overdrive reaches the whole yard, so no rival is ever out of reach for good.
function surge(s){if(s.rise<1&&s.mom<FULL&&!s.spent){s.rise++;s.mom++;note(s,'surge',ME,s.x,s.mom)}}
function die(s,f,why){f.hp=0;note(s,'dead',f.id,f.x,f.part,why);if(f.k==='D')return boom(s,f);
 // What the yard takes, you can't keep.
 if(why==='crush'||why==='fall'){s.fell++;if(why==='fall')surge(s);if(why==='crush'&&s.hp>0)s.hp=Math.min(s.max,s.hp+1)}else s.got.push(f.part);if(why==='foe')s.mates++;if(f.k==='X')boom(s,f)}
function boom(s,f){note(s,'boom',f.id,f.x);for(const x of[f.x-1,f.x+1]){if(x===s.x)hurtMe(s,KIND[f.k].bite,'boom',null);const g=on(s,x);if(g)hurt(s,g,KIND[f.k].bite,'boom')}}
function hurtMe(s,n,why,by){if(s.hp<=0)return;if(s.safe&&(why==='crush'||why==='wire'||why==='boom'))n=0;else if(why!=='bump'&&why!=='fuel')n=Math.max(0,n-s.guard);if(by&&s.bounce)hurt(s,by,s.bounce,'bounce');
 if(!n){note(s,'block',ME,s.x);if(why==='foe')surge(s);return}s.hp=Math.max(0,s.hp-n);s.lost+=n;note(s,'hurt',ME,s.x,n,why)}
const free=(s,y)=>In(y)&&y!==s.x&&!on(s,y);
// Put a rival somewhere; oil carries it one further.
function put(s,f,y,d){f.x=y;note(s,'move',f.id,y);if(y===s.oil&&free(s,y+d)){f.x=y+d;note(s,'slip',f.id,f.x)}}
function putMe(s,y,d){s.x=y;note(s,'move',ME,y);if(y===s.oil&&free(s,y+d)){s.x=y+d;note(s,'slip',ME,s.x)}}
function shove(s,f,d,n,hit){for(let i=0;i<n&&f.hp>0;i++){const y=f.x+d;if(!In(y)&&s.pit){note(s,'fall',f.id,y);die(s,f,'fall');return}
  if(!free(s,y)){hurt(s,f,hit,'bump');const g=on(s,y);if(g)hurt(s,g,hit,'bump');return}put(s,f,y,d)}}
function shoveMe(s,d,n){for(let i=0;i<n;i++){const y=s.x+d;if(!free(s,y)){hurtMe(s,1,'bump',null);const g=on(s,y);if(g)hurt(s,g,1,'bump');return}putMe(s,y,d)}}
function drag(s,f,d,n){for(let i=0;i<n&&f.hp>0&&free(s,f.x+d);i++)put(s,f,f.x+d,d)}
function turn(f){f.dir=-f.dir;if(f.k==='L'&&f.aim>=0){f.aim=2*f.x-f.aim;if(!In(f.aim))f.aim=-1}}
const angry=f=>f.k==='K'&&f.hp<=4;
const ray=(s,f)=>{let y=f.x+f.dir;while(free(s,y))y+=f.dir;return y};
// The spaces a rival will hit if nothing changes. Off the line means a charge that meets nobody.
export function cells(s,f){if(f.aim<0)return[];switch(f.k){case'L':return[f.aim];case'B':case'S':return[f.x+f.dir];case'K':return angry(f)?[ray(s,f)]:[f.x+f.dir,f.x+2*f.dir];case'X':return[f.x-1,f.x+1];case'Z':return[f.x-2,f.x+2];default:return[ray(s,f)]}}
export function act(old,o,kit,mk){const s=copy(old),w=PARTS[kit[0]].id,h=PARTS[kit[1]].id,v=PARTS[kit[2]].id,[a,b,c]=mk,d=o.d,first=s.x;
 s.turn++;if(s.arm)s.arm--;if(s.body)s.body--;if(s.legs)s.legs--;s.guard=0;s.bounce=0;s.rise=0;s.spent=0;s.safe=v==='stilts';
 const near=d?on(s,s.x+d):null,blow=n=>{const t=n+s.charge;s.charge=0;return t};
 if(v==='skis'&&['drive'].includes(o.act))s.guard=c;
 if(o.act==='drive'){const back=on(s,s.x-d);putMe(s,o.x,d);const f=on(s,s.x+d);
  if(f&&v==='wheels'&&c>1)hurt(s,f,1,'ram',s.x);if(f&&v==='roller')hurt(s,f,c,'ram',s.x);if(f&&v==='ram')hurt(s,f,blow(1+c),'ram',s.x);
  if(back&&v==='tractor'&&back.hp>0){hurt(s,back,c,'tow');if(back.hp>0&&!KIND[back.k].heavy)drag(s,back,d,Math.abs(s.x-first))}}
 else if(o.act==='brace'){note(s,'brace',ME,s.x,1,h);const both=[on(s,s.x-1),on(s,s.x+1)];
  if(h==='cage'){if(!s.body){s.guard=99;s.body=4}else s.guard=1}else if(h==='telly'){if(!s.body){for(const f of s.foes)if(f.aim>=0){f.aim=-1;f.wait=Math.max(f.wait,1)}s.body=5-b}else s.guard=1}else s.guard=1;
  if(h==='grille')s.bounce=1+b;if(h==='toaster'&&!s.body){s.hp=Math.min(s.max,s.hp+1);s.body=6-b}if(h==='battery')s.charge=1+b;
  if(h==='boiler')both.forEach((f,i)=>{if(f){hurt(s,f,b,'blast');if(f.hp>0)shove(s,f,i?1:-1,2,1)}});
  if(h==='washer')both.forEach(f=>{if(f){turn(f);note(s,'turn',f.id,f.x);hurt(s,f,b-1,'blast')}});
  if(h==='fridge')both.forEach(f=>{if(f){f.wait=b;note(s,'freeze',f.id,f.x)}});
  if(h==='vacuum')for(const e of[-1,1]){let y=s.x+e;while(In(y)&&!on(s,y))y+=e;const f=In(y)?on(s,y):null;if(f){if(!KIND[f.k].heavy)drag(s,f,-e,2);hurt(s,f,b-1,'blast')}}}

 // Overdrive: everyone on both sides takes 2 and is hurled outwards, farthest first, and nothing touches you this turn.
 else if(o.act==='over'){note(s,'over',ME,s.x);s.mom=0;s.spent=1;s.guard=99;for(const e of[-1,1]){const row=s.foes.filter(f=>f.hp>0&&Math.sign(f.x-s.x)===e).sort((p,q)=>(q.x-p.x)*e);for(const f of row){if(f.hp<=0)continue;hurt(s,f,2,'over');if(f.hp>0&&f.k!=='D'&&!KIND[f.k].heavy)shove(s,f,e,3,2)}}}
 else if(o.act==='throw'){note(s,'throw',near.id,s.x-d);near.x=s.x-d;s.arm=2;hurt(s,near,a-1,'throw')}
 else if(o.act==='hook'){const f=on(s,o.x);note(s,'hook',f.id,s.x+d);f.x=s.x+d;s.arm=2}
 else if(o.act==='pull'){const f=on(s,o.x);note(s,'pull',f.id,f.x);drag(s,f,-d,2);hurt(s,f,a-1,'hit',s.x)}
 else if(o.act==='swap'){const x=near.x;note(s,'swap',near.id,s.x);s.legs=4;near.x=s.x;s.x=x;hurt(s,near,c-1,'hit')}
 else if(o.act==='leap'){note(s,'leap',ME,o.x);s.x=o.x;hurt(s,near,c-1,'hit')}
 else if(o.act==='push'){const was=near.x;note(s,'push',ME,was);hurt(s,near,blow(c),'hit',s.x);if(near.hp>0)shove(s,near,d,1,1);if(!on(s,was))putMe(s,was,d)}
 else if(o.act==='spear'){const f=on(s,o.x);note(s,'spear',ME,f.x);s.arm=3;hurt(s,f,blow(1+a),'hit',s.x)}
 else if(o.act==='burn'){note(s,'burn',ME,s.x+3*d);const n=blow(a);for(let i=1;i<=3;i++){const f=on(s,s.x+i*d);if(f)hurt(s,f,n,'hit',s.x)}}
 else if(o.act==='stab'){note(s,'stab',ME,near.x);const n=blow(1+a),g=on(s,near.x+d);hurt(s,near,n,'hit',s.x);if(g)hurt(s,g,n,'hit',s.x)}
 else{note(s,o.act,ME,near.x);hurt(s,near,blow(o.act==='cut'?2+a:o.act==='punch'?2:o.act==='knock'&&KIND[near.k].heavy?1+a:a),'hit',s.x);if(near.hp>0){if(o.act==='knock'&&!KIND[near.k].heavy)shove(s,near,d,3,2);if(o.act==='spin'){turn(near);note(s,'turn',near.id,near.x)}if(o.act==='stun'){near.aim=-1;near.wait=1;note(s,'freeze',near.id,near.x)}}}
 const tidy=()=>{s.foes=s.foes.filter(f=>f.hp>0)};tidy();
 for(const f of[...s.foes]){if(f.hp<=0||s.hp<=0||f.k==='D')continue;if(f.wait){f.wait--;note(s,'wait',f.id,f.x);continue}const q=KIND[f.k];
  if(f.aim>=0){const list=cells(s,f);f.aim=-1;
   if(f.k==='X'){die(s,f,'fuse');continue}
   if(f.k==='R'||f.k==='T'||f.k==='K'&&list.length===1){const y=list[0];f.x=y-f.dir;note(s,'charge',f.id,f.x);if(!In(y)){if(s.pit){note(s,'fall',f.id,y);die(s,f,'fall')}else hurt(s,f,1,'wall')}if(f.k==='T')f.wait=1}
   else note(s,{B:'smash',S:'smash',K:'smash',L:'lob',P:'yank',H:'blow',Z:'zap'}[f.k],f.id,list[list.length-1]);
   let hit=false;for(const y of list){if(y===s.x){hit=true;hurtMe(s,q.bite,'foe',f);if(f.hp>0&&s.hp>0){if(f.k==='P')for(let i=0;i<2&&free(s,s.x-f.dir);i++)putMe(s,s.x-f.dir,-f.dir);if(f.k==='H')shoveMe(s,f.dir,2)}}
    else{const g=In(y)?on(s,y):null;if(g){hit=true;hurt(s,g,q.bite,'foe',f.x);if(g.hp>0){if(f.k==='P')drag(s,g,-f.dir,2);if(f.k==='H')shove(s,g,f.dir,2,1)}}}}
   if(!hit&&s.hp>0){note(s,'miss',f.id,f.x);surge(s)}
   continue}
  const to=Math.sign(s.x-f.x),far=Math.abs(s.x-f.x),go=d=>{if(free(s,f.x+d)){put(s,f,f.x+d,d);return true}return false},aim=()=>{f.aim=s.x;note(s,'aim',f.id,f.x)};
  if(f.k==='M'){const g=s.foes.filter(g=>g!==f&&g.hp>0&&g.k!=='D'&&g.hp<full(s,g.k))[0];if(g){g.hp++;note(s,'mend',g.id,g.x,1)}else if(far<=2)go(-to);continue}
  f.dir=to;
  if('BSX'.includes(f.k)){if(far===1)aim();else go(to)}else if(f.k==='K'){if(far<=2||angry(f))aim();else go(to)}
  else if(f.k==='Z'){if(far===2)aim();else if(far>2)go(to);else if(!go(-to))aim()}
  else if(far>1||!go(-to))aim()}
 tidy();
 if(s.belt&&s.hp>0){const all=[...s.foes.map(f=>f.x),s.x].sort((p,q)=>(q-p)*s.belt);for(const x of all){if(x===s.x){if(free(s,x+s.belt)){s.x+=s.belt;note(s,'ride',ME,s.x)}}else{const f=on(s,x);if(!f)continue;if(free(s,x+s.belt)){f.x+=s.belt;note(s,'ride',f.id,f.x)}else if(!In(x+s.belt)&&s.pit){note(s,'fall',f.id,x+s.belt);die(s,f,'fall')}}}tidy()}
 if(s.wire>=0&&s.hp>0){if(s.x===s.wire)hurtMe(s,1,'wire',null);else{const f=on(s,s.wire);if(f)hurt(s,f,1,'wire')}tidy()}
 if(s.press>=0&&s.hp>0&&--s.slam<=0){note(s,'crush',ME,s.press);if(s.x===s.press)hurtMe(s,CRUSH,'crush',null);const f=on(s,s.press);if(f)hurt(s,f,CRUSH,'crush');s.slam=EVERY;tidy()}
 if(s.hp>0){if(s.goal==='hold'&&s.x===s.spot){s.held++;note(s,'hold',ME,s.x,s.held)}if(s.goal==='heist'&&s.crates.includes(s.x)){s.crates=s.crates.filter(x=>x!==s.x);note(s,'crate',ME,s.x,s.crates.length)}}
 if(s.hp>0&&over(s)!=='won'){if(s.fuel>0)s.fuel--;else hurtMe(s,1,'fuel',null)}
 if(s.hp>0&&over(s)!=='won'&&s.next.length&&real(s).length<CROWD){const e=s.x<=4?N-1:0,x=free(s,e)?e:N-1-e;if(free(s,x)){const k=s.next.shift(),part=s.loot[s.made];s.foes.push({id:s.made,k,x,hp:full(s,k),dir:x?-1:1,aim:-1,wait:0,bare:0,part});note(s,'enter',s.made,x);s.made++}}
 return s}
// How good a position looks to the test players.
export const value=s=>s.hp<=0?-500+s.turn:s.hp*4+s.got.length*2+s.charge-real(s).reduce((a,f)=>a+3+f.hp*1.5-(f.wait?1:0),0)-s.next.length*9+(over(s)?50:0)+s.mom*1.5+(s.goal==='hold'?s.held*7-Math.abs(s.x-s.spot):0)-(s.goal==='heist'?s.crates.length*8+(s.crates.length?Math.min(...s.crates.map(x=>Math.abs(x-s.x))):0):0)-(s.goal==='boss'?s.foes.filter(f=>f.k==='K').reduce((a,f)=>a+f.hp*2,s.next.includes('K')?20:0):0);
export function plan(s,kit,mk,depth,roll=Math.random){const look=(s,d)=>{if(!d||over(s))return value(s);let b=-1e9;for(const o of options(s,kit,mk))b=Math.max(b,look(act(s,o,kit,mk),d-1));return b};let b=-1e9,c=[];for(const o of options(s,kit,mk)){const q=look(act(s,o,kit,mk),depth-1);if(q>b+.01){b=q;c=[o]}else if(q>b-.01)c.push(o)}return c[roll()*c.length|0]}
export function play(y,kit,mk,depth=2,roll=Math.random,mom=0){let s=begin(y,kit,mk,mom);while(!over(s)&&s.turn<60)s=act(s,plan(s,kit,mk,depth,roll),kit,mk);return s}
