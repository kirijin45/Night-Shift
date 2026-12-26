Shader "M7/Puddle" {

 Properties { _Map("Mirror",2D)="black"{} _Noise("Road",2D)="white"{} }
 SubShader {Tags{"Queue"="Transparent-5" "RenderType"="Transparent"} Blend SrcAlpha OneMinusSrcAlpha Cull Off ZWrite Off
 Pass{
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_Map);SAMPLER(sampler_Map);TEXTURE2D(_Noise);SAMPLER(sampler_Noise);
 float _Rain;
 struct V {float4 pos:SV_POSITION;float3 world:TEXCOORD0;float4 screen:TEXCOORD1;};
 V vert(float4 p:POSITION){V o;o.world=TransformObjectToWorld(p.xyz);o.pos=TransformWorldToHClip(o.world);o.screen=ComputeScreenPos(o.pos);return o;}
 half4 frag(V v):SV_Target{
 float2 uv=v.screen.xy/v.screen.w;uv.y=1-uv.y;
 float2 p=v.world.xz*.19;
 half grain=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,p).r;
 half n=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,p*.32).r;
 float2 waves=float2(grain-.05,grain-.05);
 uv.xy+=waves*float2(.21,1.64);
 float3 V=normalize(_WorldSpaceCameraPos-v.world);
 float fres=pow(1-saturate(V.y),2.6);
 float3 c=SAMPLE_TEXTURE2D(_Map,sampler_Map,saturate(uv)).rgb;
 float k=smoothstep(.019,.087,n);
 return half4(c*float3(.71,.81,.94),saturate(_Rain*(.17+.63*fres)*(.14+.91*k)));
 }
 ENDHLSL
 }
 }
}
