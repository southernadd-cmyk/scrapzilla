// Scanned surface: albedo, normal and AO/roughness/metal mask, with ground grime and settled dust.
Shader "Scrap/Surface" {
Properties {
 _Color("Tint",Color)=(1,1,1,1) _MainTex("Albedo",2D)="white"{} [Normal]_BumpMap("Normal",2D)="bump"{} _Mask("AO Rough Metal",2D)="white"{}
 _Grime("Noise",2D)="gray"{} _Desat("Desaturate",Range(0,1))=0 _Bump("Bump",Float)=1 _Gloss("Gloss",Float)=1 _Metal("Metal",Float)=1 _Dirt("Dirt height",Float)=.6 _Glow("Glow",Color)=(0,0,0,0)
}
SubShader {
 Tags{"RenderType"="Opaque"}
 CGPROGRAM
 #pragma surface surf Yard noshadow noforwardadd exclude_path:deferred exclude_path:prepass nofog nolightmap nodynlightmap nometa
 #pragma target 3.0
 #include "Lamps.cginc"
 #include "Sun.cginc"
 sampler2D _MainTex,_BumpMap,_Mask,_Grime; fixed4 _Color; half4 _Glow; half _Desat,_Bump,_Gloss,_Metal,_Dirt;
 struct Input{float2 uv_MainTex;float3 worldPos;float3 worldNormal;INTERNAL_DATA};
 void surf(Input IN,inout SurfaceOutputYard o){
  o.At=IN.worldPos;
  half3 a=tex2D(_MainTex,IN.uv_MainTex).rgb; half3 m=tex2D(_Mask,IN.uv_MainTex).rgb;
  half l=dot(a,half3(.3,.59,.11)); a=lerp(a,(l*2.4).xxx,_Desat)*_Color.rgb;
  half3 t=UnpackNormal(tex2D(_BumpMap,IN.uv_MainTex)); t.xy*=_Bump; o.Normal=normalize(t);
  float3 w=IN.worldPos; half4 n=tex2D(_Grime,float2(w.x+w.z,w.y*.35)*.11); half4 n2=tex2D(_Grime,w.xz*.07+w.y*.02);
  half up=saturate(WorldNormalVector(IN,o.Normal).y);
  a*=lerp(.62,1.16,n.g*.6+n2.r*.4);
  half mud=saturate(1.2-w.y/max(.01,_Dirt)+(n.r-.5)*1.4)*step(.01,_Dirt);
  half dust=smoothstep(.55,.95,up)*smoothstep(.35,.75,n2.b)*.55;
  a=lerp(a,half3(.105,.078,.052)*(.6+n.b*.8),mud*.72); a=lerp(a,half3(.27,.225,.17),dust);
  o.Albedo=a; o.Metallic=m.b*_Metal*(1-max(mud*.8,dust)); o.Smoothness=saturate((1-m.g)*_Gloss)*(1-max(mud*.6,dust*.8)); o.Occlusion=m.r;
  o.Emission=_Glow.rgb+Lamps(w,WorldNormalVector(IN,o.Normal),a)*m.r;
 }
 ENDCG
}
Fallback "Diffuse"
}
