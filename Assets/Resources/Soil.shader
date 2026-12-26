Shader "Market/Soil" {
Properties { _MainTex ("Mask", 2D) = "white" {} _Tint ("Tint",Color)=(1,1,1,1) }
SubShader {
 Tags { "Queue"="Transparent+6" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Pass {
 Cull Off ZWrite Off ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
 float4 _Tint;
 struct Input { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
 struct Output { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; };
 Output vert(Input v) {Output o;o.vertex=TransformObjectToHClip(v.vertex.xyz);o.uv=v.uv;return o;}
 half4 frag(Output i) : SV_Target {
 half4 p=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);
 float2 cell=i.uv*42;
 float seed=frac(sin(dot(floor(cell),float2(12.99,76.21)))*321.1);
 float2 delta=frac(cell)-.5;
 float radius=.21+.21*seed;
 float r=length(delta);
 half ring=1-smoothstep(.018,.069,abs(r-radius));
 half shine=1-smoothstep(.028,.114,length(delta-float2(-.52,.52)*radius));
 half foam=p.g*saturate(.51+.29*p.b+.31*ring+.4*shine-.2*(1-smoothstep(.0,radius,r)));
 return half4(lerp(_Tint.rgb*p.b,half3(.66,.88,.92),foam),max(p.r*_Tint.a,foam*.91));
 }
 ENDHLSL
 }
}
}
