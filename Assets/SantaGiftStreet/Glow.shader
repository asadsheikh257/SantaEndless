Shader "GiftStreet/Glow"
{
 Properties { _Color ("Tint",Color)=(1,1,1,.7) }
 SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" }
 Pass {
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct V{float4 p:SV_POSITION;half2 uv:TEXCOORD0;half4 color:COLOR;};
 half4 _Color;
 V vert(appdata_full v){V o;o.p=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy*2-1;o.color=v.color*_Color;return o;}
 half4 frag(V i):SV_Target {half edge=saturate(1-dot(i.uv,i.uv));return half4(i.color.rgb,i.color.a*edge*edge);}
 ENDCG
 }
 }
}
