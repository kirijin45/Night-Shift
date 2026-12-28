Shader "M7/Puddle" {
 Properties {
  _Map("Planar reflection",2D)="black"{}
  _Noise("Road mask",2D)="white"{}
  _Finish("Surface mask",2D)="white"{}
  _TileScale("Tile repeats per metre",Float)=0
 }
 SubShader {
  Tags{"Queue"="Transparent-8" "RenderType"="Transparent" "DisableBatching"="True"}
  Blend SrcAlpha OneMinusSrcAlpha ZWrite Off
  Pass {
   HLSLPROGRAM
   #pragma target 3.0
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   TEXTURE2D(_Map); SAMPLER(sampler_Map);
   TEXTURE2D(_Noise); SAMPLER(sampler_Noise);
   TEXTURE2D(_Finish); SAMPLER(sampler_Finish);
   float4x4 _WetVP;
   float4 _Map_TexelSize,_Observer,_Weather;
   float _TileScale;
   struct V {
    float4 pos:SV_POSITION;
    float3 world:TEXCOORD0;
    float4 projected:TEXCOORD1;
    float2 tile:TEXCOORD2;
   };
   V vert(float4 p:POSITION,float2 uv:TEXCOORD0){
    V o;
    o.world=TransformObjectToWorld(p.xyz);
    o.pos=TransformWorldToHClip(o.world);
    o.projected=mul(_WetVP,float4(o.world,1));
    o.tile=uv*float2(unity_ObjectToWorld._m00,unity_ObjectToWorld._m22)*_TileScale;
    // Surveillance and the till mirror must not pick up a second viewpoint.
    float3 offset=_WorldSpaceCameraPos-_Observer.xyz;
    if(dot(offset,offset)>.08)o.pos=float4(0,0,-2,1);
    return o;
   }
   float depthField(float2 p){return SAMPLE_TEXTURE2D(_Noise,sampler_Noise,p).a;}
   half3 readReflection(float2 uv){return SAMPLE_TEXTURE2D(_Map,sampler_Map,uv).rgb;}
   // Each cell hosts an expanding, fading ring. Anchor rings to the asphalt.
   float2 impacts(float2 p,float t){
    float2 id=floor(p);
    float3 a=frac(float3(id.xyx)*float3(.1031,.1030,.0973));
    a+=dot(a,a.yzx+33.33);
    float3 seed=frac((a.xxy+a.yzz)*a.zyx);
    float age=frac(t+seed.z);
    float2 direction=frac(p)-.5-(seed.xy-.5)*.32;
    float radius=length(direction);
    float delta=radius-age*.33;
    float slope=delta*29.*saturate(1.-abs(delta)*15.);
    return slope*direction/max(.02,radius)*(1.-age);
   }
   half4 frag(V v):SV_Target{
    float2 uv=.5+.5*v.projected.xy/max(.001,v.projected.w);
    float2 border=min(uv,1.-uv);
    float edge=saturate(min(border.x,border.y)*21.)*step(.01,v.projected.w);
    float2 p=v.world.xz;
    float3 toEye=_WorldSpaceCameraPos-v.world;
    float grazing=1.-saturate(normalize(toEye).y);
    float fres=grazing*grazing*grazing*grazing;
    float2 slope=float2(depthField(p*.93),depthField(p.yx*.88+.37))-.245;
    float opacity,blur;
    if(_TileScale>0.){
     float smoothness=SAMPLE_TEXTURE2D(_Finish,sampler_Finish,v.tile).a;
     float polished=smoothstep(.34,.75,smoothness);
     // Water tracked through the front door dries with the pavement.
     float track=_Weather.x*(1.-smoothstep(.7,4.2,length(p*float2(1.3,.87))));
     opacity=polished*(.038+.27*fres+.11*track);
     blur=lerp(5.4,2.4,polished)*(1.-.41*track);
     uv+=slope*float2(.023,.077);
    }else{
     float moisture=_Weather.x;
     float basin=depthField(p*.077)*.72+depthField(p.yx*.25+.3)*.28;
     float pool=smoothstep(.203,.284,basin-(1.-moisture)*.122);
     float wind=_Weather.w,rain=_Weather.y;
     opacity=moisture*lerp(.075+.21*fres,.18+.57*fres,pool);
     float2 ripples=impacts(p*2.35,_Weather.z*1.52)*rain;
     float2 wave=float2(depthField(p*.61+_Weather.z*float2(.041,.02)),
                        depthField(p.yx*.73-_Weather.z*float2(.026,.05)))-.245;
     uv+=slope*lerp(.39,.052,pool)*float2(.44,1.45);
     uv+=pool*(wave*(.049*wind+.051*rain)+ripples*.029);
     blur=lerp(3.4,.58,pool)+rain*.63;
    }
    // Blur vertically to stretch point lights on rough patches.
    float2 spread=abs(_Map_TexelSize.xy)*blur;
    half3 c=readReflection(uv)*.32;
    float2 d=spread*float2(.43,1.);
    c+=(readReflection(uv+d)+readReflection(uv-d))*.19;
    d=spread*float2(-.37,2.3);
    c+=(readReflection(uv+d)+readReflection(uv-d))*.15;
    return half4(c*half3(.93,.975,1.),opacity*edge);
   }
   ENDHLSL
  }
 }
}
