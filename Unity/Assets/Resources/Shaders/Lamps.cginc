// Yard lamps and impact flashes, evaluated inside the surface pass. A Unity light would redraw everything it touches.
float4 _LampAt[5]; half4 _LampTone[5];
half3 Lamps(float3 p,half3 n,half3 albedo){
 half3 s=0;
 for(int i=0;i<5;i++){float3 d=_LampAt[i].xyz-p;float q=dot(d,d);half f=saturate(1-q*_LampAt[i].w);s+=_LampTone[i].rgb*(f*f*saturate(dot(n,d)/sqrt(q+.01)*.85+.15));}
 return s*albedo;
}
