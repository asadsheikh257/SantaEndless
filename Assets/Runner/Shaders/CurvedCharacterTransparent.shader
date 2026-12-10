// Transparent beard/eye surface, retaining the supplier's alpha blending.
Shader "Runner/Curved Character Transparent"
{
    Properties
    {
        _Color ("Tint", Color) = (1,1,1,1)
        _MainTex ("Albedo", 2D) = "white" {}
        _Metallic ("Metallic", Range(0,1)) = 0
        _Glossiness ("Smoothness", Range(0,1)) = 0.5
        _EmissionMap ("Emission", 2D) = "white" {}
        _EmissionColor ("Emission tint", Color) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 200
        CGPROGRAM
        #pragma surface surf Standard alpha:fade vertex:vert
        #pragma target 3.0
        #pragma shader_feature_local _EMISSION
        #include "UnityCG.cginc"
        #include "Assets/3D Runner Engine/CurvedWorld/Shaders Build-In/Curved/CurvedSurfaceCore.cginc"
        sampler2D _MainTex, _EmissionMap;
        fixed4 _Color, _EmissionColor;
        half _Metallic, _Glossiness;
        struct Input { float2 uv_MainTex; float2 uv_EmissionMap; };
        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 color = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            o.Albedo = color.rgb;
            o.Alpha = color.a;
            o.Metallic = _Metallic;
            o.Smoothness = _Glossiness;
            #if defined(_EMISSION)
                o.Emission = tex2D(_EmissionMap, IN.uv_EmissionMap).rgb * _EmissionColor.rgb;
            #endif
        }
        ENDCG
    }
    FallBack "Standard"
}
