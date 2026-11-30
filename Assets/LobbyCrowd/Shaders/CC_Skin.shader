// Built-in RP skin for CharacterCustomizer bodies/heads. Like the original shader graph,
// it cuts away skin that is covered by clothing (upper body / lower body / footwear masks)
// so the body does not poke through the clothes.
Shader "Claude/CC_Skin"
{
    Properties
    {
        _Color_Map ("Skin", 2D) = "white" {}
        _Normal_Map ("Normal", 2D) = "bump" {}
        _UpperBody_Mask ("Upper Body Mask", 2D) = "black" {}
        _LowerBody_Mask ("Lower Body Mask", 2D) = "black" {}
        _Footwear_Mask ("Footwear Mask", 2D) = "black" {}
        _Glossiness ("Smoothness", Range(0,1)) = 0.32
        _MaskCut ("Mask Cut", Range(0,1)) = 0.5
    }
    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows addshadow
        #pragma target 3.0
        sampler2D _Color_Map, _Normal_Map, _UpperBody_Mask, _LowerBody_Mask, _Footwear_Mask;
        half _Glossiness, _MaskCut;
        struct Input { float2 uv_Color_Map; };
        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            float2 uv = IN.uv_Color_Map;
            half covered = max(tex2D(_UpperBody_Mask, uv).r, max(tex2D(_LowerBody_Mask, uv).r, tex2D(_Footwear_Mask, uv).r));
            clip(_MaskCut - covered);
            o.Albedo = tex2D(_Color_Map, uv).rgb;
            o.Normal = UnpackNormal(tex2D(_Normal_Map, uv));
            o.Smoothness = _Glossiness;
            o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
