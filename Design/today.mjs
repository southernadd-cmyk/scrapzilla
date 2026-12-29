// Today's fight, solved: how many bouts are won, and does the choice matter?
const inc=[35,20,48,20],kind=[1,0,2,0]; // charge, quick, power, quick
const moves=(r,c,sp,rec)=>{const k=kind[r%4],m=[];if(c==3)m.push(['Overdrive',58,-3,1]);m.push(['Tool',23,1,0]);if(c>0)m.push(['Hammer',37,-1,0]);if(!rec)m.push(['Dodge',k==1?26:k==2?15:0,1,1]);if(!sp)m.push(['Throw',31,0,1]);return m};
const memo=new Map();
function best(r,hp,e,c,sp,rec){if(e<=0)return hp;if(hp<=0||r>30)return -1;const k=[r,hp,e,c,sp,rec].join();if(memo.has(k))return memo.get(k);let b=-1;for(const m of moves(r,c,sp,rec))b=Math.max(b,step(r,hp,e,c,sp,rec,m,best));memo.set(k,b);return b}
function step(r,hp,e,c,sp,rec,m,next){const lethal=m[1]>=e;return next(r+1,m[3]||lethal?hp:hp-inc[r%4],e-m[1],Math.max(0,Math.min(3,c+m[2])),sp||m[0]=='Throw',m[0]=='Dodge')}
const H=95,E=110;console.log('TODAY best possible hull left:',best(0,H,E,1,false,false),'of',H);
let w=0,N=20000,len=0;for(let i=0;i<N;i++){let r=0,hp=H,e=E,c=1,sp=false,rec=false;while(hp>0&&e>0){const ms=moves(r,c,sp,rec),m=ms[Math.random()*ms.length|0],L=m[1]>=e;if(!(m[3]||L))hp-=inc[r%4];e-=m[1];c=Math.max(0,Math.min(3,c+m[2]));sp||=m[0]=='Throw';rec=m[0]=='Dodge';r++}w+=e<=0;len+=r}
console.log('TODAY button-mashing at random wins',(w/N*100).toFixed(0)+'%','in',(len/N).toFixed(1),'rounds');
