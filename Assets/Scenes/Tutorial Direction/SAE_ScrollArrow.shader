// Built-in pass for the tutorial's scrolling arrow03 sprite.
Shader "SAE/Scroll Arrow"
{
    Properties
    {
        _mainTexture ("Arrows", 2D) = "white" {}
        _scrollDirection ("Scroll Direction", Vector) = (-2,0,0,0)
        _tiling ("Tiling", Vector) = (1,1,0,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Offset -1, -1
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _mainTexture;
            float4 _scrollDirection;
            float4 _tiling;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                float stripLength = length(mul((float3x3)unity_ObjectToWorld, float3(1,0,0)));
                o.uv = float2(v.uv.x * stripLength, v.uv.y);
                return o;
            }

            half4 frag (v2f i) : SV_Target
            {
                float2 scrolled = i.uv * _tiling.xy + _Time.y * _scrollDirection.xy;
                return tex2D(_mainTexture, scrolled);
            }
            ENDCG
        }
    }
}
