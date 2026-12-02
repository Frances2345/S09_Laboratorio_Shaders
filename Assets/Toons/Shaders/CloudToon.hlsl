#ifndef TOON_CLOUD_INCLUDED
#define TOON_CLOUD_INCLUDED

float CloudToon_Hash(float2 p)
{
    return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453123);
}

float CloudToon_Noise(float2 p)
{
    float2 i = floor(p);
    float2 f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);

    float a = CloudToon_Hash(i);
    float b = CloudToon_Hash(i + float2(1.0, 0.0));
    float c = CloudToon_Hash(i + float2(0.0, 1.0));
    float d = CloudToon_Hash(i + float2(1.0, 1.0));

    return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
}

float CloudToon_Fbm(float2 p)
{
    float valor = 0.0;
    float amplitud = 0.5;

    for (int i = 0; i < 5; i++)
    {
        valor += CloudToon_Noise(p) * amplitud;
        p = p * 2.02 + float2(13.7, 7.3);
        amplitud *= 0.5;
    }

    return valor / 0.96875;
}

void CloudToon_float(float2 InUV, out float3 OutColor, out float OutAlpha)
{
    float2 uv = InUV + _OffsetUV.xy;
    float2 p = uv * _Escala;
    float2 t = _Velocidad.xy * _Time.y;

    float2 deformacion = float2(
        CloudToon_Fbm(p * 0.5 + t * 0.7),
        CloudToon_Fbm(p * 0.5 + t * 0.5 + float2(4.7, 9.2))
    ) - 0.5;

    float n = CloudToon_Fbm(p + t + deformacion * _Distorsion);
    float mascara = smoothstep(_Densidad - _Suavidad, _Densidad + _Suavidad, n);

    float2 distanciaBorde = abs(InUV - 0.5) * 2.0;
    float borde = 1.0 - smoothstep(1.0 - _Borde, 1.0, max(distanciaBorde.x, distanciaBorde.y));
    float alpha = mascara * borde * _Opacidad;

    float luz = smoothstep(_Densidad - _Suavidad, _Densidad + _Suavidad, n + 0.12);
    half3 color = lerp(_ColorOscuro.rgb, _ColorClaro.rgb, luz);

    OutColor = color;
    OutAlpha = alpha;
}

void CloudToon_half(half2 InUV, out half3 OutColor, out half OutAlpha)
{
    float3 color;
    float alpha;
    CloudToon_float(InUV, color, alpha);
    OutColor = (half3)color;
    OutAlpha = (half)alpha;
}

#endif
