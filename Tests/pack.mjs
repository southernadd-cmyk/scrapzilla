// Convert our original Three.js GLBs to a compact file the game reads one machine part at a time.
import fs from 'node:fs';
import {gunzipSync} from 'node:zlib';
import {GLTFLoader} from 'three/examples/jsm/loaders/GLTFLoader.js';
globalThis.self=globalThis;
globalThis.createImageBitmap=async blob=>({bytes:Buffer.from(await blob.arrayBuffer())});
const src=Array.from({length:7},(_,n)=>fs.readFileSync('Tools/parts/game-'+n+'.js','utf8')).join('\n');
const files=new Map([...src.matchAll(/parts\["([^"]+)"\]="([^"]+)"/g)].map(m=>[m[1],m[2]]));
const plans=JSON.parse(src.slice(src.indexOf('plans={')+6).split('\n}')[0]+'\n}');
// The order is the family number the game uses.
const FAMILIES=['Crusher','Ripper','Magnetron','Firestorm','Titan','Spin Cycle','Dead Air','Whistle','Haywire','Deep Six','Lunchbox','Roadkill','Cold Snap','Blackout','Dust Devil'];
const images=[],modules=[];
// Panels share liveries, so each picture is stored once.
function image(bytes){if(!bytes)return -1;let i=images.findIndex(b=>b.equals(bytes));if(i<0){i=images.length;images.push(bytes)}return i}
const int=n=>{const b=Buffer.alloc(4);b.writeInt32LE(n);return b},floats=a=>Buffer.from(new Float32Array(a).buffer),shorts=a=>Buffer.from(new Int16Array(a.map(Math.round)).buffer);
const loader=new GLTFLoader();
for(const name of FAMILIES)for(const slot of ['Drive','Chassis','Left','Right']){
 const part=plans[name][slot],out=[];
 const buf=gunzipSync(Buffer.from(files.get(part.file),'base64'));
 const {scene}=await loader.parseAsync(Uint8Array.from(buf).buffer,'');
 scene.updateMatrixWorld(true);
 const groups=[];
 scene.traverse(obj=>{if(obj.isMesh)groups.push(obj)});
 if(!groups.length)throw Error(part.file);
 out.push(floats(part.position),int(groups.length));
 for(const obj of groups){
  const g=obj.geometry.clone().applyMatrix4(obj.matrixWorld),mat=obj.material,pos=g.attributes.position,uv=g.attributes.uv,n=pos.count;
  if(n>65535)throw Error('Too many points in '+part.file);
  const p=[],t=[];let far=1e-6,wide=1e-6;
  for(let i=0;i<n;i++){p.push(-pos.getX(i),pos.getY(i),pos.getZ(i));t.push(uv?uv.getX(i):0,uv?1-uv.getY(i):0)}
  for(const v of p)far=Math.max(far,Math.abs(v));for(const v of t)wide=Math.max(wide,Math.abs(v));
  const ix=g.index?Array.from(g.index.array):Array.from({length:n},(_,i)=>i);
  if(obj.matrixWorld.determinant()>0)ix.reverse();
  out.push(floats([...mat.color.toArray(),mat.metalness??0,mat.roughness??.7]),int(image(mat.map?.image?.bytes)),int(n),floats([far,wide]),
   shorts(p.map(v=>v/far*32767)),shorts(t.map(v=>v/wide*32767)),int(ix.length),Buffer.from(new Uint16Array(ix).buffer));
 }
 modules.push(Buffer.concat(out));
}
// Header: how many of each, then where each begins.
const all=[...modules,...images];let at=8+all.length*4;const head=[int(modules.length),int(images.length)];
for(const b of all){head.push(int(at));at+=b.length+(modules.includes(b)?0:4)}
fs.mkdirSync('Unity/Assets/Resources',{recursive:true});
fs.writeFileSync('Unity/Assets/Resources/Salvage.bytes',Buffer.concat([...head,...modules,...images.flatMap(b=>[int(b.length),b])]));
console.log(modules.length,'parts,',images.length,'shared images,',(at/1048576).toFixed(1),'MB');
