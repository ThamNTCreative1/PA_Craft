// Map Minecraft: 1 atlas 8x8 ô 64px. uv0 = toạ độ trong ô (lặp bằng frac -> gộp được mặt lớn),
// uv1 = (chỉ số ô, độ sáng mặt). Cắt alpha cho lá/cỏ/kính. Không mipmap, lọc Point.
Shader "Playable/BlockAtlas"
{
    Properties
    {
        _MainTex ("Atlas", 2D) = "white" {}
        _Tiles ("Tiles per row", Float) = 8
        _Cutoff ("Alpha cutoff", Float) = 0.5
        _Brightness ("Brightness", Range(0.5, 2)) = 1.25
        _Saturation ("Saturation", Range(0, 2)) = 1.15
        _ShadeLift ("Shade lift (mặt tối sáng lên)", Range(0, 1)) = 0.35
        _TileRes ("Tile resolution (px/ô, nhỏ = bớt nhiễu)", Float) = 16
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }
        Cull Back
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Tiles;
            float _Cutoff;
            float _Brightness;
            float _Saturation;
            float _ShadeLift;
            float _TileRes;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float2 ts : TEXCOORD1;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 tile : TEXCOORD1; // xy = ô, z = độ sáng
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                float t = floor(v.ts.x + 0.5);
                float ty = floor(t / _Tiles + 0.001);
                float tx = t - ty * _Tiles;
                o.tile = float3(tx, ty, v.ts.y);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 f = frac(i.uv);
                // lấy mẫu ở tâm texel của lưới _TileRes x _TileRes (16 = kiểu Minecraft):
                // texel to hơn ~ khớp pixel màn hình -> hết nhiễu hạt / nhấp nháy khi không có mipmap
                f = (floor(f * _TileRes) + 0.5) / _TileRes;
                float2 auv = (i.tile.xy + f) / _Tiles;
                fixed4 c = tex2D(_MainTex, auv);
                clip(c.a - _Cutoff);
                // độ sáng mặt: nâng mặt tối lên một phần để tổng thể sáng hơn
                c.rgb *= lerp(i.tile.z, 1.0, _ShadeLift);
                // đẩy sáng + tăng bão hoà màu
                float g = dot(c.rgb, float3(0.299, 0.587, 0.114));
                c.rgb = lerp(float3(g, g, g), c.rgb, _Saturation) * _Brightness;
                c.rgb = saturate(c.rgb);
                c.a = 1;
                return c;
            }
            ENDCG
        }
    }
}
