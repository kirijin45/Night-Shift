Shader "M7/RainGlass" {

 Properties{_Drops("Drops",2D)="white"{}}
 SubShader{Tags{"Queue"="Transparent" "RenderType"="Transparent"} Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
 Pass{
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_Drops);SAMPLER(sampler_Drops);
 float _Amount,_Chilled,_Storm;
 float4 _M7Lighting;
 struct V{float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;};
 V vert(float4 p:POSITION,float3 n:NORMAL){V o;o.p=TransformObjectToWorld(p.xyz);o.pos=TransformWorldToHClip(o.p);o.n=TransformObjectToWorldNormal(n);return o;}
 float dropAt(float2 uv){return SAMPLE_TEXTURE2D(_Drops,sampler_Drops,uv).r;}
 half4 frag(V i):SV_Target{
 float3 N=normalize(i.n),Vdir=normalize(_WorldSpaceCameraPos-i.p);
 float2 uv=float2(abs(N.x)>.7?i.p.z:i.p.x,i.p.y);
 uv*=float2(1.11,1.07);
 float2 scroll=uv*float2(1.63,.69)+float2(0,(_Time.y*.072)*_Storm);
 float ice=dropAt(uv*.5+.28);
 float beads=dropAt(uv+.036*ice);
 float stream=dropAt(scroll+.033*beads);
 float gradient=dropAt(uv+float2(.004,.006))-beads;
 float2 flow=float2(gradient,stream-.5);
 float droplet=saturate((beads-.56)*2.5+(stream-.5)*.8)*saturate(_Amount);
 float glint=saturate(-gradient*3.4)*droplet;
 float streak=smoothstep(.57,.84,stream)*_Storm;
 float3 R=reflect(-Vdir,N);
 R.xy+=flow*.15*droplet;
 float fresnel=pow(1.-saturate(abs(dot(N,Vdir))),4.);
 // Project the ceiling and outdoor sources into the glass, in world space.
 float2 lamp=i.p.xz+R.xz*((3.62-i.p.y)/max(.02,R.y));
 float2 grid=abs(lamp-float2(6,5)*round((lamp-float2(0,4))/float2(6,5))-float2(0,4));
 float2 aa=clamp(fwidth(grid),.015,.17);
 float light=(1.-smoothstep(1.16,1.31+aa.x,grid.x))*(1.-smoothstep(.056,.123+aa.y,grid.y));
 light*=saturate(R.y*8.)*step(abs(lamp.x),7.4)*step(lamp.y,19.5)*step(-2.,lamp.y);
 light*=lamp.y<0?_M7Lighting.z:_M7Lighting.x;
 float3 warm=float3(1.,.51,.19);
 float street=0.;
 for(int s=-1;s<=1;s+=2){
  float3 toLight=normalize(float3(14.*s,5.86,-8.)-i.p);
  street+=pow(saturate(dot(R,toLight)),320.);
 }
 float fog=_Chilled*smoothstep(.49,.85,ice)*.16;
 float3 tint=lerp(float3(.041,.079,.102),float3(.23,.36,.45),_M7Lighting.w);
 tint+=float3(.39,.54,.64)*(glint+droplet*.35+streak*.32+fog);
 tint+=light*float3(.98,1.16,1.21)+warm*street*_M7Lighting.z;
 float alpha=.039+.23*fresnel+.114*droplet+.043*streak+fog+.105*light+.22*street*_M7Lighting.z;
 return half4(tint,saturate(alpha));
 }
 ENDHLSL
 }
 }
}
