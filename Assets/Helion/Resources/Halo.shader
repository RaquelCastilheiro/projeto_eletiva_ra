Shader "Helion/Luz"{
Properties{_Sky("Sky",Float)=0}
SubShader{Tags{"Queue"="Transparent-10" "RenderPipeline"="UniversalPipeline"}
Pass{Cull Off ZWrite Off Blend One One
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
struct V{float4 p:SV_POSITION;float2 xy:TEXCOORD0;};
float _Sky,_HelionPresence,_QuietSky,_BudgetSky;
V vert(float4 p:POSITION){V o;o.xy=p.xy*2;o.p=TransformObjectToHClip(p.xyz);return o;}
float h2(float2 p){
 float3 p3=frac(float3(p.xyx)*float3(.1031,.103,.0973));
 p3+=dot(p3,p3.yzx+33.33);
 return frac((p3.x+p3.y)*p3.z);
}
float field(float2 st){
 float2 p=floor(st),f=frac(st);f=f*f*(3.-2.*f);
 return lerp(lerp(h2(p),h2(p+float2(1,0)),f.x),lerp(h2(p+float2(0,1)),h2(p+1),f.x),f.y);
}
float stars(float2 p,float chance){
 float2 cell=floor(p);float seed=h2(cell);
 float2 d=frac(p)-.13-.74*frac(float2(seed*17.61,seed*57.8));
 float rad=length(d);
 float light=(1-smoothstep(0,.044,rad))*.79;
 light+=step(.967,seed)*(.14*exp(-rad*14)+.46*(1-smoothstep(0,.18,rad))*(1-smoothstep(0,.024,min(abs(d.x),abs(d.y)))));
 return light*step(chance,seed)*(.35+.65*frac(seed*37));
}
half4 frag(V i):SV_Target{
float r=length(i.xy);
if(_Sky>.5){
float2 p=i.xy*float2(1,2.04);
float2 q=float2(p.x*.85+p.y*.52,p.y*.85-p.x*.52);
float2 uv=q*2.7+float2(15,3);
float turbulence=field(uv)*.57+field(uv*2.32)*.26;
if(_BudgetSky<.5)turbulence+=field(uv*5.86)*.12+field(uv*13.1)*.05;
else turbulence+=.085;
float band=abs(q.y-.18+.75*(turbulence-.5));
float vapor=exp(-band*2.15)*(.26+1.48*turbulence*turbulence);
float3 sky=float3(.008,.028,.105)*saturate(1.3-abs(p.y)*.6);
sky+=lerp(float3(.055,.155,.44),float3(.16,.082,.41),saturate(q.x*.64+.4))*vapor;
sky+=float3(.05,.25,.36)*pow(saturate(1-length(p-float2(-.96,-.24))*.79),3);
sky+=float3(.67,.83,1)*stars(p*21,.68);
if(_BudgetSky<.5)sky+=float3(.30,.46,.86)*stars(p*42,.81);
sky*=1-_QuietSky*(.22+.46*smoothstep(-.42,.3,-i.xy.y));
return half4(sky,1);}
return half4(float3(1,.31,.038)*_HelionPresence*(.65*exp(-(13+1.6*sin(atan2(i.xy.y,i.xy.x)*19+_Time.y)) *max(0,r-.24))+.06*pow(saturate(1-r),3))*saturate((1-r)*6),1);}
ENDHLSL
}}}