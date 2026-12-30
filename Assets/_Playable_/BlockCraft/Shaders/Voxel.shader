// Built-in Forward, unlit: atlas * vertex colour (baked sun + ambient occlusion), alpha cutout and a
// sky-coloured distance haze (same curve as BlockCraft/Sky, so the terrain edge melts into the sky).
Shader "BlockCraft/Voxel"
{
    Properties
    {
        _MainTex ("Atlas", 2D) = "white" {}
        _Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.4
        _HazeDistance ("Haze Distance", Float) = 40
        _HazeTop ("Sky Top", Color) = (0, 0.467, 1, 1)
        _HazeBottom ("Sky Horizon", Color) = (0.529, 0.808, 0.922, 1)
    }
    SubShader
    {
        Tags { "Queue" = "AlphaTest" "RenderType" = "TransparentCutout" "IgnoreProjector" = "True" }
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Cutoff;
            float _HazeDistance;
            float4 _HazeTop;
            float4 _HazeBottom;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                float4 haze : TEXCOORD1;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                float3 d = mul(unity_ObjectToWorld, v.vertex).xyz - _WorldSpaceCameraPos;
                float h = saturate(atan2(d.y, max(length(d.xz), 0.001)) / 1.5707963);
                float k = saturate(length(d) / _HazeDistance);
                o.haze.rgb = lerp(_HazeBottom.rgb, _HazeTop.rgb, pow(max(h, 0.0001), 0.6));
                o.haze.a = k * k * k * k;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float4 c = tex2D(_MainTex, i.uv);
                clip(c.a - _Cutoff);
                // transparent texels are black in the atlas (Luna's png optimiser does that anyway):
                // dividing by alpha removes the dark fringe of the filtered edges
                c.rgb /= max(c.a, 0.001);
                return fixed4(lerp(c.rgb * i.color.rgb, i.haze.rgb, i.haze.a), 1);
            }
            ENDCG
        }
    }
}
