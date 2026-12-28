Shader "M7/MistDrop" {
 Properties { _Kind("Kind",Float)=0 _Lamps("Light",Vector)=(0,0,0,0) }
 SubShader {Tags{"Queue"="Transparent" "RenderType"="Transparent"} Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
 Pass{
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V{float4 pos:SV_POSITION;half4 color:COLOR;float2 uv:TEXCOORD0;};
 float _Kind;
 float4 _Lamps;
 V vert(float4 p:POSITION,half4 color:COLOR,float2 uv:TEXCOORD0){
  V o;float3 w=TransformObjectToWorld(p.xyz);o.pos=TransformWorldToHClip(w);o.color=color;o.uv=uv;
  if(_Kind>.5){
   // The street, bus shelter, store, staff annex and forest hut have fixed footprints.
   // Suppress rain under their eaves even as the emission field drifts across the roof.
   bool store=abs(w.x)<10.53&&w.z>-2.25&&w.z<23.2&&w.y<4.2;
   bool annex=w.x>-15.2&&w.x<-9.9&&w.z>15.9&&w.z<23.2&&w.y<4.15;
   bool stop=abs(w.x-15)<2.54&&abs(w.z+18)<1.07&&w.y<2.88;
   bool hut=abs(w.x-16)<3.72&&abs(w.z+44)<3.86&&w.y<3.19;
   if(store||annex||stop||hut||w.y<-.01)o.color.a=0;
   o.color.a*=smoothstep(.41,1.53,o.pos.w)*(1.-smoothstep(19.,33.,o.pos.w));
   if(_Kind<2.5){
    float3 delta=float3(abs(w.x)-14.,w.y-4.,w.z+8.);
    half street=saturate(1-dot(delta,delta)*.031)*_Lamps.x;
    half windowLight=saturate(1-abs(w.z+2.35)*.19)*saturate(11-abs(w.x))*_Lamps.y;
    o.color.rgb*=.49+float3(2.4,1.35,.67)*street+float3(.56,.86,1.06)*windowLight+_Lamps.z*1.35;
   }
  }
  return o;
 }
 half4 frag(V i):SV_Target{
  half2 p=i.uv*2.-1.;
  if(_Kind>4.5)p.x*=2.6;
  half shape=saturate(1.-dot(p,p));
  if(_Kind>3.5&&_Kind<4.5)shape*=shape;
  return half4(i.color.rgb,i.color.a*shape*shape);
 }
 ENDHLSL
 }
 }
}
