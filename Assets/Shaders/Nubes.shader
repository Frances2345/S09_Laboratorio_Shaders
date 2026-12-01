Shader "Tecsup/S09/Nubes"
{
    Properties
    {
        _ColorClaro("Color Claro", Color) = (1, 1, 1, 1)
        _ColorOscuro("Color Oscuro", Color) = (0.66, 0.72, 0.8, 1)
        _Densidad("Densidad", Range(0, 1)) = 0.52
        _Suavidad("Suavidad", Range(0.01, 0.5)) = 0.18
        _Escala("Escala", Range(1, 12)) = 4
        _Velocidad("Velocidad", Vector) = (0.025, 0.006, 0, 0)
        _OffsetUV("Desplazamiento UV", Vector) = (0, 0, 0, 0)
        _Distorsion("Distorsion", Range(0, 1)) = 0.35
        _Opacidad("Opacidad", Range(0, 1)) = 0.7
        _Borde("Desvanecimiento Borde", Range(0.01, 1)) = 0.35
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "Unlit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _ColorClaro;
                half4 _ColorOscuro;
                float _Densidad;
                float _Suavidad;
                float _Escala;
                float4 _Velocidad;
                float4 _OffsetUV;
                float _Distorsion;
                float _Opacidad;
                float _Borde;
            CBUFFER_END

            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453123);
            }

            float Noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);

                float a = Hash(i);
                float b = Hash(i + float2(1.0, 0.0));
                float c = Hash(i + float2(0.0, 1.0));
                float d = Hash(i + float2(1.0, 1.0));

                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            float Fbm(float2 p)
            {
                float valor = 0.0;
                float amplitud = 0.5;

                for (int i = 0; i < 5; i++)
                {
                    valor += Noise(p) * amplitud;
                    p = p * 2.02 + float2(13.7, 7.3);
                    amplitud *= 0.5;
                }

                return valor / 0.96875;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.uv + _OffsetUV.xy;
                float2 p = uv * _Escala;
                float2 t = _Velocidad.xy * _Time.y;

                float2 deformacion = float2(
                    Fbm(p * 0.5 + t * 0.7),
                    Fbm(p * 0.5 + t * 0.5 + float2(4.7, 9.2))
                ) - 0.5;

                float n = Fbm(p + t + deformacion * _Distorsion);
                float mascara = smoothstep(_Densidad - _Suavidad, _Densidad + _Suavidad, n);

                float2 distanciaBorde = abs(IN.uv - 0.5) * 2.0;
                float borde = 1.0 - smoothstep(1.0 - _Borde, 1.0, max(distanciaBorde.x, distanciaBorde.y));
                float alpha = mascara * borde * _Opacidad;

                float luz = smoothstep(_Densidad - _Suavidad, _Densidad + _Suavidad, n + 0.12);
                half3 color = lerp(_ColorOscuro.rgb, _ColorClaro.rgb, luz);

                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}
