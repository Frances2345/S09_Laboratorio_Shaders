Shader "Custom/BasicToonWaterShader"
{
    Properties
    {
        _Color ("Water Color", Color) = (0.1, 0.4, 0.8, 0.8)
        _MainTex ("Water Texture", 2D) = "white" {}
        _WaveSpeed ("Wave Speed", Float) = 0.5
        _WaveStrength ("Wave Strength", Range(0, 0.1)) = 0.01
        _WaveAmount ("Wave Amount", Float) = 0.1
        _WaveFrequency ("Wave Frequency", Float) = 1
        _TextureDistortion ("Texture Distortion", Range(0, 1)) = 0.5
        _CartoonFactor ("Cartoon Factor", Range(0, 1)) = 0.5
        _ColorSteps ("Color Steps", Range(2, 10)) = 4
        _EdgeThreshold ("Edge Threshold", Range(0, 1)) = 0.2
        _EdgeColor ("Edge Color", Color) = (0, 0, 0, 1)
        _OutlineColor ("Outline Color", Color) = (0, 0, 0, 1)
        _OutlineWidth ("Outline Width", Range(0, 0.1)) = 0.01
        _FoamColor ("Foam Color", Color) = (1, 1, 1, 1)
        _FoamAmount ("Foam Amount", Range(0, 1)) = 0.1
        _FoamCutoff ("Foam Cutoff", Range(0, 1)) = 0.5
        _FoamSpeed ("Foam Speed", Float) = 0.1
        _FoamNoiseScale ("Foam Noise Scale", Float) = 20
        _FoamSmoothness ("Foam Smoothness", Range(0, 0.5)) = 0.1
        _FoamEdgeSize ("Foam Edge Size", Range(0, 1)) = 0.2
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }
        LOD 100

        // ---------------- Outline pass ----------------
        Pass
        {
            Name "Outline"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            Cull Front
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vertOutline
            #pragma fragment fragOutline
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _Color;
                float4 _EdgeColor;
                float4 _FoamColor;
                float4 _OutlineColor;
                float _WaveSpeed;
                float _WaveStrength;
                float _WaveAmount;
                float _WaveFrequency;
                float _TextureDistortion;
                float _CartoonFactor;
                float _ColorSteps;
                float _EdgeThreshold;
                float _OutlineWidth;
                float _FoamAmount;
                float _FoamCutoff;
                float _FoamSpeed;
                float _FoamNoiseScale;
                float _FoamSmoothness;
                float _FoamEdgeSize;
            CBUFFER_END

            struct AttributesOutline
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct VaryingsOutline
            {
                float4 positionCS : SV_POSITION;
            };

            VaryingsOutline vertOutline(AttributesOutline v)
            {
                VaryingsOutline o;
                float3 expanded = v.positionOS.xyz + normalize(v.normalOS) * _OutlineWidth;
                o.positionCS = TransformObjectToHClip(expanded);
                return o;
            }

            half4 fragOutline(VaryingsOutline i) : SV_Target
            {
                return _OutlineColor;
            }
            ENDHLSL
        }

        // ---------------- Toon water pass ----------------
        Pass
        {
            Name "ToonWaterForward"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _Color;
                float4 _EdgeColor;
                float4 _FoamColor;
                float4 _OutlineColor;
                float _WaveSpeed;
                float _WaveStrength;
                float _WaveAmount;
                float _WaveFrequency;
                float _TextureDistortion;
                float _CartoonFactor;
                float _ColorSteps;
                float _EdgeThreshold;
                float _OutlineWidth;
                float _FoamAmount;
                float _FoamCutoff;
                float _FoamSpeed;
                float _FoamNoiseScale;
                float _FoamSmoothness;
                float _FoamEdgeSize;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS   : TEXCOORD2;
                float3 viewDirWS  : TEXCOORD3;
            };

            float2 random2(float2 st)
            {
                st = float2(dot(st, float2(127.1, 311.7)),
                            dot(st, float2(269.5, 183.3)));
                return -1.0 + 2.0 * frac(sin(st) * 43758.5453123);
            }

            float noise(float2 st)
            {
                float2 i = floor(st);
                float2 f = frac(st);
                float2 u = f * f * (3.0 - 2.0 * f);

                return lerp(lerp(dot(random2(i + float2(0.0, 0.0)), f - float2(0.0, 0.0)),
                                 dot(random2(i + float2(1.0, 0.0)), f - float2(1.0, 0.0)), u.x),
                            lerp(dot(random2(i + float2(0.0, 1.0)), f - float2(0.0, 1.0)),
                                 dot(random2(i + float2(1.0, 1.0)), f - float2(1.0, 1.0)), u.x), u.y);
            }

            float smootherstep(float edge0, float edge1, float x)
            {
                x = saturate((x - edge0) / max(1e-5, edge1 - edge0));
                return x * x * x * (x * (x * 6.0 - 15.0) + 10.0);
            }

            Varyings vert(Attributes v)
            {
                Varyings o;
                VertexPositionInputs posInputs = GetVertexPositionInputs(v.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(v.normalOS);

                o.positionCS = posInputs.positionCS;
                o.positionWS = posInputs.positionWS;
                o.normalWS = normInputs.normalWS;
                o.viewDirWS = GetWorldSpaceViewDir(posInputs.positionWS);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float2 uv = i.uv;

                float2 waveOffset = float2(
                    noise(uv * _WaveFrequency + _Time.y * _WaveSpeed),
                    noise(uv * _WaveFrequency * 1.2 + _Time.y * _WaveSpeed * 1.1)
                ) * _WaveAmount;

                float2 distortedUV = uv + waveOffset * _WaveStrength * _TextureDistortion;
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, distortedUV);

                float3 normalWS = normalize(i.normalWS);
                float3 viewDirWS = normalize(i.viewDirWS);

                // Toon ramp lighting
                Light mainLight = GetMainLight();
                float ndl = dot(normalWS, mainLight.direction);
                float h = ndl * 0.5 + 0.5;
                float ramp = floor(h * _ColorSteps) / _ColorSteps;
                ramp = lerp(h, ramp, _CartoonFactor);
                half3 toonLight = 0.35 + 0.65 * ramp;

                // Fresnel edge
                float edge = 1.0 - saturate(dot(viewDirWS, normalWS));
                half3 baseColor = c.rgb * _Color.rgb;
                baseColor = lerp(baseColor, _EdgeColor.rgb, step(_EdgeThreshold, edge) * _CartoonFactor);
                half3 finalColor = baseColor * toonLight * mainLight.color;

                // Shoreline foam based on depth difference
                float2 screenUV = GetNormalizedScreenSpaceUV(i.positionCS);
                float sceneEye = LinearEyeDepth(SampleSceneDepth(screenUV), _ZBufferParams);
                float surfaceEye = -TransformWorldToView(i.positionWS).z;
                float depthDiff = max(0.0, sceneEye - surfaceEye);

                float2 foamUV = i.positionWS.xz * _FoamNoiseScale + _Time.y * _FoamSpeed;
                float foamNoise = noise(foamUV);
                float foamLine = 1.0 - saturate(_FoamAmount * depthDiff);
                float foamGradient = smootherstep(_FoamCutoff - _FoamSmoothness, _FoamCutoff + _FoamSmoothness, foamLine + foamNoise);
                float foam = foamGradient * _FoamEdgeSize;

                finalColor = lerp(finalColor, _FoamColor.rgb, foam);

                half alpha = saturate(c.a * _Color.a);
                alpha = saturate(max(alpha, foam * _FoamColor.a));

                return half4(finalColor, alpha);
            }
            ENDHLSL
        }
    }

    FallBack "Universal Render Pipeline/Unlit"
}
