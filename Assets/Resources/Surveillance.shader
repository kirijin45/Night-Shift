Shader "Market/Surveillance" {
 Properties { _MainTex("Video",2D)="black"{} }
 SubShader { Pass { ZWrite Off ZTest Always Cull Off
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float _Night, _Noise, _Tick;
 float hash(float2 p){return frac(sin(dot(p,float2(21.112,59.731)))*37111.13);}
 fixed4 frag(v2f_img i):SV_Target {
 float2 uv=i.uv;
 float roll=smoothstep(.92,1.,sin(uv.y*12+_Tick*.13));
 uv.x+=_Noise*.035*roll*(hash(float2(floor(uv.y*82),_Tick))-.5);
 float3 c=tex2D(_MainTex,uv).rgb;
 float l=dot(c,float3(.26,.65,.09));
 c=lerp(c*.83+l*.17,float3(.28,1,.54)*pow(saturate(l*2.7),.62),_Night);
 float noise=hash(floor(uv*float2(920,518))+_Tick)-.5;
 c+=noise*(.018+_Noise*.47);
 c*=.93+.065*sin(uv.y*1596);
 c*=1.04-.62*dot(uv-.5,uv-.5);
 return float4(saturate(c),1);
 }
 ENDCG
 } }
}
