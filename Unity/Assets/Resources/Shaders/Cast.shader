// Depth from the sun. Pulls surfaces in slightly so they never shade themselves.
Shader "Hidden/Scrap/Cast" {
SubShader{ Pass{
 ZWrite On ZTest LEqual ColorMask 0 Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 float4 _CastSun; float _CastShrink;
 float4 vert(appdata_base v):SV_POSITION{
  float3 w=mul(unity_ObjectToWorld,v.vertex).xyz,n=UnityObjectToWorldNormal(v.normal); float c=dot(n,_CastSun.xyz);
  w-=n*sqrt(saturate(1-c*c))*_CastShrink+_CastSun.xyz*.045;
  return mul(UNITY_MATRIX_VP,float4(w,1));
 }
 half4 frag():SV_Target{return 0;}
 ENDCG
}}}
