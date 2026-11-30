// Built-in RP replacement for CharacterCustomizer's URP apparel shader graph.
// Tints the base colour with the R/G/B channels of the tint mask.
Shader "Claude/CC_Apparel"
{
    Properties
    {
        _Base_Color ("Base Color", 2D) = "white" {}
        _Tint_Mask ("Tint Mask", 2D) = "black" {}
        _Normal ("Normal", 2D) = "bump" {}
        _Tint ("Tint", Color) = (1,1,1,1)
        _Tint_R ("Tint R", Color) = (1,1,1,1)
        _Tint_G ("Tint G", Color) = (1,1,1,1)
        _Tint_B ("Tint B", Color) = (1,1,1,1)
        _Glossiness ("Smoothness", Range(0,1)) = 0.25
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        Cull Off
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0
        sampler2D _Base_Color, _Tint_Mask, _Normal;
        fixed4 _Tint, _Tint_R, _Tint_G, _Tint_B;
        half _Glossiness;
        struct Input { float2 uv_Base_Color; };
        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 c = tex2D(_Base_Color, IN.uv_Base_Color);
            fixed3 m = tex2D(_Tint_Mask, IN.uv_Base_Color).rgb;
            fixed rest = saturate(1 - m.r - m.g - m.b);
            fixed3 tint = m.r * _Tint_R.rgb + m.g * _Tint_G.rgb + m.b * _Tint_B.rgb + rest;
            o.Albedo = c.rgb * tint * _Tint.rgb;
            o.Normal = UnpackNormal(tex2D(_Normal, IN.uv_Base_Color));
            o.Smoothness = _Glossiness;
            o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
