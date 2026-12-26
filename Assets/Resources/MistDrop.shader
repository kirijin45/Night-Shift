Shader "M7/MistDrop" {

 SubShader {Tags{"Queue"="Transparent" "RenderType"="Transparent"} Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
 Pass{
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V{float4 pos:SV_POSITION;half4 color:COLOR;float2 uv:TEXCOORD0;};
 V vert(float4 p:POSITION,half4 color:COLOR,float2 uv:TEXCOORD0){V o;o.pos=TransformObjectToHClip(p.xyz);o.color=color;o.uv=uv;return o;}
 half4 frag(V i):SV_Target{return half4(i.color.rgb,i.color.a*pow(saturate(1-length(i.uv*2-1)),1.5));}
 ENDHLSL
 }
 }
}
