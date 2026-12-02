#ifndef TOON_WATER_INCLUDED
#define TOON_WATER_INCLUDED

#ifndef SHADERGRAPH_PREVIEW
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#endif
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/SpaceTransforms.hlsl"

float2 WaterToon_Random2(float2 st)
{
    st = float2(dot(st, float2(127.1, 311.7)),
                dot(st, float2(269.5, 183.3)));
    return -1.0 + 2.0 * frac(sin(st) * 43758.5453123);
}

float WaterToon_GradientNoise(float2 st)
{
    float2 i = floor(st);
    float2 f = frac(st);
    float2 u = f * f * (3.0 - 2.0 * f);

    return lerp(lerp(dot(WaterToon_Random2(i + float2(0.0, 0.0)), f - float2(0.0, 0.0)),
                     dot(WaterToon_Random2(i + float2(1.0, 0.0)), f - float2(1.0, 0.0)), u.x),
                lerp(dot(WaterToon_Random2(i + float2(0.0, 1.0)), f - float2(0.0, 1.0)),
                     dot(WaterToon_Random2(i + float2(1.0, 1.0)), f - float2(1.0, 1.0)), u.x), u.y);
}

void WaterToon_float(
    float2 InUV,
    float3 WorldPos,
    float SceneEye,
    float3 NormalWS,
    out float3 OutColor,
    out float OutAlpha)
{
    float2 uv = InUV * _MainTex_ST.xy + _MainTex_ST.zw;

    float2 waveOffset = float2(
        WaterToon_GradientNoise(uv * _WaveFrequency + _Time.y * _WaveSpeed),
        WaterToon_GradientNoise(uv * _WaveFrequency * 1.2 + _Time.y * _WaveSpeed * 1.1)
    ) * _WaveAmount;

    float2 distortedUV = uv + waveOffset * _WaveStrength * _TextureDistortion;

    half4 texDist = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, distortedUV);
    half4 texOrig = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
    half4 c = lerp(texOrig, texDist, _TextureDistortion) * _TextureColor;

    float transparencyPulse = (sin(_Time.y * _TransparencySpeed) + 1.0) * 0.5;
    float textureTransparency = lerp(1.0, transparencyPulse, _TransparencyStrength);

    float surfaceEye = -TransformWorldToView(WorldPos).z;
    float depthDiff = max(0.0, SceneEye - surfaceEye);

    float2 foamUV = WorldPos.xz * _FoamNoiseScale + _Time.y * _FoamSpeed;
    float foamNoise = WaterToon_GradientNoise(foamUV) * 0.5 + 0.5;

    float foamLine = 1.0 - saturate(_FoamAmount * depthDiff);
    float foam = saturate(foamLine + (foamNoise - 0.5) * 0.35);
    foam = smoothstep(_FoamCutoff, 1.0, foam);

    half3 finalColor = lerp(_Color.rgb, c.rgb, c.a * textureTransparency);
    finalColor = lerp(finalColor, _FoamColor.rgb, foam);

    float3 normalWS = normalize(NormalWS);
#if defined(SHADERGRAPH_PREVIEW)
    float ndl = saturate(dot(normalWS, float3(0.0, 1.0, 0.0)));
    float3 lighting = 0.8 + 0.25 * ndl;
#else
    Light mainLight = GetMainLight();
    float ndl = saturate(dot(normalWS, mainLight.direction));
    float3 lighting = 0.8 + 0.25 * mainLight.color * ndl;
#endif
    finalColor *= lighting;

    half alpha = lerp(_Color.a, c.a * _TextureColor.a, c.a * textureTransparency);
    alpha = saturate(max(alpha, foam * _FoamColor.a));

    OutColor = finalColor;
    OutAlpha = alpha;
}

void WaterToon_half(
    half2 InUV,
    half3 WorldPos,
    half SceneEye,
    half3 NormalWS,
    out half3 OutColor,
    out half OutAlpha)
{
    float3 color;
    float alpha;
    WaterToon_float(InUV, WorldPos, SceneEye, NormalWS, color, alpha);
    OutColor = (half3)color;
    OutAlpha = (half)alpha;
}

#endif
