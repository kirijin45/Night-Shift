Shader "Market/WorldText" {
Properties { _MainTex ("Font", 2D) = "white" {} }
SubShader {
 Tags { "Queue"="Transparent+10" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Pass {
  Cull Back ZWrite Off ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
  HLSLPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
  struct Input { float4 vertex : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
  struct Output { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
  Output vert(Input v) {
    Output o; o.vertex=TransformObjectToHClip(v.vertex.xyz);o.color=v.color;o.uv=v.uv;return o;
  }
  half4 frag(Output i) : SV_Target {
    half a=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).a;
    return half4(i.color.rgb,a*i.color.a);
  }
  ENDHLSL
 }
}
}
