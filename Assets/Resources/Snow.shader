Shader "M7/Snow" {
 Properties { _Noise("Road",2D)="white"{} }
 SubShader {
 Tags{"Queue"="Transparent-7" "RenderType"="Transparent"}
 Blend SrcAlpha OneMinusSrcAlpha ZWrite Off
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fog
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_Noise);SAMPLER(sampler_Noise);
 float _Cover;
 struct V{float4 pos:SV_POSITION;float3 world:TEXCOORD0;half fog:TEXCOORD1;};
 V vert(float4 p:POSITION){V o;o.world=TransformObjectToWorld(p.xyz);o.pos=TransformWorldToHClip(o.world);o.fog=ComputeFogFactor(o.pos.z);return o;}
 half4 frag(V i):SV_Target{
 float2 p=i.world.xz;
 float n=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,p*.127).r;
 float dust=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,p*1.1).g;
 float stripes=abs(frac((p.y+25.0)*.215+.02*sin(p.x*1.21))-.5);
 float track=1.-smoothstep(.017,.077,abs(stripes-.161));
 float lane=1.-smoothstep(3.9,5.1,abs(p.y+25.0));
 float door=smoothstep(.04,3.,length(p*float2(1,.59)));
 float flake=smoothstep(.31,.77,_Cover+n*4.-.3+dust*1.24);
 float a=flake*saturate(_Cover*4.)*(.92-lane*(.33+.52*track))*door;
 float3 c=float3(.17,.225,.309)*(.47+1.91*n+3.1*dust);
 return half4(MixFog(c,i.fog),a);
 }
 ENDHLSL
 }
 }
}
