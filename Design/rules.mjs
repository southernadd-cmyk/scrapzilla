// Fight rules shared by the balance test and the playable sketch.
// Moves: 0 strike, 1 brace, 2 slip, 3 vent. Rival: 0 smash, 1 rush, 2 wind up. `last` is the part you used last round (3 = none).
export const P={hull:12,foe:14,smash:4,boost:4,rush:2,strike:[1,1,3],brace:3,slip:2,hot:2,again:2,burn:4,chip:1,limit:4};
export const TELLS=[[.7,.3,0],[.7,0,.3],[.3,.7,0],[0,.7,.3],[.3,0,.7],[0,.3,.7],[.5,.5,0]];
export const RIVALS={Bruiser:[4,3,1,0,3,0,1],Ripper:[1,0,4,3,0,2,2],Schemer:[2,2,2,2,2,2,3]};
export const start=(hull=P.hull,foe=P.foe)=>({h:hull,e:foe,arm:3,leg:3,heat:0,up:0,last:3});
export function clash(s,m,r,p=P){
 const n={...s,hit:0,took:0,read:0,burnt:0,last:m},hot=s.heat>=2?p.hot:0;
 const into=r===0?(s.arm>0?p.smash:p.smash-2)+(s.up?p.boost:0):r===1?(s.leg>0?p.rush:p.rush-1)+(s.up?1:0):0;
 n.took=into;
 if(m===0){n.hit=p.strike[r]+hot;n.read=+(r===2)}
 if(m===1){if(r===1){n.hit=p.brace+hot;n.took=0;n.arm=Math.max(0,s.arm-1-hot);n.read=1}else n.took=Math.max(0,into-2)}
 if(m===2){if(r===0){n.hit=p.slip+hot;n.took=0;n.leg=Math.max(0,s.leg-1-hot);n.read=1}else n.hit=r===2?p.chip:0}
 if(m===3){n.heat=0;n.took=Math.max(0,into-1)}else n.heat+=s.last===m?p.again:1;
 n.up=+(r===2&&m!==0);
 if(n.heat>=p.limit){n.burnt=1;n.heat=1;n.took+=p.burn}
 n.e=Math.max(0,s.e-n.hit);if(n.e===0)n.took=0;n.h=Math.max(0,s.h-n.took);return n}
