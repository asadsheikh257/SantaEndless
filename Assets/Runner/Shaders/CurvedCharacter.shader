// Keep the existing world deformation with the supplied character's surface maps.
Shader "Runner/Curved Character"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _BumpMap ("Normal", 2D) = "bump" {}
        _BumpScale ("Normal strength", Float) = 1
        _Metallic ("Metallic", Range(0,1)) = 0
        _Glossiness ("Smoothness", Range(0,1)) = 0.5
        _EmissionMap ("Emission", 2D) = "white" {}
        _EmissionColor ("Emission tint", Color) = (0,0,0,0)
        _Cutoff ("Alpha cutoff", Range(0,1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows vertex:vert addshadow
        #pragma target 3.0
        #pragma shader_feature_local _NORMALMAP
        #pragma shader_feature_local _EMISSION
        #pragma shader_feature_local _ALPHATEST_ON
        #include "UnityCG.cginc"
        #include "UnityStandardUtils.cginc"
        #include "Assets/3D Runner Engine/CurvedWorld/Shaders Build-In/Curved/CurvedSurfaceCore.cginc"
        sampler2D _MainTex;
        sampler2D _BumpMap, _EmissionMap;
        fixed4 _Color;
        fixed4 _EmissionColor;
        half _BumpScale, _Metallic, _Glossiness, _Cutoff;
        struct Input
        {
            float2 uv_MainTex;
            float2 uv_BumpMap;
            float2 uv_EmissionMap;
        };
        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 texColor = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            #if defined(_ALPHATEST_ON)
                clip(texColor.a - _Cutoff);
            #endif
            o.Albedo = texColor.rgb;
            o.Alpha = texColor.a;
            o.Metallic = _Metallic;
            o.Smoothness = _Glossiness;
            #if defined(_NORMALMAP)
                o.Normal = UnpackScaleNormal(tex2D(_BumpMap, IN.uv_BumpMap), _BumpScale);
            #endif
            #if defined(_EMISSION)
                o.Emission = tex2D(_EmissionMap, IN.uv_EmissionMap).rgb * _EmissionColor.rgb;
            #endif
        }
        ENDCG
    }
    FallBack "Standard"
}
