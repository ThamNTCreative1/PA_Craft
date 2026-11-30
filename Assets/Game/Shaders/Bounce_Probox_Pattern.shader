Shader "Bounce/Probox/PatternShader"
{
    Properties
    {
        _BaseColor ("Color", Color) = (1,1,1,1)
        [NoScaleOffset] _BaseMap ("Albedo", 2D) = "white" {}
        [NoScaleOffset] _Stud ("Stud", 2D) = "white" {}
        [NoScaleOffset] _Checker ("Checker", 2D) = "white" {}
        _Pattern_Scale ("Pattern Scale", Float) = 0.1
        _Lego_Tiling ("Lego Tiling", Float) = 24
        _Checker_Tiling ("Checker Tiling", Float) = 8
        _Pattern_Strength ("Pattern Strength", Range(0, 3)) = 1
        _Emission_Strength ("Emission Strength", Float) = 1
        [Toggle(_GLOWMAP)] _UseGlowMap ("Glow Map", Float) = 0
        [NoScaleOffset] _GlowMap ("Glow Map (RGB color, A amount)", 2D) = "black" {}
        _Glow_Strength ("Glow Strength", Float) = 3
        [Toggle(_ALPHATEST_ON)] _AlphaClip ("Alpha Clip", Float) = 0
        _Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
        Cull [_Cull]

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            float _Pattern_Scale;
            float _Lego_Tiling;
            float _Checker_Tiling;
            half _Pattern_Strength;
            half _Emission_Strength;
            half _Glow_Strength;
            half _Cutoff;
        CBUFFER_END

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #pragma shader_feature_local _ALPHATEST_ON
            #pragma shader_feature_local _GLOWMAP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_GlowMap);
            SAMPLER(sampler_GlowMap);
            TEXTURE2D(_Stud);
            SAMPLER(sampler_Stud);
            TEXTURE2D(_Checker);
            SAMPLER(sampler_Checker);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 patternPos : TEXCOORD1;
                float3 normalOS : TEXCOORD2;
                float3 normalWS : TEXCOORD3;
                float fogFactor : TEXCOORD4;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                VertexPositionInputs position = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = position.positionCS;
                output.uv = input.uv;
                output.patternPos = input.positionOS.xyz * _Pattern_Scale;
                output.normalOS = input.normalOS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.fogFactor = ComputeFogFactor(position.positionCS.z);
                return output;
            }

            half4 frag(Varyings input, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                half4 baseMap = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                #if defined(_ALPHATEST_ON)
                clip(baseMap.a - _Cutoff);
                #endif
                float3 n = abs(input.normalOS);
                float2 patternUV = n.x > n.y && n.x > n.z ? input.patternPos.zy : (n.y > n.z ? input.patternPos.xz : input.patternPos.xy);
                half3 pattern = SAMPLE_TEXTURE2D(_Stud, sampler_Stud, patternUV * _Lego_Tiling).rgb
                    * SAMPLE_TEXTURE2D(_Checker, sampler_Checker, patternUV * _Checker_Tiling).rgb;
                pattern = saturate(1.0h - (1.0h - pattern) * _Pattern_Strength);
                half3 albedo = baseMap.rgb * pattern * _BaseColor.rgb;
                half3 normalWS = normalize(input.normalWS) * IS_FRONT_VFACE(face, 1.0h, -1.0h);
                Light mainLight = GetMainLight();
                half diffuse = saturate(dot(normalWS, mainLight.direction)) * mainLight.distanceAttenuation;
                half3 lighting = SampleSH(normalWS) + mainLight.color * diffuse;
                half3 color = min(albedo * lighting, 1.0h) + albedo * _Emission_Strength * 0.1;
                #if defined(_GLOWMAP)
                half4 glow = SAMPLE_TEXTURE2D(_GlowMap, sampler_GlowMap, input.uv);
                color = lerp(color, glow.rgb * _Glow_Strength, glow.a);
                #endif
                color = MixFog(color, input.fogFactor);
                return half4(color, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma shader_feature_local _ALPHATEST_ON

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                #if defined(_ALPHATEST_ON)
                clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).a - _Cutoff);
                #endif
                return 0;
            }
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
