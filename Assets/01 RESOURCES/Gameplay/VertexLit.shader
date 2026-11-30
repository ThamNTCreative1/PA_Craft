Shader "SAEEH/Vertex Lit"
{
    Properties { _MainTex ("Texture", 2D) = "white" {} _Color ("Tint", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert vertex:vert
        sampler2D _MainTex;
        fixed4 _Color;
        struct Input { float2 uv_MainTex; fixed4 vertexColor; };
        void vert(inout appdata_full v, out Input o) { UNITY_INITIALIZE_OUTPUT(Input,o); o.vertexColor = v.color; }
        void surf(Input IN, inout SurfaceOutput o) { fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color * IN.vertexColor; o.Albedo = c.rgb; o.Alpha = 1; }
        ENDCG
    }
    Fallback "Diffuse"
}
