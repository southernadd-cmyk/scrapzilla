// Plays the built game in a browser and checks its real state after every choice.
// node Tests/render.cjs <label> [url]    SHOTS=<dir>  GPU=1 for a machine with graphics hardware
const {chromium}=require(process.env.PLAYWRIGHT||'playwright-core');
const path=require('node:path');
const label=process.argv[2]||'yard',url=process.argv[3]||'http://127.0.0.1:8123/',dir=process.env.SHOTS||'.';
const fail=m=>{throw Error(m)};
(async()=>{
 const gpu=!!process.env.GPU;
 const browser=await chromium.launch(gpu?{channel:'chrome',headless:true,args:['--mute-audio','--use-angle=d3d11','--enable-gpu','--ignore-gpu-blocklist']}:{executablePath:'/usr/bin/google-chrome',args:['--mute-audio','--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader']});
 try{
 const page=await browser.newPage({viewport:gpu?{width:1600,height:900}:{width:960,height:600}});
 // Never talk out loud: system speech ignores the browser's own mute.
 await page.addInitScript(()=>{Object.defineProperty(window,'speechSynthesis',{configurable:true,value:{speaking:false,pending:false,cancel(){},speak(){}}})});
 let faults=0;
 page.on('pageerror',e=>{faults++;console.log('PAGE',e.message.slice(0,300))});
 page.on('dialog',async d=>{faults++;console.log('DIALOG',d.message().slice(0,300));await d.dismiss()});
 page.on('console',m=>{const t=m.text();if(/Exception|missing:|ERROR: Shader/i.test(t))faults++;if(/error|exception|failed|missing|not supported/i.test(t))console.log(t.slice(0,300))});
 const state=()=>page.evaluate(()=>window.yardState);
 const until=async(want,what,ms=120000)=>{const end=Date.now()+ms;let s;while(Date.now()<end){s=await state();if(s&&want(s))return s;await page.waitForTimeout(120)}fail('Timed out: '+what+' '+JSON.stringify(s))};
 const shot=async n=>{await page.screenshot({path:path.join(dir,n+'.png'),timeout:90000})};
 const ready=s=>!s.busy;
 const open=async()=>{await page.goto(url+(gpu?process.env.QUERY||'':'?quality=low'));await until(s=>s.mode!=='drive'&&!s.busy,'yard opens',240000);await page.waitForFunction(()=>document.getElementById('unity-loading-bar').style.display==='none')};
 const click=async name=>{const s=await until(s=>!s.busy&&s.choices.includes(name)&&s.spots.length===s.choices.length*2,'choice '+name);const i=s.choices.indexOf(name),b=await page.locator('canvas').boundingBox();
  // tags move with the camera, so wait until they rest
  let at=s.spots;for(let n=0;n<40;n++){await page.waitForTimeout(gpu?550:1500);const now=(await state()).spots;const still=now.length===at.length&&now.every((v,k)=>Math.abs(v-at[k])<.004);at=now;if(still)break}
  if(at.some(v=>!(v>.02&&v<.98)))fail('A choice is off the screen '+JSON.stringify(at));
  await page.mouse.move(b.x+b.width*at[i*2],b.y+b.height*at[i*2+1]);await page.mouse.down();await page.waitForTimeout(gpu?60:900);await page.mouse.up()};
 const key=async code=>{await page.keyboard.down(code);await page.waitForTimeout(gpu?70:700);await page.keyboard.up(code);await page.waitForTimeout(gpu?120:500)};
 const pick=async name=>{for(let n=0;n<9;n++){const s=await until(ready,'idle');if(s.choices[s.cursor]===name){await key('Enter');return}const was=s.cursor;await key('Space');await until(q=>q.cursor!==was,'space moves')}fail('Never reached '+name)};
 const settle=()=>page.waitForTimeout(gpu?2600:5000);
 const rules=await import('../Design/yard.mjs');
 const plain=s=>{const{log,guard,bounce,safe,rise,spent,...r}=s;const sort=o=>Array.isArray(o)?o.map(sort):o&&typeof o==='object'?Object.fromEntries(Object.keys(o).sort().map(k=>[k,sort(o[k])])):o;return JSON.stringify(sort(r))};
 // Plays one turn and holds the game to the design, robot by robot.
 let turns=0;const seen=new Set();
 const go=async(choose,name,wild)=>{
  const w=await until(s=>s.mode==='fight'&&!s.busy,'ready to choose'),want=rules.options(w.fight,w.kit,w.mk);
  if(JSON.stringify(want)!==JSON.stringify(w.options.map(o=>({act:o.act,d:o.d,x:o.x}))))fail('Choices differ '+JSON.stringify([w.options,want]));
  if(new Set(w.choices).size!==w.choices.length)fail('Two choices read the same: '+w.choices);
  if(w.details.some(d=>/undefined|null|NaN/.test(d)||d.length<4))fail('Bad wording '+w.details);
  const o=wild?want[want.length-1]:rules.plan(w.fight,w.kit,w.mk,gpu?3:2),i=want.findIndex(q=>q.act===o.act&&q.x===o.x&&q.d===o.d),n=rules.act(w.fight,o,w.kit,w.mk);seen.add(o.act);
  await choose(w.choices[i]);const b=await until(s=>s.busy,'turn starts');if(b.note!==w.choices[i])fail('Announced '+b.note+' for '+w.choices[i]);if(name){await page.waitForTimeout(gpu?650:1500);await shot(name)}
  const over=rules.over(n);turns++;
  const g=await until(s=>over?s.mode!=='fight':!s.busy,'turn ends');
  if(!over&&plain(g.fight)!==plain(n))fail('Turn wrong\n'+JSON.stringify(o)+'\nwas  '+plain(w.fight)+'\ngot  '+plain(g.fight)+'\nwant '+plain(n));
  if(over==='won'&&!['road','salvage','champion'].includes(g.mode)||over==='lost'&&g.mode!=='lost')fail('Wrong ending '+over+' '+g.mode);
  return g};
 await open();let s=await until(s=>s.mode==='wreck','three wrecks');await settle();await shot(label);
 const find=s.choices[0];await click(find);await page.waitForTimeout(1300);await shot('drive');
 s=await until(s=>s.mode==='garage'&&!s.busy,'part recovered');if(s.bag.length!==4||rules.PARTS[s.kit[0]].name!==find)fail('Wreck gave the wrong part '+JSON.stringify(s.kit));await settle();await shot('garage');
 const was=s.kit[0];await click('Weapon');
 s=await until(s=>s.mode==='compare','weapon comparison');
 if(s.kit[0]!==was||!s.details[0].includes(find)||!s.details[1].includes('Excavator'))fail('Wrong comparison or early refit');
 await shot('compare');await click('Keep fitted');
 s=await until(s=>s.mode==='garage','keep gear');if(s.kit[0]!==was)fail('Cancelled refit changed gear');
 await click('Weapon');await click('Fit part');s=await until(s=>s.kit[0]!==was&&!s.busy,'weapon changes');await page.waitForTimeout(gpu?700:2500);await shot('refit');
 // the first yard shows its rivals before it starts
 await until(s=>s.cursor===3,'scan reaches Start yard');await shot('briefing');
 await click('Start yard');s=await until(s=>s.mode==='fight'&&!s.busy,'fight');await settle();await shot('fight');
 const start=plain(s.fight);await page.waitForTimeout(8000);s=await state();if(plain(s.fight)!==start)fail('Something happened while waiting');
 for(let n=1;s.mode==='fight'&&n<=(gpu?40:4);n++)s=await go(click,n<9?'turn'+n:'');
 console.log('First yard:',turns,'turns, now',s.mode,'|',s.note);
 // Carry on through the run, changing gear between yards.
 for(let y=2;gpu&&y<=5;y++){
  if(s.mode==='lost'){await settle();await shot('lost');if(!/dragged out|keep your gear/.test(s.note))fail('No word on what the loss left you');if(!/can be won with/.test(s.details[0]))fail('No hint after losing '+s.details[0]);await click('Try again')}
 // Salvage: keep two of what was recovered, one at a time.
  if(s.mode==='salvage'){await settle();await shot('salvage'+y);for(let k=0;k<2;k++){s=await until(s=>s.mode==='salvage'&&!s.busy,'salvage');const bag=s.bag.length,name=s.choices[0];await click(name);s=await until(s=>s.bag.length===bag+1,'part kept');if(rules.PARTS[s.bag[bag]].name!==name)fail('Kept the wrong part')}s=await until(s=>s.mode==='road','roads after salvage')}
  if(s.mode==='road'){if(s.details.slice(0,2).some(d=>!/Rivals: /.test(d)))fail('A road hides its rivals');await settle();await shot('road'+y);await click(y%2?'Left road':'Right road')}else if(s.mode==='champion')break;
  s=await until(s=>s.mode==='garage'&&!s.busy,'garage');for(const slot of ['Weapon','Hull','Drive'])if(Math.random()<.6){
   const index=['Weapon','Hull','Drive'].indexOf(slot);
   const spare=s.bag.some(p=>p!==s.kit[index]&&rules.PARTS[p].slot===index);
   await click(slot);
   if(spare){await click('Fit part');s=await until(t=>t.mode==='garage'&&!t.busy,'confirmed refit')}
  }
  await settle();await shot('garage'+y);await click('Start yard');s=await until(s=>s.mode==='fight'&&!s.busy,'next fight');await settle();await shot('yard'+y);const from=turns;
  while(s.mode==='fight'&&turns-from<45)s=await go(click,turns-from<4?'yard'+y+'-'+(turns-from+1):'');
  if(s.mode==='fight')fail('Yard never ended');
  console.log('Yard',s.yard.n,s.yard.goal,'by',rules.CREWS[s.yard.crew].name,s.yard.hazards.join('+'),':',turns-from,'turns, now',s.mode,'|',s.note)}
 // two switches: Space moves, Enter selects, nothing advances by itself. The run is still there after a reload.
 const kept=await state();await open();s=await state();if(kept.mode!=='fight'&&JSON.stringify(s.bag)!==JSON.stringify(kept.bag))fail('The run was not saved');
 await click('Menu');await until(s=>s.mode==='menu','menu');await click('Settings');await until(s=>s.mode==='settings','settings');await click('Use 2 switches');await until(s=>!s.scan,'two switch');await pick('Back');await until(s=>s.mode==='menu','back to the menu');await pick('New run');await until(s=>s.mode==='fresh','asks first');await pick('Start again');s=await until(s=>s.mode==='wreck'&&!s.busy,'new run');
 if(s.collection.filter(x=>x>0).length<4||s.bag.length!==3)fail('New run lost the collection or restored old equipment');
 await page.waitForTimeout(4000);if((await state()).cursor!==s.cursor)fail('Cursor moved without a switch');
 await pick(s.choices[2]);const fitted=await until(s=>s.mode==='garage'&&!s.busy,'garage by switch');
 await pick('Drive');await until(s=>s.mode==='compare','compare by switch');
 await pick('Read again');await until(s=>s.mode==='compare'&&s.cursor===-1,'read comparison again');
 await pick('Keep fitted');const cancelled=await until(s=>s.mode==='garage','cancel by switch');
 if(JSON.stringify(fitted.kit)!==JSON.stringify(cancelled.kit)||JSON.stringify(fitted.yard)!==JSON.stringify(cancelled.yard))fail('Review changed the kit or yard');
 await pick('Start yard');s=await until(s=>s.mode==='fight'&&!s.busy,'fight by switch');s=await go(pick);
 // doing nothing but bracing should lose
 if(gpu){for(let n=0;n<45&&s.mode==='fight';n++)s=await go(pick,'',true);await settle();await shot('beaten');console.log('Only ever bracing: now',s.mode)}
 console.log('Moves used:',[...seen].join(', '));
 console.log('PASS',JSON.stringify({fps:s.fps,tier:s.tier,faults}));
 if(faults)fail('Runtime faults '+faults);
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
