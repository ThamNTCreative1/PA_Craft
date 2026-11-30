// Rewritten for URP 17 (the exported file was an AssetRipper dummy that rendered a solid white quad).
Shader "Shader Graphs/HS_ShockWave" {
	Properties {
		_MainTexture ("Main Texture", 2D) = "white" {}
		_Noise ("Noise", 2D) = "white" {}
		_Flow ("Flow", 2D) = "white" {}
		_Mask ("Mask", 2D) = "white" {}
		_DistortionSpeedXYPowerZ ("Distortion Speed XY Power Z", Vector) = (0,0,0,0)
		_NoiseSpeedXYPowerZ ("Noise Speed XY Power Z", Vector) = (0,0,1,0)
		_Emission ("Emission", Float) = 2
		_NoiseOpacityLerp ("Noise Opacity Lerp", Range(0, 1)) = 0
		[ToggleUI] _UV2Tswitch ("UV2Tswitch", Float) = 0
		[ToggleUI] _Usedepth ("Use depth?", Float) = 0
		_Depthpower ("Depth power", Float) = 1
	}
	SubShader {
		Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "PreviewType" = "Plane" }
		Blend One OneMinusSrcAlpha
		ZWrite Off
		Cull Off

		Pass {
			Name "ShockWave"
			Tags { "LightMode" = "UniversalForward" }

			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#pragma multi_compile_instancing
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

			TEXTURE2D(_MainTexture); SAMPLER(sampler_MainTexture);
			TEXTURE2D(_Noise); SAMPLER(sampler_Noise);
			TEXTURE2D(_Flow); SAMPLER(sampler_Flow);
			TEXTURE2D(_Mask); SAMPLER(sampler_Mask);

			CBUFFER_START(UnityPerMaterial)
				float4 _MainTexture_ST;
				float4 _Noise_ST;
				float4 _Flow_ST;
				float4 _Mask_ST;
				float4 _DistortionSpeedXYPowerZ;
				float4 _NoiseSpeedXYPowerZ;
				float _Emission;
				float _NoiseOpacityLerp;
				float _UV2Tswitch;
				float _Usedepth;
				float _Depthpower;
			CBUFFER_END

			struct Attributes {
				float4 positionOS : POSITION;
				float4 uv : TEXCOORD0;
				float4 uv2 : TEXCOORD1;
				half4 color : COLOR;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings {
				float4 positionCS : SV_POSITION;
				float2 uv : TEXCOORD0;
				float4 custom : TEXCOORD1;
				half4 color : COLOR;
				half fogFactor : TEXCOORD2;
				UNITY_VERTEX_OUTPUT_STEREO
			};

			// Particle vertex streams: TEXCOORD0 = UV + Custom1.xy (texture offset over lifetime), TEXCOORD1 = UV2 + Custom2.xy (opacity, distortion).
			Varyings vert(Attributes input) {
				Varyings output;
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
				output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
				output.uv = lerp(input.uv.xy, input.uv2.xy, _UV2Tswitch);
				output.custom = float4(input.uv.zw, input.uv2.zw);
				output.color = input.color;
				output.fogFactor = ComputeFogFactor(output.positionCS.z);
				return output;
			}

			half4 frag(Varyings input) : SV_Target {
				float2 uv = input.uv;
				float2 flowUV = TRANSFORM_TEX(uv, _Flow) + _Time.y * _DistortionSpeedXYPowerZ.xy;
				half flow = SAMPLE_TEXTURE2D(_Flow, sampler_Flow, flowUV).r;
				flow *= flow * flow;
				float2 distortedUV = uv + flow * _DistortionSpeedXYPowerZ.z * input.custom.w;

				half4 main = SAMPLE_TEXTURE2D(_MainTexture, sampler_MainTexture, TRANSFORM_TEX(distortedUV, _MainTexture) + input.custom.xy);
				half mask = SAMPLE_TEXTURE2D(_Mask, sampler_Mask, TRANSFORM_TEX(uv, _Mask)).r;
				float2 noiseUV = TRANSFORM_TEX(uv, _Noise) + _Time.y * _NoiseSpeedXYPowerZ.xy;
				half noise = pow(saturate(SAMPLE_TEXTURE2D(_Noise, sampler_Noise, noiseUV).r), max(_NoiseSpeedXYPowerZ.z, 0.001h));

				half alpha = saturate(main.a * mask * lerp(1.0h, noise, _NoiseOpacityLerp) * input.color.a * input.custom.z);
				half3 color = main.rgb * input.color.rgb * _Emission * alpha;
				color = MixFog(color, input.fogFactor);
				return half4(color, alpha);
			}
			ENDHLSL
		}
	}
	Fallback Off
}
