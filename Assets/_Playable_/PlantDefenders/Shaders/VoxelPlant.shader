// Built-in Forward, unlit: vertex colour (with baked ambient occlusion) * fixed sun. Vertex alpha = glow (1 ignores the sun).
Shader "PlantDefenders/VoxelPlant"
{
    Properties
    {
        _Shade ("Shade Side Brightness", Range(0, 1)) = 0.62
    }
    SubShader
    {
        Tags { "Queue" = "Geometry" "RenderType" = "Opaque" }
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _Shade;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 color : COLOR;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                float3 n = normalize(mul((float3x3)unity_ObjectToWorld, v.normal));
                float sun = saturate(dot(n, float3(0.36, 0.80, 0.48)) * 0.6 + 0.5);
                float light = lerp(_Shade, 1.06, sun);
                o.color = float4(v.color.rgb * lerp(light, 1.0, v.color.a), 1);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                return i.color;
            }
            ENDCG
        }
    }
}
