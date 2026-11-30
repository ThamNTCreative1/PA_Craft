// Lightweight lit shader for the ripped environment props (atlas texture * colour).
// Same stylised lighting as Bounce/DotTilingWorldSpace; does not use tangents, which are
// corrupted on several exported meshes and caused pixel noise with URP Lit / Simple Lit.
Shader "Bounce/SimpleToonLit" {
	Properties {
		[MainTexture] _BaseMap ("Base Map", 2D) = "white" {}
		[MainColor] _BaseColor ("Base Color", Color) = (1,1,1,1)
		[HDR] _EmissionColor ("Emission Color", Color) = (0,0,0,1)
		[NoScaleOffset] _EmissionMap ("Emission Map", 2D) = "white" {}
		_ShadeMin ("Shade Min (flat look)", Range(0, 1)) = 0.38
		_Ambient ("Ambient Strength", Range(0, 1.5)) = 0.48
		_Brightness ("Brightness", Range(0.5, 2)) = 1
		[Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
	}

	SubShader {
		Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
		LOD 200
		Cull [_Cull]

		HLSLINCLUDE
		#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

		CBUFFER_START(UnityPerMaterial)
			float4 _BaseMap_ST;
			half4 _BaseColor;
			half4 _EmissionColor;
			half _ShadeMin;
			half _Ambient;
			half _Brightness;
			half _Cull;
		CBUFFER_END

		TEXTURE2D(_BaseMap);     SAMPLER(sampler_BaseMap);
		TEXTURE2D(_EmissionMap); SAMPLER(sampler_EmissionMap);
		ENDHLSL

		Pass {
			Name "ForwardLit"
			Tags { "LightMode"="UniversalForward" }

			HLSLPROGRAM
			#pragma target 3.0
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
			#pragma multi_compile_fragment _ _SHADOWS_SOFT
			#pragma multi_compile_fog
			#pragma multi_compile_instancing
			#pragma shader_feature_local_fragment _EMISSION
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

			struct Attributes {
				float4 positionOS : POSITION;
				float3 normalOS : NORMAL;
				float2 uv : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};
			struct Varyings {
				float4 positionCS : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 positionWS : TEXCOORD1;
				float3 normalWS : TEXCOORD2;
				float fogFactor : TEXCOORD3;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			Varyings vert(Attributes v)
			{
				Varyings o = (Varyings)0;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_TRANSFER_INSTANCE_ID(v, o);
				VertexPositionInputs pos = GetVertexPositionInputs(v.positionOS.xyz);
				o.positionCS = pos.positionCS;
				o.positionWS = pos.positionWS;
				o.normalWS = TransformObjectToWorldNormal(v.normalOS);
				o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
				o.fogFactor = ComputeFogFactor(pos.positionCS.z);
				return o;
			}

			half4 frag(Varyings i) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID(i);
				// Guard against zero-length normals from broken mesh data.
				float3 n = i.normalWS;
				float len2 = dot(n, n);
				float3 N = len2 > 1e-8 ? n * rsqrt(len2) : float3(0, 1, 0);

				half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb * _Brightness;

				Light mainLight = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
				half ndl = saturate(dot(N, mainLight.direction));
				half atten = mainLight.shadowAttenuation * mainLight.distanceAttenuation;
				half shade = lerp(_ShadeMin, 1.0, ndl * atten);
				half3 col = albedo * (shade * mainLight.color + SampleSH(N) * _Ambient);

			#if _EMISSION
				col += SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, i.uv).rgb * _EmissionColor.rgb;
			#endif

				col = MixFog(col, i.fogFactor);
				return half4(max(col, 0), 1);
			}
			ENDHLSL
		}

		Pass {
			Name "ShadowCaster"
			Tags { "LightMode"="ShadowCaster" }
			ZWrite On ZTest LEqual ColorMask 0

			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_instancing
			#pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

			float3 _LightDirection;
			float3 _LightPosition;

			struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
			struct Varyings { float4 positionCS : SV_POSITION; };

			Varyings vert(Attributes v)
			{
				Varyings o;
				UNITY_SETUP_INSTANCE_ID(v);
				float3 posWS = TransformObjectToWorld(v.positionOS.xyz);
				float3 nWS = TransformObjectToWorldNormal(v.normalOS);
			#if _CASTING_PUNCTUAL_LIGHT_SHADOW
				float3 lightDir = normalize(_LightPosition - posWS);
			#else
				float3 lightDir = _LightDirection;
			#endif
				float4 cs = TransformWorldToHClip(ApplyShadowBias(posWS, nWS, lightDir));
			#if UNITY_REVERSED_Z
				cs.z = min(cs.z, UNITY_NEAR_CLIP_VALUE);
			#else
				cs.z = max(cs.z, UNITY_NEAR_CLIP_VALUE);
			#endif
				o.positionCS = cs;
				return o;
			}
			half4 frag(Varyings i) : SV_Target { return 0; }
			ENDHLSL
		}

		Pass {
			Name "DepthOnly"
			Tags { "LightMode"="DepthOnly" }
			ZWrite On ColorMask R

			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_instancing
			struct Attributes { float4 positionOS : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
			struct Varyings { float4 positionCS : SV_POSITION; };
			Varyings vert(Attributes v) { Varyings o; UNITY_SETUP_INSTANCE_ID(v); o.positionCS = TransformObjectToHClip(v.positionOS.xyz); return o; }
			half frag(Varyings i) : SV_Target { return i.positionCS.z; }
			ENDHLSL
		}

		Pass {
			Name "DepthNormals"
			Tags { "LightMode"="DepthNormals" }
			ZWrite On

			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_instancing
			struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
			struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; };
			Varyings vert(Attributes v)
			{
				Varyings o; UNITY_SETUP_INSTANCE_ID(v);
				o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
				o.normalWS = TransformObjectToWorldNormal(v.normalOS);
				return o;
			}
			half4 frag(Varyings i) : SV_Target { return half4(NormalizeNormalPerPixel(i.normalWS), 0); }
			ENDHLSL
		}
	}
	Fallback "Hidden/Universal Render Pipeline/FallbackError"
}
