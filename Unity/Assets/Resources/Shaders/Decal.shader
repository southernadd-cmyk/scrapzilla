Shader "Scrap/Decal" {
Properties{_Color("Tint",Color)=(1,1,1,1) _MainTex("Mark",2D)="white"{} _Gloss("Gloss",Range(0,1))=.25}
SubShader{
 Tags{"Queue"="Geometry+20" "RenderType"="Transparent" "ForceNoShadowCasting"="True"}
 Offset -2,-2 ZWrite Off Cull Off
 CGPROGRAM
 #pragma surface surf Standard decal:blend noforwardadd nofog nolightmap nodynlightmap nometa
 #pragma target 3.0
 #include "Lamps.cginc"
 sampler2D _MainTex; fixed4 _Color; half _Gloss; struct Input{float2 uv_MainTex;float3 worldPos;};
 void surf(Input IN,inout SurfaceOutputStandard o){fixed4 c=tex2D(_MainTex,IN.uv_MainTex)*_Color;o.Albedo=c.rgb;o.Smoothness=_Gloss;o.Alpha=c.a;o.Emission=Lamps(IN.worldPos,half3(0,1,0),c.rgb)*.8;}
 ENDCG
}}
