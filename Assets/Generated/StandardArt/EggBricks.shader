Shader "SAEEH/BuiltIn/EggBricks"
{
    Properties
    {
        _BaseColor ("Tint", Color) = (1,1,1,1)
        _EggFlash ("Egg flash", Range(0,1)) = 0
        _LegoDetail ("Stud detail", 2D) = "white" {}
        [Normal] _LegoNormal ("Stud normal", 2D) = "bump" {}
        _CheckerDetail ("Checker", 2D) = "white" {}
        _Lego_Tiling ("Stud tiling", Float) = 1
        _Checker_Tiling ("Checker tiling", Float) = 1
        _IS_LEGODETAIL ("Studs", Float) = 0
        _IS_CHECKERDETAIL ("Checker enabled", Float) = 0
        _EMISSION ("Emissive", Float) = 0
        _Emission_Strength ("Emission strength", Float) = 1
        _Smoothness ("Smoothness", Range(0,1)) = 0.25
        _Surface ("Transparent", Float) = 0
        _SrcBlend ("Source blend", Float) = 1
        _DstBlend ("Destination blend", Float) = 0
        _ZWrite ("Depth write", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Blend [_SrcBlend] [_DstBlend]
        ZWrite [_ZWrite]
        CGPROGRAM
        #pragma target 3.0
        #pragma surface surf Standard vertex:vert keepalpha finalcolor:finish noforwardadd nolightmap novertexlights exclude_path:deferred exclude_path:prepass
        #pragma skip_variants FOG_EXP FOG_EXP2
        sampler2D _LegoDetail, _LegoNormal, _CheckerDetail;
        half4 _BaseColor;
        half _EggFlash;
        half _Lego_Tiling, _Checker_Tiling, _IS_LEGODETAIL, _IS_CHECKERDETAIL;
        half _Smoothness, _EMISSION, _Emission_Strength, _Surface;
        struct Input { float2 brickUV; float4 vertexColor; };
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.brickUV = v.texcoord2.xy;
            o.vertexColor = v.color;
        }
        void surf(Input i, inout SurfaceOutputStandard s)
        {
            half4 color = i.vertexColor * _BaseColor;
            if (_IS_LEGODETAIL > 0.5)
            {
                float2 uv = i.brickUV * _Lego_Tiling;
                color.rgb *= tex2D(_LegoDetail, uv).rgb;
                s.Normal = UnpackNormal(tex2D(_LegoNormal, uv));
            }
            if (_IS_CHECKERDETAIL > 0.5)
                color.rgb *= tex2D(_CheckerDetail, i.brickUV * _Checker_Tiling).rgb;
            s.Albedo = color.rgb;
            s.Smoothness = _Smoothness;
            s.Alpha = _Surface > 0.5 ? color.a : 1;
        }
        void finish(Input i, SurfaceOutputStandard s, inout fixed4 color)
        {
            color.rgb = min(color.rgb, 1.0) + s.Albedo * _EMISSION * _Emission_Strength * (i.vertexColor.a * _BaseColor.a);
            color.rgb = lerp(color.rgb, half3(3, 3, 3), _EggFlash);
        }
        ENDCG
    }
    FallBack "Diffuse"
}
