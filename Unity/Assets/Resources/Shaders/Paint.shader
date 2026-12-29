// Machine paint. Chips, rust and mud are projected in object space so they ride with moving parts.
Shader "Scrap/Paint" {
Properties {
 _Color("Paint",Color)=(1,1,1,1) _MainTex("Livery",2D)="white"{} _Rust("Rust",2D)="gray"{} [Normal]_RustN("Rust normal",2D)="bump"{} _Grime("Noise",2D)="gray"{}
 _Metal("Metal",Range(0,1))=.3 _Gloss("Gloss",Range(0,1))=.55 _Wear("Wear",Range(0,1))=.5 _Edges("Has edge data",Float)=0 _Hot("Heat",Color)=(0,0,0,0) _Glow("Glow",Color)=(0,0,0,0)
}
SubShader {
 Tags{"RenderType"="Opaque"}
 CGPROGRAM
 #pragma surface surf Yard noshadow noforwardadd exclude_path:deferred exclude_path:prepass vertex:vert nofog nolightmap nodynlightmap nometa
 #pragma target 3.0
 #include "Lamps.cginc"
 #include "Sun.cginc"
 sampler2D _MainTex,_Rust,_RustN,_Grime; fixed4 _Color; half4 _Hot,_Glow; half _Metal,_Gloss,_Wear,_Edges;
 struct Input{float2 uv_MainTex;float4 lp;float3 ln;float4 edge;float4 tint;float3 worldPos;float3 worldNormal;INTERNAL_DATA};
 void vert(inout appdata_full v,out Input o){
  UNITY_INITIALIZE_OUTPUT(Input,o);
  float3 s=float3(length(unity_ObjectToWorld._m00_m10_m20),length(unity_ObjectToWorld._m01_m11_m21),length(unity_ObjectToWorld._m02_m12_m22));
  // joined machines keep each plate's paint in its vertices: tint+gloss, metal beside the edges, wear beside the uv
  o.edge=float4(v.texcoord1.xyz,lerp(_Metal,v.texcoord1.w,_Edges)); o.tint=lerp(float4(_Color.rgb,_Gloss),v.texcoord2,_Edges); o.lp=float4(v.vertex.xyz*s,lerp(_Wear,v.texcoord.z,_Edges)); o.ln=v.normal; float3 a=abs(v.normal);
  float3 t=a.y>.6?float3(1,0,0):float3(0,1,0); v.tangent=float4(normalize(cross(v.normal,t)+1e-5),-1);
 }
 void surf(Input IN,inout SurfaceOutputYard o){
  o.At=IN.worldPos;o.Occlusion=1;
  float3 a=abs(IN.ln),p=IN.lp.xyz; float2 uv=a.y>max(a.x,a.z)?p.xz:a.x>a.z?p.zy:p.xy;
  half3 paint=tex2D(_MainTex,IN.uv_MainTex).rgb*IN.tint.rgb;
  half4 n=tex2D(_Grime,uv*.42),f=tex2D(_Grime,uv*1.9+.37);
  half3 rust=tex2D(_Rust,uv*.8).rgb;
  half k=n.r*.55+f.g*.45+(n.b-.5)*.35;
  // edge holds the distance to each hard edge of the plate: paint goes there first
  half ed=min(IN.edge.x,min(IN.edge.y,IN.edge.z)); half rim=(1-smoothstep(.003,.032,ed+(f.g-.5)*.05+(n.a-.5)*.03))*_Edges;
  k+=rim*.36;
  half th=lerp(.98,.5,IN.lp.w);
  half chip=smoothstep(th,th+.05,k), halo=smoothstep(th-.13,th+.02,k);
  half streak=smoothstep(.5,.85,tex2D(_Grime,uv*float2(1.7,.16)).a);
  half3 bare=lerp(half3(.20,.19,.18),rust*half3(.62,.42,.3),smoothstep(.35,.65,f.b));
  paint*=lerp(.68,1.1,n.a); paint=lerp(paint,paint*half3(.52,.4,.3),max(halo*.75,streak*.55));
  half mud=saturate(.95-IN.worldPos.y*1.35+(f.r-.5)*1.5);
  half3 c=lerp(paint,bare,chip); c=lerp(c,half3(.115,.085,.058)*(.6+f.a*.8),mud*.7);
  half3 rn=UnpackNormal(tex2D(_RustN,uv*.8)); rn.xy*=lerp(.25,1,chip)+mud*.5; o.Normal=normalize(rn);
  c*=lerp(1,1.25,rim*chip); o.Albedo=c; o.Metallic=lerp(IN.edge.w,.75*step(f.b,.5),chip)*(1-mud);
  o.Smoothness=lerp(IN.tint.a*(.62+n.g*.6),.42,chip)*(1-mud*.75)*(1-streak*.35);
  o.Emission=Lamps(IN.worldPos,WorldNormalVector(IN,o.Normal),c)+_Glow.rgb+_Hot.rgb*(.25+chip*2+f.r);
 }
 ENDCG
}
Fallback "Diffuse"
}
