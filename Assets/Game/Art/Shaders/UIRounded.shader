// Bo góc cho UI Image (dùng cho card intro). Kích thước rect truyền qua _RectSize (px) để bo góc đúng tỉ lệ.
Shader "CherryGame/UI Rounded"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _RectSize ("Rect Size (px)", Vector) = (560,570,0,0)
        _Radius ("Corner Radius (px)", Float) = 40
        _UVRect ("Crop UV Rect (x,y,w,h)", Vector) = (0,0,1,1)
        _BorderWidth ("Border Width (px)", Float) = 10
        _BorderColor ("Border Color", Color) = (1,1,1,1)

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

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

            sampler2D _MainTex;
            fixed4 _Color;
            float4 _RectSize;
            float _Radius;
            float4 _UVRect;
            float _BorderWidth;
            fixed4 _BorderColor;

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
                float2 size = _RectSize.xy;
                float r = min(_Radius, min(size.x, size.y) * 0.5);
                float2 p = (i.uv - 0.5) * size;
                float2 q = abs(p) - (size * 0.5 - r);
                float d = length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - r; // khoảng cách có dấu tới mép (px)

                fixed4 col = tex2D(_MainTex, _UVRect.xy + i.uv * _UVRect.zw) * i.color; // cắt phần giữa ảnh bằng UV, không dùng sprite con
                float useBorder = step(0.001, _BorderWidth);
                float b = saturate(d + _BorderWidth + 0.75) * useBorder;
                col.rgb = lerp(col.rgb, _BorderColor.rgb, b);
                col.a = lerp(col.a, _BorderColor.a * i.color.a, b);
                col.a *= saturate(0.75 - d);
                return col;
            }
            ENDCG
        }
    }
}
