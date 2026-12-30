// Dashed frame of the next cell to build: always on top, each edge is drawn from corner to corner (_Reveal 0..1).
Shader "BlockCraft/Highlight"
{
    Properties
    {
        _MainTex ("Dashed Frame", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 0.9)
        _Reveal ("Reveal", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+100" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Cull Back
            ZWrite Off
            ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _Color;
            float _Reveal;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 local : TEXCOORD1;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.local = v.vertex.xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float4 c = tex2D(_MainTex, i.uv) * _Color;
                clip(c.a - 0.05);
                float3 d = 0.5 - abs(i.local);
                float along;
                if (d.x <= d.y && d.x <= d.z) along = d.y > d.z ? i.local.y : i.local.z;
                else if (d.y <= d.z) along = d.x > d.z ? i.local.x : i.local.z;
                else along = d.x > d.y ? i.local.x : i.local.y;
                clip(_Reveal - (along + 0.5));
                return c;
            }
            ENDCG
        }
    }
}
