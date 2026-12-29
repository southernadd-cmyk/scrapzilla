Shader "Scrap/Link" {
Properties{_Color("Tint",Color)=(1,1,1,1) _MainTex("Wire",2D)="white"{}}
SubShader{
 Tags{"RenderType"="TransparentCutout" "Queue"="AlphaTest"} Cull Off
 CGPROGRAM
 #pragma surface surf Standard addshadow noforwardadd nofog nolightmap nodynlightmap nometa
 #pragma target 3.0
 sampler2D _MainTex; fixed4 _Color; struct Input{float2 uv_MainTex;};
 void surf(Input IN,inout SurfaceOutputStandard o){fixed4 c=tex2D(_MainTex,IN.uv_MainTex);clip(c.a-.3);o.Albedo=c.rgb*_Color.rgb;o.Metallic=.6;o.Smoothness=.4;}
 ENDCG
}}
