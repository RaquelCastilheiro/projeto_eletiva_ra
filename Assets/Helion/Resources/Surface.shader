Shader "Helion/Globe"{
Properties{_MainTex("Map",2D)="white"{} _Night("Night",2D)="black"{} _Cloud("Cloud",2D)="black"{} _Kind("Body",Float)=0 _Tint("Rim",Color)=(1,1,1,1)}
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Geometry"}
Pass{
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
struct V{float4 p:SV_POSITION;float3 n:TEXCOORD0;float3 w:TEXCOORD1;float2 uv:TEXCOORD2;};
V vert(float4 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0){V o;o.w=TransformObjectToWorld(p.xyz);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(n);o.uv=uv;return o;}
sampler2D _MainTex,_Night,_Cloud;float _SourceRadius,_DetailBias,_Picked,_Kind,_Phase,_Lights;float4 _Blocker;float3 _Sun;float4 _Tint;float3 _LightDir;float _HelionPresence,_HelionLight,_HelionWarmth;float4 _MainTex_TexelSize;
half4 frag(V i):SV_Target{
if(_HelionPresence<.999)clip(_HelionPresence-frac(52.982*frac(dot(floor(i.p.xy),float2(.06711056,.00583715)))));
float3 n=normalize(i.n),v=GetWorldSpaceNormalizeViewDir(i.w);
float d=dot(n,normalize(_LightDir));float rim=pow(1-saturate(dot(n,v)),3);
float2 uv=i.uv;
if(_Kind==2||_Kind==5||_Kind==8)uv.x+=.0016*sin(uv.y*63+_Phase*.042)+.0006*sin(uv.y*130-_Phase*.065);
float3 c=tex2Dbias(_MainTex,float4(uv,0,_DetailBias)).rgb;
if(_Kind==1||_Kind==9||_Kind==4){
 float relief=tex2D(_MainTex,uv+_MainTex_TexelSize.xy).r-tex2D(_MainTex,uv-_MainTex_TexelSize.xy).r;
 c*=clamp(1+relief*1.2,.74,1.3);
 if(_Kind==4)c=lerp(c,float3(.73,.62,.55),smoothstep(.43,.499,abs(uv.y-.5))*.38);
}
if(_Kind==7||_Kind==8)c+=float3(.015,.046,.062)*(.5+.5*sin(uv.y*86+sin(uv.x*12+_Phase*.036)));
if(_Kind==0){float3 hot=tex2D(_MainTex,i.uv*2+float2(_Phase*.002,0)).rgb;return half4(c*(1.35+.21*sin(_Phase*.29+hot.r*12))+hot*.28+rim*float3(.5,.19,.015),1);}
float3 extra=_Picked*rim*float3(1,.52,.18);
if(_Kind==3){float clouds=tex2D(_Cloud,i.uv+float2(_Phase*.002,0)).r;float sea=saturate((c.b-c.r)*8);
float reflection=pow(saturate(dot(reflect(-normalize(_LightDir),n),v)),42);
c*=1-.3*tex2D(_Cloud,i.uv+float2(_Phase*.002+.002,.002)).r;
c=lerp(c,1,saturate(clouds*1.35));extra+=reflection*sea*(1-clouds)*.48+_Lights*tex2D(_Night,i.uv).rgb*(1-smoothstep(-.25,.12,d))*1.6;}
if(_Kind==6){float3 ray=normalize(TransformWorldToObjectDir(_LightDir));float3 p=TransformWorldToObject(i.w);float t=-p.y/(abs(ray.y)<.01?.01:ray.y);float a=length(p+t*ray)/max(.001,length(p));if(t>0&&a>1.24&&a<2.15)c*=1-(.22+.022*sin(84*a))*smoothstep(1.24,1.34,a)*(1-smoothstep(1.96,2.15,a));}
float shade=1;
if(_Blocker.w>0){
 float3 ray=_Sun-i.w;
 float3 offset=_Blocker.xyz-i.w;
 float fraction=dot(offset,ray)/max(dot(ray,ray),.000001);
 float axisDistance=length(offset-fraction*ray);
 float spread=_SourceRadius*fraction;
 if(fraction>0&&fraction<1){
 float angleScale=_Blocker.w/max(.001,spread);
 float coverage=min(1,angleScale*angleScale)*(1-smoothstep(abs(_Blocker.w-spread),_Blocker.w+spread,axisDistance));
 shade=1-.91*coverage;
 }}
return half4((c*(.129+1.14*pow(saturate(d*.85+.15),.72))+extra+_Tint.rgb*rim*(.14+.82*saturate(d+.25)))*shade*_HelionLight*float3(1+_HelionWarmth,1,1-_HelionWarmth),1);}
ENDHLSL
}}}