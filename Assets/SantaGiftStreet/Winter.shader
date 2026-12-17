Shader "GiftStreet/Winter"
{
 Properties
 {
  _MainTex ("Base",2D)="white"{}
  _Color ("Tint",Color)=(1,1,1,1)
  _Trim ("Knit",Color)=(1,1,1,1)
  _Glow ("Glow",Range(0,2))=0
  _BumpMap ("Bump",2D)="bump"{}
  _SantaFolds ("Folds",2D)="white"{}
  _Part ("Part",Float)=0
  _BumpScale ("Strength",Float)=1
 }
 SubShader
 {
  Tags { "RenderType"="Opaque" }
  Pass
  {
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #pragma multi_compile_instancing
   #include "UnityCG.cginc"
   // GIFT_LOCAL_INCLUDE
   sampler2D _MainTex,_BumpMap,_SantaFolds;
   float4 _MainTex_ST;
   half4 _Color,_Trim;
   half _Glow,_Part,_BumpScale;
   struct A { float4 vertex:POSITION; float3 normal:NORMAL; float4 tangent:TANGENT; float2 uv:TEXCOORD0; float2 rest:TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID };
   struct V { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float3 n:TEXCOORD1; float3 t:TEXCOORD2; float3 b:TEXCOORD3; float3 w:TEXCOORD4;float2 rest:TEXCOORD5; };
   V vert(A v)
   {
    UNITY_SETUP_INSTANCE_ID(v);
    V o;o.rest=v.rest;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.uv=TRANSFORM_TEX(v.uv,_MainTex);
    o.n=UnityObjectToWorldNormal(v.normal);
    o.t=UnityObjectToWorldDir(v.tangent.xyz);
    o.b=cross(o.n,o.t)*v.tangent.w*unity_WorldTransformParams.w;
    o.w=mul(unity_ObjectToWorld,v.vertex).xyz;
    return o;
   }
   half4 frag(V i):SV_Target
   {
    half4 c=tex2D(_MainTex,i.uv)*_Color;
    half3 n=normalize(i.n);
    half3 eye=normalize(_WorldSpaceCameraPos.xyz-i.w);
    half3 base=c.rgb;
    if(_Part<-.5) {
      float x=abs(i.rest.x),y=i.rest.y;
      float cuff=_Part<-1.5?.553:.615;
      float v = 0.5+0.5*cos(351*y);
      half3 thread=_Trim.rgb*(.91+.09*v);
      half3 knit = base*(.94+.04*v+.025*cos(286*x));
      if(y<.235) knit=half3(.24,.125,.149);
      else if(y<.81) knit=half3(.131,.190,.285);
      else if(x>cuff+.069) knit=half3(.31,.126,.169);
      else if(x>cuff||y<.876||abs(y-1.196)<.025||abs(y-1.25)<.009) knit=thread;
      else if(abs(y-1.31-.018*cos(x*90))<.009) knit=thread;
      base=knit;
    }
    half key=saturate(dot(n,half3(.45,.71,-.54))*.76+.24);
    half rim=pow(1-saturate(dot(eye,n)),3);
    half3 lit=base*(half3(.57,.62,.77)+key*half3(.58,.50,.36)) + rim*half3(.045,.074,.105);
    #ifdef SANTA_SURFACE_INCLUDED
    if (_Part>.5) {
     half shine,metal=0,ao=1,alpha=1;
     half face=step(1.5,_Part);
     half2 detail=tex2D(_SantaFolds,float2((i.uv.x+face)*.5,i.uv.y)).rg;
     if(_Part>2.5){SantaHair(c,i.uv,base,alpha,shine);clip(alpha-.27);}
     else{
      if (_Part>1.5) SantaFace(c.rgb,base,shine);
      else SantaClothing(c.rgb,i.uv,detail.g,base,shine,metal);
      ao=lerp(.48,1.,detail.r);
      half3 bump=UnpackNormal(tex2D(_BumpMap,i.uv));
      n=normalize(i.t*bump.x*_BumpScale + i.b*bump.y*_BumpScale + n*bump.z);
     }
     lit=SantaPortrait(base,mul((float3x3)UNITY_MATRIX_V,n),ao,shine,metal);
    }
    #endif
    half mist=saturate((distance(i.w,_WorldSpaceCameraPos.xyz)-10)*.018);
    return half4(lerp(lit+base*_Glow,half3(.42,.54,.78),mist*.8),1);
   }
   ENDCG
  }
 }
}
