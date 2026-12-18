Shader "Helion/Ink"{
Properties{_MainTex("Map",2D)="white"{} _Color("Ink",Color)=(1,1,1,1)}
SubShader{Tags{"Queue"="Transparent" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent"}
Pass{Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float4 col:COLOR;};
V vert(float4 p:POSITION,float2 uv:TEXCOORD0,float4 c:COLOR){V o;o.p=TransformObjectToHClip(p.xyz);o.uv=uv;o.col=c;return o;}
sampler2D _MainTex;float4 _Color;float _HelionPresence,_Guide;
half4 frag(V i):SV_Target{return tex2D(_MainTex,i.uv)*_Color*i.col*float4(1,1,1,max(_Guide,_HelionPresence));}
ENDHLSL
}}}