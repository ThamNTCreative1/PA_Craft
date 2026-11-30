// Rewritten for URP 17 (the exported file was an AssetRipper dummy).
// Voxel pets: colour comes from mesh vertex colours, lego/checker detail is tiled per UV unit (one voxel).
Shader "Bounce/Problox/VertexColorShader" {
	Properties {
		_BaseColor ("Color", Vector) = (1,1,1,1)
		[NoScaleOffset] _BaseMap ("Albedo", 2D) = "white" {}
		[NoScaleOffset] [Normal] _BumpMap ("Normal Map", 2D) = "bump" {}
		[NoScaleOffset] _Checker ("Checker", 2D) = "white" {}
		_Emission_Strength ("Emission Strength", Float) = 2
		_Lego_Tiling ("Lego Tiling", Float) = 1
		_Checker_Tiling ("Checker Tiling", Float) = 1
		_Smoothness ("Smoothness", Range(0, 1)) = 0.25
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] _XRMotionVectorsPass ("_XRMotionVectorsPass", Float) = 1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
	}

	SubShader {
		Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" "UniversalMaterialType" = "Lit" }
		LOD 300

		HLSLINCLUDE
		#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
		#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

		CBUFFER_START(UnityPerMaterial)
			half4 _BaseColor;
			half _Emission_Strength;
			float _Lego_Tiling;
			float _Checker_Tiling;
			half _Smoothness;
		CBUFFER_END

		TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
		TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
		TEXTURE2D(_Checker); SAMPLER(sampler_Checker);

		half3 EvaluateAlbedo(float2 uv, half4 vertexColor)
		{
			// Vertex colours are authored in sRGB; matching the original icons needs them linearised.
			half3 color = SRGBToLinear(vertexColor.rgb) * _BaseColor.rgb;
			color *= SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv * _Lego_Tiling).rgb;
			color *= SAMPLE_TEXTURE2D(_Checker, sampler_Checker, uv * _Checker_Tiling).rgb;
			return color;
		}

		// Full float: half precision here produces per-pixel lighting noise on some GPUs (Intel UHD).
		float3 EvaluateNormalWS(float2 uv, float3 normalWS, float4 tangentWS)
		{
			normalWS = normalize(normalWS);
			float3 normalTS = UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv * _Lego_Tiling));
			float3 bitangentWS = cross(normalWS, tangentWS.xyz) * tangentWS.w * GetOddNegativeScale();
			return normalize(tangentWS.xyz * normalTS.x + bitangentWS * normalTS.y + normalWS * normalTS.z);
		}
		ENDHLSL

		Pass {
			Name "ForwardLit"
			Tags { "LightMode" = "UniversalForward" }

			HLSLPROGRAM
			#pragma target 3.5
			#pragma vertex vert
			#pragma fragment frag

			#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
			#pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
			#pragma multi_compile _ _CLUSTER_LIGHT_LOOP
			#pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
			#pragma multi_compile _ SHADOWS_SHADOWMASK
			#pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
			#pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
			#pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
			#pragma multi_compile _ DIRLIGHTMAP_COMBINED
			#pragma multi_compile _ LIGHTMAP_ON
			#pragma multi_compile_instancing
			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

			struct Attributes
			{
				float4 positionOS : POSITION;
				float3 normalOS : NORMAL;
				float4 tangentOS : TANGENT;
				half4 color : COLOR;
				float2 texcoord : TEXCOORD0;
				float2 staticLightmapUV : TEXCOORD1;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings
			{
				float2 uv : TEXCOORD0;
				float3 positionWS : TEXCOORD1;
				float3 normalWS : TEXCOORD2;
				float4 tangentWS : TEXCOORD3;
				float4 color : TEXCOORD4;
				float fogFactor : TEXCOORD5;
				DECLARE_LIGHTMAP_OR_SH(staticLightmapUV, vertexSH, 6);
				#ifdef _ADDITIONAL_LIGHTS_VERTEX
					float3 vertexLight : TEXCOORD7;
				#endif
				#ifdef USE_APV_PROBE_OCCLUSION
					float4 probeOcclusion : TEXCOORD8;
				#endif
				float4 positionCS : SV_POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			Varyings vert(Attributes input)
			{
				Varyings output = (Varyings)0;
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_TRANSFER_INSTANCE_ID(input, output);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

				VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
				VertexNormalInputs normalInput = GetVertexNormalInputs(input.normalOS, input.tangentOS);

				output.uv = input.texcoord;
				output.color = input.color;
				output.positionWS = vertexInput.positionWS;
				output.positionCS = vertexInput.positionCS;
				output.normalWS = normalInput.normalWS;
				output.tangentWS = float4(normalInput.tangentWS, input.tangentOS.w);
				output.fogFactor = ComputeFogFactor(vertexInput.positionCS.z);

				OUTPUT_LIGHTMAP_UV(input.staticLightmapUV, unity_LightmapST, output.staticLightmapUV);
				OUTPUT_SH4(vertexInput.positionWS, output.normalWS.xyz, GetWorldSpaceNormalizeViewDir(vertexInput.positionWS), output.vertexSH, output.probeOcclusion);
				#ifdef _ADDITIONAL_LIGHTS_VERTEX
					output.vertexLight = VertexLighting(vertexInput.positionWS, normalInput.normalWS);
				#endif
				return output;
			}

			half4 frag(Varyings input) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

				InputData inputData = (InputData)0;
				inputData.positionWS = input.positionWS;
				inputData.positionCS = input.positionCS;
				inputData.normalWS = NormalizeNormalPerPixel(EvaluateNormalWS(input.uv, input.normalWS, input.tangentWS));
				inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
				#if defined(MAIN_LIGHT_CALCULATE_SHADOWS)
					inputData.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
				#endif
				inputData.fogCoord = InitializeInputDataFog(float4(input.positionWS, 1.0), input.fogFactor);
				#ifdef _ADDITIONAL_LIGHTS_VERTEX
					inputData.vertexLighting = input.vertexLight;
				#endif
				inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);

				#if !defined(LIGHTMAP_ON) && (defined(PROBE_VOLUMES_L1) || defined(PROBE_VOLUMES_L2))
					inputData.bakedGI = SAMPLE_GI(input.vertexSH, GetAbsolutePositionWS(inputData.positionWS), inputData.normalWS,
						inputData.viewDirectionWS, input.positionCS.xy, input.probeOcclusion, inputData.shadowMask);
				#else
					inputData.bakedGI = SAMPLE_GI(input.staticLightmapUV, input.vertexSH, inputData.normalWS);
					inputData.shadowMask = SAMPLE_SHADOWMASK(input.staticLightmapUV);
				#endif

				SurfaceData surfaceData = (SurfaceData)0;
				surfaceData.albedo = EvaluateAlbedo(input.uv, input.color);
				surfaceData.alpha = 1;
				surfaceData.smoothness = _Smoothness;
				surfaceData.normalTS = half3(0, 0, 1);
				surfaceData.occlusion = 1;

				half4 color = UniversalFragmentPBR(inputData, surfaceData);
				color.rgb = min(color.rgb, 1.0h);
				color.rgb = MixFog(color.rgb, inputData.fogCoord);
				color.a = 1;
				return color;
			}
			ENDHLSL
		}

		Pass {
			Name "ShadowCaster"
			Tags { "LightMode" = "ShadowCaster" }
			ZWrite On
			ZTest LEqual
			ColorMask 0

			HLSLPROGRAM
			#pragma target 3.5
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_instancing
			#pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

			float3 _LightDirection;
			float3 _LightPosition;

			struct Attributes
			{
				float4 positionOS : POSITION;
				float3 normalOS : NORMAL;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			float4 vert(Attributes input) : SV_POSITION
			{
				UNITY_SETUP_INSTANCE_ID(input);
				float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
				float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
				#if _CASTING_PUNCTUAL_LIGHT_SHADOW
					float3 lightDirectionWS = normalize(_LightPosition - positionWS);
				#else
					float3 lightDirectionWS = _LightDirection;
				#endif
				return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirectionWS)));
			}

			half4 frag() : SV_Target
			{
				return 0;
			}
			ENDHLSL
		}

		Pass {
			Name "DepthOnly"
			Tags { "LightMode" = "DepthOnly" }
			ZWrite On
			ColorMask R

			HLSLPROGRAM
			#pragma target 3.5
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_instancing
			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"

			struct Attributes
			{
				float4 positionOS : POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			float4 vert(Attributes input) : SV_POSITION
			{
				UNITY_SETUP_INSTANCE_ID(input);
				return TransformObjectToHClip(input.positionOS.xyz);
			}

			half frag() : SV_Target
			{
				return 0;
			}
			ENDHLSL
		}

		Pass {
			Name "DepthNormals"
			Tags { "LightMode" = "DepthNormals" }
			ZWrite On

			HLSLPROGRAM
			#pragma target 3.5
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
			#pragma multi_compile_instancing
			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"

			struct Attributes
			{
				float4 positionOS : POSITION;
				float3 normalOS : NORMAL;
				float4 tangentOS : TANGENT;
				float2 texcoord : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings
			{
				float2 uv : TEXCOORD0;
				float3 normalWS : TEXCOORD1;
				float4 tangentWS : TEXCOORD2;
				float4 positionCS : SV_POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			Varyings vert(Attributes input)
			{
				Varyings output = (Varyings)0;
				UNITY_SETUP_INSTANCE_ID(input);
				VertexNormalInputs normalInput = GetVertexNormalInputs(input.normalOS, input.tangentOS);
				output.uv = input.texcoord;
				output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
				output.normalWS = normalInput.normalWS;
				output.tangentWS = float4(normalInput.tangentWS, input.tangentOS.w);
				return output;
			}

			half4 frag(Varyings input) : SV_Target
			{
				float3 normalWS = NormalizeNormalPerPixel(EvaluateNormalWS(input.uv, input.normalWS, input.tangentWS));
				#if defined(_GBUFFER_NORMALS_OCT)
					float2 octNormalWS = PackNormalOctQuadEncode(normalWS);
					return half4(PackFloat2To888(saturate(octNormalWS * 0.5 + 0.5)), 0.0);
				#else
					return half4(normalWS, 0.0);
				#endif
			}
			ENDHLSL
		}
	}
	Fallback "Hidden/Universal Render Pipeline/FallbackError"
}
