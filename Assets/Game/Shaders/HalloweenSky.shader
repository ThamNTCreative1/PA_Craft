Shader "FarmRebuild/HalloweenSky"
{
    Properties
    {
        [NoScaleOffset] _HS_CloudNoise ("Cloud Noise", 2D) = "gray" {}
        [NoScaleOffset] _HS_StarNoise ("Baked Star Noise", 2D) = "black" {}
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off

        Pass
        {
            Name "HalloweenSky"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            half4 _HS_SkyTop, _HS_SkyHorizon, _HS_SkyBottom;
            float4 _HS_MoonDir;
            half4 _HS_MoonColor, _HS_MoonHalo;
            float _HS_MoonSize;
            half _HS_Stars;
            half4 _HS_CloudColor;
            half4 _HS_CloudParams;
            float4 _HS_Swirl;

            #define SWIRL_ARMS 3.0
            TEXTURE2D(_HS_CloudNoise);
            SAMPLER(sampler_HS_CloudNoise);
            float4 _HS_CloudNoise_TexelSize;
            TEXTURE2D(_HS_StarNoise);
            SAMPLER(sampler_HS_StarNoise);

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 dir : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert (Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                o.dir = input.positionOS.xyz;
                return o;
            }

            half disc (float d, float cosSize)
            {
                return (half)saturate((d - cosSize) / max(1 - cosSize, 1e-5) * 6);
            }

            float3 swirlDir (float3 d)
            {
                float angle = _Time.y * _HS_Swirl.x * (0.4 + saturate(d.y)) + _HS_Swirl.y * d.y;
                float s = sin(angle), c = cos(angle);
                return float3(c * d.x - s * d.z, d.y, s * d.x + c * d.z);
            }

            half stars (float3 sd)
            {
                float3 p = sd * 140;
                float3 cell = floor(p);
                float2 noiseUV = (cell.xy + cell.z * float2(37, 17) + 0.5) / 256.0;
                float h = SAMPLE_TEXTURE2D_LOD(_HS_StarNoise, sampler_HS_StarNoise, noiseUV, 0).r;
                h = (h * 255.0 + 0.5) / 256.0;
                half star = step(0.992, h) * saturate(1 - length(frac(p) - 0.5) * 3);
                half twinkle = 0.65 + 0.35 * sin(_Time.y * (2 + h * 4) + h * 100);
                return star * twinkle;
            }

            half4 clouds (float3 d)
            {
                float2 p = d.xz / (d.y + 0.12);
                float r = length(p);
                float logR = log(max(r, 1e-3));
                float spin = frac(_Time.y * _HS_Swirl.x / (2 * PI)) * SWIRL_ARMS;
                float flow = frac(_Time.y * _HS_Swirl.z);
                float u = atan2(p.y, p.x) / (2 * PI) * SWIRL_ARMS + spin + logR * _HS_Swirl.y * 0.25;
                float v = logR * _HS_CloudParams.y * 0.8 + flow;
                float2 uv = float2(u, v);
                float2 dx = ddx(uv), dy = ddy(uv);
                dx.x -= SWIRL_ARMS * round(dx.x / SWIRL_ARMS);
                dy.x -= SWIRL_ARMS * round(dy.x / SWIRL_ARMS);
                float lod = 0.5 * log2(max(dot(dx, dx), dot(dy, dy)) * _HS_CloudNoise_TexelSize.z * _HS_CloudNoise_TexelSize.w);
                half n = SAMPLE_TEXTURE2D_LOD(_HS_CloudNoise, sampler_HS_CloudNoise, uv, lod).r;

                half threshold = 1 - _HS_CloudParams.x;
                half coverage = smoothstep(threshold, threshold + 0.3, n) * smoothstep(0.03, 0.25, r);
                half thickness = saturate((n - threshold) * 2.5);
                half3 col = _HS_CloudColor.rgb * lerp(1.0, 0.72, thickness);
                return half4(col, coverage * _HS_CloudParams.z * smoothstep(0.0, 0.2, d.y));
            }

            half3 moon (float3 d, half3 col, half above)
            {
                float moonDot = dot(d, _HS_MoonDir.xyz);
                half moonDisc = disc(moonDot, _HS_MoonSize);
                half3 moonCol = _HS_MoonColor.rgb;
                [branch] if (moonDisc > 0)
                {
                    float3 m = _HS_MoonDir.xyz;
                    float3 tangent = normalize(cross(abs(m.y) < 0.99 ? float3(0, 1, 0) : float3(1, 0, 0), m));
                    float3 bitangent = cross(m, tangent);
                    float radius = sqrt(max(1 - _HS_MoonSize * _HS_MoonSize, 1e-6));
                    float2 local = float2(dot(d, tangent), dot(d, bitangent)) / radius;
                    half crater = SAMPLE_TEXTURE2D_LOD(_HS_CloudNoise, sampler_HS_CloudNoise, local * 0.4 + 0.37, 0).r;
                    moonCol *= smoothstep(0.25, 0.75, crater) * 0.3 + 0.85;
                    moonCol *= 1 - 0.2 * saturate(dot(local, local));
                }
                float m2 = saturate(moonDot);
                m2 *= m2;
                float m4 = m2 * m2;
                float m8 = m4 * m4;
                float m16 = m8 * m8;
                float m64 = m16 * m16;
                m64 *= m64;
                float m512 = m64 * m64;
                m512 *= m512;
                m512 *= m512;
                half outside = 1 - moonDisc;
                col = lerp(col, moonCol, moonDisc * above);
                col += _HS_MoonColor.rgb * (m512 * m64 * m16 * m8) * 0.25 * outside * above;
                col += _HS_MoonHalo.rgb * (m64 * m16 * 0.7 + m8 * 0.3) * _HS_MoonHalo.a * outside * above;
                return col;
            }

            half4 frag (Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);

                float3 d = normalize(i.dir);
                half y = d.y;
                half3 col = y >= 0
                    ? lerp(_HS_SkyHorizon.rgb, _HS_SkyTop.rgb, pow(saturate(y), 0.625))
                    : lerp(_HS_SkyHorizon.rgb, _HS_SkyBottom.rgb, saturate(-y * 6));

                half above = smoothstep(-0.02, 0.02, y);

                [branch] if (y > 0 && _HS_Stars > 0.001)
                    col += _HS_Stars * stars(swirlDir(d)) * above * saturate(y * 5);

                [branch] if (y > -0.02 && _HS_MoonDir.y > -0.05)
                    col = moon(d, col, above);

                half4 cloud = clouds(d);
                col = lerp(col, cloud.rgb, cloud.a);

                return half4(min(col, 1), 1);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
