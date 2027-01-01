// The game's side of the hub contract, checked without a browser: node --test Tests/hub.test.mjs
import test from 'node:test';import assert from 'node:assert/strict';import fs from 'node:fs';import {createRequire} from 'node:module';
const H=createRequire(import.meta.url)('../Unity/Assets/WebGLTemplates/Yard/hub.js');
const A='a'.repeat(32),B='b'.repeat(32),here='https://x';
function world({search='',path='/switch/',embedded=true,data=new Map(),synth,online=true}={}){
 const on={},sent=[],live={textContent:''},notice={hidden:true,textContent:''},doc={referrer:embedded?here+path:'',hidden:false,getElementById:id=>id==='live'?live:id==='offline-speech'?notice:null,addEventListener:(t,f)=>on['doc '+t]=f};
 const win={now:1000,navigator:{onLine:online},location:{search,origin:here},document:doc,localStorage:{getItem:k=>data.get(k)??null,setItem:(k,v)=>data.set(k,v)},performance:{now:()=>win.now},addEventListener:(t,f)=>on[t]=f,setTimeout:(f,ms)=>{win.due=[f,ms];return 1},clearTimeout:()=>{win.due=null},speechSynthesis:synth,SpeechSynthesisUtterance:function(t){this.text=t}};
 win.parent=embedded?{location:{origin:here,pathname:path},postMessage:(m,o)=>sent.push([m,o])}:win;
 const hub=H.create(win),key=(t,code,x={})=>on[t]({code,preventDefault(){},...x});
 return{win,hub,sent,data,on,live,notice,tell:(type,settings,x={})=>on.message({source:win.parent,origin:here,data:{type,settings},...x}),tap(code,ms=60){key('keydown',code);win.now+=ms;key('keyup',code)},key}}
test('each player has their own save, and a bad launch saves nothing',()=>{
 const data=new Map(),open=(search,o={})=>world({search,data,...o}).hub,a=open('?hubProfile='+A),b=open('?hubProfile='+B),alone=open('',{embedded:false});
 a.save('run','one');alone.save('run','mine');assert.equal(a.load('run'),'one');assert.equal(b.load('run'),'');assert.equal(alone.load('run'),'mine');
 a.save('collection','record A');b.save('collection','record B');alone.save('collection','standalone record');
 assert.equal(a.load('collection'),'record A');assert.equal(b.load('collection'),'record B');assert.equal(alone.load('collection'),'standalone record');
 assert.ok(data.has(`switch-hub-save-v1:${A}:scrapzilla:collection`));assert.ok(data.has(`switch-hub-save-v1:${A}:scrapzilla:run`));const size=data.size;
 for(const bad of[open('?hubProfile=nonsense'),open('?hubProfile='+A,{path:'/elsewhere/'}),open('?hubProfile='+A,{embedded:false}),open(`?hubProfile=${A}&hubProfile=${B}`)]){assert.equal(bad.save('run','x'),false);assert.equal(bad.load('run'),'');assert.equal(bad.save('collection','x'),false);assert.equal(bad.load('collection'),'')}
 assert.equal(data.size,size)});
test('shared settings are asked for, checked and taken',()=>{
 const w=world({search:'?hubProfile='+A}),s=w.hub.settings;assert.deepEqual(w.sent.map(m=>m[0].type),['narbe-scan-settings-request','narbe-voice-settings-request','switch-hub-display-settings-request']);assert.ok(w.sent.every(m=>m[1]===here));
 const v=w.hub.version();w.tell(H.SCAN,{autoScan:false,scanInterval:4000,inputSensitivity:200,spaceBrake:true,waitForSpeech:false,parking:'chosen',loopsBeforeParking:3});w.tell(H.VOICE,{ttsEnabled:false,rate:1.5});w.tell(H.SHOW,{highContrast:true,largeText:true,reducedMotion:true,highlight:'cyan'});
 assert.deepEqual([s.auto,s.interval,s.filter,s.pause,s.wait,s.parking,s.loops,s.speech,s.rate,s.highContrast,s.largeText,s.reducedMotion,s.highlight],[false,4000,200,true,false,'chosen',3,false,1.5,true,true,true,'cyan']);assert.equal(w.hub.version(),v+3);
 const was=JSON.stringify(s);w.tell(H.SCAN,{autoScan:'yes',scanInterval:7,parking:'x'});w.tell(H.SHOW,{highlight:'red'});w.tell(H.SCAN,{autoScan:true},{origin:'https://evil'});w.tell(H.SCAN,{autoScan:true},{source:{}});assert.equal(JSON.stringify(s),was)});
test('saved hub settings apply before the hub answers, and never standalone',()=>{
 const data=new Map([['narbe-scan-settings','{"autoScan":false}'],['switch-hub-v1','{"highlight":"pink"}']]);
 assert.equal(world({data}).hub.settings.auto,false);assert.equal(world({data}).hub.settings.highlight,'pink');assert.equal(world({data,embedded:false}).hub.settings.auto,true)});
test('changes made in the game reach the hub, or are remembered standalone',()=>{
 const w=world();w.sent.length=0;w.hub.change({autoScan:false});w.hub.change({ttsEnabled:false});assert.deepEqual(w.sent.map(m=>m[0]),[{type:H.SCAN,settings:{autoScan:false}},{type:H.VOICE,settings:{ttsEnabled:false}}]);
 const data=new Map(),a=world({data,embedded:false});assert.equal(JSON.parse(a.hub.state()).fresh,true);a.hub.change({scanInterval:3000});const b=world({data,embedded:false});assert.equal(b.hub.settings.interval,3000);assert.equal(JSON.parse(b.hub.state()).fresh,false);
 w.sent.length=0;w.hub.exit();assert.deepEqual(w.sent[0][0],{action:'focusBackButton'})});
test('a press counts once, however long it is held',()=>{
 const w=world();w.key('keydown','Space');w.key('keydown','Space',{repeat:true});w.key('keydown','Space');assert.equal(w.hub.press(),1);assert.equal(w.hub.press(),0);w.win.now+=5000;w.key('keyup','Space');
 w.win.now+=20;w.tap('Space');assert.equal(w.hub.press(),0,'inside the filter');w.win.now+=100;w.tap('Space');assert.equal(w.hub.press(),1);w.tap('NumpadEnter');assert.equal(w.hub.press(),2);w.tap('KeyA');assert.equal(w.hub.press(),0);
 w.win.now+=100;w.tap('Enter');w.win.document.hidden=true;w.on['doc visibilitychange']();assert.equal(w.hub.press(),0,'nothing carries over from a hidden page')});
test('speech uses the player\'s voice and can never hang the highlight',()=>{
 const said=[],synth={cancel(){},speak:u=>said.push(u),getVoices:()=>[{name:'Fr',lang:'fr-FR'},{name:'Ann',lang:'en-GB'},{name:'Bob',lang:'en-US'}]},w=world({synth});w.tell(H.VOICE,{voiceName:'Bob',rate:2,volume:.5});w.hub.say('Hello');
 assert.deepEqual([said[0].voice.name,said[0].rate,said[0].volume],['Bob',2,.5]);assert.equal(w.hub.talking(),true);w.win.due[0]();assert.equal(w.hub.talking(),false);
 w.hub.say('Again');said[1].onend();assert.equal(w.hub.talking(),false);w.hub.say('More');w.tell(H.SCAN,{waitForSpeech:false});assert.equal(w.hub.talking(),false);w.hub.change({ttsEnabled:false});w.hub.say('No');assert.equal(said.length,3)});
test('the manifest fits the hub',()=>{
 const m=JSON.parse(fs.readFileSync(new URL('../hub.config.json',import.meta.url)));assert.equal(m.schemaVersion,1);assert.equal(m.id,H.ID);assert.equal(m.profileSaves,1);assert.equal(m.hubs.benny,false);assert.equal(typeof m.hubs.switch,'boolean');
 assert.ok(m.title.length<=80&&m.description.length<=200);assert.ok(fs.existsSync(new URL('../'+m.image,import.meta.url)))});
test('nothing the player reads names a key',()=>{
 for(const f of['Yard','Duel','Dash','Lane','Switches','YardWords']){const src=fs.readFileSync(new URL(`../Unity/Assets/${f}.cs`,import.meta.url),'utf8');for(const m of src.matchAll(/"((?:[^"\\]|\\.)*)"/g))assert.ok(!/\bENTER\b|\bSPACE\b|\bEnter\b|\bSpace\b/.test(m[1])||m[1].startsWith('Setup: '),f+': '+m[1])}});

test('speech-off still exposes announcement text and adjacent different switches stay queued',()=>{
 const w=world();w.tell(H.SCAN,{autoScan:false});w.tell(H.VOICE,{ttsEnabled:false});
 const msg='Your health 4 of 4. Fuel for 13 turns. Momentum 0 of 5.';w.hub.say(msg);assert.equal(w.live.textContent,msg);assert.equal(w.hub.talking(),false);
 w.tap('Space',0);w.tap('Enter',0);assert.equal(w.hub.press(),1);assert.equal(w.hub.press(),2);assert.equal(w.hub.press(),0);
});

test('offline pinned launch only uses explicitly local voices; no local voice releases scanning',()=>{
 const said=[],network={name:'Network',lang:'en-GB',localService:false},local={name:'Device',lang:'en-GB',localService:true};
 const synth={cancel(){},speak:u=>said.push(u),getVoices:()=>[network,local]};
 const w=world({search:'?hubOffline=1',synth});
 w.tell(H.VOICE,{voiceName:'Network'});w.hub.say('Device only');assert.equal(said[0].voice,local);
 assert.equal(w.notice.textContent,'Offline device voice (may vary)');w.win.due[0]();assert.equal(w.hub.talking(),false);
 synth.getVoices=()=>[network];w.hub.say('No local voice');assert.equal(said.length,1);assert.equal(w.live.textContent,'No local voice');
 assert.equal(w.notice.textContent,'Offline speech unavailable');assert.equal(w.hub.talking(),false);
 w.hub.change({ttsEnabled:false});assert.equal(w.notice.textContent,'Offline speech off');
});
test('disconnect cancels online voice and releases wait',()=>{
 const said=[];let cancellations=0;const remote={name:'Network',lang:'en-GB',localService:false};
 const w=world({synth:{getVoices:()=>[remote],speak:u=>said.push(u),cancel(){cancellations++}}});
 w.hub.say('Online');assert.equal(w.hub.talking(),true);const was=cancellations;
 w.win.navigator.onLine=false;w.on.offline();assert.equal(w.hub.talking(),false);assert.ok(cancellations>was);
 w.hub.say('Offline');assert.equal(said.length,1);assert.equal(w.live.textContent,'Offline');
});
