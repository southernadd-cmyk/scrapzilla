// Plays the built game inside a stand-in for the Switch Game Hub: node Tests/hub.cjs <player folder>    SHOTS=<dir>  GPU=1
const {chromium}=require(process.env.PLAYWRIGHT||'playwright-core');
const http=require('node:http'),fs=require('node:fs'),path=require('node:path');
const root=path.resolve(process.argv[2]),dir=process.env.SHOTS||'.',gpu=!!process.env.GPU,A='a1'.repeat(16),B='b2'.repeat(16);
const fail=m=>{throw Error(m)},types={'.html':'text/html','.js':'text/javascript','.wasm':'application/wasm'};
const host=`<!doctype html><title>Hub</title><style>html,body{margin:0;height:100%;overflow:hidden}iframe{width:100%;height:100%;border:0}</style><iframe id=g></iframe><script>
const at=new URLSearchParams(location.search),g=document.getElementById('g');window.sent=[];
window.prefs={scan:{autoScan:at.get('auto')!=='0',scanInterval:1000,spaceBrake:at.get('pause')==='1',inputSensitivity:50,waitForSpeech:true,parking:at.get('park')||'off',loopsBeforeParking:1},voice:{ttsEnabled:true},show:{highContrast:at.get('plain')!=='1',largeText:at.get('plain')!=='1',reducedMotion:at.get('plain')!=='1',highlight:'cyan'}};
const tell=(type,settings)=>g.contentWindow.postMessage({type,settings},location.origin);
addEventListener('message',e=>{if(e.source!==g.contentWindow)return;sent.push(e.data);const t=e.data.type;if(t==='narbe-scan-settings-request')tell('narbe-scan-settings-changed',prefs.scan);if(t==='narbe-voice-settings-request')tell('narbe-voice-settings-changed',prefs.voice);if(t==='switch-hub-display-settings-request')tell('switch-hub-display-settings-changed',prefs.show)});
g.src='/scrapzilla/?hubProfile='+at.get('who')+'${gpu?'':'&quality=low'}'</script>`;
const server=http.createServer((q,r)=>{const u=new URL(q.url,'http://x');if(u.pathname==='/switch/'){r.setHeader('content-type','text/html');return r.end(host)}
 const f=path.join(root,u.pathname.replace(/^\/scrapzilla\//,'')||'');const file=u.pathname.endsWith('/')?path.join(f,'index.html'):f;if(!file.startsWith(root)||!fs.existsSync(file)){r.statusCode=404;return r.end()}
 r.setHeader('content-type',types[path.extname(file)]||'application/octet-stream');fs.createReadStream(file).pipe(r)});
(async()=>{
 await new Promise(ok=>server.listen(0,'127.0.0.1',ok));const base='http://127.0.0.1:'+server.address().port;
 const browser=await chromium.launch(gpu?{channel:'chrome',headless:true,args:['--mute-audio','--use-angle=d3d11','--enable-gpu','--ignore-gpu-blocklist']}:{executablePath:'/usr/bin/google-chrome',args:['--mute-audio','--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader']});
 try{
  const page=await browser.newPage({viewport:gpu?{width:1600,height:900}:{width:960,height:600}});let faults=0;
  // Silent, but it keeps what would have been said.
  await page.addInitScript(()=>{window.said=[];Object.defineProperty(window,'speechSynthesis',{configurable:true,value:{speaking:false,cancel(){},getVoices:()=>[],speak(u){window.said.push(u.text);setTimeout(()=>u.onend&&u.onend(),40)}}})});
  page.on('pageerror',e=>{faults++;console.log('PAGE',e.message.slice(0,300))});page.on('console',m=>{if(/Exception|missing:|ERROR: Shader/i.test(m.text())){faults++;console.log(m.text().slice(0,400))}});
  const game=()=>page.frames().find(f=>f.url().includes('/scrapzilla/')),state=()=>game()?.evaluate(()=>window.yardState).catch(()=>null);
  const until=async(ok,what,ms=120000)=>{const end=Date.now()+ms;let s;while(Date.now()<end){s=await state();if(s&&ok(s))return s;await page.waitForTimeout(60)}fail('Timed out: '+what+' '+JSON.stringify(s))};
  const open=async q=>{await page.goto(base+'/switch/?'+q);const s=await until(s=>s.mode!=='drive'&&!s.busy,'opens in the hub',240000);await game().waitForFunction(()=>document.getElementById('unity-loading-bar').style.display==='none');await page.locator('#g').focus();await game().locator('canvas').focus();return s};
  const tap=async k=>{await page.keyboard.down(k);await page.waitForTimeout(gpu?70:300);await page.keyboard.up(k);await page.waitForTimeout(gpu?90:400)};
  const shot=async n=>{await page.waitForTimeout(gpu?1500:4000);await page.screenshot({path:path.join(dir,'hub-'+n+'.png'),timeout:90000})};
  // Two switches: Next moves, Select chooses, and nothing moves alone.
  const pick=async name=>{for(let n=0;n<9;n++){const s=await until(s=>!s.busy,'idle');if(s.choices[s.cursor]===name)return tap('Enter');await tap('Space');await until(q=>q.cursor!==s.cursor,'Next moves')}fail('Never reached '+name)};
  const keys=()=>page.evaluate(()=>Object.keys(localStorage).sort());
  let s=await open('who='+A+'&auto=0');
  s=await until(s=>!s.scan&&s.highlight==='cyan'&&s.calm&&s.big&&s.contrast&&s.interval===1,'hub settings arrive');
  if(s.collection.filter(x=>x>0).length!==3)fail("Starting collection should contain only three fitted parts");
  if(s.cursor!==-1)fail('No resting stop first');await tap('Enter');if((await state()).mode!=='wreck')fail('Select acted on the resting stop');
  await page.waitForTimeout(3000);if((await state()).cursor!==-1)fail('The highlight moved by itself');
  await tap('Space');await shot('wreck');await pick(s.choices[0]);await until(s=>s.mode==='garage'&&!s.busy,'garage');await tap('Space');await shot('garage');await pick('Start yard');
  s=await until(s=>s.mode==='fight'&&!s.busy,'fight');await tap('Space');await shot('fight');
  const summary=await game().evaluate(()=>window.said.findLast(t=>t.includes('Your health')));
  if(!summary||!summary.includes('Fuel for ')||!summary.includes('Momentum ')||!summary.includes('Bonus part: ')||!/more (?:rivals coming|coming:)/i.test(summary)||/\.\.|^\. |\. \./.test(summary))fail('Incomplete fight speech '+summary);
  if(s.fight.press>=0&&!summary.includes('Crusher '))fail('Crusher not announced '+summary);
  if(s.choices.at(-1)!=='Menu'||s.choices.length!==s.options.length+1)fail('No menu in a fight '+s.choices);
  await pick('Menu');s=await until(s=>s.mode==='menu','menu');await tap('Space');await shot('menu');if(s.choices.at(-1)!=='Exit to hub')fail('No way back to the hub '+s.choices);
  const beforeBook=JSON.stringify([s.bag,s.kit,s.fight,s.yard]);
  const recorded=s.collection.filter(x=>x>0).length;if(recorded!==4)fail('Wreck was not recorded or unchosen wreck was counted');
  await pick('Parts collection');s=await until(s=>s.mode==='collection','collection opens');
  await shot('collection');await pick('Weapon');s=await until(s=>s.mode==='collection'&&s.collectionSlot===0,'weapon catalogue');
  await shot('collection-weapon');await pick('Next page');await until(s=>s.collectionPage===1,'next collection page');
  await pick('Read again');await until(s=>s.cursor===-1&&s.collectionPage===1,'read page again');
  await pick('Back');await until(s=>s.collectionSlot===-1,'collection categories');await pick('Back');s=await until(s=>s.mode==='menu','return from collection');
  if(JSON.stringify([s.bag,s.kit,s.fight,s.yard])!==beforeBook)fail('Collection altered the fight or parts');
  if(!(await game().evaluate(()=>window.said.some(t=>t.includes('4 of 27 found')))))fail('Collection summary not spoken');
  await pick('How to play');await until(s=>s.mode==='help','help');await shot('help');await pick('Back');await until(s=>s.mode==='menu','menu again');
  await pick('Settings');await until(s=>s.mode==='settings','settings');await tap('Space');await shot('settings');await pick('Speech off');await until(s=>!s.speech,'speech off');
  if(!(await page.evaluate(()=>sent.some(m=>m.type==='narbe-voice-settings-changed'&&m.settings.ttsEnabled===false))))fail('The hub was not told about speech');
  await pick('Back');await until(s=>s.mode==='menu','menu');await pick('Back to game');await until(s=>s.mode==='fight','back in the fight');await pick('Menu');await until(s=>s.mode==='menu','menu');await pick('Exit to hub');
  await page.waitForFunction(()=>sent.some(m=>m.action==='focusBackButton'),null,{timeout:10000});
  const spoken=await game().evaluate(()=>window.said.join(' '));if(!spoken.length)fail('Nothing was said');if(/\b(Space|Enter)\b/.test(spoken))fail('Speech names a key: '+spoken.match(/.{40}\b(Space|Enter)\b.{20}/));
  let k=await keys();if(!k.includes(`switch-hub-save-v1:${A}:scrapzilla:run`)||k.some(n=>n.startsWith('scrapzilla-')))fail('Saved in the wrong place '+k);
  const mine=await page.evaluate(k=>localStorage[k],`switch-hub-save-v1:${A}:scrapzilla:run`);
  // Another player starts afresh, with one switch and chosen parking.
  s=await open('who='+B+'&park=chosen&plain=1');if(s.mode!=='wreck'||s.bag.length!==3||s.collection.filter(x=>x>0).length!==3)fail('Second player got the first one\'s run');
  s=await until(s=>s.parked,'opens parked');await page.waitForTimeout(2500);if((await state()).cursor!==-1)fail('A parked highlight moved');
  await tap('Enter');s=await until(s=>!s.parked&&s.cursor===0,'a press starts it');if(s.mode!=='wreck')fail('Resuming chose something');await until(s=>s.cursor===1,'then it moves by itself');await shot('one-switch');
  const autoPick=async name=>{let a=await until(s=>!s.busy,'idle auto select');if(a.parked){await tap('Enter');await until(s=>!s.parked,'resume scan')}await until(s=>s.choices[s.cursor]===name,'auto highlight '+name);await tap('Enter')};
  await autoPick('Menu');await until(s=>s.mode==='menu','one-switch menu');await autoPick('Parts collection');await until(s=>s.mode==='collection','one-switch collection');await autoPick('Hull');await until(s=>s.collectionSlot===1,'one-switch hull');
  if(await page.evaluate(k=>localStorage[k],`switch-hub-save-v1:${A}:scrapzilla:run`)!==mine)fail('The first player\'s run was touched');
  // Select + Pause: the pause switch only ever pauses and resumes.
  s=await open('who='+A+'&pause=1&park=auto&plain=1');if(s.mode!=='garage'||s.bag.length!==4||s.collection.filter(x=>x>0).length!==4)fail('The first player\'s run or collection did not come back '+s.mode);
  await until(s=>s.cursor===1,'scanning');await tap('Space');s=await until(s=>s.paused,'pauses');const held=s.cursor;await page.waitForTimeout(2500);if((await state()).cursor!==held)fail('Moved while paused');await tap('Space');await until(s=>!s.paused&&s.cursor!==held,'carries on');
  await until(s=>s.parked,'parks after a full round');
  console.log('HUB PASS',JSON.stringify({faults}));if(faults)fail('Runtime faults '+faults);
 }finally{await browser.close();server.close()}
})().catch(e=>{console.error(e);process.exitCode=1;server.close()});
