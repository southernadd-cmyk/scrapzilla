Shader "Scrap/Grass" {
Properties{_Root("Root",Color)=(.10,.085,.03,1) _Tip("Tip",Color)=(.56,.45,.17,1)}
SubShader{
 Tags{"RenderType"="Opaque"} Cull Off
 CGPROGRAM
 #pragma surface surf Blade vertex:vert noshadow noforwardadd exclude_path:deferred exclude_path:prepass nofog nolightmap nodynlightmap nometa
 #pragma target 3.0
 #include "Sun.cginc"
 struct SurfaceOutputBlade{fixed3 Albedo;fixed3 Normal;fixed3 Emission;half Specular;fixed Gloss;fixed Alpha;float3 At;};
 fixed4 _Root,_Tip; struct Input{float2 h;float3 worldPos;};
 void vert(inout appdata_full v,out Input o){
  UNITY_INITIALIZE_OUTPUT(Input,o); o.h=v.texcoord.xy; float3 w=mul(unity_ObjectToWorld,v.vertex).xyz;
  float g=sin(_Time.y*1.7+w.x*.45+w.z*.3)*.6+sin(_Time.y*4.3+w.x*2.1)*.25; v.vertex.xz+=float2(-1,.3)*(g+.5)*.09*v.texcoord.y*v.texcoord.y;
 }
 half4 LightingBlade(SurfaceOutputBlade s,half3 l,half3 v,half atten){
  atten*=Sunlit(s.At);
  half d=saturate(abs(dot(s.Normal,l))*.6+.4), back=pow(saturate(dot(v,-l)),3)*1.4*s.Gloss;
  return half4(s.Albedo*_LightColor0.rgb*(d+back)*atten,1);
 }
 void surf(Input IN,inout SurfaceOutputBlade o){o.At=IN.worldPos;half3 t=lerp(_Tip.rgb,half3(.26,.30,.10),IN.h.x);o.Albedo=lerp(_Root.rgb,t,IN.h.y)*(.35+.65*IN.h.y);o.Gloss=IN.h.y;}
 ENDCG
}}
