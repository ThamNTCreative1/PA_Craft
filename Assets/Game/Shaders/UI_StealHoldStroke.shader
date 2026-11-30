Shader "SAEEH/UI/Steal Hold Stroke"
{
    Properties
    {
        [PerRendererData] _MainTex ("UI Texture", 2D) = "white" {}
        _Progress ("Hold progress", Range(0,1)) = 0
        _Width ("Colored ring width (fraction of diameter)", Range(0.01,0.2)) = 0.05
        _OutlineWidth ("White outer stroke width", Range(0,0.02)) = 0.018
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.5
            #include "UnityCG.cginc"
            float _Progress, _Width, _OutlineWidth;
            struct Vertex { float4 position : POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            Varyings vert(Vertex v)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(v.position);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }
            fixed4 frag(Varyings i) : SV_Target
            {
                float2 p = i.uv - 0.5;
                float r = length(p);
                float aa = max(fwidth(r), 0.0001);
                float inner = saturate(0.5 + (0.48 - _Width - r) / aa);
                float rim = saturate(0.5 + (0.48 - r) / aa);
                float outer = saturate(0.5 + (0.48 + _OutlineWidth - r) / aa);
                float coverage = outer - inner;
                float white = (outer - rim) / max(coverage, 0.0001);
                float turn = frac(atan2(p.x, p.y) / (2.0 * UNITY_PI) + 1.0);
                if (_Progress <= 0.0 || turn > _Progress) coverage = 0;
                return fixed4(lerp(i.color.rgb, fixed3(1, 1, 1), white), coverage * i.color.a);
            }
            ENDCG
        }
    }
}
