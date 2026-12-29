// Broken yard floor: slab concrete giving way to rubble, with standing water in the dips.
Shader "Scrap/Ground" {
Properties {
 _MainTex("Slab",2D)="gray"{} [Normal]_BumpMap("Slab n",2D)="bump"{} _Mask("Slab m",2D)="white"{}
 _Rub("Rubble",2D)="gray"{} [Normal]_RubN("Rubble n",2D)="bump"{} _Grime("Noise",2D)="gray"{}
}
SubShader {
 Tags{"RenderType"="Opaque"}
 CGPROGRAM
 #pragma surface surf Yard noshadow noforwardadd exclude_path:deferred exclude_path:prepass nofog nolightmap nodynlightmap nometa
 #pragma target 3.0
 #include "Lamps.cginc"
 #include "Sun.cginc"
 sampler2D _MainTex,_BumpMap,_Mask,_Rub,_RubN,_Grime;
 struct Input{float3 worldPos;};
 void surf(Input IN,inout SurfaceOutputYard o){
  o.At=IN.worldPos;
  float2 w=IN.worldPos.xz; half4 b=tex2D(_Grime,w*.017),n=tex2D(_Grime,w*.083+.3),f=tex2D(_Grime,w*.43);
  half3 a=tex2D(_MainTex,w*.24).rgb,r=tex2D(_Rub,w*.38).rgb; half3 m=tex2D(_Mask,w*.24).rgb;
  half3 an=UnpackNormal(tex2D(_BumpMap,w*.24)),rn=UnpackNormal(tex2D(_RubN,w*.38));
  // expansion joints every six metres, wandering slightly
  float2 g=abs(frac((w+(n.rg-.5)*.22)/6)-.5)*6; half joint=1-smoothstep(.02,.085,3-max(g.x,g.y)); joint*=step(f.r,.8);
  half rubble=smoothstep(.5,.62,b.r*.55+n.g*.35+f.b*.2-.03);
  half3 c=lerp(a*half3(.60,.565,.52),r*half3(.56,.47,.39),rubble);
  c*=lerp(.58,1.2,n.b*.55+b.g*.45); c=lerp(c,half3(.03,.025,.02),joint*(1-rubble)*.85);
  half grease=smoothstep(.56,.75,n.a*.7+f.a*.3); c*=1-grease*.5;
  half dip=b.b*.62+n.r*.38; half damp=smoothstep(.455,.37,dip); half pool=smoothstep(.375,.345,dip+(f.g-.5)*.02);
  c*=lerp(1,.42,damp); c=lerp(c,half3(.018,.016,.013),pool);
  half3 t=lerp(an,rn,rubble); t.xy*=1.15*(1-pool); o.Normal=normalize(t+half3((f.rg-.5)*.012*pool,0));
  c*=.74; o.Albedo=c; o.Emission=Lamps(IN.worldPos,half3(t.x,1,t.y),c); o.Metallic=0; o.Occlusion=lerp(m.r,1,pool);
  o.Smoothness=max(lerp((1-m.g)*.7+grease*.22,.12,rubble),max(damp*.62,pool*.965));
 }
 ENDCG
}
Fallback "Diffuse"
}
