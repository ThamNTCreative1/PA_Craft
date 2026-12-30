// Shader nhẹ cho voxel: màu đỉnh * (ambient + lambert theo hướng sáng cố định). Không dùng texture.
Shader "Playable/VertexColorLit"
{
    Properties
    {
        _LightDir ("Light Dir", Vector) = (0.45, 0.8, -0.4, 0)
        _Ambient ("Ambient", Range(0, 1)) = 0.55
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float4 _LightDir;
            float _Ambient;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                fixed4 col : COLOR;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                float3 n = normalize(UnityObjectToWorldNormal(v.normal));
                float d = saturate(dot(n, normalize(_LightDir.xyz)));
                o.col = v.color * (_Ambient + (1.0 - _Ambient) * d);
                o.col.a = 1.0;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                return i.col;
            }
            ENDCG
        }
    }
}
