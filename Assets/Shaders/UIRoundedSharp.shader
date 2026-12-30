// UI Image: bo góc + viền (stroke) + làm nét, tính trong shader nên không phụ thuộc alpha của ảnh
// (Luna có thể làm mất alpha/làm mờ ảnh khi build).
Shader "Playable/UIRoundedSharp"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _Aspect ("Aspect (rộng/cao)", Float) = 0.97
        _Radius ("Corner radius", Range(0, 0.5)) = 0.08
        _StrokeWidth ("Stroke width", Range(0, 0.1)) = 0.022
        _StrokeColor ("Stroke color", Color) = (1, 0.86, 0.25, 1)
        _Sharpen ("Sharpen", Range(0, 1.5)) = 0.6
        _Edge ("Edge softness", Range(0.0005, 0.02)) = 0.003
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" "CanUseSpriteAtlas" = "True" }
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            float _Aspect;
            float _Radius;
            float _StrokeWidth;
            fixed4 _StrokeColor;
            float _Sharpen;
            float _Edge;

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // làm nét: unsharp mask 4 lân cận
                float2 d = _MainTex_TexelSize.xy;
                fixed4 c = tex2D(_MainTex, i.uv);
                fixed3 n = tex2D(_MainTex, i.uv + float2(d.x, 0)).rgb + tex2D(_MainTex, i.uv - float2(d.x, 0)).rgb
                         + tex2D(_MainTex, i.uv + float2(0, d.y)).rgb + tex2D(_MainTex, i.uv - float2(0, d.y)).rgb;
                c.rgb = saturate(c.rgb * (1.0 + 4.0 * _Sharpen) - n * _Sharpen);

                // hình chữ nhật bo góc (SDF), toạ độ theo chiều cao = 1
                float2 halfSize = float2(_Aspect, 1.0) * 0.5;
                float2 p = (i.uv - 0.5) * float2(_Aspect, 1.0);
                float2 q = abs(p) - (halfSize - _Radius);
                float dist = length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - _Radius; // < 0: bên trong

                float inside = saturate(0.5 - dist / _Edge);
                float stroke = saturate((dist + _StrokeWidth) / _Edge + 0.5); // 1 ở dải viền sát mép
                fixed3 col = lerp(c.rgb, _StrokeColor.rgb, stroke * _StrokeColor.a);

                fixed4 o = fixed4(col, inside) * i.color;
                return o;
            }
            ENDCG
        }
    }
}
