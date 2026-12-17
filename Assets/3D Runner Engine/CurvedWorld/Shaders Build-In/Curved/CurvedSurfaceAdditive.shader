Shader "DenvzlaEstudio/Curved/CurvedSurfaceAdditive" {
    Properties {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" { }     
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" "IgnoreProjector"="True" }
        LOD 200
        Pass
        {
            Name "SEUniversalForwardOnly"
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Off
            ZWrite Off
            Blend SrcAlpha One
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex SEVertex
            #pragma fragment SEFragment
            #pragma multi_compile_instancing
            #define SE_ADDITIVE 1
            #define _SURFACE_TYPE_TRANSPARENT 1
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Assets/Runner/Shaders/SantaCurvedURP.hlsl"
            ENDHLSL
        }
    }

    SubShader {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }

        Blend SrcAlpha One

        Cull Off Lighting Off ZWrite Off Fog { Color (0,0,0,0) }
		
        CGPROGRAM

        //#pragma exclude_renderers flash
        #pragma surface surf Lambert vertex:vert noforwardadd
		           
        sampler2D _MainTex;           

        struct Input {
            float2 uv_MainTex;
            float4 color : Color;
		};

		float3 _Curvature;
		
		void vert (inout appdata_full v, out Input o)
		{			
			UNITY_INITIALIZE_OUTPUT(Input,o);
            o.color = v.color;

			// for Curved
			float4 vPos = mul( unity_ObjectToWorld, v.vertex);

			float dist = vPos.z - _WorldSpaceCameraPos.z;
			float addY = dist * dist;
			vPos.y -= addY * _Curvature.y;

			dist = vPos.x - _WorldSpaceCameraPos.x;
			float addHY = dist * dist;
			vPos.y -= addHY* _Curvature.x ;

			// for corner
			vPos.x += addY * _Curvature.z;

			vPos = mul ( unity_WorldToObject, vPos);
			v.vertex = vPos;
		}	
        
		fixed4 _Color;
		
		void surf (Input IN, inout SurfaceOutput o) {
			// Albedo comes from a texture tinted by color
			fixed4 c = tex2D (_MainTex, IN.uv_MainTex) * _Color;
			o.Albedo = c.rgb * IN.color.rgb;			
			o.Alpha = c.a * IN.color.a;
		}
		ENDCG
    }
    FallBack "Diffuse"
}