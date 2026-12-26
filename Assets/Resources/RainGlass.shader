Shader "M7/RainGlass" {

 Properties{_Drops("Drops",2D)="white"{}}
 SubShader{Tags{"Queue"="Transparent" "RenderType"="Transparent"} Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
 Pass{
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_Drops);SAMPLER(sampler_Drops);
 float _Amount;
 struct V{float4 pos:SV_POSITION;float3 p:TEXCOORD0;};
 V vert(float4 p:POSITION){V o;o.p=TransformObjectToWorld(p.xyz);o.pos=TransformWorldToHClip(o.p);return o;}
 half4 frag(V i):SV_Target{
 float2 uv=i.p.xy*.77;
 float d=SAMPLE_TEXTURE2D(_Drops,sampler_Drops,uv).r;
 float drip=SAMPLE_TEXTURE2D(_Drops,sampler_Drops,uv*float2(1.7,.76)+float2(0,_Time.y*.053)).r;
 float shine=saturate((d-.58)*3)+saturate((drip-.64)*4);
 return half4(lerp(float3(.038,.081,.099),float3(.49,.69,.78),saturate(shine)),.065+_Amount*shine*.31);
 }
 ENDHLSL
 }
 }
}
