Shader "SAEEH/BuiltIn/WorldTiles" {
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
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass {
            Tags { "LightMode"="ForwardBase" }
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            #pragma multi_compile_fog
            #pragma skip_variants FOG_EXP FOG_EXP2
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            #include "UnityStandardUtils.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"
            sampler2D _Albedo, _NormalMap, _Checker;
            half4 _Color, _LavaBase, _Glow;
            float _Tiling, _X, _Y, _DotScale, _CheckerScale;
            half _Brightness, _CheckerRef, _CheckerContrast, _NormalStrength, _ShadeMin, _Ambient, _Relief, _IS_DOT, _IS_NORMAL, _ISGLOW, _Emission;
            struct Varyings {
                float4 pos : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                UNITY_FOG_COORDS(2)
                SHADOW_COORDS(3)
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            Varyings vert(appdata_full v) {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(Varyings, o);
                UNITY_TRANSFER_INSTANCE_ID(v,o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.positionWS = mul(unity_ObjectToWorld,v.vertex).xyz;
                o.normalWS = UnityObjectToWorldNormal(v.normal);
                UNITY_TRANSFER_FOG(o,o.pos);
                TRANSFER_SHADOW(o);
                return o;
            }
float TilingValue() { return (_Tiling > 0.0001 ? _Tiling : 1.0) * _DotScale; }

		float3 TriplanarWeights(float3 n)
		{
			float3 w = pow(abs(n), 4.0);
			return w / max(dot(w, 1.0), 1e-4);
		}

		half4 SampleTriplanar(sampler2D tex, float3 p, float3 w)
		{
			half4 x = tex2D(tex, p.zy);
			half4 y = tex2D(tex, p.xz);
			half4 z = tex2D(tex, p.xy);
			return x * w.x + y * w.y + z * w.z;
		}

		// Whiteout-blended triplanar normal mapping, returns world normal.
		float3 TriplanarNormal(float3 p, float3 nWS, float3 w)
		{
			half3 tx = UnpackScaleNormal(tex2D(_NormalMap, p.zy), _NormalStrength);
			half3 ty = UnpackScaleNormal(tex2D(_NormalMap, p.xz), _NormalStrength);
			half3 tz = UnpackScaleNormal(tex2D(_NormalMap, p.xy), _NormalStrength);
			tx = half3(tx.xy + nWS.zy, abs(tx.z) * nWS.x);
			ty = half3(ty.xy + nWS.xz, abs(ty.z) * nWS.y);
			tz = half3(tz.xy + nWS.xy, abs(tz.z) * nWS.z);
			return normalize(tx.zyx * w.x + ty.xzy * w.y + tz.xyz * w.z);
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
				half3 checkerAvg = tex2Dlod(_Checker, float4(0.5,0.5,0,12)).rgb;
				// Normalise by luminance only, so a tinted checker keeps its tint (as in the original).
				half checkerGain = clamp(_CheckerRef / max(dot(checkerAvg, half3(0.299, 0.587, 0.114)), 0.05), 1.0, 1.35);
				half3 checker = SampleTriplanar(_Checker, p * _CheckerScale, w).rgb;
				checker = max(checkerAvg + (checker - checkerAvg) * _CheckerContrast, 0);
				if (_LavaBase.a > 0.5)
					// Two-tone pattern (lava / water): checker texture is a mask between base and _Color.
					albedo = lerp(_LavaBase.rgb, _Color.rgb, saturate(checker.r)) * _Brightness;
				else
					albedo *= checker * checkerGain;
				if (_IS_DOT > 0.5)
					// Dot texture is mid-grey (avg 0.5): apply as x2 detail so the base colour is preserved.
					albedo *= SampleTriplanar(_Albedo, p, w).rgb * 2.0;

				// In the original, studs only show where the dot pattern is enabled.
				float3 N = nWS;
				if (_IS_NORMAL > 0.5 && _IS_DOT > 0.5)
					N = TriplanarNormal(p, nWS, w);

				// Stylised lighting: face shading from the geometric normal keeps the flat colours bright,
				// the stud normal only adds relief (highlight/shadow around each stud).
				half3 lightDirection = normalize(UnityWorldSpaceLightDir(i.positionWS));
                UNITY_LIGHT_ATTENUATION(atten, i, i.positionWS);
				half ndlGeo = saturate(dot(nWS, lightDirection));
				half ndlDetail = saturate(dot(N, lightDirection));
				half shade = lerp(_ShadeMin, 1.0, ndlGeo * atten);
				half relief = 1.0 + (ndlDetail - ndlGeo) * _Relief;
				half3 lit = albedo * relief * (shade * _LightColor0.rgb + max(0, ShadeSH9(half4(nWS,1))) * _Ambient);

				// _Emission: blends toward unlit/self-lit colour (negative darkens).
				lit = lerp(lit, albedo, saturate(_Emission)) + albedo * min(_Emission, 0);

				if (_ISGLOW > 0.5)
				{
					// Height band glow (_X = slope, _Y = offset in world Y). _Glow is authored with very
					// high HDR values, so it is scaled down; with _X=_Y=0 the mask is 0 (no glow).
					half glowMask = saturate(i.positionWS.y * _X + _Y);
					lit += _Glow.rgb * glowMask * glowMask * 0.02;
				}

				UNITY_APPLY_FOG(i.fogCoord, lit);
				return half4(lit, 1);
			}
			            ENDCG
        }
        UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
    }
}
