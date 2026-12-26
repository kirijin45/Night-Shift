Shader "Market/CounterMirror" {
Properties { _MainTex("Reflection",2D)="black"{} }
SubShader { Tags { "RenderType"="Opaque" }
Pass { Cull Off
CGPROGRAM
#pragma vertex vert_img
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;
fixed4 frag(v2f_img i):SV_Target {float2 p=i.uv-.5;float2 uv=p*(.91+.2*dot(p,p))+.5;return tex2D(_MainTex,float2(1-uv.x,uv.y))*float4(.78,.93,.97,1);}
ENDCG
} } }
