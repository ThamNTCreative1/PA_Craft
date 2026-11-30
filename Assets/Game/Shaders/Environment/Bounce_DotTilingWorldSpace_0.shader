// Rebuilt from the lost Shader Graph "Bounce/DotTilingWorldSpace".
// World-space triplanar: lego dot albedo/normal (_Albedo/_NormalMap) x big checker (_Checker), tinted by _Color.
Shader "Bounce/DotTilingWorldSpace" {
	Properties {
		_Color ("Color", Color) = (1,1,1,1)
		[NoScaleOffset] _Albedo ("Albedo", 2D) = "white" {}
		[NoScaleOffset] [Normal] _NormalMap ("NormalMap", 2D) = "bump" {}
		[NoScaleOffset] _Checker ("Checker", 2D) = "white" {}
		[ToggleUI] _IS_DOT ("Is Dot", Float) = 0
		[ToggleUI] _IS_NORMAL ("Is Normal", Float) = 0
		_Tiling ("Tiling", Float) = 0
		_Emission ("Emission", Float) = 0
		[ToggleUI] _ISGLOW ("IsGlow", Float) = 0
		[HDR] _Glow ("Glow", Color) = (1,1,1,1)
		_X ("X", Float) = 0
		_Y ("Y", Float) = 0
		[NoScaleOffset] [Normal] _Triplanar_f97fcaae8b3d4f0c842caf4079c9bbc6_Texture_1_Texture2D ("Texture2D", 2D) = "bump" {}

		[Header(Rebuild tuning)]
		_DotScale ("Dot Scale (world)", Float) = 0.5
		_CheckerScale ("Checker Scale (relative to dots)", Float) = 0.25
		_CheckerRef ("Checker Normalised Brightness", Range(0.5, 1.2)) = 0.82
		_CheckerContrast ("Checker Contrast", Range(0, 3)) = 1
		_LavaBase ("Lava Base (alpha>0: lerp base->Color by checker)", Color) = (0,0,0,0)
		_NormalStrength ("Normal Strength", Range(0, 2)) = 1
		_Relief ("Stud Relief", Range(0, 3)) = 1
		_Brightness ("Brightness", Range(0.5, 2)) = 1
		_ShadeMin ("Shade Min (flat look)", Range(0, 1)) = 0.38
		_Ambient ("Ambient Strength", Range(0, 1.5)) = 0.48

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
			half4 _Glow;
			float _Tiling;
			float _Emission;
			float _X;
			float _Y;
			float _DotScale;
			float _CheckerScale;
			half _CheckerRef;
			half _CheckerContrast;
			half4 _LavaBase;
			half _Relief;
			half _Brightness;
			half _NormalStrength;
			half _ShadeMin;
			half _Ambient;
			half _IS_DOT;
			half _IS_NORMAL;
			half _ISGLOW;
		CBUFFER_END

		TEXTURE2D(_Albedo);    SAMPLER(sampler_Albedo);
		TEXTURE2D(_NormalMap); SAMPLER(sampler_NormalMap);
		TEXTURE2D(_Checker);   SAMPLER(sampler_Checker);

		float TilingValue() { return (_Tiling > 0.0001 ? _Tiling : 1.0) * _DotScale; }

		float3 TriplanarWeights(float3 n)
		{
			float3 w = pow(abs(n), 4.0);
			return w / max(dot(w, 1.0), 1e-4);
		}

		half4 SampleTriplanar(TEXTURE2D_PARAM(tex, samp), float3 p, float3 w)
		{
			half4 x = SAMPLE_TEXTURE2D(tex, samp, p.zy);
			half4 y = SAMPLE_TEXTURE2D(tex, samp, p.xz);
			half4 z = SAMPLE_TEXTURE2D(tex, samp, p.xy);
			return x * w.x + y * w.y + z * w.z;
		}

		// Whiteout-blended triplanar normal mapping, returns world normal.
		float3 TriplanarNormal(float3 p, float3 nWS, float3 w)
		{
			half3 tx = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, p.zy), _NormalStrength);
			half3 ty = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, p.xz), _NormalStrength);
			half3 tz = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, p.xy), _NormalStrength);
			tx = half3(tx.xy + nWS.zy, abs(tx.z) * nWS.x);
			ty = half3(ty.xy + nWS.xz, abs(ty.z) * nWS.y);
			tz = half3(tz.xy + nWS.xy, abs(tz.z) * nWS.z);
			return normalize(tx.zyx * w.x + ty.xzy * w.y + tz.xyz * w.z);
		}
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
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};
			struct Varyings {
				float4 positionCS : SV_POSITION;
				float3 positionWS : TEXCOORD0;
				float3 normalWS : TEXCOORD1;
				float fogFactor : TEXCOORD2;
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
				o.fogFactor = ComputeFogFactor(pos.positionCS.z);
				return o;
			}

			half4 frag(Varyings i) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID(i);
				float3 nWS = normalize(i.normalWS);
				float3 w = TriplanarWeights(nWS);
				float3 p = (i.positionWS + float3(_X, 0, _Y)) * TilingValue();

				half3 albedo = _Color.rgb * _Brightness;
				// Checker textures differ in overall brightness/tint (0.66..0.95 avg): normalise by the
				// texture's average (lowest mip) so every zone keeps its _Color, only the pattern remains.
				half3 checkerAvg = SAMPLE_TEXTURE2D_LOD(_Checker, sampler_Checker, float2(0.5, 0.5), 12).rgb;
				// Normalise by luminance only, so a tinted checker keeps its tint (as in the original).
				half checkerGain = clamp(_CheckerRef / max(dot(checkerAvg, half3(0.299, 0.587, 0.114)), 0.05), 1.0, 1.35);
				half3 checker = SampleTriplanar(TEXTURE2D_ARGS(_Checker, sampler_Checker), p * _CheckerScale, w).rgb;
				checker = max(checkerAvg + (checker - checkerAvg) * _CheckerContrast, 0);
				if (_LavaBase.a > 0.5)
					// Two-tone pattern (lava / water): checker texture is a mask between base and _Color.
					albedo = lerp(_LavaBase.rgb, _Color.rgb, saturate(checker.r)) * _Brightness;
				else
					albedo *= checker * checkerGain;
				if (_IS_DOT > 0.5)
					// Dot texture is mid-grey (avg 0.5): apply as x2 detail so the base colour is preserved.
					albedo *= SampleTriplanar(TEXTURE2D_ARGS(_Albedo, sampler_Albedo), p, w).rgb * 2.0;

				// In the original, studs only show where the dot pattern is enabled.
				float3 N = nWS;
				if (_IS_NORMAL > 0.5 && _IS_DOT > 0.5)
					N = TriplanarNormal(p, nWS, w);

				// Stylised lighting: face shading from the geometric normal keeps the flat colours bright,
				// the stud normal only adds relief (highlight/shadow around each stud).
				Light mainLight = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
				half atten = mainLight.shadowAttenuation * mainLight.distanceAttenuation;
				half ndlGeo = saturate(dot(nWS, mainLight.direction));
				half ndlDetail = saturate(dot(N, mainLight.direction));
				half shade = lerp(_ShadeMin, 1.0, ndlGeo * atten);
				half relief = 1.0 + (ndlDetail - ndlGeo) * _Relief;
				half3 lit = albedo * relief * (shade * mainLight.color + SampleSH(nWS) * _Ambient);

				// _Emission: blends toward unlit/self-lit colour (negative darkens).
				lit = lerp(lit, albedo, saturate(_Emission)) + albedo * min(_Emission, 0);

				if (_ISGLOW > 0.5)
				{
					// Height band glow (_X = slope, _Y = offset in world Y). _Glow is authored with very
					// high HDR values, so it is scaled down; with _X=_Y=0 the mask is 0 (no glow).
					half glowMask = saturate(i.positionWS.y * _X + _Y);
					lit += _Glow.rgb * glowMask * glowMask * 0.02;
				}

				lit = MixFog(lit, i.fogFactor);
				return half4(lit, 1);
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
