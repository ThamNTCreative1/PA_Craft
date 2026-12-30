// White ghost cube swelling over a block that was just placed: flat colour, drawn on top of everything.
Shader "BlockCraft/Flash"
{
    Properties
    {
        _Color ("Color", Color) = (1, 1, 1, 0.85)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+90" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Cull Back
            ZWrite Off
            ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float4 _Color;

            float4 vert (float4 vertex : POSITION) : SV_POSITION
            {
                return UnityObjectToClipPos(vertex);
            }

            fixed4 frag () : SV_Target
            {
                return _Color;
            }
            ENDCG
        }
    }
}
