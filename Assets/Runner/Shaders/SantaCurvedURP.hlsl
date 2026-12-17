// Shared by the six curved URP subshaders. Keep the old material names, UVs and globals.
#ifndef SANTA_CURVED_URP_INCLUDED
#define SANTA_CURVED_URP_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
TEXTURE2D(_EmissionMap); SAMPLER(sampler_EmissionMap);
#if defined(SE_CHARACTER)
// Local appearance functions are supplied by the owner's character subshader.
// The public generic path also compiles when those private assets are absent.
TEXTURE2D(_SantaFolds); SAMPLER(sampler_SantaFolds);
#endif

CBUFFER_START(UnityPerMaterial)
    float4 _MainTex_ST, _BumpMap_ST, _EmissionMap_ST;
    half4 _Color, _EmissionColor;
    half _BumpScale, _Cutoff, _Metallic, _Glossiness;
    #if defined(SE_CHARACTER)
        half _SantaPart, _SantaStudio;
    #endif
CBUFFER_END
#if !defined(SE_CHARACTER)
// Per-renderer opt-in permits compatible repeated route meshes to use GPU
// instancing instead of one SRP draw per object. Zero preserves the exact pose.
UNITY_INSTANCING_BUFFER_START(SantaRouteInstances)
    UNITY_DEFINE_INSTANCED_PROP(float, _SantaRouteInstanceOffset)
UNITY_INSTANCING_BUFFER_END(SantaRouteInstances)
#endif
float3 _Curvature;
float _Distance;
#if defined(SE_SHADOW)
    float3 _LightPosition;
    float3 _LightDirection;
#endif

struct SEInput
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float4 tangentOS : TANGENT;
    float2 uv : TEXCOORD0;
    float2 lightmapUV : TEXCOORD1;
    half4 color : COLOR;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};
struct SEVaryings
{
    float4 positionCS : SV_POSITION;
    float2 uv : TEXCOORD0;
    float3 positionWS : TEXCOORD1;
    half3 normalWS : TEXCOORD2;
    half4 tangentWS : TEXCOORD3;
    half4 fogAndVertex : TEXCOORD4;
    DECLARE_LIGHTMAP_OR_SH(lightmapUV, vertexSH, 5);
    half4 color : COLOR;
    UNITY_VERTEX_INPUT_INSTANCE_ID
    UNITY_VERTEX_OUTPUT_STEREO
};

float3 SEBend(float3 p)
{
    float2 offset = p.xz - GetCameraPositionWS().xz;
    float z = abs(offset.y);
    #if !defined(SE_ADDITIVE)
        z = max(0.0, z - _Distance);
    #endif
    p.y -= z * z * _Curvature.y + offset.x * offset.x * _Curvature.x;
    p.x += z * z * _Curvature.z;
    return p;
}

SEVaryings SEVertex(SEInput v)
{
    SEVaryings o = (SEVaryings)0;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_TRANSFER_INSTANCE_ID(v, o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.uv = v.uv;
    o.color = v.color;
    float3 world = TransformObjectToWorld(v.positionOS.xyz);
    #if !defined(SE_CHARACTER)
        world.y += UNITY_ACCESS_INSTANCED_PROP(SantaRouteInstances, _SantaRouteInstanceOffset);
    #endif
    o.positionWS = SEBend(world);
    o.normalWS = TransformObjectToWorldNormal(v.normalOS);
    #if defined(SE_SHADOW)
        #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
            float3 lightDir = normalize(_LightPosition - o.positionWS);
        #else
            float3 lightDir = _LightDirection;
        #endif
        float3 biased = ApplyShadowBias(o.positionWS, o.normalWS, lightDir);
        o.positionCS = ApplyShadowClamping(TransformWorldToHClip(biased));
    #else
        o.positionCS = TransformWorldToHClip(o.positionWS);
        o.tangentWS = half4(TransformObjectToWorldDir(v.tangentOS.xyz), v.tangentOS.w * GetOddNegativeScale());
        OUTPUT_LIGHTMAP_UV(v.lightmapUV, unity_LightmapST, o.lightmapUV);
        OUTPUT_SH(o.normalWS, o.vertexSH);
        o.fogAndVertex = half4(ComputeFogFactor(o.positionCS.z), VertexLighting(o.positionWS, o.normalWS));
    #endif
    return o;
}

half4 SEFragment(SEVaryings i) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i);
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    #if defined(SE_CHARACTER)
        half4 tex = SAMPLE_TEXTURE2D_BIAS(_MainTex, sampler_MainTex, TRANSFORM_TEX(i.uv, _MainTex), -.4h * _SantaStudio) * _Color;
    #else
        half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, TRANSFORM_TEX(i.uv, _MainTex)) * _Color;
    #endif
    #if defined(_ALPHATEST_ON)
        clip(tex.a - _Cutoff);
    #endif
    #if defined(SE_SHADOW)
        return 0;
    #elif defined(SE_DEPTH)
        return i.positionCS.zzzz;
    #endif
    half3 n = NormalizeNormalPerPixel(i.normalWS);
    #if defined(_NORMALMAP)
        half3 ts = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, TRANSFORM_TEX(i.uv, _BumpMap)), _BumpScale);
        half3 t = normalize(i.tangentWS.xyz);
        n = NormalizeNormalPerPixel(ts.x * t + ts.y * cross(n,t) * i.tangentWS.w + ts.z * n);
    #endif
    #if defined(SE_NORMALS)
        #if defined(_GBUFFER_NORMALS_OCT)
            float2 oct = PackNormalOctQuadEncode(n) * 0.5 + 0.5;
            return half4(PackFloat2To888(saturate(oct)), 0);
        #else
            return half4(n, 0);
        #endif
    #endif

    half fog = InitializeInputDataFog(float4(i.positionWS, 1.0), i.fogAndVertex.x);
    #if defined(SE_ADDITIVE)
        tex *= i.color;
        return half4(MixFogColor(tex.rgb, half3(0,0,0), fog), tex.a);
    #elif defined(SE_UNLIT)
        return half4(MixFog(tex.rgb, fog), tex.a);
    #else
        InputData d = (InputData)0;
        d.positionWS = i.positionWS;
        d.normalWS = n;
        d.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.positionWS);
        d.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
        #if defined(_MAIN_LIGHT_SHADOWS_SCREEN) && !defined(_SURFACE_TYPE_TRANSPARENT)
            d.shadowCoord = ComputeScreenPos(TransformWorldToHClip(i.positionWS));
        #else
            d.shadowCoord = TransformWorldToShadowCoord(i.positionWS);
        #endif
        d.fogCoord = fog;
        d.vertexLighting = i.fogAndVertex.yzw;
        d.bakedGI = SAMPLE_GI(i.lightmapUV, i.vertexSH, n);
        d.shadowMask = SAMPLE_SHADOWMASK(i.lightmapUV);
        SurfaceData s = (SurfaceData)0;
        s.albedo = tex.rgb;
        s.alpha = tex.a;
        s.normalTS = half3(0,0,1);
        s.occlusion = 1;
        // The alpha world shader originally used Standard's material controls.
        // Character overrides below retain their authored surface treatment.
        s.metallic = _Metallic;
        s.smoothness = _Glossiness;
        #if defined(_EMISSION)
            s.emission = SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, TRANSFORM_TEX(i.uv, _EmissionMap)).rgb * _EmissionColor.rgb;
        #endif
        #if defined(SE_CHARACTER) && defined(SANTA_SURFACE_INCLUDED)
        if (_SantaPart > .5h)
        {
            half3 pigment; half shine, metal = 0, ao = 1;
            float2 uv = TRANSFORM_TEX(i.uv, _MainTex);
            if (_SantaPart > 2.5h)
            {
                SantaHair(tex, uv, pigment, s.alpha, shine);
                s.emission = pigment * .16h;
            }
            else
            {
                half face = step(1.5h, _SantaPart);
                half2 detail = SAMPLE_TEXTURE2D(_SantaFolds, sampler_SantaFolds, float2((uv.x + face) * .5, uv.y)).rg;
                ao = lerp(.48h, 1.h, detail.r);
                if (face > .5h) SantaFace(tex.rgb, pigment, shine);
                else SantaClothing(tex.rgb, uv, detail.g, pigment, shine, metal);
                s.emission = pigment * ao * .135h;
            }
            s.albedo = pigment * ao; s.occlusion = ao;
            s.metallic = metal; s.smoothness = shine;
            if (_SantaStudio > .5h)
            {
                s.emission = SantaPortrait(pigment, normalize(mul((half3x3)UNITY_MATRIX_V,n)), ao, shine, metal);
                s.albedo *= .06h; s.occlusion = 0;
            }
        }
        #endif
        #if defined(SE_LAMBERT)
            half4 result = UniversalFragmentBlinnPhong(d, s);
        #else
            #if defined(SE_CHARACTER)
                #if defined(SANTA_SURFACE_INCLUDED)
                if (_SantaPart <= .5h) { s.metallic = _Metallic; s.smoothness = _Glossiness; }
                #else
                s.metallic = _Metallic; s.smoothness = _Glossiness;
                #endif
            #endif
            half4 result = UniversalFragmentPBR(d, s);
        #endif
        result.rgb = MixFog(result.rgb, d.fogCoord);
        #if defined(_SURFACE_TYPE_TRANSPARENT)
            result.a = s.alpha;
        #else
            result.a = 1;
        #endif
        return result;
    #endif
}
#endif
