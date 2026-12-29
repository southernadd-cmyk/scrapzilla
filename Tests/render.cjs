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
 if(s.hp!==start.hp||s.rival!==start.rival)fail('Damage while waiting');
 if(s.cursor===start.cursor&&!s.scan)fail('Scan mode lost');
 await click('Dodge & counter');await until(s=>s.busy,'counter starts');await page.waitForTimeout(gpu?500:1500);await shot('exchange');
 s=await until(s=>!s.busy,'counter ends');if(s.hp!==start.hp||s.rival!==start.rival-26)fail('Counter wrong '+JSON.stringify(s));
 await click('Drum hammer');await until(s=>s.busy,'hammer');await page.waitForTimeout(gpu?540:1500);await shot('hammer');
 const after=await until(s=>!s.busy,'hammer ends');if(after.rival>=s.rival)fail('No exchange damage');await settle();await shot('next');
 // two switches: Space moves, Enter selects, nothing advances by itself
 await open();await click('Controls');await until(s=>s.mode==='settings','settings');await click('Use 2 switches');await until(s=>!s.scan,'two switch');await click('Back');await until(s=>s.mode==='bay','back');
 s=await state();await page.waitForTimeout(5000);if((await state()).cursor!==s.cursor)fail('Cursor moved without a switch');
 const pick=async name=>{for(let n=0;n<8;n++){s=await state();if(s.choices[s.cursor]===name){await key('Enter');return}const was=s.cursor;await key('Space');await until(q=>q.cursor!==was,'space moves')}fail('Never reached '+name)};
 await pick('Enter cup');await until(s=>s.mode==='briefing','briefing by switch');await pick('Start bout');
 const m=await until(s=>s.mode==='fight','fight by switch');await pick('Dodge & counter');await until(s=>s.busy,'switch counter');
 s=await until(s=>!s.busy,'switch counter ends');if(s.hp!==m.hp||s.rival!==m.rival-26)fail('Switch counter wrong');
 await shot('switch');
 console.log('PASS',JSON.stringify({fps:s.fps,tier:s.tier,faults}));
 if(faults)fail('Runtime faults '+faults);
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
