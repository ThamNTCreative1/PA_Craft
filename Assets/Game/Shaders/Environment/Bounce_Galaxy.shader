Shader "Bounce/Galaxy"
{
    Properties
    {
        [NoScaleOffset] _SampleReflectedCubemap_c325adebab7c4fbfb68ffee907347232_Cube_1_Cubemap ("Galaxy", Cube) = "" {}
        [NoScaleOffset] _SampleReflectedCubemap_8030047a962a4f789abf4d56ea90a1d4_Cube_1_Cubemap ("Stars", Cube) = "" {}
        [HDR] _GalaxyColor ("Galaxy Color", Color) = (0.31,0.094,1.035,1)
        [HDR] _StarColor ("Star Color", Color) = (6.5,2.3,0,1)
        [HDR] _FresnelCplor ("Fresnel Color", Color) = (0.81,0.113,1.839,1)
        _FresnelPower ("Fresnel Power", Float) = 20
        _Scale ("Scale", Float) = 6.5
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURECUBE(_SampleReflectedCubemap_c325adebab7c4fbfb68ffee907347232_Cube_1_Cubemap);
            SAMPLER(sampler_SampleReflectedCubemap_c325adebab7c4fbfb68ffee907347232_Cube_1_Cubemap);
            TEXTURECUBE(_SampleReflectedCubemap_8030047a962a4f789abf4d56ea90a1d4_Cube_1_Cubemap);
            SAMPLER(sampler_SampleReflectedCubemap_8030047a962a4f789abf4d56ea90a1d4_Cube_1_Cubemap);

            CBUFFER_START(UnityPerMaterial)
                half4 _GalaxyColor;
                half4 _StarColor;
                half4 _FresnelCplor;
                float _FresnelPower;
                float _Scale;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float fogFactor : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                VertexPositionInputs pos = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = pos.positionCS;
                output.positionWS = pos.positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.fogFactor = ComputeFogFactor(pos.positionCS.z);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float3 n = normalize(input.normalWS);
                float3 v = normalize(GetWorldSpaceViewDir(input.positionWS));
                float3 r = reflect(-v, n);
                half3 galaxy = SAMPLE_TEXTURECUBE(_SampleReflectedCubemap_c325adebab7c4fbfb68ffee907347232_Cube_1_Cubemap, sampler_SampleReflectedCubemap_c325adebab7c4fbfb68ffee907347232_Cube_1_Cubemap, r).rgb * _GalaxyColor.rgb;
                half3 stars = SAMPLE_TEXTURECUBE(_SampleReflectedCubemap_8030047a962a4f789abf4d56ea90a1d4_Cube_1_Cubemap, sampler_SampleReflectedCubemap_8030047a962a4f789abf4d56ea90a1d4_Cube_1_Cubemap, r).rgb * _StarColor.rgb;
                half fresnel = pow(1.0 - saturate(dot(n, v)), max(_FresnelPower * 0.25, 0.01));
                half3 col = galaxy + stars + fresnel * _FresnelCplor.rgb;
                col = MixFog(col, input.fogFactor);
                return half4(col, 1);
            }
            ENDHLSL
        }
    }
}
