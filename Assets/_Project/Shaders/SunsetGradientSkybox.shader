Shader "DesiRacer/SunsetGradientSkybox"
{
    Properties
    {
        _TopColor ("Top Sky Color", Color) = (0.14, 0.08, 0.32, 1)
        _MidColor ("Mid Sky Color", Color) = (0.72, 0.27, 0.38, 1)
        _HorizonColor ("Horizon Glow Color", Color) = (1.0, 0.58, 0.22, 1)
        _GroundColor ("Ground Color", Color) = (0.12, 0.07, 0.10, 1)
        _SunColor ("Sun Color", Color) = (1.0, 0.90, 0.65, 1)
        _SunDirection ("Sun Direction", Vector) = (0.0, 0.16, 0.98, 0)
        _SunSize ("Sun Size", Range(0.01, 0.35)) = 0.085
        _SunHalo ("Sun Halo", Range(0.5, 12.0)) = 4.2
        _Exposure ("Exposure", Range(0.2, 3.0)) = 1.15
        _MidHeight ("Mid Height", Range(0.05, 0.8)) = 0.28
        _Exponent ("Gradient Sharpness", Range(0.2, 4.0)) = 1.1
        _StarIntensity ("Star Intensity (Night)", Range(0.0, 1.0)) = 0.0
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _TopColor;
            fixed4 _MidColor;
            fixed4 _HorizonColor;
            fixed4 _GroundColor;
            fixed4 _SunColor;
            float4 _SunDirection;
            float _SunSize;
            float _SunHalo;
            float _Exposure;
            float _MidHeight;
            float _Exponent;
            float _StarIntensity;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float h = d.y;

                float3 sky;
                if (h >= 0.0)
                {
                    float t1 = saturate(h / max(_MidHeight, 0.001));
                    float t2 = saturate((h - _MidHeight) / max(1.0 - _MidHeight, 0.001));
                    sky = lerp(_HorizonColor.rgb, _MidColor.rgb, pow(t1, _Exponent));
                    sky = lerp(sky, _TopColor.rgb, pow(t2, _Exponent));
                }
                else
                {
                    float tg = saturate(-h * 4.0);
                    sky = lerp(_HorizonColor.rgb * 0.45, _GroundColor.rgb, tg);
                }

                // Sun disc & atmospheric halo
                float3 sunDir = normalize(_SunDirection.xyz);
                float sunDot = saturate(dot(d, sunDir));
                float halo = pow(sunDot, _SunHalo) * 0.55 * saturate(h + 0.2);
                float disc = smoothstep(1.0 - _SunSize * _SunSize, 1.0 - _SunSize * _SunSize * 0.35, sunDot);
                float horizonGlow = exp(-abs(h) * 7.5) * pow(sunDot, 2.0) * 0.38;

                sky += _SunColor.rgb * (halo + horizonGlow + disc * 2.2);

                // Subtle stars for Monsoon Night preset
                if (_StarIntensity > 0.01 && h > 0.05)
                {
                    float2 starUV = floor((d.xz / (h + 0.25)) * 180.0);
                    float n = Hash21(starUV);
                    if (n > 0.9965)
                    {
                        float twinkle = 0.6 + 0.4 * sin(_Time.y * 2.0 + n * 200.0);
                        sky += float3(0.85, 0.90, 1.0) * _StarIntensity * saturate(h * 3.0) * twinkle;
                    }
                }

                return fixed4(sky * _Exposure, 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
