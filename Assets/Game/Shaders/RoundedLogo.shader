Shader "SAEEH/UI/Rounded Logo"
{
    Properties
    {
        [PerRendererData] _MainTex ("Logo", 2D) = "white" {}
        _Radius ("Corner Radius (fraction of width)", Range(0, 0.5)) = 0.2
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "CanUseSpriteAtlas"="False" }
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

            sampler2D _MainTex;
            float _Radius;

            struct Vertex
            {
                float4 position : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct Interpolators
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            Interpolators vert(Vertex input)
            {
                Interpolators output;
                output.position = UnityObjectToClipPos(input.position);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            fixed4 frag(Interpolators input) : SV_Target
            {
                float2 corner = abs(input.uv - 0.5) - (0.5 - _Radius);
                float distanceToEdge = length(max(corner, 0)) + min(max(corner.x, corner.y), 0) - _Radius;
                float coverage = saturate(0.5 - distanceToEdge / max(fwidth(distanceToEdge), 0.00001));
                fixed4 color = tex2D(_MainTex, input.uv) * input.color;
                color.a *= coverage;
                return color;
            }
            ENDCG
        }
    }
}
