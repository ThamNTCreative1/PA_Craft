Shader "PCL/UI/BuildReveal"
{
    Properties
    {
        [PerRendererData] _MainTex ("Build", 2D) = "white" {}
        _Progress ("Progress", Range(0,1)) = 1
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
            struct InputVertex { float4 vertex : POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            struct Varyings { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            sampler2D _MainTex;
            float _Progress;
            Varyings vert(InputVertex v)
            {
                Varyings o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }
            fixed4 frag(Varyings i) : SV_Target
            {
                fixed4 color = tex2D(_MainTex, i.uv) * i.color;
                color.a *= saturate((_Progress * 1.006 - i.uv.y) / 0.006);
                return color;
            }
            ENDCG
        }
    }
}
