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
 page.on('console',m=>{const t=m.text();if(/NullReference|IndexOutOfRange|ArgumentException|missing:|ERROR: Shader/i.test(t))faults++;if(/error|exception|failed|missing|not supported/i.test(t))console.log(t.slice(0,300))});
 const state=()=>page.evaluate(()=>window.yardState);
 const until=async(want,what,ms=120000)=>{const end=Date.now()+ms;let s;while(Date.now()<end){s=await state();if(s&&want(s))return s;await page.waitForTimeout(120)}fail('Timed out: '+what+' '+JSON.stringify(s))};
 const shot=async n=>{await page.screenshot({path:path.join(dir,n+'.png'),timeout:90000})};
 const open=async()=>{await page.goto(url+(gpu?process.env.QUERY||'':'?quality=low'));await until(s=>s.mode==='bay','yard opens',240000);await page.waitForFunction(()=>document.getElementById('unity-loading-bar').style.display==='none')};
 const click=async name=>{const s=await until(s=>!s.busy&&s.choices.includes(name),'choice '+name);const i=s.choices.indexOf(name),b=await page.locator('canvas').boundingBox();await page.mouse.move(b.x+b.width*(i+.5)/s.choices.length,b.y+b.height*.88);await page.mouse.down();await page.waitForTimeout(gpu?60:900);await page.mouse.up()};
 const key=async code=>{await page.keyboard.down(code);await page.waitForTimeout(gpu?70:700);await page.keyboard.up(code);await page.waitForTimeout(gpu?120:500)};
 const settle=()=>page.waitForTimeout(gpu?2600:5000);
 await open();await settle();await shot(label);
 await click('Salvage run');await until(s=>s.mode==='routes','routes open');await settle();await shot('routes');
 await click('Tool shed');await page.waitForTimeout(1300);await shot('drive');
 await until(s=>s.mode==='ready','arrive at wreck');await settle();await shot('wreck');
 await click('Smash wreck');await until(s=>s.busy,'smash starts');await page.waitForTimeout(gpu?830:2500);await shot('impact');
 await until(s=>s.mode==='bay'&&!s.busy,'part recovered');await settle();await shot('reward');
 await click('Enter cup');await until(s=>s.mode==='briefing','rival');await settle();await shot('rival');
 await click('Start bout');let s=await until(s=>s.mode==='fight','fight');await settle();await shot('fight');
 const start=s;await page.waitForTimeout(12000);s=await state();
 if(s.hp!==start.hp||s.rival!==start.rival||s.round!==start.round)fail('Something happened while waiting');
 if(s.cursor===start.cursor&&!s.scan)fail('Scan mode lost');
 const {clash,P}=await import('../Design/rules.mjs');
 // Plays one exchange and holds the game to the design's own arithmetic.
 const trade=async(choose,name,forced)=>{
  const w=await until(s=>s.mode==='fight'&&!s.busy,'ready to choose'),m=forced??(w.heat>=3?3:[2,1,0][w.tell.indexOf(Math.max(...w.tell))]);
  await choose(['Strike','Brace','Slip','Vent'][m]);await until(s=>s.busy,'exchange starts');await page.waitForTimeout(gpu?520:1500);if(name)await shot(name);
  const n=await until(s=>!s.busy,'exchange ends'),[smash,rush,low,stop,brace,slip]=w.power;
  const want=clash({h:w.hp,e:w.rival,arm:w.arm,leg:w.leg,heat:w.heat,up:w.up,last:w.last},m,n.act,{...P,smash,rush,strike:[low,low,stop],brace,slip});
  if(!w.tell[n.act])fail('The rival did something it never showed');
  if(n.mode==='bay')return n;
  if(n.hp!==want.h||n.rival!==want.e||n.arm!==want.arm||n.leg!==want.leg||n.heat!==want.heat||n.up!==want.up)fail('Exchange wrong '+JSON.stringify({w,m,n,want}));
  if(name&&n.mode==='fight'){await page.waitForTimeout(gpu?900:3000);await shot(name+'-after')}
  return n};
 let turns=0;do{s=await trade(click,'round'+ ++turns)}while(s.mode==='fight'&&turns<(gpu?30:3));
 if(s.mode==='choosing'){await settle();await shot('prize');if(s.arm===0&&s.choices.some(c=>c.endsWith('#23'))||s.leg===0&&s.choices.some(c=>c.endsWith('#25')))fail('Offered a broken part');await click(s.choices[0]);s=await until(s=>s.mode==='bay','prize fitted')}
 console.log('First bout:',turns,'exchanges, now',s.mode);
 // two switches: Space moves, Enter selects, nothing advances by itself
 await open();await click('Controls');await until(s=>s.mode==='settings','settings');await click('Use 2 switches');await until(s=>!s.scan,'two switch');await click('Back');await until(s=>s.mode==='bay','back');
 s=await state();await page.waitForTimeout(5000);if((await state()).cursor!==s.cursor)fail('Cursor moved without a switch');
 const pick=async name=>{for(let n=0;n<8;n++){s=await state();if(s.choices[s.cursor]===name){await key('Enter');return}const was=s.cursor;await key('Space');await until(q=>q.cursor!==was,'space moves')}fail('Never reached '+name)};
 await pick('Enter cup');await until(s=>s.mode==='briefing','briefing by switch');await pick('Start bout');
 await until(s=>s.mode==='fight','fight by switch');s=await trade(pick);
 await shot('switch');
 // slipping blindly should lose, and losing should bring you home
 if(gpu){for(let n=0;n<30&&s.mode==='fight';n++)s=await trade(pick,'',2);await settle();await shot('lost');console.log('Second bout, played badly: now',s.mode);if(s.mode!=='bay'&&s.mode!=='choosing')fail('Bout never ended')}
 console.log('PASS',JSON.stringify({fps:s.fps,tier:s.tier,faults}));
 if(faults)fail('Runtime faults '+faults);
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
