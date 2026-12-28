Shader "M7/RoadFog" {
 Properties { _Noise("Mist",2D)="white"{} }
 SubShader {
 Tags{"Queue"="Transparent+70" "RenderType"="Transparent" "DisableBatching"="True"}
 Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ZTest Always Cull Off
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
 TEXTURE2D(_Noise);SAMPLER(sampler_Noise);
 float4 _FogState;
 struct V{float4 pos:SV_POSITION;float3 ray:TEXCOORD0;};
 V vert(float4 p:POSITION){
 V o;o.pos=TransformObjectToHClip(p.xyz);
 o.ray=TransformObjectToWorld(p.xyz)-_WorldSpaceCameraPos;
 return o;
 }
 half4 frag(V i):SV_Target{
 float2 uv=i.pos.xy/_ScaledScreenParams.xy;
 float z=LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams);
 float3 ray=normalize(i.ray);
 float3 p=_WorldSpaceCameraPos+ray*min(z,35.);
 float2 noiseUV=(p.xz+float2(0,p.y*.68))*.014;
 half2 noise=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,noiseUV-float2(_FogState.w,0)).rg;
 half detail=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,noiseUV*.58-float2(_FogState.w*.72,.02)).b;
 half feather=saturate(noise.x*.64+noise.y*.28+detail*.08);
 float reach=max(0,z-_FogState.z);
 half volume=1.-exp2(-reach*reach*.0035);
 half bank=1.-smoothstep(.4,6.6,p.y);
 half height=1.-smoothstep(.01,.72,ray.y);
 half alpha=volume*_FogState.x*(.39+.32*height+.29*bank)*lerp(.58,1.,feather);
 half3 tint=lerp(half3(.066,.094,.128),half3(.26,.205,.157),_FogState.y);
 return half4(tint*(.84+.43*feather),saturate(alpha));
 }
 ENDHLSL
 }
 }
}
