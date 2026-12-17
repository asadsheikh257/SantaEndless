// Upgrade NOTE: upgraded instancing buffer 'Props' to new syntax.

Shader "DenvzlaEstudio/Curved/CurvedSurface" {

 Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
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
            #define SE_LAMBERT 1
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile _ DIRLIGHTMAP_COMBINED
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
            #define SE_LAMBERT 1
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
            #define SE_LAMBERT 1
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
            #define SE_LAMBERT 1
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

        // Usamos el modelo Lambert que simula iluminación difusa sin reflejos especulares
        #pragma surface surf Lambert vertex:vert addshadow
        #pragma target 3.0

        #include "UnityCG.cginc"
        #include "CurvedSurfaceCore.cginc"

        sampler2D _MainTex;

        struct Input
        {
            float2 uv_MainTex;
        };

        fixed4 _Color;

        UNITY_INSTANCING_BUFFER_START(Props)
        UNITY_INSTANCING_BUFFER_END(Props)

        void surf (Input IN, inout SurfaceOutput o)
        {
            fixed4 texColor = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            o.Albedo = texColor.rgb;
            o.Alpha = texColor.a;
        }

        ENDCG
    }

    FallBack "Diffuse"

}