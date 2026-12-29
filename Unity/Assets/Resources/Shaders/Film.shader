// The lens: ambient occlusion, sunlit haze, bloom, shallow focus, filmic grade, antialiasing.
Shader "Hidden/Scrap/Film" {
Properties{_MainTex("",2D)="white"{}}
CGINCLUDE
 #include "UnityCG.cginc"
 #pragma target 3.0
 sampler2D _MainTex,_AO,_Bloom,_Blur,_OnBlack,_OnWhite; float4 _MainTex_TexelSize; sampler2D_float _PlateDepth; float4 _PlateDepth_TexelSize;
 float4 _Ray; float4x4 _ToWorld; float3 _Sun; half4 _Cool,_Warm; float4 _Haze; float3 _Eye; float4 _Focus; float4 _Look; half4 _Flash; float _Seed;
 struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 v2f vert(appdata_img v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord;return o;}
 float Raw(float2 uv){return tex2Dlod(_PlateDepth,float4(uv,0,0)).r;}
 float Z(float2 uv){return LinearEyeDepth(Raw(uv));}
 float3 P(float2 uv){float z=Z(uv);return float3((uv*2-1)*_Ray.xy*z,z);}
 float Dither(float2 p){return frac(52.9829189*frac(dot(p,float2(.06711056,.00583715))));}
 half4 fAO(v2f i):SV_Target{
  float2 e=_PlateDepth_TexelSize.xy; float3 p=P(i.uv); if(p.z>70)return 1;
  float3 l=p-P(i.uv-float2(e.x,0)),r=P(i.uv+float2(e.x,0))-p,d=p-P(i.uv-float2(0,e.y)),u=P(i.uv+float2(0,e.y))-p;
  float3 n=normalize(cross(abs(l.z)<abs(r.z)?l:r,abs(d.z)<abs(u.z)?d:u)); if(n.z>0)n=-n;
  float a=Dither(i.pos.xy)*6.2832,s=0; float2 rad=.85/p.z/_Ray.xy*.5; rad=min(rad,.16);
  for(int k=0;k<10;k++){float q=(k+.5)/10;a+=2.39996;float3 v=P(i.uv+float2(cos(a),sin(a))*rad*q)-p;float vv=dot(v,v);s+=max(0,dot(v,n)-.012*p.z*.12-.015)/(vv+.03)*saturate(1.6-vv);}
  return saturate(1-s*.105);
 }
 half4 fAOBlur(v2f i):SV_Target{
  float z=Z(i.uv); half s=0,w=0; for(int x=-1;x<=2;x++)for(int y=-1;y<=2;y++){float2 u=i.uv+(float2(x,y)-.5)*_MainTex_TexelSize.xy;half k=saturate(1-abs(Z(u)-z)*3/(1+z*.1))+.001;s+=tex2Dlod(_MainTex,float4(u,0,0)).r*k;w+=k;}
  return s/w;
 }
 half4 fAir(v2f i):SV_Target{
  half3 c=tex2D(_MainTex,i.uv).rgb; float raw=Raw(i.uv),z=LinearEyeDepth(raw); float3 v=float3((i.uv*2-1)*_Ray.xy,1); float len=length(v);
  float3 d=mul((float3x3)_ToWorld,float3(v.xy,-1))/len; half sky=Linear01Depth(raw)>.995;
  half ao=lerp(1,tex2D(_AO,i.uv).r,_Look.w*(1-sky)); half lum=dot(c,half3(.3,.6,.1)); c*=lerp(ao,1,saturate(lum*.35))*lerp(half3(1,.96,.92),1,ao);
  float dist=z*len, y0=_Eye.y, y1=y0+d.y*dist; float dens=exp(-max(0,min(y0,y1)*.5+max(0,y1)*.5)*_Haze.y);
  half f=(1-exp(-max(0,dist-_Haze.z)*_Haze.x*dens))*_Haze.w; if(sky)f=saturate(exp(-max(0,d.y)*9))*_Haze.w;
  half s=saturate(dot(d,_Sun)); half3 air=lerp(_Cool.rgb,_Warm.rgb,pow(s*.5+.5,3))+_Warm.rgb*pow(s,14)*.9;
  return half4(max(0,lerp(c,air,f)),1);
 }
 half3 Box(float2 uv,float o){float4 e=_MainTex_TexelSize.xyxy*float4(-o,-o,o,o);return(tex2D(_MainTex,uv+e.xy).rgb+tex2D(_MainTex,uv+e.zy).rgb+tex2D(_MainTex,uv+e.xw).rgb+tex2D(_MainTex,uv+e.zw).rgb)*.25;}
 half4 fPre(v2f i):SV_Target{half3 c=min(Box(i.uv,1),24);half b=max(c.r,max(c.g,c.b));half k=clamp(b-1.1,0,1);k=k*k*.25;return half4(c*max(k,b-1.6)/max(b,1e-4)/(1+b*.04),1);}
 half4 fDown(v2f i):SV_Target{return half4(Box(i.uv,1),1);}
 half4 fUp(v2f i):SV_Target{return half4(Box(i.uv,.75)*.62+tex2D(_Bloom,i.uv).rgb,1);}
 float Coc(float z){return clamp((z-_Focus.x)/max(z,.1)*_Focus.y,-_Focus.z*.1,_Focus.z);}
 half4 fDof(v2f i):SV_Target{
  float c0=Coc(Z(i.uv)); half3 s=min(tex2D(_MainTex,i.uv).rgb,12); half w=1; float a=Dither(i.pos.xy)*6.2832; float2 asp=float2(_MainTex_TexelSize.x/_MainTex_TexelSize.y,1); float mx=max(abs(c0),_Focus.z*.35);
  for(int k=1;k<20;k++){float r=sqrt(k/20.)*mx;a+=2.39996;float2 u=i.uv+float2(cos(a),sin(a))*asp*r;float c=Coc(Z(u));half q=smoothstep(r*.6,r+.0008,c<c0?abs(c):min(abs(c),abs(c0)*2));half3 t=min(tex2Dlod(_MainTex,float4(u,0,0)).rgb,12);q*=1+dot(t,.33)*.25;s+=t*q;w+=q;}
  return half4(s/w,saturate(abs(c0)/.0022));
 }
 half3 Aces(half3 v){
  v=mul(half3x3(.59719,.35458,.04823,.07600,.90834,.01566,.02840,.13383,.83777),v);
  v=(v*(v+.0245786)-.000090537)/(v*(.983729*v+.4329510)+.238081);
  return saturate(mul(half3x3(1.60475,-.53108,-.07367,-.10208,1.10813,-.00605,-.00327,-.07276,1.07602),v));
 }
 half4 fFilm(v2f i):SV_Target{
  float2 q=i.uv-.5; float rr=dot(q,q); float2 ca=q*rr*.010*_Look.y;
  half3 c=tex2D(_MainTex,i.uv).rgb; c.r=tex2D(_MainTex,i.uv+ca).r; c.b=tex2D(_MainTex,i.uv-ca).b;
  half4 b=tex2D(_Blur,i.uv); c=lerp(c,b.rgb,b.a*_Focus.w); c+=tex2D(_Bloom,i.uv).rgb*half3(.105,.10,.095);
  c=c*_Look.x+_Flash.rgb*_Flash.a; c=Aces(c*1.55); 
  half l=dot(c,half3(.2126,.7152,.0722)); c=lerp(l.xxx,c,.84);
  half3 g=pow(max(c,0),1/2.2); half gl=pow(l,1/2.2);
  g+=half3(-.016,.003,.017)*smoothstep(0,.12,gl)*(1-smoothstep(.15,.55,gl)); g*=lerp(1,half3(1.02,1.0,.965),smoothstep(.45,.95,gl)); g=lerp(g,g*g*(3-2*g),.42);
  g*=1-saturate(rr*1.35-.12)*.62*_Look.y;
  float n=frac(sin(dot(floor(i.pos.xy),float2(12.9898,78.233))+_Seed)*43758.5453)-.5; g+=n*.035*(1-gl*.6);
  return half4(pow(saturate(g),2.2),1);
 }
 half Lu(half3 c){return sqrt(dot(c,half3(.3,.59,.11)));}
 // The display was painted over black and over white; the difference is exactly what shows through it.
 half4 Slip(half3 c,float2 uv){half3 b=tex2Dlod(_OnBlack,float4(uv,0,0)).rgb;return half4(c*saturate(tex2Dlod(_OnWhite,float4(uv,0,0)).rgb-b)+b,1);}
 half4 fAA(v2f i):SV_Target{
  float2 e=_MainTex_TexelSize.xy; half3 m=tex2Dlod(_MainTex,float4(i.uv,0,0)).rgb;
  half3 cn=tex2Dlod(_MainTex,float4(i.uv+float2(0,e.y),0,0)).rgb,cs=tex2Dlod(_MainTex,float4(i.uv-float2(0,e.y),0,0)).rgb,ce=tex2Dlod(_MainTex,float4(i.uv+float2(e.x,0),0,0)).rgb,cw=tex2Dlod(_MainTex,float4(i.uv-float2(e.x,0),0,0)).rgb;
  half M=Lu(m),N=Lu(cn),So=Lu(cs),E=Lu(ce),W=Lu(cw); half hi=max(M,max(max(N,So),max(E,W))),lo=min(M,min(min(N,So),min(E,W)));
  half3 sharp=max(0,m*1.36-(cn+cs+ce+cw)*.09); if(hi-lo<max(.055,hi*.12))return Slip(sharp,i.uv);
  half NW=Lu(tex2Dlod(_MainTex,float4(i.uv+float2(-e.x,e.y),0,0)).rgb),NE=Lu(tex2Dlod(_MainTex,float4(i.uv+e,0,0)).rgb),SW=Lu(tex2Dlod(_MainTex,float4(i.uv-e,0,0)).rgb),SE=Lu(tex2Dlod(_MainTex,float4(i.uv+float2(e.x,-e.y),0,0)).rgb);
  float2 d=float2((NW+NE)-(SW+SE),(NW+SW)-(NE+SE));
  float k=1/(min(abs(d.x),abs(d.y))+max((NW+NE+SW+SE)*.03,.008)); d=clamp(d*k,-6,6)*e;
  half3 A=.5*(tex2Dlod(_MainTex,float4(i.uv-d/6,0,0)).rgb+tex2Dlod(_MainTex,float4(i.uv+d/6,0,0)).rgb);
  half3 B=A*.5+.25*(tex2Dlod(_MainTex,float4(i.uv-d*.5,0,0)).rgb+tex2Dlod(_MainTex,float4(i.uv+d*.5,0,0)).rgb); half bl=Lu(B);
  return Slip(bl<lo||bl>hi?A:B,i.uv);
 }
ENDCG
SubShader{ Cull Off ZWrite Off ZTest Always
 Pass{CGPROGRAM
 #pragma vertex vert
 #pragma fragment fAO
 ENDCG}
 Pass{CGPROGRAM
 #pragma vertex vert
 #pragma fragment fAOBlur
 ENDCG}
 Pass{CGPROGRAM
 #pragma vertex vert
 #pragma fragment fAir
 ENDCG}
 Pass{CGPROGRAM
 #pragma vertex vert
 #pragma fragment fPre
 ENDCG}
 Pass{CGPROGRAM
 #pragma vertex vert
 #pragma fragment fDown
 ENDCG}
 Pass{CGPROGRAM
 #pragma vertex vert
 #pragma fragment fUp
 ENDCG}
 Pass{CGPROGRAM
 #pragma vertex vert
 #pragma fragment fDof
 ENDCG}
 Pass{CGPROGRAM
 #pragma vertex vert
 #pragma fragment fFilm
 ENDCG}
 Pass{CGPROGRAM
 #pragma vertex vert
 #pragma fragment fAA
 ENDCG}
}}
