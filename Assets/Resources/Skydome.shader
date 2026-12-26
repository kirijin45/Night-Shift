Shader "M7/Skydome" {

 Properties { _Noise("Clouds",2D)="white"{} }
 SubShader {
 Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
 Cull Off ZWrite Off
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_Noise); SAMPLER(sampler_Noise);
 float4 _SkyState;
 struct V {float4 pos:SV_POSITION; float3 ray:TEXCOORD0;};
 V vert(float4 p:POSITION){V o;o.pos=TransformObjectToHClip(p.xyz);o.ray=p.xyz;return o;}
 half4 frag(V i):SV_Target{
 float3 d=normalize(i.ray);float height=saturate(d.y);
 float2 p=d.xz/(max(.03,d.y)+.11)*.19+float2(_SkyState.x,0);
 float c=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,p).g;
 c=lerp(c,SAMPLE_TEXTURE2D(_Noise,sampler_Noise,p*2-.5*_SkyState.x).g,.3);
 float cloud=smoothstep(.063,.134,c*.46+_SkyState.y*.033);
 float moon=length(d-normalize(float3(.46,.395,.87)));
 float glow=exp(-moon*9);
 float3 fog=lerp(float3(.024,.043,.074),float3(.47,.246,.13),_SkyState.z);
 float3 sky=lerp(fog,float3(.0019,.004,.014)+_SkyState.z*float3(.024,.065,.127),pow(height,.47));
 float2 uv=d.xz/(height+.12)*319;
 float seed=frac(sin(dot(floor(uv),float2(12.9898,78.233)))*43758.54);
 float stars=step(.992,seed)*(1-smoothstep(.0,.245,length(frac(uv)-.5)))*height;
 sky+=((1-smoothstep(.024,.026,moon))*2.2+glow*.42+stars)*float3(.66,.83,1)*(1-_SkyState.z);
 sky=lerp(sky,fog*(.57+1.6*glow),cloud*.9);
 return half4(sky+_SkyState.w*.3,1);
 }
 ENDHLSL
 }
 }
}
