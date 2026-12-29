// Premultiplied sprite: _Add 1 = light, 0 = lit smoke. Fades near the lens and into the ground.
Shader "Scrap/Fx" {
Properties{_MainTex("Sprite",2D)="white"{} _Add("Additive",Range(0,1))=0 _Gain("Gain",Float)=1 _Soft("Softness",Float)=1.2}
SubShader{
 Tags{"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
 Blend One OneMinusSrcAlpha ZWrite Off Cull Off
 Pass{
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 sampler2D _MainTex; half _Add,_Gain,_Soft;
 struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 sp:TEXCOORD1;half4 c:COLOR;};
 v2f vert(appdata_full v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;o.c=v.color;o.sp=0;o.sp.x=mul(unity_ObjectToWorld,v.vertex).y;o.sp.z=-UnityObjectToViewPos(v.vertex).z;return o;}
 half4 frag(v2f i):SV_Target{
  half a=tex2D(_MainTex,i.uv).a*i.c.a;
  a*=saturate((i.sp.z-.4)/_Soft)*saturate(i.sp.x/_Soft*2+.35);
  return half4(i.c.rgb*a*_Gain,a*(1-_Add));
 }
 ENDCG
 }
}}
