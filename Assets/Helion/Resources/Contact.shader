Shader "Helion/Contact"{
SubShader{Tags{"Queue"="Transparent-15" "RenderPipeline"="UniversalPipeline"}
Pass{Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
struct V{float4 p:SV_POSITION;float2 xy:TEXCOORD0;};
float _HelionPresence,_ContactStrength;
V vert(float4 p:POSITION){V o;o.xy=p.xy*2;o.p=TransformObjectToHClip(p.xyz);return o;}
half4 frag(V i):SV_Target{return half4(.008,.012,.022,_ContactStrength*_HelionPresence*pow(saturate(1-dot(i.xy,i.xy)),3));}
ENDHLSL
}}}