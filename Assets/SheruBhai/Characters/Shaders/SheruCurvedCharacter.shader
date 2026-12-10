Shader "SheruBhai/Curved Character"
{
    Properties
    {
        _MainTex ("Authored base color (sRGB)", 2D) = "white" {}
        _SurfaceMask ("R Metallic G Smoothness B Occlusion (Linear)", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 250
        CGPROGRAM
        #pragma surface surf Standard vertex:vert addshadow fullforwardshadows
        #pragma target 3.0
        #include "UnityCG.cginc"
        // Use the kit's unmodified deformation in both the surface and generated shadow pass.
        #include "Assets/3D Runner Engine/CurvedWorld/Shaders Build-In/Curved/CurvedSurfaceCore.cginc"
        sampler2D _MainTex;
        sampler2D _SurfaceMask;
        fixed4 _Color;
        struct Input { float2 uv_MainTex; };
        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 color = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            fixed3 mask = tex2D(_SurfaceMask, IN.uv_MainTex).rgb;
            o.Albedo = color.rgb;
            o.Metallic = mask.r;
            o.Smoothness = mask.g;
            o.Occlusion = mask.b;
            o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
