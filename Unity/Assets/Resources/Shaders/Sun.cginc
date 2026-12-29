// Standard lighting with the yard's own two sun-shadow maps in place of Unity's.
#include "UnityPBSLighting.cginc"
UNITY_DECLARE_SHADOWMAP(_FarShade); UNITY_DECLARE_SHADOWMAP(_NearShade);
float4x4 _FarMat,_NearMat; float4 _ShadeSize; // far width, near width, soft, strength
// 5x5 tent from nine filtered taps
#define TENT(name,map) half name(float3 q,float size){ \
 float2 p=q.xy*size,b=floor(p+.5),s=p+.5-b; b=(b-.5)/size; \
 float3 wu=float3(4-3*s.x,7,1+3*s.x),wv=float3(4-3*s.y,7,1+3*s.y); \
 float3 u=float3((3-2*s.x)/wu.x-2,(3+s.x)/7,s.x/wu.z+2)/size,v=float3((3-2*s.y)/wv.x-2,(3+s.y)/7,s.y/wv.z+2)/size; \
 half t=wu.x*wv.x*UNITY_SAMPLE_SHADOW(map,float3(b+float2(u.x,v.x),q.z))+wu.y*wv.x*UNITY_SAMPLE_SHADOW(map,float3(b+float2(u.y,v.x),q.z))+wu.z*wv.x*UNITY_SAMPLE_SHADOW(map,float3(b+float2(u.z,v.x),q.z)); \
 t+=wu.x*wv.y*UNITY_SAMPLE_SHADOW(map,float3(b+float2(u.x,v.y),q.z))+wu.y*wv.y*UNITY_SAMPLE_SHADOW(map,float3(b+float2(u.y,v.y),q.z))+wu.z*wv.y*UNITY_SAMPLE_SHADOW(map,float3(b+float2(u.z,v.y),q.z)); \
 t+=wu.x*wv.z*UNITY_SAMPLE_SHADOW(map,float3(b+float2(u.x,v.z),q.z))+wu.y*wv.z*UNITY_SAMPLE_SHADOW(map,float3(b+float2(u.y,v.z),q.z))+wu.z*wv.z*UNITY_SAMPLE_SHADOW(map,float3(b+float2(u.z,v.z),q.z)); \
 return t/144; }
TENT(FarTent,_FarShade)
TENT(NearTent,_NearShade)
half Sunlit(float3 at){
 half s=1; float3 f=mul(_FarMat,float4(at,1)).xyz,n=mul(_NearMat,float4(at,1)).xyz; float2 e=abs(f.xy-.5),g=abs(n.xy-.5);
 UNITY_BRANCH if(max(e.x,e.y)<.498){ UNITY_BRANCH if(_ShadeSize.z>.5)s=FarTent(f,_ShadeSize.x); else s=UNITY_SAMPLE_SHADOW(_FarShade,f); }
 UNITY_BRANCH if(max(g.x,g.y)<.49&&s>.004){ half k; UNITY_BRANCH if(_ShadeSize.z>.5)k=NearTent(n,_ShadeSize.y); else k=UNITY_SAMPLE_SHADOW(_NearShade,n); s=min(s,k); }
 return lerp(1,s,_ShadeSize.w);
}
struct SurfaceOutputYard{fixed3 Albedo;float3 Normal;half3 Emission;half Metallic;half Smoothness;half Occlusion;fixed Alpha;float3 At;};
SurfaceOutputStandard Plain(SurfaceOutputYard s){
 SurfaceOutputStandard r; UNITY_INITIALIZE_OUTPUT(SurfaceOutputStandard,r);
 r.Albedo=s.Albedo;r.Normal=s.Normal;r.Emission=s.Emission;r.Metallic=s.Metallic;r.Smoothness=s.Smoothness;r.Occlusion=s.Occlusion;r.Alpha=s.Alpha;return r;
}
half4 LightingYard(SurfaceOutputYard s,float3 viewDir,UnityGI gi){
 // surfaces turned away from the sun need no shadow lookups
 half k=0; UNITY_BRANCH if(dot(s.Normal,gi.light.dir)>0)k=Sunlit(s.At);
 gi.light.color*=k; return LightingStandard(Plain(s),viewDir,gi);
}
void LightingYard_GI(SurfaceOutputYard s,UnityGIInput data,inout UnityGI gi){LightingStandard_GI(Plain(s),data,gi);}
