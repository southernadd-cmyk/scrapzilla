Shader "Scrap/Sky" {
Properties{_Sky("Sky",Cube)="black"{} _Turn("Turn",Float)=0 _Gain("Gain",Float)=1}
SubShader{Tags{"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"} Cull Off ZWrite Off
 Pass{
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 samplerCUBE _Sky; half4 _Sky_HDR; float _Turn; half _Gain;
 struct v2f{float4 pos:SV_POSITION;float3 d:TEXCOORD0;};
 v2f vert(float4 p:POSITION){v2f o;o.pos=UnityObjectToClipPos(p);float s,c;sincos(_Turn*UNITY_PI/180,s,c);o.d=float3(c*p.x-s*p.z,p.y,s*p.x+c*p.z);return o;}
 half4 frag(v2f i):SV_Target{float3 d=normalize(i.d);d.y=abs(d.y)+.012;half3 c=DecodeHDR(texCUBE(_Sky,d),_Sky_HDR);return half4(min(c*_Gain,30),1);}
 ENDCG
 }
}}
