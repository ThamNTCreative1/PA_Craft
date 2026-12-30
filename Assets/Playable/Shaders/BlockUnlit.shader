Shader "Playable/BlockUnlit"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Brightness ("Brightness", Float) = 1
        _GlowTex ("Drowned detail", 2D) = "black" {}
        _GlowStrength ("Drowned detail amount", Float) = 0
        _Hit ("Hit red", Range(0,1)) = 0
        _Cutoff ("Alpha cutoff", Range(0,1)) = 0.1
    }
    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
        Cull Off
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; };
            sampler2D _MainTex;
            sampler2D _GlowTex;
            float _GlowStrength;
            float4 _MainTex_ST;
            fixed4 _Color;
            fixed _Cutoff;
            float _Brightness;
            float _Hit;
            v2f vert(appdata v) { v2f o; o.vertex = UnityObjectToClipPos(v.vertex); o.uv = TRANSFORM_TEX(v.uv, _MainTex); return o; }
            fixed4 frag(v2f i) : SV_Target { fixed4 c = tex2D(_MainTex, i.uv) * _Color; clip(c.a - _Cutoff); float3 glow = tex2D(_GlowTex, i.uv).rgb; float glowMask = saturate((glow.g - 0.45) * 5) * step(glow.r, glow.g * 0.85) * _GlowStrength; c.rgb = lerp(c.rgb, saturate(glow * 1.35), glowMask); c.rgb = lerp(saturate(c.rgb * _Brightness), float3(1,0.06,0.03), _Hit * 0.8); return c; }
            ENDCG
        }
    }
}
