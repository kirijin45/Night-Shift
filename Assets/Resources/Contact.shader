Shader "M7/Contact" {
 SubShader {
 Tags{"Queue"="Transparent-5" "RenderType"="Transparent"}
 Blend SrcAlpha OneMinusSrcAlpha ZWrite Off
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V{float4 pos:SV_POSITION; float2 uv:TEXCOORD0;};
 V vert(float4 p:POSITION,float2 uv:TEXCOORD0){V o;o.pos=TransformObjectToHClip(p.xyz);o.uv=uv*2-1;return o;}
 half4 frag(V i):SV_Target{
 float2 v=i.uv*i.uv;float f=dot(v,v);
 return half4(.008,.009,.012,.66*pow(saturate(1-sqrt(f)),2));
 }
 ENDHLSL
 }
 }
}
