Shader "FarmRebuild/DayNightSky"
{
    Properties
    {
        [NoScaleOffset] _DN_CloudNoise ("Cloud Noise", 2D) = "gray" {}
        [NoScaleOffset] _DN_StarNoise ("Baked Star Noise", 2D) = "black" {}
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off

        Pass
        {
            Name "DayNightSky"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            half4 _DN_SkyTop, _DN_SkyHorizon, _DN_SkyBottom;
            float4 _DN_SunDir, _DN_MoonDir;
            half4 _DN_SunColor, _DN_MoonColor;
            float _DN_SunSize, _DN_MoonSize;
            half _DN_SunGlow;
            half _DN_Stars;
            float _DN_StarAngle;
            half4 _DN_CloudColor;
            half4 _DN_CloudParams;
            float4 _DN_CloudWind;

            #define CLOUD_NOISE_CELLS 8.0
            TEXTURE2D(_DN_CloudNoise);
            SAMPLER(sampler_DN_CloudNoise);
            TEXTURE2D(_DN_StarNoise);
            SAMPLER(sampler_DN_StarNoise);

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 dir : TEXCOORD0;
                float3 starDir : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert (Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                float3 d = input.positionOS.xyz;
                o.dir = d;
                float s = sin(_DN_StarAngle), c = cos(_DN_StarAngle);
                o.starDir = float3(d.x, c * d.y - s * d.z, s * d.y + c * d.z);
                return o;
            }

            half disc (float d, float cosSize)
            {
                return (half)saturate((d - cosSize) / max(1 - cosSize, 1e-5) * 6);
            }

            half pow6 (half x)
            {
                half x2 = x * x;
                return x2 * x2 * x2;
            }

            half stars (float3 sd)
            {
                float3 p = normalize(sd) * 140;
                // Fold the 3D cell into a baked 256x256 random table.
                // Point filtering, Repeat and mip level 0 keep one value per cell.
                float3 cell = floor(p);
                float2 noiseUV = (cell.xy + cell.z * float2(37, 17) + 0.5) / 256.0;
                float h = SAMPLE_TEXTURE2D_LOD(_DN_StarNoise, sampler_DN_StarNoise, noiseUV, 0).r;
                // Map R8 values to bin centers to keep the ~0.8% star density.
                h = (h * 255.0 + 0.5) / 256.0;
                half star = step(0.992, h) * saturate(1 - length(frac(p) - 0.5) * 3);
                half twinkle = 0.65 + 0.35 * sin(_Time.y * (2 + h * 4) + h * 100);
                return star * twinkle;
            }

            half4 clouds (float3 d, float sunDot)
            {
                float2 wind = frac(_Time.y * _DN_CloudWind.xy / CLOUD_NOISE_CELLS);
                float2 uv = d.xz / (d.y + 0.12) * (_DN_CloudParams.y / CLOUD_NOISE_CELLS) + wind;
                half n = SAMPLE_TEXTURE2D(_DN_CloudNoise, sampler_DN_CloudNoise, uv).r;
                half threshold = 1 - _DN_CloudParams.x;
                half coverage = smoothstep(threshold, threshold + 0.3, n);
                half thickness = saturate((n - threshold) * 2.5);

                half3 col = _DN_CloudColor.rgb * lerp(1.0, 0.72, thickness);
                col += _DN_SunColor.rgb * pow6((half)saturate(sunDot)) * (1 - thickness) * 0.5 * _DN_CloudColor.a;
                return half4(col, coverage * _DN_CloudParams.z * smoothstep(0.0, 0.2, d.y));
            }

            half4 frag (Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);

                float3 d = normalize(i.dir);
                half y = d.y;
                half3 col = y >= 0
                    ? lerp(_DN_SkyHorizon.rgb, _DN_SkyTop.rgb, pow(saturate(y), 0.625))
                    : lerp(_DN_SkyHorizon.rgb, _DN_SkyBottom.rgb, saturate(-y * 6));

                half above = smoothstep(-0.02, 0.02, y);
                float sunDot = dot(d, _DN_SunDir.xyz);

                half glow = pow6((half)saturate(sunDot * 0.5 + 0.5)) * (1 - saturate(abs(y) * 2.5));
                col += _DN_SunColor.rgb * glow * _DN_SunGlow * 0.6;

                [branch] if (_DN_Stars > 0.001)
                    col += _DN_Stars * stars(i.starDir) * above * saturate(y * 5);

                [branch] if (_DN_SunDir.y > -0.05)
                    col += _DN_SunColor.rgb * (pow(saturate(sunDot), 300) * 0.6 + disc(sunDot, _DN_SunSize) * 2) * above;

                [branch] if (_DN_MoonDir.y > -0.05)
                {
                    float moonDot = dot(d, _DN_MoonDir.xyz);
                    col += _DN_MoonColor.rgb * (pow(saturate(moonDot), 600) * 0.25 + disc(moonDot, _DN_MoonSize)) * _DN_MoonColor.a * above;
                }

                half4 cloud = clouds(d, sunDot);
                col = lerp(col, cloud.rgb, cloud.a);

                return half4(min(col, 1), 1);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
