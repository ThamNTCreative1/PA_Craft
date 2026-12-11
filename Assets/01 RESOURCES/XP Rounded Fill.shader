Shader "PCL/UI/XP Rounded Fill"
{
    Properties
    {
        [PerRendererData] _MainTex ("Fill", 2D) = "white" {}
        _Progress ("Progress", Range(0,1)) = 0
        _Aspect ("Bar width / height", Float) = 11.785714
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
            #include "UnityCG.cginc"
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            sampler2D _MainTex;
            float _Progress, _Aspect;
            Varyings vert(appdata_full v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.color = v.color;
                return o;
            }
            fixed4 frag(Varyings i) : SV_Target
            {
                float2 uv = i.uv;
                // At full XP the animated level label replaces the baked Lv.1.
                if (_Progress >= 1.0 && uv.x > 0.72 && uv.x < 0.90)
                    uv.x = 0.70;
                fixed4 color = tex2D(_MainTex, uv) * i.color;
                float width = _Progress * _Aspect;
                // The inner frame has an 11 px corner radius on its 28 px track.
                float radius = min(11.0 / 28.0, width * 0.5);
                float2 corner = max(float2(i.uv.x * _Aspect - width + radius,
                    abs(i.uv.y - 0.5) - (0.5 - radius)), 0.0);
                float distanceInside = radius - length(corner);
                float coverage = saturate(distanceInside / max(fwidth(distanceInside), 0.001) + 0.5);
                color.a *= _Progress >= 1.0 ? 1.0 : coverage;
                return color;
            }
            ENDCG
        }
    }
}
