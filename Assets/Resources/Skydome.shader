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
 float2 p=d.xz/(height+.12)*.15;
 float3 n=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,p-float2(_SkyState.x,0)).rgb;
 float3 n2=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,p*1.61-float2(_SkyState.x*1.18,.09)).rgb;
 float density=dot(n,float3(.46,.19,.09))+dot(n2,float3(.14,.08,.04));
 float cloud=smoothstep(.48,.78,density+_SkyState.y*.27);
 float moon=length(d-normalize(float3(.46,.395,.87)));
 float glow=exp(-moon*9);
 float3 fog=lerp(float3(.024,.043,.074),float3(.47,.246,.13),_SkyState.z);
 float3 sky=lerp(fog,float3(.0019,.004,.014)+_SkyState.z*float3(.024,.065,.127),pow(height,.47));
 float2 uv=d.xz/(height+.12)*319;
 float seed=frac(sin(dot(floor(uv),float2(12.9898,78.233)))*43758.54);
 float stars=step(.992,seed)*(1-smoothstep(.0,.245,length(frac(uv)-.5)))*height;
 float crater=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,d.xy*4.).g;
 sky+=((1-smoothstep(.0175,.0195,moon))*(1.55+crater)+glow*.38+stars)*float3(.66,.83,1)*(1-_SkyState.z);
 float edge=1.-smoothstep(.41,.78,density);
 float3 vapor=lerp(fog*.68,float3(.028,.045,.073)+_SkyState.z*.12,smoothstep(.04,.6,height));
 sky=lerp(sky,vapor*(.46+.64*edge+glow*edge*5.),cloud*.93);
 float front=saturate(dot(d,normalize(float3(.22,.38,-1.))));
 float flash=_SkyState.w*(.14+front*front*front*1.45)*(1.13-density*.91);
 return half4(sky+float3(.64,.81,1)*flash,1);
 }
 ENDHLSL
 }
 }
}
