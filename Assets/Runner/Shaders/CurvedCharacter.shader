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
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        LOD 200
        Pass
        {
            Name "SEUniversalForwardOnly"
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Back
            ZWrite On
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex SEVertex
            #pragma fragment SEFragment
            #pragma multi_compile_instancing
            #define SE_CHARACTER 1
            #pragma shader_feature_local_fragment _ALPHATEST_ON
            #pragma shader_feature_local_fragment _EMISSION
            #pragma shader_feature_local_fragment _NORMALMAP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include "Assets/Runner/Shaders/SantaCurvedURP.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "SEShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            Cull Back
            ZWrite On
            ColorMask 0
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex SEVertex
            #pragma fragment SEFragment
            #pragma multi_compile_instancing
            #define SE_CHARACTER 1
            #pragma shader_feature_local_fragment _ALPHATEST_ON
            #define SE_SHADOW 1
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Assets/Runner/Shaders/SantaCurvedURP.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "SEDepthOnly"
            Tags { "LightMode"="DepthOnly" }
            Cull Back
            ZWrite On
            ColorMask R
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex SEVertex
            #pragma fragment SEFragment
            #pragma multi_compile_instancing
            #define SE_CHARACTER 1
            #pragma shader_feature_local_fragment _ALPHATEST_ON
            #define SE_DEPTH 1
            #include "Assets/Runner/Shaders/SantaCurvedURP.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "SEDepthNormalsOnly"
            Tags { "LightMode"="DepthNormalsOnly" }
            Cull Back
            ZWrite On
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex SEVertex
            #pragma fragment SEFragment
            #pragma multi_compile_instancing
            #define SE_CHARACTER 1
            #pragma shader_feature_local_fragment _ALPHATEST_ON
            #pragma shader_feature_local_fragment _NORMALMAP
            #define SE_NORMALS 1
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #include "Assets/Runner/Shaders/SantaCurvedURP.hlsl"
            ENDHLSL
        }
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
