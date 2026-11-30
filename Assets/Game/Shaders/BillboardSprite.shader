Shader "Custom/BillboardSprite"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        [Toggle(_LOCK_Y)] _LockY ("Lock Y Axis (stay upright)", Float) = 0
        _BobAmplitude ("Bob Amplitude (world units)", Float) = 0
        _BobSpeed ("Bob Speed", Float) = 2
        [Toggle] _BobRandomPhase ("Bob Random Phase Per Object", Float) = 1
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 4
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
            "DisableBatching" = "True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        ZTest [_ZTest]
        Cull Off

        Pass
        {
            Name "Unlit"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local _LOCK_Y
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _BobAmplitude;
                float _BobSpeed;
                float _BobRandomPhase;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                float fogFactor : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                float3 pivotWS = TransformObjectToWorld(float3(0, 0, 0));
                float phase = _BobRandomPhase * frac(sin(dot(pivotWS.xz, float2(12.9898, 78.233))) * 43758.5453) * 6.2831853;
                pivotWS.y += sin(_Time.y * _BobSpeed + phase) * _BobAmplitude;
                float2 scale = float2(
                    length(float3(UNITY_MATRIX_M[0].x, UNITY_MATRIX_M[1].x, UNITY_MATRIX_M[2].x)),
                    length(float3(UNITY_MATRIX_M[0].y, UNITY_MATRIX_M[1].y, UNITY_MATRIX_M[2].y)));
                float2 offset = input.positionOS.xy * scale;

                #if defined(_LOCK_Y)
                    float3 toCamera = GetCameraPositionWS() - pivotWS;
                    toCamera.y = 0;
                    float3 forward = length(toCamera) > 1e-4 ? normalize(toCamera) : float3(0, 0, 1);
                    float3 right = normalize(cross(forward, float3(0, 1, 0)));
                    float3 positionWS = pivotWS + right * offset.x + float3(0, 1, 0) * offset.y;
                    output.positionCS = TransformWorldToHClip(positionWS);
                #else
                    float3 pivotVS = TransformWorldToView(pivotWS);
                    float3 positionVS = pivotVS + float3(offset, 0);
                    output.positionCS = TransformWViewToHClip(positionVS);
                #endif

                output.uv = input.uv;
                output.color = input.color * _Color;
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;
                color.rgb = MixFog(color.rgb, input.fogFactor);
                return color;
            }
            ENDHLSL
        }
    }

    Fallback "Universal Render Pipeline/2D/Sprite-Unlit-Default"
}
