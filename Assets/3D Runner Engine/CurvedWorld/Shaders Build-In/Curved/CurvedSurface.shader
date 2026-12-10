// Upgrade NOTE: upgraded instancing buffer 'Props' to new syntax.

Shader "DenvzlaEstudio/Curved/CurvedSurface" {

 Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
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