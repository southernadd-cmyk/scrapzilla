"""Recompress scanned textures and paint the decal, smoke and HUD sprites.
python Tools/art.py <raw dir>"""
import json,os,sys,random,math,shutil
from PIL import Image,ImageDraw,ImageFont,ImageFilter,ImageChops,ImageOps
raw=sys.argv[1];out='Unity/Assets/Resources/'
random.seed(7)
SMALL={'old_tyre','rusted_wheel_rim_01','Barrel_01','barrel_03','flood_lights','modular_industrial_pipes_01_group01','modular_industrial_pipes_01_group02','rollershutter_door','rollershutter_door_graffiti','modular_factory_facade_windows','modular_factory_facade_trim_01','modular_factory_facade_garage','modular_factory_facade_brick'}
def put(src,name,size):
    im=Image.open(src).convert('RGB')
    if im.width!=size: im=im.resize((size,size),Image.LANCZOS)
    im.save(out+'Tex/'+name+'.jpg',quality=90,subsampling=0 if name.endswith('_n') else 2)
for key,(d,n,m) in json.load(open(raw+'/models/textures.json')):
    for s,p in zip('dnm',(d,n,m)): put(p,f'{key}_{s}',512 if key in SMALL else 1024)
for f in os.listdir(raw+'/tex'):
    b,k=f[:-4].split('_Diffuse')[0].split('_nor_gl')[0].split('_arm')[0],None
    k='d' if 'Diffuse' in f else 'n' if 'nor_gl' in f else 'm'
    put(raw+'/tex/'+f,f'{b}_{k}',1024)
shutil.copy(raw+'/sky/freight.hdr',out+'Sky/freight.hdr')
shutil.copy(raw+'/sky/freight.hdr',out+'Sky/freight_spec.hdr')
for f in('SairaCondensed-Bold.ttf','SairaCondensed-SemiBold.ttf','OFL.txt'): shutil.copy(raw+'/font/'+f,out+'Font/'+f)

def noise(n,octaves=6,start=4):
    acc=Image.new('L',(n,n),128)
    for o in range(octaves):
        k=start<<o
        if k>n: break
        small=Image.new('L',(k,k));small.putdata([random.randrange(256) for _ in range(k*k)])
        # wrap so the noise tiles
        w=Image.new('L',(k*3,k*3));[w.paste(small,(x*k,y*k)) for x in range(3) for y in range(3)]
        big=w.resize((n*3,n*3),Image.BICUBIC).crop((n,n,2*n,2*n))
        acc=Image.blend(acc,big,1/(1.6**o+0.35) if o else 1)
    return ImageOps.autocontrast(acc)
def rgba(alpha,col=(255,255,255)):
    im=Image.new('RGBA',alpha.size,col+(0,));im.putalpha(alpha);return im
fx=out+'Fx/'
a,b,c,d=(noise(512,7,s) for s in(3,4,6,8))
Image.merge('RGBA',(a,b,c,d)).save(fx+'noise.png')
# 2x2 smoke puffs
sheet=Image.new('L',(512,512))
for i in range(4):
    n=noise(256,6,3);r=Image.new('L',(256,256));dr=ImageDraw.Draw(r)
    for _ in range(26):
        q=random.random()*62;t=random.random()*6.28;s=random.randint(22,52);x,y=128+q*math.cos(t),128+q*math.sin(t)
        dr.ellipse((x-s,y-s,x+s,y+s),fill=random.randint(120,255))
    r=r.filter(ImageFilter.GaussianBlur(15))
    sheet.paste(ImageChops.multiply(r,n.point(lambda v:min(255,int(60+v*1.0)))),(i%2*256,i//2*256))
rgba(sheet).save(fx+'smoke.png')
g=Image.new('L',(128,128))
g.putdata([int(255*max(0,1-math.hypot(x-63.5,y-63.5)/63)**2.4) for y in range(128) for x in range(128)])
rgba(g).save(fx+'glow.png')
# chain link
f=Image.new('L',(256,256));dr=ImageDraw.Draw(f)
for k in range(-256,512,64):
    dr.line((k,0,k+256,256),fill=255,width=9);dr.line((k+256,0,k,256),fill=255,width=9)
rgba(f,(150,152,150)).save(fx+'link.png')
# stencils, worn by noise
font=lambda s:ImageFont.truetype(out+'Font/SairaCondensed-Bold.ttf',s)
wear=noise(512,7,5)
def worn(im,amount=105,soft=5):
    w=wear.resize(im.size).point(lambda v:max(0,min(255,(v-amount)*soft)));return ImageChops.multiply(im,w)
def text(name,s,size,wh,col=(226,224,214)):
    im=Image.new('L',wh);d=ImageDraw.Draw(im);d.text((wh[0]/2,wh[1]/2),s,font=font(size),fill=235,anchor='mm')
    for x in range(size//3,wh[0],int(size*.62)): d.rectangle((x,0,x+size//34,wh[1]),fill=0)
    rgba(worn(im,95),col).save(fx+name+'.png')
text('st_A4','A4',420,(512,512));text('st_B7','B7',420,(512,512));text('st_C2','C2',420,(512,512))
text('st_name','SCRAPZILLA',220,(1024,256));text('st_bay','BREAKING ZONE',170,(1024,256),(238,172,38))
h=Image.new('L',(1024,128));d=ImageDraw.Draw(h)
for x in range(-128,1100,128): d.polygon([(x,128),(x+64,128),(x+192,0),(x+128,0)],fill=240)
rgba(worn(h,85),(240,168,28)).save(fx+'hazard.png')
ln=Image.new('L',(256,256));ImageDraw.Draw(ln).rectangle((40,0,216,256),fill=230);rgba(worn(ln,110),(232,190,70)).save(fx+'line.png')
def blot(name,col,n,spread,seed,gain):
    random.seed(seed);r=Image.new('L',(512,512));d=ImageDraw.Draw(r)
    for _ in range(n):
        q=random.random()**1.5*spread;t=random.random()*6.28;s=random.randint(12,74)*(1-q/330);x,y=256+q*math.cos(t),256+q*math.sin(t)
        d.ellipse((x-s,y-s,x+s,y+s),fill=255)
    r=r.filter(ImageFilter.GaussianBlur(14));rgba(ImageChops.multiply(r,noise(512,7,5).point(lambda v:min(255,int(v*gain)))),col).save(fx+name+'.png')
blot('oil',(9,8,8),40,150,3,1.5);blot('scorch',(14,11,9),64,160,9,1.25);blot('ruststain',(92,44,17),44,150,5,1.0)
sk=Image.new('L',(256,1024));d=ImageDraw.Draw(sk)
for x in(38,166):
    d.rectangle((x,0,x+52,1024),fill=190)
    for y in range(0,1024,26): d.polygon([(x,y),(x+52,y+13),(x+52,y+20),(x,y+7)],fill=70)
fade=Image.new('L',(1,1024));fade.putdata([int(255*math.sin(math.pi*i/1023)**.5) for i in range(1024)])
rgba(ImageChops.multiply(worn(sk.filter(ImageFilter.GaussianBlur(2)),70,3),fade.resize((256,1024))),(16,14,13)).save(fx+'skid.png')

# HUD: white art, tinted in game. Drawn at 4x then reduced.
def hud(name,w,h,draw,glow=0):
    im=Image.new('L',(w*4,h*4));draw(ImageDraw.Draw(im));im=im.resize((w,h),Image.LANCZOS)
    if glow:
        s=im.filter(ImageFilter.GaussianBlur(glow)).point(lambda v:min(255,int(v*1.3)));im=ImageChops.lighter(im,s.point(lambda v:int(v*.55)))
    rgba(im).save(fx+'hud_'+name+'.png')
def cham(w,h,c,i): return [(i+c,i),(w-i,i),(w-i,h-i-c),(w-i-c,h-i),(i,h-i),(i,i+c)]
S=4
hud('fill',96,96,lambda d:d.polygon(cham(96*S,96*S,22*S,8*S),fill=255))
def ol(d):
    p=cham(96*S,96*S,22*S,8*S);d.line(p+p[:2],fill=255,width=2*S+2,joint='curve')
hud('edge',96,96,ol,4)
def br(d): d.line([(14*S,58*S),(14*S,24*S),(26*S,12*S),(62*S,12*S)],fill=255,width=3*S,joint='curve')
hud('bracket',72,72,br,3)
def tri(d):
    p=[(10*S,14*S),(54*S,14*S),(32*S,50*S)];d.line(p+p[:2],fill=255,width=3*S+2,joint='curve')
hud('arrow',64,64,tri,3)
def dia(d):
    p=[(32*S,14*S),(54*S,32*S),(32*S,50*S),(10*S,32*S)];d.line(p+p[:2],fill=255,width=3*S,joint='curve')
hud('diamond',64,64,dia,3)
def ring(d):
    c=128*S
    d.arc((14*S,14*S,242*S,242*S),35,145,fill=255,width=3*S);d.arc((14*S,14*S,242*S,242*S),215,325,fill=110,width=2*S)
    for a in range(35,146,5):
        r0,r1=(104 if a%15 else 97)*S,111*S;t=math.radians(a);d.line((c+r0*math.cos(t),c+r0*math.sin(t),c+r1*math.cos(t),c+r1*math.sin(t)),fill=220,width=2*S)
hud('ring',256,256,ring,3)
hud('cell',24,24,lambda d:d.polygon([(6*S,2*S),(23*S,2*S),(18*S,22*S),(1*S,22*S)],fill=255))
def shade(d):
    for y in range(64*S): d.line((0,y,8*S,y),fill=int(255*(y/(64*S))**1.35))
hud('shade',8,64,shade)
def target(d):
    c=32*S
    for r,w in((26,3),(12,4)): d.ellipse((c-r*S,c-r*S,c+r*S,c+r*S),outline=255,width=w*S)
    for a in range(45,360,90):
        t=math.radians(a);d.line((c+15*S*math.cos(t),c+15*S*math.sin(t),c+30*S*math.cos(t),c+30*S*math.sin(t)),fill=0,width=6*S)
hud('target',64,64,target,3)
