// Sky gradient on a cube around the camera (no skybox clear). Same colours as BlockCraft/Voxel haze.
Shader "BlockCraft/Sky"
{
    Properties
    {
        _HazeTop ("Sky Top", Color) = (0, 0.467, 1, 1)
        _HazeBottom ("Sky Horizon", Color) = (0.529, 0.808, 0.922, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "IgnoreProjector" = "True" }
        Pass
        {
            Cull Off
            ZWrite Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float4 _HazeTop;
            float4 _HazeBottom;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            v2f vert (float4 vertex : POSITION)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(vertex);
                o.dir = mul(unity_ObjectToWorld, vertex).xyz - _WorldSpaceCameraPos;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float h = saturate(atan2(i.dir.y, max(length(i.dir.xz), 0.001)) / 1.5707963);
                return fixed4(lerp(_HazeBottom.rgb, _HazeTop.rgb, pow(max(h, 0.0001), 0.6)), 1);
            }
            ENDCG
        }
    }
}
