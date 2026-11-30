// Rewritten for URP 17 (the exported file was an AssetRipper dummy).
// Property names/keywords match the original so existing materials keep working.
Shader "Bounce/Problox/SurfaceProboxShader" {
	Properties {
		_BaseColor ("Color", Vector) = (1,1,1,1)
		[Toggle(_IS_TEXTURE)] _IS_TEXTURE ("Is Texture", Float) = 0
		[Toggle(_IS_ALBEDO_MOVEMENT)] _IS_ALBEDO_MOVEMENT ("Is Albedo Movement", Float) = 0
		[HideInInspector] _Albedo ("Albedo", 2D) = "white" {}
		[Toggle(_IS_LEGODETAIL)] _IS_LEGODETAIL ("Is LegoDetail", Float) = 0
		[HideInInspector] [NoScaleOffset] _LegoDetail ("LegoDetail", 2D) = "white" {}
		[HideInInspector] [NoScaleOffset] [Normal] _LegoNormal ("LegoNormal", 2D) = "bump" {}
		[Toggle(_IS_CHECKERDETAIL)] _IS_CHECKERDETAIL ("Is CheckerDetail", Float) = 0
		[HideInInspector] [NoScaleOffset] _CheckerDetail ("CheckerDetail", 2D) = "white" {}
		[Toggle(_EMISSION)] _EMISSION ("Emission", Float) = 0
		_Emission_Strength ("Emission Strength", Range(0, 10)) = 3
		_Checker_Tiling ("Checker Tiling", Float) = 8
		_Lego_Tiling ("Lego Tiling", Float) = 1
		_Movement_X_Y ("Movement X/Y", Vector) = (0.1,0,0,0)
		[ToggleUI] _Checker_WorldSpace ("Checker World Space", Float) = 0
		[ToggleUI] _Lego_WorldSpace ("Lego World Space", Float) = 0
		[ToggleUI] _Texture_WorldSpace ("Texture World Space", Float) = 0
		_Smoothness ("Smoothness", Range(0, 1)) = 0.25
		[ToggleUI] _Baked_Bricks ("Baked Bricks", Float) = 0
		[HideInInspector] _FlashColor ("Flash Color", Vector) = (1,1,1,0)
		[HideInInspector] _WorkflowMode ("_WorkflowMode", Float) = 1
		[HideInInspector] _CastShadows ("_CastShadows", Float) = 1
		[HideInInspector] _ReceiveShadows ("_ReceiveShadows", Float) = 1
		[HideInInspector] _Surface ("_Surface", Float) = 0
		[HideInInspector] _Blend ("_Blend", Float) = 0
		[HideInInspector] _AlphaClip ("_AlphaClip", Float) = 0
		[HideInInspector] _BlendModePreserveSpecular ("_BlendModePreserveSpecular", Float) = 1
		[HideInInspector] _SrcBlend ("_SrcBlend", Float) = 1
		[HideInInspector] _DstBlend ("_DstBlend", Float) = 0
		[HideInInspector] _SrcBlendAlpha ("_SrcBlendAlpha", Float) = 1
		[HideInInspector] _DstBlendAlpha ("_DstBlendAlpha", Float) = 0
		[ToggleUI] [HideInInspector] _ZWrite ("_ZWrite", Float) = 1
		[HideInInspector] _ZWriteControl ("_ZWriteControl", Float) = 0
		[HideInInspector] _ZTest ("_ZTest", Float) = 4
		[HideInInspector] _Cull ("_Cull", Float) = 2
		[HideInInspector] _AlphaToMask ("_AlphaToMask", Float) = 0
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

		CBUFFER_START(UnityPerMaterial)
			half4 _BaseColor;
			float4 _Albedo_ST;
			float4 _Movement_X_Y;
			half _Emission_Strength;
			float _Checker_Tiling;
			float _Lego_Tiling;
			half _Checker_WorldSpace;
			half _Lego_WorldSpace;
			half _Texture_WorldSpace;
			half _Smoothness;
			half _Surface;
			half4 _FlashColor;
			half _Baked_Bricks;
		CBUFFER_END

		TEXTURE2D(_Albedo);        SAMPLER(sampler_Albedo);
		TEXTURE2D(_LegoDetail);    SAMPLER(sampler_LegoDetail);
		TEXTURE2D(_LegoNormal);    SAMPLER(sampler_LegoNormal);
		TEXTURE2D(_CheckerDetail); SAMPLER(sampler_CheckerDetail);

		struct ProboxSurface
		{
			half3 albedo;
			half alpha;
			half3 normalWS;
			half3 emission;
		};

		// Box projection: pick the world plane facing the dominant normal axis.
		void BoxProjection(float3 positionWS, float3 normalWS, out float2 uv, out float3 tangentWS, out float3 bitangentWS)
		{
			float3 a = abs(normalWS);
			if (a.x >= a.y && a.x >= a.z)
			{
				uv = positionWS.zy;
				tangentWS = float3(0, 0, 1);
				bitangentWS = float3(0, 1, 0);
			}
			else if (a.y >= a.z)
			{
				uv = positionWS.xz;
				tangentWS = float3(1, 0, 0);
				bitangentWS = float3(0, 0, 1);
			}
			else
			{
				uv = positionWS.xy;
				tangentWS = float3(1, 0, 0);
				bitangentWS = float3(0, 1, 0);
			}
		}

		ProboxSurface EvaluateProboxSurface(float2 uv, float3 positionWS, half3 normalWS, half4 tangentWS, half4 vertexColor, float2 brickUV)
		{
			ProboxSurface s;
			normalWS = normalize(normalWS);

			float2 worldUV;
			float3 worldT, worldB;
			BoxProjection(positionWS, normalWS, worldUV, worldT, worldB);

			// Non-world detail is box-projected in object space: one unit = one tile, matching unit cubes
			// and keeping studs square on voxel meshes whose UVs are per-voxel.
			bool baked = _Baked_Bricks > 0.5;
			float2 objectUV = brickUV;
			float3 objectT = 0, objectB = 0;
			if (!baked)
				BoxProjection(TransformWorldToObject(positionWS), TransformWorldToObjectNormal(normalWS), objectUV, objectT, objectB);

			half4 color = _BaseColor;
			if (baked)
				color *= vertexColor;
			color.rgb = lerp(color.rgb, _FlashColor.rgb, _FlashColor.a);

			#if defined(_IS_TEXTURE)
				float2 albedoUV = _Texture_WorldSpace > 0.5 ? worldUV : uv;
				albedoUV = albedoUV * _Albedo_ST.xy + _Albedo_ST.zw;
				#if defined(_IS_ALBEDO_MOVEMENT)
					albedoUV += _Movement_X_Y.xy * _Time.y;
				#endif
				color *= SAMPLE_TEXTURE2D(_Albedo, sampler_Albedo, albedoUV);
			#endif

			s.normalWS = normalWS;

			#if defined(_IS_LEGODETAIL)
				bool legoWorld = _Lego_WorldSpace > 0.5;
				float2 legoUV = (legoWorld ? worldUV : objectUV) * _Lego_Tiling;
				color.rgb *= SAMPLE_TEXTURE2D(_LegoDetail, sampler_LegoDetail, legoUV).rgb;

				half3 normalTS = UnpackNormal(SAMPLE_TEXTURE2D(_LegoNormal, sampler_LegoNormal, legoUV));
				float3 t, b;
				if (legoWorld)
				{
					t = worldT;
					b = worldB;
				}
				else if (baked)
				{
					t = normalize(tangentWS.xyz);
					b = cross(normalWS, t) * tangentWS.w;
				}
				else
				{
					t = TransformObjectToWorldDir(objectT);
					b = TransformObjectToWorldDir(objectB);
				}
				s.normalWS = normalize(t * normalTS.x + b * normalTS.y + normalWS * normalTS.z);
			#endif

			#if defined(_IS_CHECKERDETAIL)
				float2 checkerUV = (_Checker_WorldSpace > 0.5 ? worldUV : objectUV) * _Checker_Tiling;
				color.rgb *= SAMPLE_TEXTURE2D(_CheckerDetail, sampler_CheckerDetail, checkerUV).rgb;
			#endif

			s.albedo = color.rgb;
			s.alpha = color.a;

			#if defined(_EMISSION)
				// Weighted by alpha so translucent shells glow faintly instead of turning solid.
				s.emission = color.rgb * _Emission_Strength * color.a;
			#else
				s.emission = 0;
			#endif
			return s;
		}
		ENDHLSL

		Pass {
			Name "ForwardLit"
			Tags { "LightMode" = "UniversalForward" }
			Blend [_SrcBlend] [_DstBlend], [_SrcBlendAlpha] [_DstBlendAlpha]
			ZWrite [_ZWrite]
			ZTest [_ZTest]
			Cull [_Cull]

			HLSLPROGRAM
			#pragma target 3.5
			#pragma vertex vert
			#pragma fragment frag

			#pragma shader_feature_local _IS_TEXTURE
			#pragma shader_feature_local _IS_ALBEDO_MOVEMENT
			#pragma shader_feature_local _IS_LEGODETAIL
			#pragma shader_feature_local _IS_CHECKERDETAIL
			#pragma shader_feature_local_fragment _EMISSION
			#pragma shader_feature_local _SURFACE_TYPE_TRANSPARENT
			#pragma shader_feature_local_fragment _ALPHAPREMULTIPLY_ON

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
				float2 texcoord : TEXCOORD0;
				float2 staticLightmapUV : TEXCOORD1;
				float2 brickUV : TEXCOORD2;
				half4 color : COLOR;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings
			{
				float4 uv : TEXCOORD0;
				float3 positionWS : TEXCOORD1;
				float3 normalWS : TEXCOORD2;
				float4 tangentWS : TEXCOORD3;
				float fogFactor : TEXCOORD4;
				half4 color : TEXCOORD8;
				DECLARE_LIGHTMAP_OR_SH(staticLightmapUV, vertexSH, 5);
				#ifdef _ADDITIONAL_LIGHTS_VERTEX
					float3 vertexLight : TEXCOORD6;
				#endif
				#ifdef USE_APV_PROBE_OCCLUSION
					float4 probeOcclusion : TEXCOORD7;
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

				output.uv = float4(input.texcoord, input.brickUV);
				output.color = input.color;
				output.positionWS = vertexInput.positionWS;
				output.positionCS = vertexInput.positionCS;
				output.normalWS = normalInput.normalWS;
				output.tangentWS = half4(normalInput.tangentWS, input.tangentOS.w);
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

				ProboxSurface s = EvaluateProboxSurface(input.uv.xy, input.positionWS, input.normalWS, input.tangentWS, input.color, input.uv.zw);

				InputData inputData = (InputData)0;
				inputData.positionWS = input.positionWS;
				inputData.positionCS = input.positionCS;
				inputData.normalWS = NormalizeNormalPerPixel(s.normalWS);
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
				surfaceData.albedo = s.albedo;
				surfaceData.alpha = s.alpha;
				surfaceData.metallic = 0;
				surfaceData.specular = 0;
				surfaceData.smoothness = _Smoothness;
				surfaceData.normalTS = half3(0, 0, 1);
				surfaceData.occlusion = 1;
				// Keep lit surfaces below the scene bloom threshold; only emission is allowed to glow.
				half4 color = UniversalFragmentPBR(inputData, surfaceData);
				color.rgb = min(color.rgb, 1.0h) + s.emission;
				color.rgb = MixFog(color.rgb, inputData.fogCoord);
				color.a = OutputAlpha(color.a, IsSurfaceTypeTransparent(_Surface));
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
			Cull [_Cull]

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
				float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirectionWS));
				return ApplyShadowClamping(positionCS);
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
			Cull [_Cull]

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
			Cull [_Cull]

			HLSLPROGRAM
			#pragma target 3.5
			#pragma vertex vert
			#pragma fragment frag
			#pragma shader_feature_local _IS_LEGODETAIL
			#pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
			#pragma multi_compile_instancing
			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"

			struct Attributes
			{
				float4 positionOS : POSITION;
				float3 normalOS : NORMAL;
				float4 tangentOS : TANGENT;
				float2 texcoord : TEXCOORD0;
				float2 brickUV : TEXCOORD2;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings
			{
				float4 uv : TEXCOORD0;
				float3 positionWS : TEXCOORD1;
				float3 normalWS : TEXCOORD2;
				float4 tangentWS : TEXCOORD3;
				float4 positionCS : SV_POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			Varyings vert(Attributes input)
			{
				Varyings output = (Varyings)0;
				UNITY_SETUP_INSTANCE_ID(input);
				VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
				VertexNormalInputs normalInput = GetVertexNormalInputs(input.normalOS, input.tangentOS);
				output.uv = float4(input.texcoord, input.brickUV);
				output.positionWS = vertexInput.positionWS;
				output.positionCS = vertexInput.positionCS;
				output.normalWS = normalInput.normalWS;
				output.tangentWS = half4(normalInput.tangentWS, input.tangentOS.w);
				return output;
			}

			half4 frag(Varyings input) : SV_Target
			{
				ProboxSurface s = EvaluateProboxSurface(input.uv.xy, input.positionWS, input.normalWS, input.tangentWS, half4(1, 1, 1, 1), input.uv.zw);
				float3 normalWS = NormalizeNormalPerPixel(s.normalWS);
				#if defined(_GBUFFER_NORMALS_OCT)
					float2 octNormalWS = PackNormalOctQuadEncode(normalWS);
					return half4(PackFloat2To888(saturate(octNormalWS * 0.5 + 0.5)), 0.0);
				#else
					return half4(normalWS, 0.0);
				#endif
			}
			ENDHLSL
		}

		Pass {
			Name "Meta"
			Tags { "LightMode" = "Meta" }
			Cull Off

			HLSLPROGRAM
			#pragma target 3.5
			#pragma vertex vert
			#pragma fragment frag
			#pragma shader_feature_local_fragment _EMISSION
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/MetaInput.hlsl"

			struct Attributes
			{
				float4 positionOS : POSITION;
				float2 uv1 : TEXCOORD1;
				float2 uv2 : TEXCOORD2;
			};

			float4 vert(Attributes input) : SV_POSITION
			{
				return MetaVertexPosition(input.positionOS, input.uv1, input.uv2, unity_LightmapST, unity_DynamicLightmapST);
			}

			half4 frag() : SV_Target
			{
				MetaInput metaInput = (MetaInput)0;
				metaInput.Albedo = _BaseColor.rgb;
				#if defined(_EMISSION)
					metaInput.Emission = _BaseColor.rgb * _Emission_Strength;
				#endif
				return MetaFragment(metaInput);
			}
			ENDHLSL
		}
	}
	Fallback "Hidden/Universal Render Pipeline/FallbackError"
}
