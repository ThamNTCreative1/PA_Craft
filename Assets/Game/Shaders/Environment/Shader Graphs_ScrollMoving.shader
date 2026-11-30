// Rebuilt from the lost Shader Graph "Shader Graphs/ScrollMoving".
// Palette albedo (uv0) + lego stud normal (world triplanar) + scrolling detail (uv1) tinted by HDR _Color.
Shader "Shader Graphs/ScrollMoving" {
	Properties {
		[HDR] _Color ("Color", Color) = (0,0,0,1)
		[NoScaleOffset] _Albedo ("Albedo", 2D) = "white" {}
		[NoScaleOffset] _Detail ("Detail", 2D) = "white" {}
		_Speed ("Speed", Float) = 0
		[NoScaleOffset] _FadeMask ("FadeMask", 2D) = "white" {}
		[NoScaleOffset] _Emission ("Emission", 2D) = "black" {}
		[NoScaleOffset] [Normal] _LegoNormal ("LegoNormal", 2D) = "bump" {}

		[Header(Rebuild tuning)]
		_ScrollDir ("Scroll Direction (uv)", Vector) = (0, -1, 0, 0)
		_LegoScale ("Lego Normal Scale (world)", Float) = 1
		_NormalStrength ("Normal Strength", Range(0, 2)) = 1
		_ShadeMin ("Shade Min (flat look)", Range(0, 1)) = 0.38
		_Ambient ("Ambient Strength", Range(0, 1.5)) = 0.48
		_Tint ("Final Tint", Color) = (1,1,1,1)
		_EmissionScale ("Emission Map Scale", Range(0, 2)) = 1

		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
	}

	SubShader {
		Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
		LOD 200

		HLSLINCLUDE
		#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

		CBUFFER_START(UnityPerMaterial)
			half4 _Color;
			float _Speed;
			float4 _ScrollDir;
			float _LegoScale;
			half _NormalStrength;
			half _ShadeMin;
			half _Ambient;
			half4 _Tint;
			half _EmissionScale;
		CBUFFER_END

		TEXTURE2D(_Albedo);     SAMPLER(sampler_Albedo);
		TEXTURE2D(_Detail);     SAMPLER(sampler_Detail);
		TEXTURE2D(_FadeMask);   SAMPLER(sampler_FadeMask);
		TEXTURE2D(_Emission);   SAMPLER(sampler_Emission);
		TEXTURE2D(_LegoNormal); SAMPLER(sampler_LegoNormal);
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
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

			struct Attributes {
				float4 positionOS : POSITION;
				float3 normalOS : NORMAL;
				float2 uv0 : TEXCOORD0;
				float2 uv1 : TEXCOORD1;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};
			struct Varyings {
				float4 positionCS : SV_POSITION;
				float2 uv0 : TEXCOORD0;
				float2 uvDetail : TEXCOORD1;
				float3 positionWS : TEXCOORD2;
				float3 normalWS : TEXCOORD3;
				float fogFactor : TEXCOORD4;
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
				o.uv0 = v.uv0;
				// Detail/scroll always uses the second UV set. Vertices outside the belt have uv1 = (0,0),
				// which lands on the black edge of the fade mask, so only the belt shows scrolling arrows.
				o.uvDetail = v.uv1;
				o.fogFactor = ComputeFogFactor(pos.positionCS.z);
				return o;
			}

			float3 LegoTriplanarNormal(float3 p, float3 n)
			{
				float3 w = pow(abs(n), 4.0);
				w /= max(dot(w, 1.0), 1e-4);
				half3 tx = UnpackNormalScale(SAMPLE_TEXTURE2D(_LegoNormal, sampler_LegoNormal, p.zy), _NormalStrength);
				half3 ty = UnpackNormalScale(SAMPLE_TEXTURE2D(_LegoNormal, sampler_LegoNormal, p.xz), _NormalStrength);
				half3 tz = UnpackNormalScale(SAMPLE_TEXTURE2D(_LegoNormal, sampler_LegoNormal, p.xy), _NormalStrength);
				tx = half3(tx.xy + n.zy, abs(tx.z) * n.x);
				ty = half3(ty.xy + n.xz, abs(ty.z) * n.y);
				tz = half3(tz.xy + n.xy, abs(tz.z) * n.z);
				return normalize(tx.zyx * w.x + ty.xzy * w.y + tz.xyz * w.z);
			}

			half4 frag(Varyings i) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID(i);
				float3 nWS = normalize(i.normalWS);
				half3 albedo = SAMPLE_TEXTURE2D(_Albedo, sampler_Albedo, i.uv0).rgb;
				float3 N = LegoTriplanarNormal(i.positionWS * _LegoScale, nWS);

				Light mainLight = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
				half ndl = saturate(dot(N, mainLight.direction));
				half atten = mainLight.shadowAttenuation * mainLight.distanceAttenuation;
				half shade = lerp(_ShadeMin, 1.0, ndl * atten);
				half3 col = albedo * (shade * mainLight.color + SampleSH(N) * _Ambient);

				// Static emission map + scrolling detail (arrows / water) masked and tinted by HDR _Color.
				col += SAMPLE_TEXTURE2D(_Emission, sampler_Emission, i.uv0).rgb * _EmissionScale;
				float2 scrollUV = i.uvDetail + _ScrollDir.xy * (_Speed * _Time.y);
				half detail = SAMPLE_TEXTURE2D(_Detail, sampler_Detail, scrollUV).r;
				half mask = SAMPLE_TEXTURE2D(_FadeMask, sampler_FadeMask, i.uvDetail).r;
				col += detail * mask * _Color.rgb;

				col *= _Tint.rgb;
				col = MixFog(col, i.fogFactor);
				return half4(col, 1);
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
