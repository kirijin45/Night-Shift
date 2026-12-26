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
 float3 p=_WorldSpaceCameraPos+ray*min(z,32.);
 float2 noiseUV=(p.xz+float2(0,p.y*.6))*.022;
 float n=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,noiseUV+float2(_Time.y*.012,0)).g;
 float feather=saturate(.58+n*1.65);
 float reach=max(0,z-_FogState.z);
 float volume=1.-exp2(-reach*reach*.0052);
 float height=1.-smoothstep(.01,.85,ray.y);
 float alpha=volume*_FogState.x*(.52+.48*height)*lerp(.72,1.,feather);
 float3 tint=lerp(float3(.077,.116,.147),float3(.26,.205,.157),_FogState.y);
 return half4(tint*(.94+.28*feather),saturate(alpha));
 }
 ENDHLSL
 }
 }
}
