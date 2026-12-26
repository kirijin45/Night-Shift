Shader "Market/Marquee" {
Properties {
 _MainTex ("Print",2D)="white"{}
 _Power ("Current",Float)=1
 _Chase ("Moving light",Float)=0
}
SubShader {
 Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
 CBUFFER_START(UnityPerMaterial)
 float _Power,_Chase;
 CBUFFER_END
 struct V{float4 pos:POSITION;float2 uv:TEXCOORD0;};
 struct F{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 F vert(V v){F f;f.pos=TransformObjectToHClip(v.pos.xyz);f.uv=v.uv;return f;}
 half4 frag(F f):SV_Target{
 float2 uv=f.uv;
 half3 printColor=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv).rgb;
 float sweep=saturate(1-abs(frac(uv.x*.67-_Time.y*.17)-.5)*7);
 float edge=step(.425,abs(uv.y-.5));
 return half4(printColor*_Power*(1+_Chase*(.18+edge*2)*sweep),1);
 }
 ENDHLSL
 }
}
}
