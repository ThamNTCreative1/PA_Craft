// Rebuilt from the lost Shader Graph "SAEEH/BuiltIn/TreadmillBelt".
// Palette albedo (uv0) + lego stud normal (world triplanar) + scrolling detail (uv1) tinted by HDR _Color.
Shader "SAEEH/BuiltIn/TreadmillBelt" {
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
		Tags { "RenderType"="Opaque"  "Queue"="Geometry" }
		LOD 200

		CGINCLUDE
		#include "UnityCG.cginc"

		
			half4 _Color;
			float _Speed;
			float4 _ScrollDir;
			float _LegoScale;
			half _NormalStrength;
			half _ShadeMin;
			half _Ambient;
			half4 _Tint;
			half _EmissionScale;
		

		sampler2D _Albedo;
		sampler2D _Detail;
		sampler2D _FadeMask;
		sampler2D _Emission;
		sampler2D _LegoNormal;
		ENDCG

		Pass {
			Name "ForwardLit"
			Tags { "LightMode"="ForwardBase" }

			CGPROGRAM
			#pragma target 3.0
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
			
			#pragma multi_compile_fog
			#pragma skip_variants FOG_EXP FOG_EXP2
			#pragma multi_compile_instancing
			#include "Lighting.cginc"
            #include "UnityStandardUtils.cginc"
            #include "AutoLight.cginc"

			struct Attributes {
				float4 vertex : POSITION;
				float3 normalOS : NORMAL;
				float2 uv0 : TEXCOORD0;
				float2 uv1 : TEXCOORD1;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};
			struct Varyings {
				float4 pos : SV_POSITION;
				float2 uv0 : TEXCOORD0;
				float2 uvDetail : TEXCOORD1;
				float3 positionWS : TEXCOORD2;
				float3 normalWS : TEXCOORD3;
				UNITY_FOG_COORDS(4)
                SHADOW_COORDS(5)
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			Varyings vert(Attributes v)
			{
				Varyings o = (Varyings)0;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_TRANSFER_INSTANCE_ID(v, o);
				
				o.pos = UnityObjectToClipPos(v.vertex);
				o.positionWS = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.normalWS = UnityObjectToWorldNormal(v.normalOS);
				o.uv0 = v.uv0;
				// Detail/scroll always uses the second UV set. Vertices outside the belt have uv1 = (0,0),
				// which lands on the black edge of the fade mask, so only the belt shows scrolling arrows.
				o.uvDetail = v.uv1;
				UNITY_TRANSFER_FOG(o,o.pos); TRANSFER_SHADOW(o);
				return o;
			}

			float3 LegoTriplanarNormal(float3 p, float3 n)
			{
				float3 w = pow(abs(n), 4.0);
				w /= max(dot(w, 1.0), 1e-4);
				half3 tx = UnpackScaleNormal(tex2D(_LegoNormal, p.zy), _NormalStrength);
				half3 ty = UnpackScaleNormal(tex2D(_LegoNormal, p.xz), _NormalStrength);
				half3 tz = UnpackScaleNormal(tex2D(_LegoNormal, p.xy), _NormalStrength);
				tx = half3(tx.xy + n.zy, abs(tx.z) * n.x);
				ty = half3(ty.xy + n.xz, abs(ty.z) * n.y);
				tz = half3(tz.xy + n.xy, abs(tz.z) * n.z);
				return normalize(tx.zyx * w.x + ty.xzy * w.y + tz.xyz * w.z);
			}

			half4 frag(Varyings i) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID(i);
				float3 nWS = normalize(i.normalWS);
				half3 albedo = tex2D(_Albedo, i.uv0).rgb;
				float3 N = LegoTriplanarNormal(i.positionWS * _LegoScale, nWS);

				
				half ndl = saturate(dot(N, _WorldSpaceLightPos0.xyz));
				half atten = SHADOW_ATTENUATION(i);
				half shade = lerp(_ShadeMin, 1.0, ndl * atten);
				half3 col = albedo * (shade * _LightColor0.rgb + ShadeSH9(half4(N,1)) * _Ambient);

				// Static emission map + scrolling detail (arrows / water) masked and tinted by HDR _Color.
				col += tex2D(_Emission, i.uv0).rgb * _EmissionScale;
				float2 scrollUV = i.uvDetail + _ScrollDir.xy * (_Speed * _Time.y);
				half detail = tex2D(_Detail, scrollUV).r;
				half mask = tex2D(_FadeMask, i.uvDetail).r;
				col += detail * mask * _Color.rgb;

				col *= _Tint.rgb;
				UNITY_APPLY_FOG(i.fogCoord, col);
				return half4(col, 1);
			}
			ENDCG
		}

		UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
} }
