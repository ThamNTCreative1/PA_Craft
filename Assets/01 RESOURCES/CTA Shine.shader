Shader "PCL/UI/CTA Shine"
{
    Properties
    {
        [PerRendererData] _MainTex ("Button", 2D) = "white" {}
        _Intensity ("Intensity", Range(0,1)) = 0.72
        _Width ("Stripe Width", Range(0.01,1)) = 0.24
        _Tilt ("Tilt", Range(-1,1)) = 0.19
        _SweepTime ("Sweep Duration (seconds)", Range(0.05,5)) = 0.79
        _PauseTime ("Pause Between Sweeps (seconds)", Range(0,10)) = 1.21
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

            struct Vertex { float4 position : POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            sampler2D _MainTex;
            float _Intensity, _Width, _Tilt, _SweepTime, _PauseTime;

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
                fixed4 color = tex2D(_MainTex, i.uv) * i.color;
                float cycle = _SweepTime + _PauseTime;
                float phase = saturate(frac(_Time.y / cycle) * cycle / _SweepTime);
                float halfWidth = _Width * 0.5;
                float margin = halfWidth + abs(_Tilt) * 0.5;
                float center = lerp(-margin, 1.0 + margin, phase);
                float distanceToStripe = abs(i.uv.x - (i.uv.y - 0.5) * _Tilt - center);
                float shine = 1.0 - smoothstep(halfWidth * 0.21, halfWidth, distanceToStripe);
                color.rgb = lerp(color.rgb, fixed3(1, 1, 1), shine * _Intensity);
                return color;
            }
            ENDCG
        }
    }
}
