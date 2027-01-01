// Joins the game to the Switch Game Hub: shared settings, a save for each player, switch presses, speech and the way out.
// The message shapes are in the hub's docs/PROTOCOL.md. Opened on its own, the game keeps its own settings and save.
(function(root,make){if(typeof module==='object'&&module.exports)module.exports=make();else root.YardHub=make()})(typeof self!=='undefined'?self:this,function(){
'use strict';
const ID='scrapzilla',SCAN='narbe-scan-settings-changed',VOICE='narbe-voice-settings-changed',SHOW='switch-hub-display-settings-changed';
const plain=o=>!!o&&typeof o==='object'&&!Array.isArray(o);
const alone=()=>({auto:true,interval:2000,filter:50,pause:false,wait:true,parking:'off',loops:2,speech:true,voiceName:null,voiceIndex:0,rate:1,pitch:1,volume:1,highContrast:false,largeText:false,reducedMotion:false,highlight:'amber'});

// Takes only valid values, so one bad field never disturbs the rest. True if anything changed.
function take(type,p,s){
 if(!plain(p))return false;const was=JSON.stringify(s);
 const yes=(from,to)=>{if(typeof p[from]==='boolean')s[to]=p[from]},one=(from,to,of)=>{if(of.includes(p[from]))s[to]=p[from]},span=(k,a,b)=>{if(typeof p[k]==='number'&&p[k]>=a&&p[k]<=b)s[k]=p[k]};
 if(type===SCAN){
  yes('autoScan','auto');yes('spaceBrake','pause');yes('waitForSpeech','wait');one('parking','parking',['off','chosen','auto']);one('loopsBeforeParking','loops',[1,2,3]);
  if([0,1,2,3,4].includes(p.scanSpeedIndex))s.interval=(p.scanSpeedIndex+1)*1000;one('scanInterval','interval',[1000,2000,3000,4000,5000]);
  if([0,1,2,3].includes(p.inputSensitivityIndex))s.filter=[50,100,200,300][p.inputSensitivityIndex];one('inputSensitivity','filter',[50,100,200,300]);
 }else if(type===VOICE){
  yes('ttsEnabled','speech');if(p.voiceName===null||typeof p.voiceName==='string')s.voiceName=p.voiceName;if(Number.isInteger(p.voiceIndex)&&p.voiceIndex>=0)s.voiceIndex=p.voiceIndex;
  span('rate',.5,2);span('pitch',.5,1.5);span('volume',0,1);
 }else if(type===SHOW){for(const k of['highContrast','largeText','reducedMotion'])yes(k,k);one('highlight','highlight',['yellow','cyan','white','pink'])}
 return was!==JSON.stringify(s)}

// Who is playing. A hub launch that does not check out saves nothing, so it can never overwrite anyone.
function player(win){
 const ids=new URLSearchParams(win.location.search).getAll('hubProfile');if(!ids.length)return{mode:'alone'};
 let hosted=false;try{hosted=win.parent!==win&&win.parent.location.origin===win.location.origin&&/\/switch\/(index\.html)?$/.test(win.parent.location.pathname)}catch(_){}
 return hosted&&ids.length===1&&/^[0-9a-f]{32}$/.test(ids[0])?{mode:'player',id:ids[0]}:{mode:'invalid'}}

function create(win){
 const s=alone(),who=player(win),embedded=!!win.parent&&win.parent!==win,store=()=>win.localStorage;
 let origin=null,version=1,token=0,talking=false,timer=null;const queue=[],key={Space:{last:-1e9,down:false},Enter:{last:-1e9,down:false}};
 if(embedded){try{origin=new URL(win.document.referrer).origin}catch(_){}}
 const read=k=>{try{return JSON.parse(store().getItem(k)||'null')}catch(_){return null}};
 const name=rec=>who.mode==='player'?`switch-hub-save-v1:${who.id}:${ID}:${rec}`:`${ID}-${rec}`;
 const post=m=>{if(embedded)win.parent.postMessage(m,origin||win.location.origin)};
 const ask=()=>{for(const t of['narbe-scan-settings-request','narbe-voice-settings-request','switch-hub-display-settings-request'])post({type:t})};
 function hear(e){
  if(e.source!==win.parent||e.origin!==(origin||win.location.origin)||!plain(e.data))return;
  if(take(e.data.type,e.data.settings,s)){version++;if(!s.speech)hush();offlineNotice()}}
 // Repeats from a held switch never count, and neither does a second press inside the player's filter time.
 const code=e=>e.code==='NumpadEnter'?'Enter':e.code||(e.key===' '?'Space':e.key);
 function down(e){
  const k=key[code(e)];if(!k||e.ctrlKey||e.altKey||e.metaKey)return;e.preventDefault();
  if(e.repeat||k.down)return;k.down=true;const now=win.performance.now();k.ok=now-k.last>=s.filter;if(!k.ok)return;
  k.last=now;if(queue.length<2)queue.push(code(e)==='Space'?1:2)}
 function up(e){const k=key[code(e)];if(!k)return;e.preventDefault();k.down=false;if(k.ok)k.last=win.performance.now()}
 const release=()=>{queue.length=0;for(const k of Object.values(key))k.down=false};
 const offline=()=>new URLSearchParams(win.location.search).get('hubOffline')==='1'||win.navigator?.onLine===false;
 function voice(){
  const all=(win.speechSynthesis?.getVoices?.()||[]).filter(v=>!offline()||v.localService===true),en=all.filter(v=>/^en([-_]|$)/i.test(v.lang)),list=en.length?en:all;
  return list.find(v=>v.name===s.voiceName)||list[s.voiceIndex]||list[0]||null}
 function offlineNotice(){
  const note=win.document.getElementById('offline-speech');if(!note)return;
  note.hidden=!offline();
  if(offline())note.textContent=!s.speech?'Offline speech off':voice()?'Offline device voice (may vary)':'Offline speech unavailable';
 }
 function hush(){token++;talking=false;win.clearTimeout(timer);try{win.speechSynthesis?.cancel()}catch(_){}}
 function say(text){
  const live=win.document.getElementById('live');if(live&&text)live.textContent=text;
  hush();offlineNotice();if(!text||!s.speech||!win.speechSynthesis||!win.SpeechSynthesisUtterance)return;
  const v=voice();if(offline()&&!v)return;
  const t=token,u=new win.SpeechSynthesisUtterance(text),end=()=>{if(t===token){talking=false;win.clearTimeout(timer)}};if(v)u.voice=v;
  u.rate=s.rate;u.pitch=s.pitch;u.volume=s.volume;u.onend=u.onerror=end;talking=true;
  // A voice that never reports its end must not stop the highlight for good.
  timer=win.setTimeout(end,Math.max(2500,text.length*130/s.rate));try{win.speechSynthesis.speak(u)}catch(_){end()}}
 if(embedded){
  take(SCAN,read('narbe-scan-settings'),s);take(VOICE,read('narbe-voice-settings'),s);take(SHOW,read('switch-hub-v1'),s);
  win.addEventListener('message',hear);win.addEventListener('focus',ask);ask();
 }else{
  if(win.matchMedia?.('(prefers-reduced-motion: reduce)').matches)s.reducedMotion=true;
  const p=read(ID+'-settings');if(plain(p)){take(SCAN,p,s);take(VOICE,p,s);s.pause=false}
 }
 win.addEventListener('offline',()=>{hush();offlineNotice()});win.addEventListener('online',offlineNotice);
 win.speechSynthesis?.addEventListener?.('voiceschanged',offlineNotice);offlineNotice();
 win.addEventListener('keydown',down,true);win.addEventListener('keyup',up,true);win.addEventListener('blur',release);
 win.document.addEventListener('visibilitychange',()=>{if(win.document.hidden){release();hush()}});
 return{
  embedded,player:who,settings:s,say,hush,talking:()=>talking&&s.wait,
  version:()=>version,press:()=>queue.shift()||0,
  state:()=>JSON.stringify({...s,voiceName:s.voiceName||'',embedded,fresh:!embedded&&read(ID+'-settings')===null,mode:who.mode}),
  load(rec){if(who.mode==='invalid')return'';try{return store().getItem(name(rec))||''}catch(_){return''}},
  save(rec,text){if(who.mode==='invalid')return false;try{store().setItem(name(rec),text);return true}catch(_){return false}},
  // A change made in the game goes to the hub, which shares it with every game. On its own, the game remembers it.
  change(p){
   const scan={},talk={};if('autoScan'in p)scan.autoScan=p.autoScan;if('scanInterval'in p)scan.scanInterval=p.scanInterval;if('ttsEnabled'in p)talk.ttsEnabled=p.ttsEnabled;
   take(SCAN,scan,s);take(VOICE,talk,s);version++;if(!s.speech)hush();offlineNotice();
   if(embedded){if(Object.keys(scan).length)post({type:SCAN,settings:scan});if(Object.keys(talk).length)post({type:VOICE,settings:talk})}
   else try{store().setItem(ID+'-settings',JSON.stringify({autoScan:s.auto,scanInterval:s.interval,ttsEnabled:s.speech}))}catch(_){}},
  exit(){hush();post({action:'focusBackButton'})}}}
return{ID,SCAN,VOICE,SHOW,alone,take,player,create}});
